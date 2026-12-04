namespace BilliardsClub.DTO
{
    public class BanBidaDTO
    {
        public const string TRONG = "Trống";
        public const string DANG_CHOI = "Đang chơi";
        public const string BAO_TRI = "Bảo trì";

        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }

        // Hóa đơn đang mở của bàn (nếu bàn đang chơi)
        public int? MaHD { get; set; }
        public DateTime? GioBatDau { get; set; }

        public bool DangChoi { get { return TrangThai == DANG_CHOI && MaHD.HasValue; } }
        public bool Trong { get { return TrangThai == TRONG; } }
        public bool BaoTri { get { return TrangThai == BAO_TRI; } }

        public override string ToString()
        {
            return TenBan + " (" + LoaiBan + ")";
        }
    }
}
