namespace BilliardsClub.GUI
{
    partial class frmQuanLyMenu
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
            grpThongTin = new GroupBox();
            lblTen = new Label();
            txtTenDV = new TextBox();
            lblLoai = new Label();
            cboLoaiDV = new ComboBox();
            lblGia = new Label();
            txtDonGia = new TextBox();
            lblTon = new Label();
            nudTonKho = new NumericUpDown();
            lblGhiChu = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            grpNhapHang = new GroupBox();
            lblMonNhap = new Label();
            lblSLNhap = new Label();
            nudNhap = new NumericUpDown();
            btnNhapHang = new Button();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            lblLoc = new Label();
            cboLocLoai = new ComboBox();
            lblChuThich = new Label();
            dgvMenu = new DataGridView();
            colMaDV = new DataGridViewTextBoxColumn();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colTonKho = new DataGridViewTextBoxColumn();
            errorProvider1 = new ErrorProvider(components);
            grpThongTin.SuspendLayout();
            grpNhapHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTonKho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.Controls.Add(lblTen);
            grpThongTin.Controls.Add(txtTenDV);
            grpThongTin.Controls.Add(lblLoai);
            grpThongTin.Controls.Add(cboLoaiDV);
            grpThongTin.Controls.Add(lblGia);
            grpThongTin.Controls.Add(txtDonGia);
            grpThongTin.Controls.Add(lblTon);
            grpThongTin.Controls.Add(nudTonKho);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Location = new Point(12, 8);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(600, 170);
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin món / dịch vụ";
            //
            // lblTen
            //
            lblTen.Location = new Point(16, 30);
            lblTen.Name = "lblTen";
            lblTen.AutoSize = true;
            lblTen.Text = "Tên dịch vụ:";
            //
            // txtTenDV
            //
            txtTenDV.Location = new Point(110, 26);
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(300, 23);
            txtTenDV.MaxLength = 100;
            //
            // lblLoai
            //
            lblLoai.Location = new Point(424, 30);
            lblLoai.Name = "lblLoai";
            lblLoai.AutoSize = true;
            lblLoai.Text = "Loại:";
            //
            // cboLoaiDV
            //
            cboLoaiDV.Location = new Point(464, 26);
            cboLoaiDV.Name = "cboLoaiDV";
            cboLoaiDV.Size = new Size(120, 23);
            cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDV.SelectedIndexChanged += cboLoaiDV_SelectedIndexChanged;
            //
            // lblGia
            //
            lblGia.Location = new Point(16, 64);
            lblGia.Name = "lblGia";
            lblGia.AutoSize = true;
            lblGia.Text = "Đơn giá (đ):";
            //
            // txtDonGia
            //
            txtDonGia.Location = new Point(110, 60);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(140, 23);
            txtDonGia.TextAlign = HorizontalAlignment.Right;
            //
            // lblTon
            //
            lblTon.Location = new Point(270, 64);
            lblTon.Name = "lblTon";
            lblTon.AutoSize = true;
            lblTon.Text = "Tồn kho:";
            //
            // nudTonKho
            //
            nudTonKho.Location = new Point(330, 60);
            nudTonKho.Name = "nudTonKho";
            nudTonKho.Size = new Size(80, 23);
            nudTonKho.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTonKho.TextAlign = HorizontalAlignment.Right;
            //
            // lblGhiChu
            //
            lblGhiChu.Location = new Point(110, 92);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.AutoSize = true;
            lblGhiChu.ForeColor = Color.DimGray;
            lblGhiChu.Text = "Phụ kiện cho thuê (gậy, phấn...) không quản lý tồn kho.";
            //
            // btnThem
            //
            btnThem.Location = new Point(110, 122);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(96, 32);
            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.ForeColor = Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(212, 122);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(96, 32);
            btnSua.BackColor = Color.FromArgb(0, 105, 217);
            btnSua.ForeColor = Color.White;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(314, 122);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(96, 32);
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.ForeColor = Color.White;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(416, 122);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(96, 32);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // grpNhapHang
            //
            grpNhapHang.Controls.Add(lblMonNhap);
            grpNhapHang.Controls.Add(lblSLNhap);
            grpNhapHang.Controls.Add(nudNhap);
            grpNhapHang.Controls.Add(btnNhapHang);
            grpNhapHang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpNhapHang.Location = new Point(624, 8);
            grpNhapHang.Name = "grpNhapHang";
            grpNhapHang.Size = new Size(264, 170);
            grpNhapHang.TabStop = false;
            grpNhapHang.Text = "Nhập thêm hàng vào kho";
            //
            // lblMonNhap
            //
            lblMonNhap.Location = new Point(14, 30);
            lblMonNhap.Name = "lblMonNhap";
            lblMonNhap.AutoSize = true;
            lblMonNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMonNhap.Text = "(chọn 1 món trong bảng)";
            //
            // lblSLNhap
            //
            lblSLNhap.Location = new Point(14, 66);
            lblSLNhap.Name = "lblSLNhap";
            lblSLNhap.AutoSize = true;
            lblSLNhap.Text = "Số lượng nhập:";
            //
            // nudNhap
            //
            nudNhap.Location = new Point(112, 62);
            nudNhap.Name = "nudNhap";
            nudNhap.Size = new Size(80, 23);
            nudNhap.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudNhap.TextAlign = HorizontalAlignment.Right;
            nudNhap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNhap.Value = new decimal(new int[] { 24, 0, 0, 0 });
            //
            // btnNhapHang
            //
            btnNhapHang.Location = new Point(14, 122);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(236, 32);
            btnNhapHang.BackColor = Color.DarkOrange;
            btnNhapHang.ForeColor = Color.White;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNhapHang.UseVisualStyleBackColor = false;
            btnNhapHang.Text = "Nhập kho";
            btnNhapHang.Click += btnNhapHang_Click;
            //
            // lblTim
            //
            lblTim.Location = new Point(12, 192);
            lblTim.Name = "lblTim";
            lblTim.AutoSize = true;
            lblTim.Text = "Tìm theo tên:";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(96, 188);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(220, 23);
            txtTimKiem.TextChanged += BoLoc_Changed;
            //
            // lblLoc
            //
            lblLoc.Location = new Point(332, 192);
            lblLoc.Name = "lblLoc";
            lblLoc.AutoSize = true;
            lblLoc.Text = "Loại:";
            //
            // cboLocLoai
            //
            cboLocLoai.Location = new Point(372, 188);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(140, 23);
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.SelectedIndexChanged += BoLoc_Changed;
            //
            // lblChuThich
            //
            lblChuThich.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblChuThich.Location = new Point(530, 192);
            lblChuThich.Name = "lblChuThich";
            lblChuThich.AutoSize = true;
            lblChuThich.ForeColor = Color.FromArgb(220, 53, 69);
            lblChuThich.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChuThich.Text = "Dòng đỏ: Đồ ăn / Đồ uống còn ≤ 10 trong kho";
            //
            // dgvMenu
            //
            dgvMenu.Columns.AddRange(new DataGridViewColumn[] { colMaDV, colTenDV, colLoaiDV, colDonGia, colTonKho });
            dgvMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMenu.Location = new Point(12, 218);
            dgvMenu.Name = "dgvMenu";
            dgvMenu.Size = new Size(876, 330);
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.White;
            dgvMenu.MultiSelect = false;
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.ReadOnly = true;
            dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;
            dgvMenu.CellFormatting += dgvMenu_CellFormatting;
            //
            // colMaDV
            //
            colMaDV.Name = "colMaDV";
            colMaDV.DataPropertyName = "MaDV";
            colMaDV.FillWeight = 7F;
            colMaDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaDV.ReadOnly = true;
            colMaDV.HeaderText = "Mã";
            //
            // colTenDV
            //
            colTenDV.Name = "colTenDV";
            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 40F;
            colTenDV.ReadOnly = true;
            colTenDV.HeaderText = "Tên dịch vụ";
            //
            // colLoaiDV
            //
            colLoaiDV.Name = "colLoaiDV";
            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.FillWeight = 15F;
            colLoaiDV.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoaiDV.ReadOnly = true;
            colLoaiDV.HeaderText = "Loại";
            //
            // colDonGia
            //
            colDonGia.Name = "colDonGia";
            colDonGia.DataPropertyName = "DonGia";
            colDonGia.FillWeight = 18F;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.ReadOnly = true;
            colDonGia.HeaderText = "Đơn giá (đ)";
            //
            // colTonKho
            //
            colTonKho.Name = "colTonKho";
            colTonKho.DataPropertyName = "TonKho";
            colTonKho.FillWeight = 12F;
            colTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTonKho.ReadOnly = true;
            colTonKho.HeaderText = "Tồn kho";
            //
            // errorProvider1
            //
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            //
            // frmQuanLyMenu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(grpThongTin);
            Controls.Add(grpNhapHang);
            Controls.Add(lblTim);
            Controls.Add(txtTimKiem);
            Controls.Add(lblLoc);
            Controls.Add(cboLocLoai);
            Controls.Add(lblChuThich);
            Controls.Add(dgvMenu);
            Font = new Font("Segoe UI", 9F);
            MinimizeBox = false;
            ShowInTaskbar = false;
            MinimumSize = new Size(916, 500);
            Name = "frmQuanLyMenu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Menu Dịch vụ & Kho hàng";
            Load += frmQuanLyMenu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpNhapHang.ResumeLayout(false);
            grpNhapHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTonKho).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblTen;
        private TextBox txtTenDV;
        private Label lblLoai;
        private ComboBox cboLoaiDV;
        private Label lblGia;
        private TextBox txtDonGia;
        private Label lblTon;
        private NumericUpDown nudTonKho;
        private Label lblGhiChu;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpNhapHang;
        private Label lblMonNhap;
        private Label lblSLNhap;
        private NumericUpDown nudNhap;
        private Button btnNhapHang;
        private Label lblTim;
        private TextBox txtTimKiem;
        private Label lblLoc;
        private ComboBox cboLocLoai;
        private Label lblChuThich;
        private DataGridView dgvMenu;
        private DataGridViewTextBoxColumn colMaDV;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colLoaiDV;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colTonKho;
        private ErrorProvider errorProvider1;
    }
}
