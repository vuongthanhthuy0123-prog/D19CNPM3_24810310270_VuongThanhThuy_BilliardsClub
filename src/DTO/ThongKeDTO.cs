namespace BilliardsClub.DTO
{
    // Các thẻ KPI tổng quan
    public class TongQuanDTO
    {
        public int SoHoaDon { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public decimal DoanhThu { get { return TienGioChoi + TienDichVu - GiamGia; } }
    }

    // Doanh thu theo từng ngày
    public class DoanhThuNgayDTO
    {
        public DateTime Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public decimal DoanhThu { get { return TienGioChoi + TienDichVu - GiamGia; } }
    }

    // Hiệu suất khai thác từng bàn
    public class HieuSuatBanDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public int SoLuot { get; set; }
        public double TongGioChoi { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal DoanhThu { get; set; }
    }

    // Số hóa đơn theo khung giờ trong ngày
    public class KhungGioDTO
    {
        public string KhungGio { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
        public double TyLe { get; set; }                 // % số hóa đơn
    }

    // Dịch vụ bán chạy
    public class TopDichVuDTO
    {
        public int Hang { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }
}
