using System.Data;

namespace BilliardsClub.BUS
{
    using BilliardsClub.DAL;
    using BilliardsClub.DTO;

    public class HoaDonBUS
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();
        private readonly ChiTietHoaDonDAL chiTietDAL = new ChiTietHoaDonDAL();
        private readonly BanBidaDAL banDAL = new BanBidaDAL();

        // ======================= QUY TẮC TÍNH GIỜ =======================
        public static int TongPhut(DateTime gioBatDau, DateTime gioKetThuc)
        {
            return Math.Max(0, (int)Math.Floor((gioKetThuc - gioBatDau).TotalMinutes));
        }

        // Làm tròn block 15 phút (dưới 15 phút tính 15 phút = 0.25 giờ), hoặc tính chính xác từng phút (tối thiểu 1 phút)
        public static double SoGioTinhTien(int tongPhut, bool lamTronBlock15)
        {
            int phut = Math.Max(1, tongPhut);
            if (lamTronBlock15)
            {
                int soBlock = (int)Math.Ceiling(phut / 15.0);
                return soBlock * 0.25;
            }
            return phut / 60.0;
        }

        public static decimal TienGioChoi(double soGio, decimal giaTheoGio)
        {
            return Math.Round((decimal)soGio * giaTheoGio, 0);            // TienGioChoi = SoGio × GiaTheoGio
        }

        public static string ThoiGianDaChoi(DateTime gioBatDau, DateTime bayGio)
        {
            TimeSpan t = bayGio - gioBatDau;
            if (t.TotalSeconds < 0) t = TimeSpan.Zero;
            return ((int)t.TotalHours).ToString("00") + ":" + t.Minutes.ToString("00") + ":" + t.Seconds.ToString("00");
        }

        // ======================= MỞ BÀN / CHUYỂN BÀN =======================
        public int MoBan(BanBidaDTO ban, out string loi)
        {
            if (ban == null) { loi = "Chưa chọn bàn."; return -1; }
            if (ban.BaoTri) { loi = "Bàn đang bảo trì, không thể mở."; return -1; }
            if (!ban.Trong) { loi = "Bàn này đang có khách."; return -1; }
            return dal.MoBan(ban.MaBan, out loi);
        }

        public bool ChuyenBan(BanBidaDTO tuBan, BanBidaDTO denBan, out string loi)
        {
            if (tuBan == null || !tuBan.DangChoi) { loi = "Chỉ chuyển được bàn đang chơi."; return false; }
            if (denBan == null) { loi = "Chưa chọn bàn muốn chuyển đến."; return false; }
            if (!denBan.Trong) { loi = "Bàn muốn chuyển đến phải đang trống."; return false; }
            if (tuBan.MaBan == denBan.MaBan) { loi = "Hãy chọn một bàn khác."; return false; }
            return dal.ChuyenBan(tuBan.MaHD.Value, tuBan.MaBan, denBan.MaBan, out loi);
        }

        // ======================= GỌI MÓN (DataTable ngắt kết nối) =======================
        public DataTable NapChiTiet(int maHD, List<MenuDichVuDTO> menu)
        {
            DataTable dt = chiTietDAL.NapChiTiet(maHD);                                   // SqlDataAdapter.Fill
            dt.Columns.Add("TenDV", typeof(string));                                      // cột hiển thị
            dt.Columns.Add("LoaiDV", typeof(string));
            dt.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");             // cột tính toán
            foreach (DataRow r in dt.Rows)
            {
                MenuDichVuDTO dv = menu.FirstOrDefault(x => x.MaDV == Convert.ToInt32(r["MaDV"]));
                r["TenDV"] = dv == null ? "?" : dv.TenDV;
                r["LoaiDV"] = dv == null ? "" : dv.LoaiDV;
            }
            dt.AcceptChanges();
            return dt;
        }

        private static DataRow TimDong(DataTable dt, int maDV)
        {
            return dt.Rows.Cast<DataRow>().FirstOrDefault(r => r.RowState != DataRowState.Deleted &&
                                                               Convert.ToInt32(r["MaDV"]) == maDV);
        }

        // Thêm món: đã có thì cộng dồn SoLuong, chưa có thì thêm dòng mới. Kiểm tra tồn kho với Đồ ăn / Đồ uống.
        public string ThemMon(DataTable dt, int maHD, MenuDichVuDTO dv, int soLuong)
        {
            if (dv == null) return "Chưa chọn món / dịch vụ.";
            if (soLuong <= 0) return "Số lượng phải lớn hơn 0.";

            DataRow dong = TimDong(dt, dv.MaDV);
            int daGoi = dong == null ? 0 : Convert.ToInt32(dong["SoLuong"]);
            if (dv.CoQuanLyKho && daGoi + soLuong > dv.TonKho)
            {
                return "\"" + dv.TenDV + "\" chỉ còn " + dv.TonKho + " trong kho" +
                       (daGoi > 0 ? " (bàn này đã gọi " + daGoi + ")" : "") + ".\nKhông thể gọi thêm " + soLuong + ".";
            }

            if (dong != null)
            {
                dong["SoLuong"] = daGoi + soLuong;
            }
            else
            {
                dong = dt.NewRow();
                dong["MaHD"] = maHD;
                dong["MaDV"] = dv.MaDV;
                dong["SoLuong"] = soLuong;
                dong["DonGia"] = dv.DonGia;          // lưu đơn giá tại thời điểm gọi
                dong["TenDV"] = dv.TenDV;
                dong["LoaiDV"] = dv.LoaiDV;
                dt.Rows.Add(dong);
            }
            return LuuThayDoi(dt);
        }

        // Giảm 1 đơn vị; còn 1 thì xóa luôn món khỏi hóa đơn
        public string GiamMon(DataTable dt, DataRow dong)
        {
            if (dong == null || dong.RowState == DataRowState.Deleted) return "Chưa chọn món.";
            int sl = Convert.ToInt32(dong["SoLuong"]);
            if (sl > 1) dong["SoLuong"] = sl - 1;
            else dong.Delete();
            return LuuThayDoi(dt);
        }

        public string XoaMon(DataTable dt, DataRow dong)
        {
            if (dong == null || dong.RowState == DataRowState.Deleted) return "Chưa chọn món.";
            dong.Delete();
            return LuuThayDoi(dt);
        }

        // adapter.Update() -> ghi thay đổi của DataTable xuống CSDL; lỗi thì hoàn tác thay đổi trên DataTable
        private string LuuThayDoi(DataTable dt)
        {
            try
            {
                chiTietDAL.Luu(dt);
                return "";
            }
            catch (Exception ex)
            {
                dt.RejectChanges();
                return LoiCSDL.DichLoi(ex, "món");
            }
        }

        public static decimal TienDichVu(DataTable dt)
        {
            decimal tong = 0;
            if (dt == null) return 0;
            foreach (DataRow r in dt.Rows)
                if (r.RowState != DataRowState.Deleted)
                    tong += Convert.ToInt32(r["SoLuong"]) * Convert.ToDecimal(r["DonGia"]);
            return tong;
        }

        // ======================= THANH TOÁN =======================
        // Lập hóa đơn tạm tính: giờ kết thúc = GETDATE() của SQL Server tại thời điểm mở hộp thoại thanh toán
        public HoaDonDTO LapHoaDonTamTinh(BanBidaDTO ban, bool lamTronBlock15, out List<ChiTietHoaDonDTO> dsMon)
        {
            DateTime gioKetThuc = banDAL.GioHienTaiServer();
            dsMon = dal.LayChiTiet(ban.MaHD.Value);
            HoaDonDTO hd = new HoaDonDTO
            {
                MaHD = ban.MaHD.Value,
                MaBan = ban.MaBan,
                TenBan = ban.TenBan,
                GiaTheoGio = ban.GiaTheoGio,
                GioBatDau = ban.GioBatDau.Value,
                GioKetThuc = gioKetThuc,
                TienDichVu = dsMon.Sum(x => x.ThanhTien)
            };
            TinhLaiTienGio(hd, lamTronBlock15);
            return hd;
        }

        public static void TinhLaiTienGio(HoaDonDTO hd, bool lamTronBlock15)
        {
            hd.TongPhut = TongPhut(hd.GioBatDau, hd.GioKetThuc.Value);
            hd.SoGioTinhTien = SoGioTinhTien(hd.TongPhut, lamTronBlock15);
            hd.TienGioChoi = TienGioChoi(hd.SoGioTinhTien, hd.GiaTheoGio);
        }

        public bool ThanhToan(HoaDonDTO hd, out string loi)
        {
            if (hd.GiamGia < 0) { loi = "Giảm giá không được âm."; return false; }
            if (hd.GiamGia > hd.TienGioChoi + hd.TienDichVu) { loi = "Giảm giá không được lớn hơn tổng tiền."; return false; }
            return dal.ThanhToan(hd, out loi);            // SqlTransaction ở tầng DAL
        }
    }
}
