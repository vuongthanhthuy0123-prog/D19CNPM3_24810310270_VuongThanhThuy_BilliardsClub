namespace BilliardsClub.BUS
{
    using BilliardsClub.DAL;
    using BilliardsClub.DTO;

    public class MenuDichVuBUS
    {
        public static readonly string[] CAC_LOAI = { MenuDichVuDTO.DO_UONG, MenuDichVuDTO.DO_AN, MenuDichVuDTO.PHU_KIEN };
        private readonly MenuDichVuDAL dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> TimKiem(string tuKhoa, string loaiDV) { return dal.TimKiem((tuKhoa ?? "").Trim(), loaiDV); }

        private string KiemTra(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV)) return "Chưa nhập tên dịch vụ.";
            if (Array.IndexOf(CAC_LOAI, dv.LoaiDV) < 0) return "Loại dịch vụ không hợp lệ.";
            if (dv.DonGia < 0) return "Đơn giá không được âm.";
            if (dv.TonKho < 0) return "Tồn kho không được âm.";
            if (!dv.CoQuanLyKho) dv.TonKho = 0;              // phụ kiện cho thuê không quản lý tồn kho
            if (dal.TrungTen(dv.TenDV, dv.MaDV)) return "Dịch vụ \"" + dv.TenDV + "\" đã có trong menu.";
            return "";
        }

        public string Them(MenuDichVuDTO dv)
        {
            try
            {
                dv.MaDV = 0;
                string loi = KiemTra(dv);
                if (loi != "") return loi;
                dv.MaDV = dal.Them(dv);
                return "";
            }
            catch (Exception ex) { return LoiCSDL.DichLoi(ex, "dịch vụ"); }
        }

        public string Sua(MenuDichVuDTO dv)
        {
            try
            {
                string loi = KiemTra(dv);
                if (loi != "") return loi;
                return dal.Sua(dv) ? "" : "Không tìm thấy dịch vụ để sửa.";
            }
            catch (Exception ex) { return LoiCSDL.DichLoi(ex, "dịch vụ"); }
        }

        public string Xoa(int maDV)
        {
            try { return dal.Xoa(maDV) ? "" : "Không tìm thấy dịch vụ để xóa."; }
            catch (Exception ex) { return LoiCSDL.DichLoi(ex, "dịch vụ"); }
        }

        public string NhapHang(MenuDichVuDTO dv, int soLuong)
        {
            if (!dv.CoQuanLyKho) return "Phụ kiện cho thuê không cần nhập kho.";
            if (soLuong <= 0) return "Số lượng nhập phải lớn hơn 0.";
            try { return dal.NhapHang(dv.MaDV, soLuong) ? "" : "Không tìm thấy dịch vụ."; }
            catch (Exception ex) { return LoiCSDL.DichLoi(ex, "dịch vụ"); }
        }
    }
}
