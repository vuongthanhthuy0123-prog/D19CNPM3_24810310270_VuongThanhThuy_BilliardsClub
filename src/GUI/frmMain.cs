using System.Data;

namespace BilliardsClub.GUI
{
    using BilliardsClub.BUS;
    using BilliardsClub.DAL;
    using BilliardsClub.DTO;

    public partial class frmMain : Form
    {
        // Màu trạng thái bàn theo yêu cầu đề bài
        private static readonly Color MAU_TRONG = ColorTranslator.FromHtml("#28A745");
        private static readonly Color MAU_DANG_CHOI = ColorTranslator.FromHtml("#DC3545");
        private static readonly Color MAU_BAO_TRI = ColorTranslator.FromHtml("#6C757D");

        private readonly BanBidaBUS banBUS = new BanBidaBUS();
        private readonly MenuDichVuBUS menuBUS = new MenuDichVuBUS();
        private readonly HoaDonBUS hoaDonBUS = new HoaDonBUS();

        private bool daKetNoi;
        private List<BanBidaDTO> dsBan = new List<BanBidaDTO>();
        private List<MenuDichVuDTO> dsMenu = new List<MenuDichVuDTO>();
        private BanBidaDTO banDangChon;
        private DataTable dtChiTiet;                     // món của bàn đang chọn (mô hình ngắt kết nối)
        private DateTime gioServer = DateTime.Now;       // giờ SQL Server lúc tải dữ liệu
        private DateTime gioMayLucLay = DateTime.Now;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            dgvChiTiet.AutoGenerateColumns = false;      // cột đã cấu hình sẵn, không tự sinh
            try
            {
                string chuoi = DBConnection.ChuoiKetNoi;
                daKetNoi = true;
                lblKetNoi.Text = "Đã kết nối CSDL BilliardsDB trên server: " + DBConnection.TenServer;
            }
            catch (Exception ex)
            {
                lblKetNoi.Text = "Chưa kết nối được CSDL";
                MessageBox.Show(ex.Message, "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            HienBanDangChon();
            TaiLai();
            tmrDemGio.Start();
            CapNhatDongHo();
        }

        // Giờ hiện tại theo SQL Server (lấy 1 lần rồi cộng thêm thời gian đã trôi trên máy)
        private DateTime BayGio
        {
            get { return gioServer + (DateTime.Now - gioMayLucLay); }
        }

        private void TaiLai()
        {
            if (!daKetNoi) return;
            try
            {
                gioServer = banBUS.GioHienTai();
                gioMayLucLay = DateTime.Now;
                dsBan = banBUS.LayDanhSach();
                dsMenu = menuBUS.TimKiem("", "");

                cboDichVu.DataSource = null;
                cboDichVu.Items.Clear();
                foreach (MenuDichVuDTO dv in dsMenu) cboDichVu.Items.Add(dv);

                VeSoDoBan();

                int? maDangChon = banDangChon == null ? (int?)null : banDangChon.MaBan;
                ChonBan(maDangChon.HasValue ? dsBan.FirstOrDefault(x => x.MaBan == maDangChon.Value) : null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================= SƠ ĐỒ BÀN: SINH BUTTON ĐỘNG =======================
        private void VeSoDoBan()
        {
            flpBan.SuspendLayout();
            flpBan.Controls.Clear();
            foreach (BanBidaDTO ban in dsBan)
            {
                Button b = new Button();
                b.Size = new Size(170, 112);
                b.Margin = new Padding(8);
                b.FlatStyle = FlatStyle.Flat;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                b.BackColor = ban.DangChoi ? MAU_DANG_CHOI : ban.BaoTri ? MAU_BAO_TRI : MAU_TRONG;
                b.FlatAppearance.BorderColor = Color.Gold;
                b.FlatAppearance.BorderSize = banDangChon != null && banDangChon.MaBan == ban.MaBan ? 4 : 0;
                b.Cursor = Cursors.Hand;
                b.Tag = ban;
                b.Text = ChuTrenNut(ban);
                b.Click += NutBan_Click;
                flpBan.Controls.Add(b);
            }
            flpBan.ResumeLayout();
            lblDemBan.Text = "Tổng " + dsBan.Count + " bàn  |  " + dsBan.Count(x => x.DangChoi) + " đang chơi  |  " +
                             dsBan.Count(x => x.Trong) + " trống  |  " + dsBan.Count(x => x.BaoTri) + " bảo trì";
        }

        private string ChuTrenNut(BanBidaDTO ban)
        {
            string s = ban.TenBan + "\n" + ban.LoaiBan + "\n" + ban.GiaTheoGio.ToString("N0") + " đ/giờ\n";
            if (ban.DangChoi && ban.GioBatDau.HasValue) s += "⏱ " + HoaDonBUS.ThoiGianDaChoi(ban.GioBatDau.Value, BayGio);
            else if (ban.BaoTri) s += "🔧 Bảo trì";
            else s += "○ Trống";
            return s;
        }

        private void NutBan_Click(object sender, EventArgs e)
        {
            ChonBan(((Button)sender).Tag as BanBidaDTO);
        }

        private void ChonBan(BanBidaDTO ban)
        {
            banDangChon = ban;
            dtChiTiet = null;
            if (ban != null && ban.DangChoi)
            {
                try
                {
                    // Lấy MaHD chưa thanh toán của bàn -> SqlDataAdapter nạp chi tiết vào DataTable
                    dtChiTiet = hoaDonBUS.NapChiTiet(ban.MaHD.Value, dsMenu);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            dgvChiTiet.DataSource = dtChiTiet;

            foreach (Control c in flpBan.Controls)
            {
                Button b = c as Button;
                BanBidaDTO t = b == null ? null : b.Tag as BanBidaDTO;
                if (t != null) b.FlatAppearance.BorderSize = ban != null && t.MaBan == ban.MaBan ? 4 : 0;
            }

            // Danh sách bàn trống để chuyển bàn
            cboBanTrong.Items.Clear();
            foreach (BanBidaDTO t in dsBan.Where(x => x.Trong)) cboBanTrong.Items.Add(t);
            if (cboBanTrong.Items.Count > 0) cboBanTrong.SelectedIndex = 0;

            HienBanDangChon();
        }

        private void HienBanDangChon()
        {
            BanBidaDTO ban = banDangChon;
            bool dangChoi = ban != null && ban.DangChoi;
            btnMoBan.Enabled = ban != null && ban.Trong;          // bàn bảo trì: vô hiệu hóa mở bàn
            btnBaoTri.Enabled = ban != null && !ban.DangChoi;
            btnBaoTri.Text = ban != null && ban.BaoTri ? "Hoạt động lại" : "Chuyển sang Bảo trì";
            btnChuyenBan.Enabled = dangChoi && cboBanTrong.Items.Count > 0;
            cboBanTrong.Enabled = dangChoi;
            cboDichVu.Enabled = dangChoi;
            nudSoLuong.Enabled = dangChoi;
            btnThemMon.Enabled = dangChoi;
            btnGiamMon.Enabled = dangChoi;
            btnXoaMon.Enabled = dangChoi;
            btnThanhToan.Enabled = dangChoi;

            if (ban == null)
            {
                lblTenBan.Text = "(chưa chọn bàn)";
                lblTenBan.ForeColor = Color.FromArgb(11, 61, 46);
                lblThongTin.Text = "Bấm vào 1 bàn ở sơ đồ bên trái.";
                lblTien.Text = "Tiền giờ (tạm tính): 0 đ\nTiền dịch vụ: 0 đ";
                lblTongCong.Text = "TẠM TÍNH: 0 đ";
                return;
            }

            lblTenBan.Text = ban.TenBan + "  -  " + ban.TrangThai.ToUpper();
            lblTenBan.ForeColor = dangChoi ? MAU_DANG_CHOI : ban.BaoTri ? MAU_BAO_TRI : MAU_TRONG;
            string s = "Loại bàn: " + ban.LoaiBan + "     Giá: " + ban.GiaTheoGio.ToString("N0") + " đ/giờ\n";
            decimal tienGio = 0;
            if (dangChoi)
            {
                int phut = HoaDonBUS.TongPhut(ban.GioBatDau.Value, BayGio);
                double soGio = HoaDonBUS.SoGioTinhTien(phut, true);
                tienGio = HoaDonBUS.TienGioChoi(soGio, ban.GiaTheoGio);
                s += "Hóa đơn #" + ban.MaHD + "  -  Bắt đầu: " + ban.GioBatDau.Value.ToString("HH:mm  dd/MM/yyyy") + "\n" +
                     "Đã chơi: " + HoaDonBUS.ThoiGianDaChoi(ban.GioBatDau.Value, BayGio) +
                     "   (tính " + soGio.ToString("0.00") + " giờ - block 15 phút)";
            }
            else if (ban.BaoTri)
            {
                s += "Bàn đang bảo trì, không thể mở bàn.\nBấm \"Hoạt động lại\" khi đã sửa xong.";
            }
            else
            {
                s += "Bàn đang trống. Bấm \"MỞ BÀN\" khi có khách.";
            }
            lblThongTin.Text = s;

            decimal tienDV = HoaDonBUS.TienDichVu(dtChiTiet);
            lblTien.Text = "Tiền giờ (tạm tính): " + tienGio.ToString("N0") + " đ\nTiền dịch vụ: " + tienDV.ToString("N0") + " đ";
            lblTongCong.Text = "TẠM TÍNH: " + (tienGio + tienDV).ToString("N0") + " đ";
        }

        // ======================= MỞ BÀN / BẢO TRÌ / CHUYỂN BÀN =======================
        private void btnMoBan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null) return;
            string loi;
            int maHD = hoaDonBUS.MoBan(banDangChon, out loi);
            if (maHD < 0)
            {
                MessageBox.Show(loi, "Không mở được bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaiLai();
                return;
            }
            lblKetNoi.Text = "Đã mở " + banDangChon.TenBan + " - hóa đơn #" + maHD + " lúc " + DateTime.Now.ToString("HH:mm:ss");
            TaiLai();
        }

        private void btnBaoTri_Click(object sender, EventArgs e)
        {
            if (banDangChon == null) return;
            string loi = banBUS.DoiBaoTri(banDangChon);
            if (loi != "") MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            TaiLai();
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            BanBidaDTO denBan = cboBanTrong.SelectedItem as BanBidaDTO;
            if (banDangChon == null || denBan == null) return;
            if (MessageBox.Show("Chuyển hóa đơn #" + banDangChon.MaHD + " từ " + banDangChon.TenBan + " sang " + denBan.TenBan + "?\n" +
                                "(Giờ bắt đầu và các món đã gọi được giữ nguyên)", "Chuyển bàn",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string loi;
            string tenCu = banDangChon.TenBan;
            if (!hoaDonBUS.ChuyenBan(banDangChon, denBan, out loi))
            {
                MessageBox.Show(loi, "Không chuyển được bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaiLai();
                return;
            }
            lblKetNoi.Text = "Đã chuyển khách từ " + tenCu + " sang " + denBan.TenBan;
            banDangChon = denBan;                          // chọn luôn bàn mới
            TaiLai();
        }

        // ======================= GỌI MÓN (DataTable) =======================
        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (dtChiTiet == null || banDangChon == null || !banDangChon.DangChoi) return;
            MenuDichVuDTO dv = cboDichVu.SelectedItem as MenuDichVuDTO;
            if (dv == null)
            {
                errorProvider1.SetError(cboDichVu, "Chọn món / dịch vụ.");
                return;
            }
            errorProvider1.SetError(cboDichVu, "");
            string loi = hoaDonBUS.ThemMon(dtChiTiet, banDangChon.MaHD.Value, dv, (int)nudSoLuong.Value);
            if (loi != "")
            {
                MessageBox.Show(loi, "Không thể gọi món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            nudSoLuong.Value = 1;
            HienBanDangChon();
        }

        private DataRow DongDangChon()
        {
            if (dgvChiTiet.CurrentRow == null) return null;
            DataRowView drv = dgvChiTiet.CurrentRow.DataBoundItem as DataRowView;
            return drv == null ? null : drv.Row;
        }

        private void btnGiamMon_Click(object sender, EventArgs e)
        {
            if (dtChiTiet == null) return;
            string loi = hoaDonBUS.GiamMon(dtChiTiet, DongDangChon());
            if (loi != "") MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            HienBanDangChon();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            DataRow dong = DongDangChon();
            if (dtChiTiet == null || dong == null) return;
            if (MessageBox.Show("Xóa \"" + dong["TenDV"] + "\" khỏi hóa đơn?", "Khách hủy món",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string loi = hoaDonBUS.XoaMon(dtChiTiet, dong);
            if (loi != "") MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            HienBanDangChon();
        }

        // ======================= THANH TOÁN =======================
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || !banDangChon.DangChoi) return;
            using (frmThanhToan f = new frmThanhToan(banDangChon))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    lblKetNoi.Text = "Đã thanh toán " + f.TenBan + " - thu " + f.SoTienDaThu.ToString("N0") + " đ lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            TaiLai();
        }

        // ======================= TIMER: ĐẾM GIỜ MỖI GIÂY =======================
        private void tmrDemGio_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        private void CapNhatDongHo()
        {
            lblDongHo.Text = DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");
            foreach (Control c in flpBan.Controls)
            {
                Button b = c as Button;
                BanBidaDTO ban = b == null ? null : b.Tag as BanBidaDTO;
                if (ban != null && ban.DangChoi) b.Text = ChuTrenNut(ban);
            }
            if (banDangChon != null && banDangChon.DangChoi) HienBanDangChon();
        }

        // ======================= MENU =======================
        private void MoForm(Form f)
        {
            if (!daKetNoi)
            {
                MessageBox.Show("Chưa kết nối được CSDL. Hãy chạy file Database\\ScriptDB.sql rồi mở lại chương trình.",
                    "Chưa có CSDL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                f.Dispose();
                return;
            }
            using (f) { f.ShowDialog(this); }
            TaiLai();
        }

        private void mnuQuanLyMenu_Click(object sender, EventArgs e) { MoForm(new frmQuanLyMenu()); }
        private void mnuThongKe_Click(object sender, EventArgs e) { MoForm(new frmStatistics()); }
        private void mnuTaiLai_Click(object sender, EventArgs e) { TaiLai(); }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
