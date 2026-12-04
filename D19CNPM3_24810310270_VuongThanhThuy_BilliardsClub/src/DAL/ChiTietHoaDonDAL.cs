using System.Data;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    // GỌI MÓN THEO MÔ HÌNH NGẮT KẾT NỐI:
    // SqlDataAdapter nạp ChiTietHoaDon của hóa đơn đang mở vào DataTable -> thêm / giảm / xóa món trên DataTable
    // -> SqlCommandBuilder sinh lệnh INSERT/UPDATE/DELETE -> adapter.Update() ghi xuống SQL Server.
    public class ChiTietHoaDonDAL
    {
        private SqlDataAdapter adapter;
        private SqlCommandBuilder builder;

        public DataTable NapChiTiet(int maHD)
        {
            SqlConnection conn = DBConnection.TaoKetNoi();
            SqlCommand cmd = new SqlCommand("SELECT MaHD, MaDV, SoLuong, DonGia FROM ChiTietHoaDon WHERE MaHD = @MaHD", conn);
            cmd.Parameters.Add(DBConnection.TS("@MaHD", maHD));

            adapter = new SqlDataAdapter(cmd);
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            builder = new SqlCommandBuilder(adapter);
            builder.ConflictOption = ConflictOption.OverwriteChanges;

            DataTable dt = new DataTable("ChiTietHoaDon");
            adapter.Fill(dt);
            return dt;
        }

        public int Luu(DataTable dt)
        {
            if (adapter == null) throw new InvalidOperationException("Chưa nạp danh sách món của hóa đơn.");
            return adapter.Update(dt);
        }
    }
}
