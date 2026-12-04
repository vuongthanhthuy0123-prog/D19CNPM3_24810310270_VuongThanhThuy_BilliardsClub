using System.Data;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    using BilliardsClub.DTO;

    // Báo cáo - thống kê: chỉ tính các hóa đơn ĐÃ THANH TOÁN, lọc theo ngày kết thúc (ngày thu tiền)
    public class ThongKeDAL
    {
        private const string DIEU_KIEN = " h.TrangThai = 1 AND CAST(h.GioKetThuc AS DATE) BETWEEN @Tu AND @Den ";

        private static SqlParameter[] KhoangNgay(DateTime tu, DateTime den)
        {
            return new[] { DBConnection.TS("@Tu", tu.Date), DBConnection.TS("@Den", den.Date) };
        }

        // 3.1 - KPI tổng quan
        public TongQuanDTO TongQuan(DateTime tu, DateTime den)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT COUNT(*) AS SoHD, ISNULL(SUM(h.TienGioChoi), 0) AS TienGio, ISNULL(SUM(h.TienDichVu), 0) AS TienDV, " +
                "ISNULL(SUM(h.GiamGia), 0) AS GiamGia FROM HoaDon h WHERE" + DIEU_KIEN, KhoangNgay(tu, den));
            DataRow r = dt.Rows[0];
            return new TongQuanDTO
            {
                SoHoaDon = Convert.ToInt32(r["SoHD"]),
                TienGioChoi = Convert.ToDecimal(r["TienGio"]),
                TienDichVu = Convert.ToDecimal(r["TienDV"]),
                GiamGia = Convert.ToDecimal(r["GiamGia"])
            };
        }

        // 3.1 - Doanh thu theo từng ngày
        public List<DoanhThuNgayDTO> DoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT CAST(h.GioKetThuc AS DATE) AS Ngay, COUNT(*) AS SoHD, SUM(h.TienGioChoi) AS TienGio, " +
                "SUM(h.TienDichVu) AS TienDV, SUM(h.GiamGia) AS GiamGia FROM HoaDon h WHERE" + DIEU_KIEN +
                "GROUP BY CAST(h.GioKetThuc AS DATE) ORDER BY Ngay", KhoangNgay(tu, den));
            List<DoanhThuNgayDTO> ds = new List<DoanhThuNgayDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new DoanhThuNgayDTO
                {
                    Ngay = Convert.ToDateTime(r["Ngay"]),
                    SoHoaDon = Convert.ToInt32(r["SoHD"]),
                    TienGioChoi = Convert.ToDecimal(r["TienGio"]),
                    TienDichVu = Convert.ToDecimal(r["TienDV"]),
                    GiamGia = Convert.ToDecimal(r["GiamGia"])
                });
            }
            return ds;
        }

        // 3.2 - Tổng số giờ chơi và doanh thu theo từng bàn
        public List<HieuSuatBanDTO> HieuSuatTheoBan(DateTime tu, DateTime den)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT b.MaBan, b.TenBan, b.LoaiBan, COUNT(h.MaHD) AS SoLuot, " +
                "ISNULL(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)), 0) / 60.0 AS TongGio, " +
                "ISNULL(SUM(h.TienGioChoi), 0) AS TienGio, " +
                "ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS DoanhThu " +
                "FROM BanBida b LEFT JOIN HoaDon h ON h.MaBan = b.MaBan AND" + DIEU_KIEN +
                "GROUP BY b.MaBan, b.TenBan, b.LoaiBan ORDER BY DoanhThu DESC", KhoangNgay(tu, den));
            List<HieuSuatBanDTO> ds = new List<HieuSuatBanDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new HieuSuatBanDTO
                {
                    MaBan = Convert.ToInt32(r["MaBan"]),
                    TenBan = r["TenBan"].ToString(),
                    LoaiBan = r["LoaiBan"].ToString(),
                    SoLuot = Convert.ToInt32(r["SoLuot"]),
                    TongGioChoi = Convert.ToDouble(r["TongGio"]),
                    TienGioChoi = Convert.ToDecimal(r["TienGio"]),
                    DoanhThu = Convert.ToDecimal(r["DoanhThu"])
                });
            }
            return ds;
        }

        // 3.2 - Số hóa đơn theo khung giờ mở bàn (Sáng 08-12h, Chiều 12-18h, Tối 18-24h)
        public List<KhungGioDTO> TheoKhungGio(DateTime tu, DateTime den)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT k.KhungGio, k.ThuTu, COUNT(*) AS SoHD, SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia) AS DoanhThu " +
                "FROM HoaDon h CROSS APPLY (SELECT CASE " +
                "  WHEN DATEPART(HOUR, h.GioBatDau) BETWEEN 8 AND 11 THEN N'Sáng (08h - 12h)' " +
                "  WHEN DATEPART(HOUR, h.GioBatDau) BETWEEN 12 AND 17 THEN N'Chiều (12h - 18h)' " +
                "  WHEN DATEPART(HOUR, h.GioBatDau) >= 18 THEN N'Tối (18h - 24h)' " +
                "  ELSE N'Đêm khuya (00h - 08h)' END AS KhungGio, " +
                "  CASE WHEN DATEPART(HOUR, h.GioBatDau) BETWEEN 8 AND 11 THEN 1 " +
                "       WHEN DATEPART(HOUR, h.GioBatDau) BETWEEN 12 AND 17 THEN 2 " +
                "       WHEN DATEPART(HOUR, h.GioBatDau) >= 18 THEN 3 ELSE 4 END AS ThuTu) k " +
                "WHERE" + DIEU_KIEN + "GROUP BY k.KhungGio, k.ThuTu ORDER BY k.ThuTu", KhoangNgay(tu, den));
            List<KhungGioDTO> ds = new List<KhungGioDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new KhungGioDTO
                {
                    KhungGio = r["KhungGio"].ToString(),
                    SoHoaDon = Convert.ToInt32(r["SoHD"]),
                    DoanhThu = Convert.ToDecimal(r["DoanhThu"])
                });
            }
            return ds;
        }

        // 3.3 - Top 5 dịch vụ bán chạy (SqlDataReader)
        public List<TopDichVuDTO> TopDichVu(DateTime tu, DateTime den, int soLuong)
        {
            List<TopDichVuDTO> ds = new List<TopDichVuDTO>();
            string sql = "SELECT TOP (@Top) dv.TenDV, dv.LoaiDV, SUM(ct.SoLuong) AS SoLuong, SUM(ct.SoLuong * ct.DonGia) AS DoanhThu " +
                         "FROM ChiTietHoaDon ct JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV JOIN HoaDon h ON ct.MaHD = h.MaHD " +
                         "WHERE" + DIEU_KIEN + "GROUP BY dv.TenDV, dv.LoaiDV ORDER BY SoLuong DESC, DoanhThu DESC";
            using (SqlConnection conn = DBConnection.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(KhoangNgay(tu, den));
                cmd.Parameters.Add(DBConnection.TS("@Top", soLuong));
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    int hang = 0;
                    while (rd.Read())
                    {
                        ds.Add(new TopDichVuDTO
                        {
                            Hang = ++hang,
                            TenDV = rd.GetString(0),
                            LoaiDV = rd.IsDBNull(1) ? "" : rd.GetString(1),
                            SoLuongBan = rd.GetInt32(2),
                            DoanhThu = rd.GetDecimal(3)
                        });
                    }
                }
            }
            return ds;
        }

        // 3.3 - Đồ ăn / Đồ uống sắp hết hàng (TonKho <= ngưỡng)
        public List<MenuDichVuDTO> SapHetHang(int nguong)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu " +
                "WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= @Nguong ORDER BY TonKho, TenDV",
                DBConnection.TS("@Nguong", nguong));
            List<MenuDichVuDTO> ds = new List<MenuDichVuDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new MenuDichVuDTO
                {
                    MaDV = Convert.ToInt32(r["MaDV"]),
                    TenDV = r["TenDV"].ToString(),
                    LoaiDV = r["LoaiDV"].ToString(),
                    DonGia = Convert.ToDecimal(r["DonGia"]),
                    TonKho = Convert.ToInt32(r["TonKho"])
                });
            }
            return ds;
        }
    }
}
