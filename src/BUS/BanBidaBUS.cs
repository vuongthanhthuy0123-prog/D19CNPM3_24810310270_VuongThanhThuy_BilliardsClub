namespace BilliardsClub.BUS
{
    using BilliardsClub.DAL;
    using BilliardsClub.DTO;

    public class BanBidaBUS
    {
        private readonly BanBidaDAL dal = new BanBidaDAL();

        public List<BanBidaDTO> LayDanhSach() { return dal.LayDanhSach(); }
        public DateTime GioHienTai() { return dal.GioHienTaiServer(); }

        // Bàn trống <-> Bảo trì (bàn đang có khách thì không được đổi)
        public string DoiBaoTri(BanBidaDTO ban)
        {
            try
            {
                if (ban.DangChoi) return "Bàn đang có khách chơi, không thể chuyển sang bảo trì.";
                bool ok = ban.BaoTri
                    ? dal.DoiTrangThai(ban.MaBan, BanBidaDTO.BAO_TRI, BanBidaDTO.TRONG)
                    : dal.DoiTrangThai(ban.MaBan, BanBidaDTO.TRONG, BanBidaDTO.BAO_TRI);
                return ok ? "" : "Trạng thái bàn đã thay đổi, hãy tải lại sơ đồ.";
            }
            catch (Exception ex) { return LoiCSDL.DichLoi(ex, "bàn"); }
        }
    }
}
