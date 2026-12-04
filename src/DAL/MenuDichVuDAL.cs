using System.Data;

namespace BilliardsClub.DAL
{
    using BilliardsClub.DTO;

    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> TimKiem(string tuKhoa, string loaiDV)
        {
            DataTable dt = DBConnection.ExecuteQuery(
                "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu " +
                "WHERE TenDV LIKE @TuKhoa AND (@Loai = N'' OR LoaiDV = @Loai) ORDER BY LoaiDV, TenDV",
                DBConnection.TS("@TuKhoa", "%" + tuKhoa + "%"), DBConnection.TS("@Loai", loaiDV ?? ""));
            List<MenuDichVuDTO> ds = new List<MenuDichVuDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new MenuDichVuDTO
                {
                    MaDV = Convert.ToInt32(r["MaDV"]),
                    TenDV = r["TenDV"].ToString(),
                    LoaiDV = r["LoaiDV"].ToString(),
                    DonGia = Convert.ToDecimal(r["DonGia"]),
                    TonKho = Convert.ToInt32(r["TonKho"])
                });
            }
            return ds;
        }

        public bool TrungTen(string tenDV, int boQuaMa)
        {
            return Convert.ToInt32(DBConnection.ExecuteScalar(
                "SELECT COUNT(*) FROM MenuDichVu WHERE TenDV = @Ten AND MaDV <> @Ma",
                DBConnection.TS("@Ten", tenDV), DBConnection.TS("@Ma", boQuaMa))) > 0;
        }

        public int Them(MenuDichVuDTO dv)
        {
            return Convert.ToInt32(DBConnection.ExecuteScalar(
                "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) OUTPUT INSERTED.MaDV VALUES (@Ten, @Loai, @Gia, @Ton)",
                DBConnection.TS("@Ten", dv.TenDV), DBConnection.TS("@Loai", dv.LoaiDV),
                DBConnection.TS("@Gia", dv.DonGia), DBConnection.TS("@Ton", dv.TonKho)));
        }

        public bool Sua(MenuDichVuDTO dv)
        {
            return DBConnection.ExecuteNonQuery(
                "UPDATE MenuDichVu SET TenDV = @Ten, LoaiDV = @Loai, DonGia = @Gia, TonKho = @Ton WHERE MaDV = @Ma",
                DBConnection.TS("@Ten", dv.TenDV), DBConnection.TS("@Loai", dv.LoaiDV), DBConnection.TS("@Gia", dv.DonGia),
                DBConnection.TS("@Ton", dv.TonKho), DBConnection.TS("@Ma", dv.MaDV)) > 0;
        }

        public bool Xoa(int maDV)
        {
            return DBConnection.ExecuteNonQuery("DELETE FROM MenuDichVu WHERE MaDV = @Ma", DBConnection.TS("@Ma", maDV)) > 0;
        }

        // Nhập thêm hàng: cộng dồn tồn kho
        public bool NhapHang(int maDV, int soLuong)
        {
            return DBConnection.ExecuteNonQuery("UPDATE MenuDichVu SET TonKho = TonKho + @SL WHERE MaDV = @Ma",
                DBConnection.TS("@SL", soLuong), DBConnection.TS("@Ma", maDV)) > 0;
        }
    }
}
