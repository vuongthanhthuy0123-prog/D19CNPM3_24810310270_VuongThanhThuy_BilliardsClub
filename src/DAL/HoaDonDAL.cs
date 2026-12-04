using System.Data;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    using BilliardsClub.DTO;

    // Các nghiệp vụ cần toàn vẹn dữ liệu đều chạy trong SqlTransaction
    public class HoaDonDAL
    {
        // ======================= MỞ BÀN =======================
        // Tạo HoaDon (GioBatDau = GETDATE(), TrangThai = 0) + đổi bàn sang "Đang chơi"
        public int MoBan(int maBan, out string thongBaoLoi)
        {
            thongBaoLoi = "";
            using (SqlConnection conn = DBConnection.TaoKetNoi())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdKT = new SqlCommand("SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @Ma", conn, trans);
                    cmdKT.Parameters.Add(DBConnection.TS("@Ma", maBan));
                    object tt = cmdKT.ExecuteScalar();
                    if (tt == null || tt.ToString() != BanBidaDTO.TRONG)
                    {
                        trans.Rollback();
                        thongBaoLoi = "Bàn này không còn trống (trạng thái hiện tại: " + tt + ").";
                        return -1;
                    }

                    SqlCommand cmdHD = new SqlCommand(
                        "INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) OUTPUT INSERTED.MaHD VALUES (@Ma, GETDATE(), 0)", conn, trans);
                    cmdHD.Parameters.Add(DBConnection.TS("@Ma", maBan));
                    int maHD = Convert.ToInt32(cmdHD.ExecuteScalar());

                    SqlCommand cmdBan = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @Ma", conn, trans);
                    cmdBan.Parameters.Add(DBConnection.TS("@Ma", maBan));
                    cmdBan.ExecuteNonQuery();

                    trans.Commit();
                    return maHD;
                }
                catch (Exception ex)
                {
                    try { trans.Rollback(); } catch { }
                    thongBaoLoi = "Lỗi khi mở bàn: " + ex.Message;
                    return -1;
                }
            }
        }

        // ======================= CHUYỂN BÀN =======================
        // Đổi MaBan của hóa đơn đang mở sang bàn trống + đảo trạng thái 2 bàn
        public bool ChuyenBan(int maHD, int tuBan, int denBan, out string thongBaoLoi)
        {
            thongBaoLoi = "";
            using (SqlConnection conn = DBConnection.TaoKetNoi())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdKT = new SqlCommand("SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @Den", conn, trans);
                    cmdKT.Parameters.Add(DBConnection.TS("@Den", denBan));
                    object tt = cmdKT.ExecuteScalar();
                    if (tt == null || tt.ToString() != BanBidaDTO.TRONG)
                    {
                        trans.Rollback();
                        thongBaoLoi = "Bàn muốn chuyển đến không còn trống.";
                        return false;
                    }

                    SqlCommand cmdHD = new SqlCommand(
                        "UPDATE HoaDon SET MaBan = @Den WHERE MaHD = @MaHD AND MaBan = @Tu AND TrangThai = 0", conn, trans);
                    cmdHD.Parameters.Add(DBConnection.TS("@Den", denBan));
                    cmdHD.Parameters.Add(DBConnection.TS("@MaHD", maHD));
                    cmdHD.Parameters.Add(DBConnection.TS("@Tu", tuBan));
                    if (cmdHD.ExecuteNonQuery() == 0)
                    {
                        trans.Rollback();
                        thongBaoLoi = "Hóa đơn không còn mở ở bàn này (có thể đã thanh toán).";
                        return false;
                    }

                    SqlCommand cmdBan = new SqlCommand(
                        "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @Den; " +
                        "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @Tu;", conn, trans);
                    cmdBan.Parameters.Add(DBConnection.TS("@Den", denBan));
                    cmdBan.Parameters.Add(DBConnection.TS("@Tu", tuBan));
                    cmdBan.ExecuteNonQuery();

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    try { trans.Rollback(); } catch { }
                    thongBaoLoi = "Lỗi khi chuyển bàn: " + ex.Message;
                    return false;
                }
            }
        }

        // Danh sách món của hóa đơn (kèm loại dịch vụ) - dùng cho hộp thoại thanh toán
        public List<ChiTietHoaDonDTO> LayChiTiet(int maHD)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT ct.MaHD, ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, ct.DonGia " +
                "FROM ChiTietHoaDon ct JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV WHERE ct.MaHD = @MaHD ORDER BY dv.TenDV",
                DBConnection.TS("@MaHD", maHD));
            List<ChiTietHoaDonDTO> ds = new List<ChiTietHoaDonDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new ChiTietHoaDonDTO
                {
                    MaHD = Convert.ToInt32(r["MaHD"]),
                    MaDV = Convert.ToInt32(r["MaDV"]),
                    TenDV = r["TenDV"].ToString(),
                    LoaiDV = r["LoaiDV"].ToString(),
                    SoLuong = Convert.ToInt32(r["SoLuong"]),
                    DonGia = Convert.ToDecimal(r["DonGia"])
                });
            }
            return ds;
        }

        // ======================= THANH TOÁN (SqlTransaction) =======================
        // 1. Cập nhật HoaDon (GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1)
        // 2. Duyệt ChiTietHoaDon: trừ TonKho (bỏ qua LoaiDV = 'Phụ kiện')
        // 3. Trả bàn về "Trống"
        // 4. Commit nếu tất cả thành công, lỗi bất kỳ -> Rollback
        public bool ThanhToan(HoaDonDTO hd, out string thongBaoLoi)
        {
            thongBaoLoi = "";
            using (SqlConnection conn = DBConnection.TaoKetNoi())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // ---- Bước 1: cập nhật hóa đơn ----
                    SqlCommand cmdHD = new SqlCommand(
                        "UPDATE HoaDon SET GioKetThuc = @GioKetThuc, TienGioChoi = @TienGio, TienDichVu = @TienDV, " +
                        "GiamGia = @GiamGia, TrangThai = 1 WHERE MaHD = @MaHD AND TrangThai = 0", conn, trans);
                    cmdHD.Parameters.Add(DBConnection.TS("@GioKetThuc", hd.GioKetThuc.Value));
                    cmdHD.Parameters.Add(DBConnection.TS("@TienGio", hd.TienGioChoi));
                    cmdHD.Parameters.Add(DBConnection.TS("@TienDV", hd.TienDichVu));
                    cmdHD.Parameters.Add(DBConnection.TS("@GiamGia", hd.GiamGia));
                    cmdHD.Parameters.Add(DBConnection.TS("@MaHD", hd.MaHD));
                    if (cmdHD.ExecuteNonQuery() == 0)
                    {
                        trans.Rollback();
                        thongBaoLoi = "Hóa đơn #" + hd.MaHD + " đã được thanh toán trước đó.";
                        return false;
                    }

                    // ---- Bước 2: duyệt chi tiết hóa đơn và trừ kho ----
                    List<ChiTietHoaDonDTO> dsMon = new List<ChiTietHoaDonDTO>();
                    SqlCommand cmdCT = new SqlCommand(
                        "SELECT ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong FROM ChiTietHoaDon ct " +
                        "JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV WHERE ct.MaHD = @MaHD", conn, trans);
                    cmdCT.Parameters.Add(DBConnection.TS("@MaHD", hd.MaHD));
                    using (SqlDataReader rd = cmdCT.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            dsMon.Add(new ChiTietHoaDonDTO
                            {
                                MaDV = rd.GetInt32(0),
                                TenDV = rd.GetString(1),
                                LoaiDV = rd.IsDBNull(2) ? "" : rd.GetString(2),
                                SoLuong = rd.GetInt32(3)
                            });
                        }
                    }

                    foreach (ChiTietHoaDonDTO mon in dsMon)
                    {
                        if (mon.LoaiDV == MenuDichVuDTO.PHU_KIEN) continue;     // thuê gậy, phấn... không trừ kho

                        SqlCommand cmdTon = new SqlCommand(
                            "SELECT TonKho FROM MenuDichVu WITH (UPDLOCK, ROWLOCK) WHERE MaDV = @MaDV", conn, trans);
                        cmdTon.Parameters.Add(DBConnection.TS("@MaDV", mon.MaDV));
                        int ton = Convert.ToInt32(cmdTon.ExecuteScalar());
                        if (ton < mon.SoLuong)
                        {
                            trans.Rollback();
                            thongBaoLoi = "\"" + mon.TenDV + "\" chỉ còn " + ton + " trong kho, không đủ " + mon.SoLuong + ".\n\n" +
                                          "Giao dịch đã được HỦY (Rollback): hóa đơn chưa thanh toán, bàn vẫn đang chơi.";
                            return false;
                        }

                        SqlCommand cmdTru = new SqlCommand(
                            "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV", conn, trans);
                        cmdTru.Parameters.Add(DBConnection.TS("@SoLuong", mon.SoLuong));
                        cmdTru.Parameters.Add(DBConnection.TS("@MaDV", mon.MaDV));
                        cmdTru.ExecuteNonQuery();
                    }

                    // ---- Bước 3: trả bàn về "Trống" ----
                    SqlCommand cmdBan = new SqlCommand("UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @Ma", conn, trans);
                    cmdBan.Parameters.Add(DBConnection.TS("@Ma", hd.MaBan));
                    cmdBan.ExecuteNonQuery();

                    // ---- Bước 4: xác nhận giao dịch ----
                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    try { trans.Rollback(); } catch { }
                    thongBaoLoi = "Lỗi khi thanh toán: " + ex.Message + "\n\nGiao dịch đã được HỦY (Rollback), dữ liệu không bị thay đổi.";
                    return false;
                }
            }
        }
    }
}
