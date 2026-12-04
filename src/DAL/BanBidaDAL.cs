using System.Data;

namespace BilliardsClub.DAL
{
    using BilliardsClub.DTO;

    public class BanBidaDAL
    {
        // Danh sách bàn + hóa đơn đang mở (nếu có) của từng bàn
        public List<BanBidaDTO> LayDanhSach()
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai, h.MaHD, h.GioBatDau " +
                "FROM BanBida b LEFT JOIN HoaDon h ON h.MaBan = b.MaBan AND h.TrangThai = 0 " +
                "ORDER BY b.MaBan");
            List<BanBidaDTO> ds = new List<BanBidaDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new BanBidaDTO
                {
                    MaBan = Convert.ToInt32(r["MaBan"]),
                    TenBan = r["TenBan"].ToString(),
                    LoaiBan = r["LoaiBan"].ToString(),
                    GiaTheoGio = Convert.ToDecimal(r["GiaTheoGio"]),
                    TrangThai = r["TrangThai"].ToString(),
                    MaHD = r["MaHD"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaHD"]),
                    GioBatDau = r["GioBatDau"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["GioBatDau"])
                });
            }
            return ds;
        }

        // Chuyển bàn giữa "Trống" <-> "Bảo trì" (chỉ khi bàn không có khách)
        public bool DoiTrangThai(int maBan, string tuTrangThai, string sangTrangThai)
        {
            return DBConnection.ExecuteNonQuery(
                "UPDATE BanBida SET TrangThai = @Moi WHERE MaBan = @Ma AND TrangThai = @Cu",
                DBConnection.TS("@Moi", sangTrangThai), DBConnection.TS("@Ma", maBan), DBConnection.TS("@Cu", tuTrangThai)) > 0;
        }

        public DateTime GioHienTaiServer()
        {
            return Convert.ToDateTime(DBConnection.ExecuteScalar("SELECT GETDATE()"));
        }
    }
}
