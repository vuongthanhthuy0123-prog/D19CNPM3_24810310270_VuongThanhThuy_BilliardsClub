namespace BilliardsClub.DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public DateTime GioBatDau { get; set; }
        public DateTime? GioKetThuc { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public bool TrangThai { get; set; }              // false: đang mở, true: đã thanh toán

        // Thông tin tính giờ (dùng để hiển thị khi thanh toán)
        public int TongPhut { get; set; }
        public double SoGioTinhTien { get; set; }

        public decimal TongTien
        {
            get { return Math.Max(0, TienGioChoi + TienDichVu - GiamGia); }
        }
    }
}
