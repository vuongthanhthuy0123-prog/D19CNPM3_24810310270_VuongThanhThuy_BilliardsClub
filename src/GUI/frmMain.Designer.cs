namespace BilliardsClub.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuTaiLai = new ToolStripMenuItem();
            sep1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuQuanLyMenu = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            lblSinhVien = new Label();
            statusStrip1 = new StatusStrip();
            lblKetNoi = new ToolStripStatusLabel();
            lblDongHo = new ToolStripStatusLabel();
            grpBan = new GroupBox();
            lblTenBan = new Label();
            lblThongTin = new Label();
            btnMoBan = new Button();
            btnBaoTri = new Button();
            lblChuyen = new Label();
            cboBanTrong = new ComboBox();
            btnChuyenBan = new Button();
            lblGoiMon = new Label();
            cboDichVu = new ComboBox();
            nudSoLuong = new NumericUpDown();
            btnThemMon = new Button();
            dgvChiTiet = new DataGridView();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            btnGiamMon = new Button();
            btnXoaMon = new Button();
            lblTien = new Label();
            lblTongCong = new Label();
            btnThanhToan = new Button();
            grpSoDo = new GroupBox();
            flpBan = new FlowLayoutPanel();
            flpChuThich = new FlowLayoutPanel();
            lblCTTrong = new Label();
            lblCTDangChoi = new Label();
            lblCTBaoTri = new Label();
            lblDemBan = new Label();
            tmrDemGio = new System.Windows.Forms.Timer(components);
            errorProvider1 = new ErrorProvider(components);
            menuStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpBan.SuspendLayout();
            grpSoDo.SuspendLayout();
            flpBan.SuspendLayout();
            flpChuThich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCao });
            menuStrip1.Dock = DockStyle.Top;
            menuStrip1.Name = "menuStrip1";
            //
            // mnuHeThong
            //
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuTaiLai, sep1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "&Hệ thống";
            //
            // mnuTaiLai
            //
            mnuTaiLai.Name = "mnuTaiLai";
            mnuTaiLai.Text = "Tải lại sơ đồ bàn";
            mnuTaiLai.Click += mnuTaiLai_Click;
            //
            // sep1
            //
            sep1.Name = "sep1";
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            //
            // mnuQuanLy
            //
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyMenu });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Text = "&Quản lý";
            //
            // mnuQuanLyMenu
            //
            mnuQuanLyMenu.Name = "mnuQuanLyMenu";
            mnuQuanLyMenu.Text = "Menu dịch vụ && Kho hàng";
            mnuQuanLyMenu.Click += mnuQuanLyMenu_Click;
            //
            // mnuBaoCao
            //
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Text = "&Báo cáo";
            //
            // mnuThongKe
            //
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê kinh doanh";
            mnuThongKe.Click += mnuThongKe_Click;
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(lblSinhVien);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1280, 60);
            pnlHeader.BackColor = Color.FromArgb(11, 61, 46);
            //
            // lblTieuDe
            //
            lblTieuDe.Location = new Point(18, 6);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Text = "BILLIARDS CLUB - SƠ ĐỒ BÀN BIDA";
            //
            // lblSinhVien
            //
            lblSinhVien.Location = new Point(21, 38);
            lblSinhVien.Name = "lblSinhVien";
            lblSinhVien.AutoSize = true;
            lblSinhVien.ForeColor = Color.Gainsboro;
            lblSinhVien.Text = "Sinh viên: Vương Thanh Thúy  |  MSV: 24810310270  |  Lớp: D19CNPM3";
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblKetNoi, lblDongHo });
            statusStrip1.Dock = DockStyle.Bottom;
            statusStrip1.Name = "statusStrip1";
            //
            // lblKetNoi
            //
            lblKetNoi.Name = "lblKetNoi";
            lblKetNoi.Spring = true;
            lblKetNoi.TextAlign = ContentAlignment.MiddleLeft;
            lblKetNoi.Text = "Đang kết nối CSDL...";
            //
            // lblDongHo
            //
            lblDongHo.Name = "lblDongHo";
            lblDongHo.Text = "--:--:--";
            //
            // grpBan
            //
            grpBan.Controls.Add(lblTenBan);
            grpBan.Controls.Add(lblThongTin);
            grpBan.Controls.Add(btnMoBan);
            grpBan.Controls.Add(btnBaoTri);
            grpBan.Controls.Add(lblChuyen);
            grpBan.Controls.Add(cboBanTrong);
            grpBan.Controls.Add(btnChuyenBan);
            grpBan.Controls.Add(lblGoiMon);
            grpBan.Controls.Add(cboDichVu);
            grpBan.Controls.Add(nudSoLuong);
            grpBan.Controls.Add(btnThemMon);
            grpBan.Controls.Add(dgvChiTiet);
            grpBan.Controls.Add(btnGiamMon);
            grpBan.Controls.Add(btnXoaMon);
            grpBan.Controls.Add(lblTien);
            grpBan.Controls.Add(lblTongCong);
            grpBan.Controls.Add(btnThanhToan);
            grpBan.Dock = DockStyle.Right;
            grpBan.Location = new Point(0, 0);
            grpBan.Name = "grpBan";
            grpBan.Size = new Size(480, 654);
            grpBan.Padding = new Padding(8);
            grpBan.TabStop = false;
            grpBan.Text = "Bàn đang chọn";
            //
            // lblTenBan
            //
            lblTenBan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTenBan.Location = new Point(14, 22);
            lblTenBan.Name = "lblTenBan";
            lblTenBan.Size = new Size(452, 30);
            lblTenBan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenBan.ForeColor = Color.FromArgb(11, 61, 46);
            lblTenBan.Text = "(chưa chọn bàn)";
            //
            // lblThongTin
            //
            lblThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblThongTin.Location = new Point(14, 54);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(452, 80);
            lblThongTin.Text = "Bấm vào 1 bàn ở sơ đồ bên trái.";
            //
            // btnMoBan
            //
            btnMoBan.Location = new Point(14, 136);
            btnMoBan.Name = "btnMoBan";
            btnMoBan.Size = new Size(150, 36);
            btnMoBan.BackColor = Color.FromArgb(40, 167, 69);
            btnMoBan.ForeColor = Color.White;
            btnMoBan.FlatStyle = FlatStyle.Flat;
            btnMoBan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMoBan.UseVisualStyleBackColor = false;
            btnMoBan.Text = "MỞ BÀN";
            btnMoBan.Click += btnMoBan_Click;
            //
            // btnBaoTri
            //
            btnBaoTri.Location = new Point(172, 136);
            btnBaoTri.Name = "btnBaoTri";
            btnBaoTri.Size = new Size(150, 36);
            btnBaoTri.BackColor = Color.FromArgb(108, 117, 125);
            btnBaoTri.ForeColor = Color.White;
            btnBaoTri.FlatStyle = FlatStyle.Flat;
            btnBaoTri.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBaoTri.UseVisualStyleBackColor = false;
            btnBaoTri.Text = "Chuyển sang Bảo trì";
            btnBaoTri.Click += btnBaoTri_Click;
            //
            // lblChuyen
            //
            lblChuyen.Location = new Point(14, 186);
            lblChuyen.Name = "lblChuyen";
            lblChuyen.AutoSize = true;
            lblChuyen.Text = "Chuyển sang bàn:";
            //
            // cboBanTrong
            //
            cboBanTrong.Location = new Point(120, 182);
            cboBanTrong.Name = "cboBanTrong";
            cboBanTrong.Size = new Size(222, 23);
            cboBanTrong.DropDownStyle = ComboBoxStyle.DropDownList;
            //
            // btnChuyenBan
            //
            btnChuyenBan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChuyenBan.Location = new Point(350, 180);
            btnChuyenBan.Name = "btnChuyenBan";
            btnChuyenBan.Size = new Size(116, 28);
            btnChuyenBan.Text = "Chuyển bàn";
            btnChuyenBan.UseVisualStyleBackColor = true;
            btnChuyenBan.Click += btnChuyenBan_Click;
            //
            // lblGoiMon
            //
            lblGoiMon.Location = new Point(14, 220);
            lblGoiMon.Name = "lblGoiMon";
            lblGoiMon.AutoSize = true;
            lblGoiMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGoiMon.Text = "Gọi đồ uống / Thuê phụ kiện:";
            //
            // cboDichVu
            //
            cboDichVu.Location = new Point(14, 242);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(290, 23);
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.MaxDropDownItems = 16;
            //
            // nudSoLuong
            //
            nudSoLuong.Location = new Point(310, 242);
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(52, 23);
            nudSoLuong.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudSoLuong.TextAlign = HorizontalAlignment.Right;
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnThemMon
            //
            btnThemMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThemMon.Location = new Point(368, 240);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(98, 28);
            btnThemMon.BackColor = Color.FromArgb(0, 105, 217);
            btnThemMon.ForeColor = Color.White;
            btnThemMon.FlatStyle = FlatStyle.Flat;
            btnThemMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemMon.UseVisualStyleBackColor = false;
            btnThemMon.Text = "Thêm món";
            btnThemMon.Click += btnThemMon_Click;
            //
            // dgvChiTiet
            //
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colTenDV, colLoaiDV, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.Location = new Point(14, 276);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Size = new Size(452, 206);
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.ReadOnly = true;
            //
            // colTenDV
            //
            colTenDV.Name = "colTenDV";
            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 36F;
            colTenDV.ReadOnly = true;
            colTenDV.HeaderText = "Món / dịch vụ";
            //
            // colLoaiDV
            //
            colLoaiDV.Name = "colLoaiDV";
            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.FillWeight = 16F;
            colLoaiDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoaiDV.ReadOnly = true;
            colLoaiDV.HeaderText = "Loại";
            //
            // colSoLuong
            //
            colSoLuong.Name = "colSoLuong";
            colSoLuong.DataPropertyName = "SoLuong";
            colSoLuong.FillWeight = 9F;
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.ReadOnly = true;
            colSoLuong.HeaderText = "SL";
            //
            // colDonGia
            //
            colDonGia.Name = "colDonGia";
            colDonGia.DataPropertyName = "DonGia";
            colDonGia.FillWeight = 18F;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.ReadOnly = true;
            colDonGia.HeaderText = "Đơn giá";
            //
            // colThanhTien
            //
            colThanhTien.Name = "colThanhTien";
            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.FillWeight = 21F;
            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.ReadOnly = true;
            colThanhTien.HeaderText = "Thành tiền";
            //
            // btnGiamMon
            //
            btnGiamMon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGiamMon.Location = new Point(14, 488);
            btnGiamMon.Name = "btnGiamMon";
            btnGiamMon.Size = new Size(120, 30);
            btnGiamMon.Text = "−  Giảm 1";
            btnGiamMon.UseVisualStyleBackColor = true;
            btnGiamMon.Click += btnGiamMon_Click;
            //
            // btnXoaMon
            //
            btnXoaMon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaMon.Location = new Point(142, 488);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(120, 30);
            btnXoaMon.Text = "Xóa món";
            btnXoaMon.UseVisualStyleBackColor = true;
            btnXoaMon.Click += btnXoaMon_Click;
            //
            // lblTien
            //
            lblTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTien.Location = new Point(14, 522);
            lblTien.Name = "lblTien";
            lblTien.Size = new Size(452, 40);
            lblTien.TextAlign = ContentAlignment.MiddleRight;
            lblTien.Text = "Tiền giờ (tạm tính): 0 đ\nTiền dịch vụ: 0 đ";
            //
            // lblTongCong
            //
            lblTongCong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTongCong.Location = new Point(14, 562);
            lblTongCong.Name = "lblTongCong";
            lblTongCong.Size = new Size(452, 30);
            lblTongCong.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongCong.ForeColor = Color.FromArgb(220, 53, 69);
            lblTongCong.TextAlign = ContentAlignment.MiddleRight;
            lblTongCong.Text = "TẠM TÍNH: 0 đ";
            //
            // btnThanhToan
            //
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThanhToan.Location = new Point(14, 596);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(452, 46);
            btnThanhToan.BackColor = Color.FromArgb(220, 53, 69);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.Click += btnThanhToan_Click;
            //
            // grpSoDo
            //
            grpSoDo.Controls.Add(flpBan);
            grpSoDo.Controls.Add(flpChuThich);
            grpSoDo.Dock = DockStyle.Fill;
            grpSoDo.Location = new Point(0, 0);
            grpSoDo.Name = "grpSoDo";
            grpSoDo.Size = new Size(800, 654);
            grpSoDo.Padding = new Padding(8);
            grpSoDo.TabStop = false;
            grpSoDo.Text = "Sơ đồ bàn";
            //
            // flpBan
            //
            flpBan.Dock = DockStyle.Fill;
            flpBan.Name = "flpBan";
            flpBan.AutoScroll = true;
            flpBan.Padding = new Padding(4);
            //
            // flpChuThich
            //
            flpChuThich.Controls.Add(lblCTTrong);
            flpChuThich.Controls.Add(lblCTDangChoi);
            flpChuThich.Controls.Add(lblCTBaoTri);
            flpChuThich.Controls.Add(lblDemBan);
            flpChuThich.Dock = DockStyle.Top;
            flpChuThich.Name = "flpChuThich";
            flpChuThich.Size = new Size(784, 30);
            //
            // lblCTTrong
            //
            lblCTTrong.Name = "lblCTTrong";
            lblCTTrong.AutoSize = true;
            lblCTTrong.BackColor = Color.FromArgb(40, 167, 69);
            lblCTTrong.ForeColor = Color.White;
            lblCTTrong.Margin = new Padding(3, 6, 6, 3);
            lblCTTrong.Text = "   Trống   ";
            //
            // lblCTDangChoi
            //
            lblCTDangChoi.Name = "lblCTDangChoi";
            lblCTDangChoi.AutoSize = true;
            lblCTDangChoi.BackColor = Color.FromArgb(220, 53, 69);
            lblCTDangChoi.ForeColor = Color.White;
            lblCTDangChoi.Margin = new Padding(3, 6, 6, 3);
            lblCTDangChoi.Text = "   Đang chơi   ";
            //
            // lblCTBaoTri
            //
            lblCTBaoTri.Name = "lblCTBaoTri";
            lblCTBaoTri.AutoSize = true;
            lblCTBaoTri.BackColor = Color.FromArgb(108, 117, 125);
            lblCTBaoTri.ForeColor = Color.White;
            lblCTBaoTri.Margin = new Padding(3, 6, 6, 3);
            lblCTBaoTri.Text = "   Bảo trì   ";
            //
            // lblDemBan
            //
            lblDemBan.Name = "lblDemBan";
            lblDemBan.AutoSize = true;
            lblDemBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDemBan.Margin = new Padding(16, 6, 3, 3);
            lblDemBan.Text = "";
            //
            // tmrDemGio
            //
            tmrDemGio.Interval = 1000;
            tmrDemGio.Tick += tmrDemGio_Tick;
            //
            // errorProvider1
            //
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            //
            // frmMain
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(grpSoDo);
            Controls.Add(grpBan);
            Controls.Add(statusStrip1);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            MainMenuStrip = menuStrip1;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 640);
            Name = "frmMain";
            Text = "Hệ thống Quản lý Bàn Bida & Dịch vụ - Billiards Club";
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpBan.ResumeLayout(false);
            grpBan.PerformLayout();
            grpSoDo.ResumeLayout(false);
            grpSoDo.PerformLayout();
            flpBan.ResumeLayout(false);
            flpBan.PerformLayout();
            flpChuThich.ResumeLayout(false);
            flpChuThich.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuTaiLai;
        private ToolStripSeparator sep1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuQuanLyMenu;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKe;
        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblSinhVien;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblKetNoi;
        private ToolStripStatusLabel lblDongHo;
        private GroupBox grpBan;
        private Label lblTenBan;
        private Label lblThongTin;
        private Button btnMoBan;
        private Button btnBaoTri;
        private Label lblChuyen;
        private ComboBox cboBanTrong;
        private Button btnChuyenBan;
        private Label lblGoiMon;
        private ComboBox cboDichVu;
        private NumericUpDown nudSoLuong;
        private Button btnThemMon;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colLoaiDV;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Button btnGiamMon;
        private Button btnXoaMon;
        private Label lblTien;
        private Label lblTongCong;
        private Button btnThanhToan;
        private GroupBox grpSoDo;
        private FlowLayoutPanel flpBan;
        private FlowLayoutPanel flpChuThich;
        private Label lblCTTrong;
        private Label lblCTDangChoi;
        private Label lblCTBaoTri;
        private Label lblDemBan;
        private System.Windows.Forms.Timer tmrDemGio;
        private ErrorProvider errorProvider1;
    }
}
