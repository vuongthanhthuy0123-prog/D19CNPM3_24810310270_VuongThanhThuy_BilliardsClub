namespace BilliardsClub.BUS
{
    using BilliardsClub.DAL;
    using BilliardsClub.DTO;

    public class ThongKeBUS
    {
        public const int NGUONG_TON_KHO = 10;
        public const int MUC_TON_DE_XUAT = 50;           // nhập hàng cho đủ 50 đơn vị
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public string KiemTraKhoangNgay(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date) return "\"Từ ngày\" phải nhỏ hơn hoặc bằng \"Đến ngày\".";
            if ((den.Date - tu.Date).TotalDays > 366) return "Chỉ thống kê tối đa 1 năm mỗi lần.";
            return "";
        }

        public TongQuanDTO TongQuan(DateTime tu, DateTime den) { return dal.TongQuan(tu, den); }

        // Điền đủ các ngày trong khoảng (ngày không có khách = 0) để bảng và biểu đồ liền mạch
        public List<DoanhThuNgayDTO> DoanhThuTheoNgay(DateTime tu, DateTime den)
        {
            Dictionary<DateTime, DoanhThuNgayDTO> coDuLieu = dal.DoanhThuTheoNgay(tu, den).ToDictionary(x => x.Ngay.Date);
            List<DoanhThuNgayDTO> ds = new List<DoanhThuNgayDTO>();
            for (DateTime d = tu.Date; d <= den.Date; d = d.AddDays(1))
            {
                DoanhThuNgayDTO x;
                ds.Add(coDuLieu.TryGetValue(d, out x) ? x : new DoanhThuNgayDTO { Ngay = d });
            }
            return ds;
        }

        public List<HieuSuatBanDTO> HieuSuatTheoBan(DateTime tu, DateTime den) { return dal.HieuSuatTheoBan(tu, den); }

        // Gộp hiệu suất theo loại bàn (Pool / Carom / Snooker)
        public List<HieuSuatBanDTO> HieuSuatTheoLoaiBan(List<HieuSuatBanDTO> theoBan)
        {
            return theoBan.GroupBy(x => x.LoaiBan)
                          .Select(g => new HieuSuatBanDTO
                          {
                              LoaiBan = g.Key,
                              TenBan = g.Key,
                              SoLuot = g.Sum(x => x.SoLuot),
                              TongGioChoi = g.Sum(x => x.TongGioChoi),
                              TienGioChoi = g.Sum(x => x.TienGioChoi),
                              DoanhThu = g.Sum(x => x.DoanhThu)
                          })
                          .OrderByDescending(x => x.DoanhThu).ToList();
        }

        public List<KhungGioDTO> TheoKhungGio(DateTime tu, DateTime den)
        {
            List<KhungGioDTO> ds = dal.TheoKhungGio(tu, den);
            int tong = ds.Sum(x => x.SoHoaDon);
            foreach (KhungGioDTO k in ds) k.TyLe = tong == 0 ? 0 : k.SoHoaDon * 100.0 / tong;
            return ds;
        }

        public List<TopDichVuDTO> Top5DichVu(DateTime tu, DateTime den) { return dal.TopDichVu(tu, den, 5); }
        public List<MenuDichVuDTO> SapHetHang() { return dal.SapHetHang(NGUONG_TON_KHO); }

        // Xuất danh sách cần nhập hàng ra file CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt)
        public void XuatCsvNhapHang(List<MenuDichVuDTO> ds, string duongDan)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("Mã DV,Tên dịch vụ,Loại,Đơn giá,Tồn kho,Số lượng đề xuất nhập");
            foreach (MenuDichVuDTO dv in ds)
            {
                int deXuat = Math.Max(0, MUC_TON_DE_XUAT - dv.TonKho);
                sb.AppendLine(dv.MaDV + "," + Csv(dv.TenDV) + "," + Csv(dv.LoaiDV) + "," +
                              dv.DonGia.ToString("0") + "," + dv.TonKho + "," + deXuat);
            }
            File.WriteAllText(duongDan, sb.ToString(), new System.Text.UTF8Encoding(true));
        }

        private static string Csv(string s)
        {
            s = s ?? "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n")) return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
