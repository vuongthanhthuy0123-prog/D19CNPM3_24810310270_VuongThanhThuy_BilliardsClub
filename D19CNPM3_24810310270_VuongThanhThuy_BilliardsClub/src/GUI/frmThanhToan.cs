namespace BilliardsClub.GUI
{
    using BilliardsClub.BUS;
    using BilliardsClub.DTO;

    // Hộp thoại xác nhận: tiền giờ, tiền dịch vụ, giảm giá, tổng tiền -> Xác nhận thì chạy SqlTransaction
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private readonly BanBidaDTO ban;
        private HoaDonDTO hoaDon;

        public string TenBan { get { return ban.TenBan; } }
        public decimal SoTienDaThu { get; private set; }

        public frmThanhToan(BanBidaDTO banCanThanhToan)
        {
            InitializeComponent();
            ban = banCanThanhToan;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            dgvMon.AutoGenerateColumns = false;
            try
            {
                List<ChiTietHoaDonDTO> dsMon;
                hoaDon = bus.LapHoaDonTamTinh(ban, rdoBlock15.Checked, out dsMon);
                dgvMon.DataSource = dsMon;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnXacNhan.Enabled = false;
                return;
            }
            lblBan.Text = ban.TenBan + " (" + ban.LoaiBan + ")  -  Hóa đơn #" + hoaDon.MaHD;
            cboKhuyenMai.SelectedIndex = 0;
            TinhLai();
        }

        private void rdoCachTinh_CheckedChanged(object sender, EventArgs e)
        {
            if (hoaDon == null || !((RadioButton)sender).Checked) return;
            HoaDonBUS.TinhLaiTienGio(hoaDon, rdoBlock15.Checked);
            TinhLai();
        }

        private void cboKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudGiamGia.Enabled = cboKhuyenMai.SelectedIndex == 3;
            TinhLai();
        }

        private void nudGiamGia_ValueChanged(object sender, EventArgs e)
        {
            if (cboKhuyenMai.SelectedIndex == 3) TinhLai();
        }

        private bool dangTinh;

        // Làm tròn tới hàng nghìn đồng
        private static decimal LamTronNghin(decimal soTien)
        {
            return Math.Round(soTien / 1000m, 0, MidpointRounding.AwayFromZero) * 1000m;
        }

        private void TinhLai()
        {
            if (hoaDon == null || dangTinh) return;
            dangTinh = true;
            try
            {
                // Giảm giá theo khuyến mãi đã chọn
                decimal giam;
                switch (cboKhuyenMai.SelectedIndex)
                {
                    case 1: giam = LamTronNghin(hoaDon.TienGioChoi * 0.2m); break;                          // giờ vàng
                    case 2: giam = LamTronNghin((hoaDon.TienGioChoi + hoaDon.TienDichVu) * 0.1m); break;    // khách VIP
                    case 3: giam = nudGiamGia.Value; break;
                    default: giam = 0; break;
                }
                giam = Math.Min(giam, hoaDon.TienGioChoi + hoaDon.TienDichVu);
                hoaDon.GiamGia = giam;
                if (cboKhuyenMai.SelectedIndex != 3) nudGiamGia.Value = Math.Min(nudGiamGia.Maximum, giam);

                TimeSpan t = TimeSpan.FromMinutes(hoaDon.TongPhut);
                lblGiaTriGio.Text = hoaDon.GioBatDau.ToString("HH:mm:ss  dd/MM/yyyy") + "\n" +
                                    hoaDon.GioKetThuc.Value.ToString("HH:mm:ss  dd/MM/yyyy") + "\n" +
                                    (int)t.TotalHours + " giờ " + t.Minutes + " phút  (" + hoaDon.TongPhut + " phút)\n" +
                                    hoaDon.SoGioTinhTien.ToString("0.00") + " giờ\n" +
                                    hoaDon.GiaTheoGio.ToString("N0") + " đ/giờ";
                lblGiaTriTong.Text = hoaDon.TienGioChoi.ToString("N0") + " đ\n" +
                                     hoaDon.TienDichVu.ToString("N0") + " đ\n" +
                                     (hoaDon.GiamGia > 0 ? "- " : "") + hoaDon.GiamGia.ToString("N0") + " đ";
                lblTongTien.Text = "KHÁCH CẦN TRẢ: " + hoaDon.TongTien.ToString("N0") + " đ";
            }
            finally { dangTinh = false; }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (hoaDon == null) return;
            string loi;
            if (!bus.ThanhToan(hoaDon, out loi))
            {
                MessageBox.Show(loi, "Thanh toán thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SoTienDaThu = hoaDon.TongTien;
            MessageBox.Show("Thanh toán thành công hóa đơn #" + hoaDon.MaHD + ".\n" +
                            "Đã thu: " + hoaDon.TongTien.ToString("N0") + " đ\n\n" +
                            "Đã trừ kho các món Đồ ăn / Đồ uống. " + ban.TenBan + " đã trở về trạng thái Trống.",
                            "Thanh toán thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
