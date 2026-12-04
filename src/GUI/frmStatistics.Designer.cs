namespace BilliardsClub.GUI
{
    partial class frmStatistics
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
            grpLoc = new GroupBox();
            lblTu = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDen = new Label();
            dtpDenNgay = new DateTimePicker();
            btn7Ngay = new Button();
            btn30Ngay = new Button();
            btnThangNay = new Button();
            btnXem = new Button();
            lblKhoang = new Label();
            tabThongKe = new TabControl();
            tabDoanhThu = new TabPage();
            tabHieuSuat = new TabPage();
            tabDichVu = new TabPage();
            pnlDoanhThu = new Panel();
            lblTieuDeDoanhThu = new Label();
            lblDoanhThu = new Label();
            pnlTienGio = new Panel();
            lblTieuDeTienGio = new Label();
            lblTienGio = new Label();
            pnlTienDV = new Panel();
            lblTieuDeTienDV = new Label();
            lblTienDV = new Label();
            pnlSoKhach = new Panel();
            lblTieuDeSoKhach = new Label();
            lblSoKhach = new Label();
            dgvTheoNgay = new DataGridView();
            colNgay = new DataGridViewTextBoxColumn();
            colSoHD = new DataGridViewTextBoxColumn();
            colTienGio = new DataGridViewTextBoxColumn();
            colTienDV = new DataGridViewTextBoxColumn();
            colDoanhThuNgay = new DataGridViewTextBoxColumn();
            bdDoanhThuNgay = new BieuDo.BieuDoCot();
            bdCoCau = new BieuDo.BieuDoTron();
            dgvTheoBan = new DataGridView();
            colMaBan = new DataGridViewTextBoxColumn();
            colTenBan = new DataGridViewTextBoxColumn();
            colLoaiBan = new DataGridViewTextBoxColumn();
            colSoLuot = new DataGridViewTextBoxColumn();
            colTongGio = new DataGridViewTextBoxColumn();
            colTienGioBan = new DataGridViewTextBoxColumn();
            colDoanhThuBan = new DataGridViewTextBoxColumn();
            lblTheoBan = new Label();
            lblTheoLoai = new Label();
            dgvTheoLoai = new DataGridView();
            colLoai2 = new DataGridViewTextBoxColumn();
            colSoLuot2 = new DataGridViewTextBoxColumn();
            colTongGio2 = new DataGridViewTextBoxColumn();
            colDoanhThu2 = new DataGridViewTextBoxColumn();
            lblKhungGio = new Label();
            dgvKhungGio = new DataGridView();
            colKhung = new DataGridViewTextBoxColumn();
            colSoHDKhung = new DataGridViewTextBoxColumn();
            colTyLe = new DataGridViewTextBoxColumn();
            colDoanhThuKhung = new DataGridViewTextBoxColumn();
            bdKhungGio = new BieuDo.BieuDoCot();
            lblTop = new Label();
            dgvTopDV = new DataGridView();
            colHang = new DataGridViewTextBoxColumn();
            colTenTop = new DataGridViewTextBoxColumn();
            colLoaiTop = new DataGridViewTextBoxColumn();
            colSLBan = new DataGridViewTextBoxColumn();
            colDoanhThuTop = new DataGridViewTextBoxColumn();
            bdTopDV = new BieuDo.BieuDoCot();
            lblTonKho = new Label();
            dgvTonKho = new DataGridView();
            colMaTK = new DataGridViewTextBoxColumn();
            colTenTK = new DataGridViewTextBoxColumn();
            colLoaiTK = new DataGridViewTextBoxColumn();
            colDonGiaTK = new DataGridViewTextBoxColumn();
            colTonTK = new DataGridViewTextBoxColumn();
            btnXuatCSV = new Button();
            grpLoc.SuspendLayout();
            tabThongKe.SuspendLayout();
            tabDoanhThu.SuspendLayout();
            tabHieuSuat.SuspendLayout();
            tabDichVu.SuspendLayout();
            pnlDoanhThu.SuspendLayout();
            pnlTienGio.SuspendLayout();
            pnlTienDV.SuspendLayout();
            pnlSoKhach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoLoai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhungGio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopDV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTonKho).BeginInit();
            SuspendLayout();
            //
            // grpLoc
            //
            grpLoc.Controls.Add(lblTu);
            grpLoc.Controls.Add(dtpTuNgay);
            grpLoc.Controls.Add(lblDen);
            grpLoc.Controls.Add(dtpDenNgay);
            grpLoc.Controls.Add(btn7Ngay);
            grpLoc.Controls.Add(btn30Ngay);
            grpLoc.Controls.Add(btnThangNay);
            grpLoc.Controls.Add(btnXem);
            grpLoc.Controls.Add(lblKhoang);
            grpLoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpLoc.Location = new Point(12, 8);
            grpLoc.Name = "grpLoc";
            grpLoc.Size = new Size(1156, 62);
            grpLoc.TabStop = false;
            grpLoc.Text = "Khoảng thời gian thống kê";
            //
            // lblTu
            //
            lblTu.Location = new Point(16, 28);
            lblTu.Name = "lblTu";
            lblTu.AutoSize = true;
            lblTu.Text = "Từ ngày:";
            //
            // dtpTuNgay
            //
            dtpTuNgay.Location = new Point(76, 24);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(120, 23);
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            //
            // lblDen
            //
            lblDen.Location = new Point(210, 28);
            lblDen.Name = "lblDen";
            lblDen.AutoSize = true;
            lblDen.Text = "Đến ngày:";
            //
            // dtpDenNgay
            //
            dtpDenNgay.Location = new Point(276, 24);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(120, 23);
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            //
            // btn7Ngay
            //
            btn7Ngay.Location = new Point(414, 22);
            btn7Ngay.Name = "btn7Ngay";
            btn7Ngay.Size = new Size(90, 28);
            btn7Ngay.Text = "7 ngày qua";
            btn7Ngay.UseVisualStyleBackColor = true;
            btn7Ngay.Click += btn7Ngay_Click;
            //
            // btn30Ngay
            //
            btn30Ngay.Location = new Point(510, 22);
            btn30Ngay.Name = "btn30Ngay";
            btn30Ngay.Size = new Size(90, 28);
            btn30Ngay.Text = "30 ngày qua";
            btn30Ngay.UseVisualStyleBackColor = true;
            btn30Ngay.Click += btn30Ngay_Click;
            //
            // btnThangNay
            //
            btnThangNay.Location = new Point(606, 22);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(90, 28);
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = true;
            btnThangNay.Click += btnThangNay_Click;
            //
            // btnXem
            //
            btnXem.Location = new Point(710, 20);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(150, 32);
            btnXem.BackColor = Color.FromArgb(11, 61, 46);
            btnXem.ForeColor = Color.White;
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Text = "Xem thống kê";
            btnXem.Click += btnXem_Click;
            //
            // lblKhoang
            //
            lblKhoang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblKhoang.Location = new Point(872, 28);
            lblKhoang.Name = "lblKhoang";
            lblKhoang.Size = new Size(270, 20);
            lblKhoang.ForeColor = Color.DimGray;
            lblKhoang.TextAlign = ContentAlignment.MiddleRight;
            lblKhoang.Text = "";
            //
            // tabThongKe
            //
            tabThongKe.Controls.Add(tabDoanhThu);
            tabThongKe.Controls.Add(tabHieuSuat);
            tabThongKe.Controls.Add(tabDichVu);
            tabThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabThongKe.Location = new Point(12, 78);
            tabThongKe.Name = "tabThongKe";
            tabThongKe.Size = new Size(1156, 610);
            //
            // tabDoanhThu
            //
            tabDoanhThu.Controls.Add(pnlDoanhThu);
            tabDoanhThu.Controls.Add(pnlTienGio);
            tabDoanhThu.Controls.Add(pnlTienDV);
            tabDoanhThu.Controls.Add(pnlSoKhach);
            tabDoanhThu.Controls.Add(dgvTheoNgay);
            tabDoanhThu.Controls.Add(bdDoanhThuNgay);
            tabDoanhThu.Controls.Add(bdCoCau);
            tabDoanhThu.Name = "tabDoanhThu";
            tabDoanhThu.Padding = new Padding(3);
            tabDoanhThu.UseVisualStyleBackColor = true;
            tabDoanhThu.Text = "1. Cơ cấu doanh thu";
            //
            // tabHieuSuat
            //
            tabHieuSuat.Controls.Add(dgvTheoBan);
            tabHieuSuat.Controls.Add(lblTheoBan);
            tabHieuSuat.Controls.Add(lblTheoLoai);
            tabHieuSuat.Controls.Add(dgvTheoLoai);
            tabHieuSuat.Controls.Add(lblKhungGio);
            tabHieuSuat.Controls.Add(dgvKhungGio);
            tabHieuSuat.Controls.Add(bdKhungGio);
            tabHieuSuat.Name = "tabHieuSuat";
            tabHieuSuat.Padding = new Padding(3);
            tabHieuSuat.UseVisualStyleBackColor = true;
            tabHieuSuat.Text = "2. Hiệu suất bàn && Khung giờ vàng";
            //
            // tabDichVu
            //
            tabDichVu.Controls.Add(lblTop);
            tabDichVu.Controls.Add(dgvTopDV);
            tabDichVu.Controls.Add(bdTopDV);
            tabDichVu.Controls.Add(lblTonKho);
            tabDichVu.Controls.Add(dgvTonKho);
            tabDichVu.Controls.Add(btnXuatCSV);
            tabDichVu.Name = "tabDichVu";
            tabDichVu.Padding = new Padding(3);
            tabDichVu.UseVisualStyleBackColor = true;
            tabDichVu.Text = "3. Dịch vụ bán chạy && Cảnh báo tồn kho";
            //
            // pnlDoanhThu
            //
            pnlDoanhThu.Controls.Add(lblTieuDeDoanhThu);
            pnlDoanhThu.Controls.Add(lblDoanhThu);
            pnlDoanhThu.Location = new Point(8, 8);
            pnlDoanhThu.Name = "pnlDoanhThu";
            pnlDoanhThu.Size = new Size(276, 78);
            pnlDoanhThu.BackColor = Color.FromArgb(11, 61, 46);
            //
            // lblTieuDeDoanhThu
            //
            lblTieuDeDoanhThu.Location = new Point(12, 8);
            lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            lblTieuDeDoanhThu.AutoSize = true;
            lblTieuDeDoanhThu.ForeColor = Color.White;
            lblTieuDeDoanhThu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTieuDeDoanhThu.Text = "TỔNG DOANH THU";
            //
            // lblDoanhThu
            //
            lblDoanhThu.Location = new Point(10, 32);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(260, 36);
            lblDoanhThu.ForeColor = Color.White;
            lblDoanhThu.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblDoanhThu.Text = "0";
            //
            // pnlTienGio
            //
            pnlTienGio.Controls.Add(lblTieuDeTienGio);
            pnlTienGio.Controls.Add(lblTienGio);
            pnlTienGio.Location = new Point(292, 8);
            pnlTienGio.Name = "pnlTienGio";
            pnlTienGio.Size = new Size(276, 78);
            pnlTienGio.BackColor = Color.FromArgb(0, 105, 217);
            //
            // lblTieuDeTienGio
            //
            lblTieuDeTienGio.Location = new Point(12, 8);
            lblTieuDeTienGio.Name = "lblTieuDeTienGio";
            lblTieuDeTienGio.AutoSize = true;
            lblTieuDeTienGio.ForeColor = Color.White;
            lblTieuDeTienGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTieuDeTienGio.Text = "TIỀN GIỜ CHƠI";
            //
            // lblTienGio
            //
            lblTienGio.Location = new Point(10, 32);
            lblTienGio.Name = "lblTienGio";
            lblTienGio.Size = new Size(260, 36);
            lblTienGio.ForeColor = Color.White;
            lblTienGio.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTienGio.Text = "0";
            //
            // pnlTienDV
            //
            pnlTienDV.Controls.Add(lblTieuDeTienDV);
            pnlTienDV.Controls.Add(lblTienDV);
            pnlTienDV.Location = new Point(576, 8);
            pnlTienDV.Name = "pnlTienDV";
            pnlTienDV.Size = new Size(276, 78);
            pnlTienDV.BackColor = Color.DarkOrange;
            //
            // lblTieuDeTienDV
            //
            lblTieuDeTienDV.Location = new Point(12, 8);
            lblTieuDeTienDV.Name = "lblTieuDeTienDV";
            lblTieuDeTienDV.AutoSize = true;
            lblTieuDeTienDV.ForeColor = Color.White;
            lblTieuDeTienDV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTieuDeTienDV.Text = "TIỀN DỊCH VỤ";
            //
            // lblTienDV
            //
            lblTienDV.Location = new Point(10, 32);
            lblTienDV.Name = "lblTienDV";
            lblTienDV.Size = new Size(260, 36);
            lblTienDV.ForeColor = Color.White;
            lblTienDV.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTienDV.Text = "0";
            //
            // pnlSoKhach
            //
            pnlSoKhach.Controls.Add(lblTieuDeSoKhach);
            pnlSoKhach.Controls.Add(lblSoKhach);
            pnlSoKhach.Location = new Point(860, 8);
            pnlSoKhach.Name = "pnlSoKhach";
            pnlSoKhach.Size = new Size(276, 78);
            pnlSoKhach.BackColor = Color.FromArgb(108, 117, 125);
            //
            // lblTieuDeSoKhach
            //
            lblTieuDeSoKhach.Location = new Point(12, 8);
            lblTieuDeSoKhach.Name = "lblTieuDeSoKhach";
            lblTieuDeSoKhach.AutoSize = true;
            lblTieuDeSoKhach.ForeColor = Color.White;
            lblTieuDeSoKhach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTieuDeSoKhach.Text = "SỐ LƯỢT KHÁCH (HÓA ĐƠN)";
            //
            // lblSoKhach
            //
            lblSoKhach.Location = new Point(10, 32);
            lblSoKhach.Name = "lblSoKhach";
            lblSoKhach.Size = new Size(260, 36);
            lblSoKhach.ForeColor = Color.White;
            lblSoKhach.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblSoKhach.Text = "0";
            //
            // dgvTheoNgay
            //
            dgvTheoNgay.Columns.AddRange(new DataGridViewColumn[] { colNgay, colSoHD, colTienGio, colTienDV, colDoanhThuNgay });
            dgvTheoNgay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvTheoNgay.Location = new Point(8, 94);
            dgvTheoNgay.Name = "dgvTheoNgay";
            dgvTheoNgay.Size = new Size(440, 480);
            dgvTheoNgay.AllowUserToAddRows = false;
            dgvTheoNgay.AllowUserToDeleteRows = false;
            dgvTheoNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoNgay.BackgroundColor = Color.White;
            dgvTheoNgay.MultiSelect = false;
            dgvTheoNgay.RowHeadersVisible = false;
            dgvTheoNgay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoNgay.ReadOnly = true;
            //
            // colNgay
            //
            colNgay.Name = "colNgay";
            colNgay.DataPropertyName = "Ngay";
            colNgay.FillWeight = 20F;
            colNgay.DefaultCellStyle.Format = "dd/MM/yyyy";
            colNgay.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNgay.ReadOnly = true;
            colNgay.HeaderText = "Ngày";
            //
            // colSoHD
            //
            colSoHD.Name = "colSoHD";
            colSoHD.DataPropertyName = "SoHoaDon";
            colSoHD.FillWeight = 11F;
            colSoHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoHD.ReadOnly = true;
            colSoHD.HeaderText = "Số HĐ";
            //
            // colTienGio
            //
            colTienGio.Name = "colTienGio";
            colTienGio.DataPropertyName = "TienGioChoi";
            colTienGio.FillWeight = 22F;
            colTienGio.DefaultCellStyle.Format = "N0";
            colTienGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienGio.ReadOnly = true;
            colTienGio.HeaderText = "Tiền giờ";
            //
            // colTienDV
            //
            colTienDV.Name = "colTienDV";
            colTienDV.DataPropertyName = "TienDichVu";
            colTienDV.FillWeight = 22F;
            colTienDV.DefaultCellStyle.Format = "N0";
            colTienDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienDV.ReadOnly = true;
            colTienDV.HeaderText = "Tiền DV";
            //
            // colDoanhThuNgay
            //
            colDoanhThuNgay.Name = "colDoanhThuNgay";
            colDoanhThuNgay.DataPropertyName = "DoanhThu";
            colDoanhThuNgay.FillWeight = 25F;
            colDoanhThuNgay.DefaultCellStyle.Format = "N0";
            colDoanhThuNgay.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDoanhThuNgay.ReadOnly = true;
            colDoanhThuNgay.HeaderText = "Doanh thu";
            //
            // bdDoanhThuNgay
            //
            bdDoanhThuNgay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bdDoanhThuNgay.Location = new Point(456, 94);
            bdDoanhThuNgay.Name = "bdDoanhThuNgay";
            bdDoanhThuNgay.Size = new Size(450, 480);
            bdDoanhThuNgay.TieuDe = "Doanh thu theo ngày (tiền giờ + dịch vụ)";
            //
            // bdCoCau
            //
            bdCoCau.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            bdCoCau.Location = new Point(912, 94);
            bdCoCau.Name = "bdCoCau";
            bdCoCau.Size = new Size(228, 480);
            bdCoCau.TieuDe = "Tỷ trọng doanh thu";
            //
            // dgvTheoBan
            //
            dgvTheoBan.Columns.AddRange(new DataGridViewColumn[] { colMaBan, colTenBan, colLoaiBan, colSoLuot, colTongGio, colTienGioBan, colDoanhThuBan });
            dgvTheoBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvTheoBan.Location = new Point(8, 30);
            dgvTheoBan.Name = "dgvTheoBan";
            dgvTheoBan.Size = new Size(640, 330);
            dgvTheoBan.AllowUserToAddRows = false;
            dgvTheoBan.AllowUserToDeleteRows = false;
            dgvTheoBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoBan.BackgroundColor = Color.White;
            dgvTheoBan.MultiSelect = false;
            dgvTheoBan.RowHeadersVisible = false;
            dgvTheoBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoBan.ReadOnly = true;
            //
            // colMaBan
            //
            colMaBan.Name = "colMaBan";
            colMaBan.DataPropertyName = "MaBan";
            colMaBan.FillWeight = 7F;
            colMaBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaBan.ReadOnly = true;
            colMaBan.HeaderText = "Mã";
            //
            // colTenBan
            //
            colTenBan.Name = "colTenBan";
            colTenBan.DataPropertyName = "TenBan";
            colTenBan.FillWeight = 22F;
            colTenBan.ReadOnly = true;
            colTenBan.HeaderText = "Tên bàn";
            //
            // colLoaiBan
            //
            colLoaiBan.Name = "colLoaiBan";
            colLoaiBan.DataPropertyName = "LoaiBan";
            colLoaiBan.FillWeight = 17F;
            colLoaiBan.ReadOnly = true;
            colLoaiBan.HeaderText = "Loại bàn";
            //
            // colSoLuot
            //
            colSoLuot.Name = "colSoLuot";
            colSoLuot.DataPropertyName = "SoLuot";
            colSoLuot.FillWeight = 10F;
            colSoLuot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuot.ReadOnly = true;
            colSoLuot.HeaderText = "Số lượt";
            //
            // colTongGio
            //
            colTongGio.Name = "colTongGio";
            colTongGio.DataPropertyName = "TongGioChoi";
            colTongGio.FillWeight = 13F;
            colTongGio.DefaultCellStyle.Format = "0.0";
            colTongGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongGio.ReadOnly = true;
            colTongGio.HeaderText = "Tổng giờ chơi";
            //
            // colTienGioBan
            //
            colTienGioBan.Name = "colTienGioBan";
            colTienGioBan.DataPropertyName = "TienGioChoi";
            colTienGioBan.FillWeight = 15F;
            colTienGioBan.DefaultCellStyle.Format = "N0";
            colTienGioBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienGioBan.ReadOnly = true;
            colTienGioBan.HeaderText = "Tiền giờ";
            //
            // colDoanhThuBan
            //
            colDoanhThuBan.Name = "colDoanhThuBan";
            colDoanhThuBan.DataPropertyName = "DoanhThu";
            colDoanhThuBan.FillWeight = 16F;
            colDoanhThuBan.DefaultCellStyle.Format = "N0";
            colDoanhThuBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDoanhThuBan.ReadOnly = true;
            colDoanhThuBan.HeaderText = "Tổng doanh thu";
            //
            // lblTheoBan
            //
            lblTheoBan.Location = new Point(8, 8);
            lblTheoBan.Name = "lblTheoBan";
            lblTheoBan.AutoSize = true;
            lblTheoBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTheoBan.Text = "Hiệu suất khai thác từng bàn (xếp theo doanh thu)";
            //
            // lblTheoLoai
            //
            lblTheoLoai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTheoLoai.Location = new Point(8, 370);
            lblTheoLoai.Name = "lblTheoLoai";
            lblTheoLoai.AutoSize = true;
            lblTheoLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTheoLoai.Text = "Tổng hợp theo loại bàn";
            //
            // dgvTheoLoai
            //
            dgvTheoLoai.Columns.AddRange(new DataGridViewColumn[] { colLoai2, colSoLuot2, colTongGio2, colDoanhThu2 });
            dgvTheoLoai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            dgvTheoLoai.Location = new Point(8, 392);
            dgvTheoLoai.Name = "dgvTheoLoai";
            dgvTheoLoai.Size = new Size(640, 182);
            dgvTheoLoai.AllowUserToAddRows = false;
            dgvTheoLoai.AllowUserToDeleteRows = false;
            dgvTheoLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoLoai.BackgroundColor = Color.White;
            dgvTheoLoai.MultiSelect = false;
            dgvTheoLoai.RowHeadersVisible = false;
            dgvTheoLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoLoai.ReadOnly = true;
            //
            // colLoai2
            //
            colLoai2.Name = "colLoai2";
            colLoai2.DataPropertyName = "LoaiBan";
            colLoai2.FillWeight = 30F;
            colLoai2.ReadOnly = true;
            colLoai2.HeaderText = "Loại bàn";
            //
            // colSoLuot2
            //
            colSoLuot2.Name = "colSoLuot2";
            colSoLuot2.DataPropertyName = "SoLuot";
            colSoLuot2.FillWeight = 15F;
            colSoLuot2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuot2.ReadOnly = true;
            colSoLuot2.HeaderText = "Số lượt";
            //
            // colTongGio2
            //
            colTongGio2.Name = "colTongGio2";
            colTongGio2.DataPropertyName = "TongGioChoi";
            colTongGio2.FillWeight = 18F;
            colTongGio2.DefaultCellStyle.Format = "0.0";
            colTongGio2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongGio2.ReadOnly = true;
            colTongGio2.HeaderText = "Tổng giờ chơi";
            //
            // colDoanhThu2
            //
            colDoanhThu2.Name = "colDoanhThu2";
            colDoanhThu2.DataPropertyName = "DoanhThu";
            colDoanhThu2.FillWeight = 22F;
            colDoanhThu2.DefaultCellStyle.Format = "N0";
            colDoanhThu2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDoanhThu2.ReadOnly = true;
            colDoanhThu2.HeaderText = "Tổng doanh thu";
            //
            // lblKhungGio
            //
            lblKhungGio.Location = new Point(658, 8);
            lblKhungGio.Name = "lblKhungGio";
            lblKhungGio.AutoSize = true;
            lblKhungGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKhungGio.Text = "Số hóa đơn theo khung giờ mở bàn";
            //
            // dgvKhungGio
            //
            dgvKhungGio.Columns.AddRange(new DataGridViewColumn[] { colKhung, colSoHDKhung, colTyLe, colDoanhThuKhung });
            dgvKhungGio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhungGio.Location = new Point(658, 30);
            dgvKhungGio.Name = "dgvKhungGio";
            dgvKhungGio.Size = new Size(482, 150);
            dgvKhungGio.AllowUserToAddRows = false;
            dgvKhungGio.AllowUserToDeleteRows = false;
            dgvKhungGio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhungGio.BackgroundColor = Color.White;
            dgvKhungGio.MultiSelect = false;
            dgvKhungGio.RowHeadersVisible = false;
            dgvKhungGio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhungGio.ReadOnly = true;
            //
            // colKhung
            //
            colKhung.Name = "colKhung";
            colKhung.DataPropertyName = "KhungGio";
            colKhung.FillWeight = 36F;
            colKhung.ReadOnly = true;
            colKhung.HeaderText = "Khung giờ";
            //
            // colSoHDKhung
            //
            colSoHDKhung.Name = "colSoHDKhung";
            colSoHDKhung.DataPropertyName = "SoHoaDon";
            colSoHDKhung.FillWeight = 16F;
            colSoHDKhung.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoHDKhung.ReadOnly = true;
            colSoHDKhung.HeaderText = "Số HĐ";
            //
            // colTyLe
            //
            colTyLe.Name = "colTyLe";
            colTyLe.DataPropertyName = "TyLe";
            colTyLe.FillWeight = 16F;
            colTyLe.DefaultCellStyle.Format = "0.0";
            colTyLe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTyLe.ReadOnly = true;
            colTyLe.HeaderText = "Tỷ lệ (%)";
            //
            // colDoanhThuKhung
            //
            colDoanhThuKhung.Name = "colDoanhThuKhung";
            colDoanhThuKhung.DataPropertyName = "DoanhThu";
            colDoanhThuKhung.FillWeight = 24F;
            colDoanhThuKhung.DefaultCellStyle.Format = "N0";
            colDoanhThuKhung.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDoanhThuKhung.ReadOnly = true;
            colDoanhThuKhung.HeaderText = "Doanh thu";
            //
            // bdKhungGio
            //
            bdKhungGio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bdKhungGio.Location = new Point(658, 188);
            bdKhungGio.Name = "bdKhungGio";
            bdKhungGio.Size = new Size(482, 386);
            bdKhungGio.TieuDe = "Lượt khách theo khung giờ";
            bdKhungGio.XepChong = false;
            bdKhungGio.DonVi = " HĐ";
            //
            // lblTop
            //
            lblTop.Location = new Point(8, 8);
            lblTop.Name = "lblTop";
            lblTop.AutoSize = true;
            lblTop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTop.Text = "Top 5 dịch vụ bán chạy nhất";
            //
            // dgvTopDV
            //
            dgvTopDV.Columns.AddRange(new DataGridViewColumn[] { colHang, colTenTop, colLoaiTop, colSLBan, colDoanhThuTop });
            dgvTopDV.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dgvTopDV.Location = new Point(8, 30);
            dgvTopDV.Name = "dgvTopDV";
            dgvTopDV.Size = new Size(560, 190);
            dgvTopDV.AllowUserToAddRows = false;
            dgvTopDV.AllowUserToDeleteRows = false;
            dgvTopDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopDV.BackgroundColor = Color.White;
            dgvTopDV.MultiSelect = false;
            dgvTopDV.RowHeadersVisible = false;
            dgvTopDV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopDV.ReadOnly = true;
            //
            // colHang
            //
            colHang.Name = "colHang";
            colHang.DataPropertyName = "Hang";
            colHang.FillWeight = 9F;
            colHang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colHang.ReadOnly = true;
            colHang.HeaderText = "Hạng";
            //
            // colTenTop
            //
            colTenTop.Name = "colTenTop";
            colTenTop.DataPropertyName = "TenDV";
            colTenTop.FillWeight = 37F;
            colTenTop.ReadOnly = true;
            colTenTop.HeaderText = "Tên dịch vụ";
            //
            // colLoaiTop
            //
            colLoaiTop.Name = "colLoaiTop";
            colLoaiTop.DataPropertyName = "LoaiDV";
            colLoaiTop.FillWeight = 16F;
            colLoaiTop.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoaiTop.ReadOnly = true;
            colLoaiTop.HeaderText = "Loại";
            //
            // colSLBan
            //
            colSLBan.Name = "colSLBan";
            colSLBan.DataPropertyName = "SoLuongBan";
            colSLBan.FillWeight = 14F;
            colSLBan.DefaultCellStyle.Format = "N0";
            colSLBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSLBan.ReadOnly = true;
            colSLBan.HeaderText = "SL bán";
            //
            // colDoanhThuTop
            //
            colDoanhThuTop.Name = "colDoanhThuTop";
            colDoanhThuTop.DataPropertyName = "DoanhThu";
            colDoanhThuTop.FillWeight = 22F;
            colDoanhThuTop.DefaultCellStyle.Format = "N0";
            colDoanhThuTop.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDoanhThuTop.ReadOnly = true;
            colDoanhThuTop.HeaderText = "Doanh thu";
            //
            // bdTopDV
            //
            bdTopDV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            bdTopDV.Location = new Point(8, 228);
            bdTopDV.Name = "bdTopDV";
            bdTopDV.Size = new Size(560, 346);
            bdTopDV.TieuDe = "Số lượng bán của Top 5";
            bdTopDV.XepChong = false;
            //
            // lblTonKho
            //
            lblTonKho.Location = new Point(580, 8);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.AutoSize = true;
            lblTonKho.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTonKho.ForeColor = Color.FromArgb(220, 53, 69);
            lblTonKho.Text = "⚠ Cảnh báo sắp hết hàng (Đồ ăn, Đồ uống có Tồn kho ≤ 10)";
            //
            // dgvTonKho
            //
            dgvTonKho.Columns.AddRange(new DataGridViewColumn[] { colMaTK, colTenTK, colLoaiTK, colDonGiaTK, colTonTK });
            dgvTonKho.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTonKho.Location = new Point(580, 30);
            dgvTonKho.Name = "dgvTonKho";
            dgvTonKho.Size = new Size(560, 490);
            dgvTonKho.AllowUserToAddRows = false;
            dgvTonKho.AllowUserToDeleteRows = false;
            dgvTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTonKho.BackgroundColor = Color.White;
            dgvTonKho.MultiSelect = false;
            dgvTonKho.RowHeadersVisible = false;
            dgvTonKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTonKho.ReadOnly = true;
            dgvTonKho.CellFormatting += dgvTonKho_CellFormatting;
            //
            // colMaTK
            //
            colMaTK.Name = "colMaTK";
            colMaTK.DataPropertyName = "MaDV";
            colMaTK.FillWeight = 9F;
            colMaTK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaTK.ReadOnly = true;
            colMaTK.HeaderText = "Mã";
            //
            // colTenTK
            //
            colTenTK.Name = "colTenTK";
            colTenTK.DataPropertyName = "TenDV";
            colTenTK.FillWeight = 40F;
            colTenTK.ReadOnly = true;
            colTenTK.HeaderText = "Tên dịch vụ";
            //
            // colLoaiTK
            //
            colLoaiTK.Name = "colLoaiTK";
            colLoaiTK.DataPropertyName = "LoaiDV";
            colLoaiTK.FillWeight = 17F;
            colLoaiTK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoaiTK.ReadOnly = true;
            colLoaiTK.HeaderText = "Loại";
            //
            // colDonGiaTK
            //
            colDonGiaTK.Name = "colDonGiaTK";
            colDonGiaTK.DataPropertyName = "DonGia";
            colDonGiaTK.FillWeight = 18F;
            colDonGiaTK.DefaultCellStyle.Format = "N0";
            colDonGiaTK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGiaTK.ReadOnly = true;
            colDonGiaTK.HeaderText = "Đơn giá";
            //
            // colTonTK
            //
            colTonTK.Name = "colTonTK";
            colTonTK.DataPropertyName = "TonKho";
            colTonTK.FillWeight = 14F;
            colTonTK.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTonTK.ReadOnly = true;
            colTonTK.HeaderText = "Tồn kho";
            //
            // btnXuatCSV
            //
            btnXuatCSV.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXuatCSV.Location = new Point(580, 530);
            btnXuatCSV.Name = "btnXuatCSV";
            btnXuatCSV.Size = new Size(260, 40);
            btnXuatCSV.BackColor = Color.DarkOrange;
            btnXuatCSV.ForeColor = Color.White;
            btnXuatCSV.FlatStyle = FlatStyle.Flat;
            btnXuatCSV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuatCSV.UseVisualStyleBackColor = false;
            btnXuatCSV.Text = "Xuất báo cáo nhập hàng (CSV)";
            btnXuatCSV.Click += btnXuatCSV_Click;
            //
            // frmStatistics
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 700);
            Controls.Add(grpLoc);
            Controls.Add(tabThongKe);
            Font = new Font("Segoe UI", 9F);
            MinimizeBox = false;
            ShowInTaskbar = false;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 600);
            Name = "frmStatistics";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê Kinh doanh - Billiards Club";
            Load += frmStatistics_Load;
            grpLoc.ResumeLayout(false);
            grpLoc.PerformLayout();
            tabThongKe.ResumeLayout(false);
            tabDoanhThu.ResumeLayout(false);
            tabDoanhThu.PerformLayout();
            tabHieuSuat.ResumeLayout(false);
            tabHieuSuat.PerformLayout();
            tabDichVu.ResumeLayout(false);
            tabDichVu.PerformLayout();
            pnlDoanhThu.ResumeLayout(false);
            pnlDoanhThu.PerformLayout();
            pnlTienGio.ResumeLayout(false);
            pnlTienGio.PerformLayout();
            pnlTienDV.ResumeLayout(false);
            pnlTienDV.PerformLayout();
            pnlSoKhach.ResumeLayout(false);
            pnlSoKhach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoLoai).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhungGio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopDV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTonKho).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpLoc;
        private Label lblTu;
        private DateTimePicker dtpTuNgay;
        private Label lblDen;
        private DateTimePicker dtpDenNgay;
        private Button btn7Ngay;
        private Button btn30Ngay;
        private Button btnThangNay;
        private Button btnXem;
        private Label lblKhoang;
        private TabControl tabThongKe;
        private TabPage tabDoanhThu;
        private TabPage tabHieuSuat;
        private TabPage tabDichVu;
        private Panel pnlDoanhThu;
        private Label lblTieuDeDoanhThu;
        private Label lblDoanhThu;
        private Panel pnlTienGio;
        private Label lblTieuDeTienGio;
        private Label lblTienGio;
        private Panel pnlTienDV;
        private Label lblTieuDeTienDV;
        private Label lblTienDV;
        private Panel pnlSoKhach;
        private Label lblTieuDeSoKhach;
        private Label lblSoKhach;
        private DataGridView dgvTheoNgay;
        private DataGridViewTextBoxColumn colNgay;
        private DataGridViewTextBoxColumn colSoHD;
        private DataGridViewTextBoxColumn colTienGio;
        private DataGridViewTextBoxColumn colTienDV;
        private DataGridViewTextBoxColumn colDoanhThuNgay;
        private BieuDo.BieuDoCot bdDoanhThuNgay;
        private BieuDo.BieuDoTron bdCoCau;
        private DataGridView dgvTheoBan;
        private DataGridViewTextBoxColumn colMaBan;
        private DataGridViewTextBoxColumn colTenBan;
        private DataGridViewTextBoxColumn colLoaiBan;
        private DataGridViewTextBoxColumn colSoLuot;
        private DataGridViewTextBoxColumn colTongGio;
        private DataGridViewTextBoxColumn colTienGioBan;
        private DataGridViewTextBoxColumn colDoanhThuBan;
        private Label lblTheoBan;
        private Label lblTheoLoai;
        private DataGridView dgvTheoLoai;
        private DataGridViewTextBoxColumn colLoai2;
        private DataGridViewTextBoxColumn colSoLuot2;
        private DataGridViewTextBoxColumn colTongGio2;
        private DataGridViewTextBoxColumn colDoanhThu2;
        private Label lblKhungGio;
        private DataGridView dgvKhungGio;
        private DataGridViewTextBoxColumn colKhung;
        private DataGridViewTextBoxColumn colSoHDKhung;
        private DataGridViewTextBoxColumn colTyLe;
        private DataGridViewTextBoxColumn colDoanhThuKhung;
        private BieuDo.BieuDoCot bdKhungGio;
        private Label lblTop;
        private DataGridView dgvTopDV;
        private DataGridViewTextBoxColumn colHang;
        private DataGridViewTextBoxColumn colTenTop;
        private DataGridViewTextBoxColumn colLoaiTop;
        private DataGridViewTextBoxColumn colSLBan;
        private DataGridViewTextBoxColumn colDoanhThuTop;
        private BieuDo.BieuDoCot bdTopDV;
        private Label lblTonKho;
        private DataGridView dgvTonKho;
        private DataGridViewTextBoxColumn colMaTK;
        private DataGridViewTextBoxColumn colTenTK;
        private DataGridViewTextBoxColumn colLoaiTK;
        private DataGridViewTextBoxColumn colDonGiaTK;
        private DataGridViewTextBoxColumn colTonTK;
        private Button btnXuatCSV;
    }
}
