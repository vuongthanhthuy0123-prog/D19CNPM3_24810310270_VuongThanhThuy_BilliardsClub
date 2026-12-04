namespace BilliardsClub.DTO
{
    public class MenuDichVuDTO
    {
        public const string DO_UONG = "Đồ uống";
        public const string DO_AN = "Đồ ăn";
        public const string PHU_KIEN = "Phụ kiện";

        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        // Đồ ăn / Đồ uống thì quản lý tồn kho, Phụ kiện (thuê gậy, phấn...) thì không
        public bool CoQuanLyKho { get { return LoaiDV != PHU_KIEN; } }

        public string HienThi
        {
            get
            {
                return TenDV + " - " + DonGia.ToString("N0") + "đ" + (CoQuanLyKho ? "  (còn " + TonKho + ")" : "");
            }
        }

        public override string ToString()
        {
            return HienThi;
        }
    }
}
