namespace BilliardsClub.GUI
{
    partial class frmThanhToan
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
            pnlTieuDe = new Panel();
            lblTieuDe = new Label();
            lblBan = new Label();
            grpGio = new GroupBox();
            lblNhanGio = new Label();
            lblGiaTriGio = new Label();
            rdoBlock15 = new RadioButton();
            rdoTheoPhut = new RadioButton();
            grpDichVu = new GroupBox();
            dgvMon = new DataGridView();
            colTenMon = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colGia = new DataGridViewTextBoxColumn();
            colTien = new DataGridViewTextBoxColumn();
            grpGiamGia = new GroupBox();
            cboKhuyenMai = new ComboBox();
            nudGiamGia = new NumericUpDown();
            lblD = new Label();
            lblNhanTong = new Label();
            lblGiaTriTong = new Label();
            lblTongTien = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();
            pnlTieuDe.SuspendLayout();
            grpGio.SuspendLayout();
            grpDichVu.SuspendLayout();
            grpGiamGia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).BeginInit();
            SuspendLayout();
            //
            // pnlTieuDe
            //
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(lblBan);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(520, 58);
            pnlTieuDe.BackColor = Color.FromArgb(11, 61, 46);
            //
            // lblTieuDe
            //
            lblTieuDe.Location = new Point(16, 6);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Text = "XÁC NHẬN THANH TOÁN";
            //
            // lblBan
            //
            lblBan.Location = new Point(18, 34);
            lblBan.Name = "lblBan";
            lblBan.AutoSize = true;
            lblBan.ForeColor = Color.Gainsboro;
            lblBan.Text = "Bàn ... - Hóa đơn #...";
            //
            // grpGio
            //
            grpGio.Controls.Add(lblNhanGio);
            grpGio.Controls.Add(lblGiaTriGio);
            grpGio.Controls.Add(rdoBlock15);
            grpGio.Controls.Add(rdoTheoPhut);
            grpGio.Location = new Point(12, 66);
            grpGio.Name = "grpGio";
            grpGio.Size = new Size(496, 160);
            grpGio.TabStop = false;
            grpGio.Text = "Tiền giờ chơi";
            //
            // lblNhanGio
            //
            lblNhanGio.Location = new Point(14, 22);
            lblNhanGio.Name = "lblNhanGio";
            lblNhanGio.Size = new Size(200, 100);
            lblNhanGio.AutoSize = false;
            lblNhanGio.Text = "Giờ bắt đầu:\nGiờ kết thúc:\nTổng thời gian chơi:\nSố giờ tính tiền:\nGiá theo giờ:";
            //
            // lblGiaTriGio
            //
            lblGiaTriGio.Location = new Point(214, 22);
            lblGiaTriGio.Name = "lblGiaTriGio";
            lblGiaTriGio.Size = new Size(268, 100);
            lblGiaTriGio.TextAlign = ContentAlignment.TopRight;
            lblGiaTriGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiaTriGio.Text = "";
            //
            // rdoBlock15
            //
            rdoBlock15.Location = new Point(14, 128);
            rdoBlock15.Name = "rdoBlock15";
            rdoBlock15.Size = new Size(220, 22);
            rdoBlock15.Checked = true;
            rdoBlock15.Text = "Làm tròn block 15 phút";
            rdoBlock15.CheckedChanged += rdoCachTinh_CheckedChanged;
            //
            // rdoTheoPhut
            //
            rdoTheoPhut.Location = new Point(250, 128);
            rdoTheoPhut.Name = "rdoTheoPhut";
            rdoTheoPhut.Size = new Size(220, 22);
            rdoTheoPhut.Text = "Tính chính xác theo phút";
            rdoTheoPhut.CheckedChanged += rdoCachTinh_CheckedChanged;
            //
            // grpDichVu
            //
            grpDichVu.Controls.Add(dgvMon);
            grpDichVu.Location = new Point(12, 232);
            grpDichVu.Name = "grpDichVu";
            grpDichVu.Size = new Size(496, 170);
            grpDichVu.TabStop = false;
            grpDichVu.Text = "Dịch vụ đã gọi";
            //
            // dgvMon
            //
            dgvMon.Columns.AddRange(new DataGridViewColumn[] { colTenMon, colSL, colGia, colTien });
            dgvMon.Location = new Point(10, 20);
            dgvMon.Name = "dgvMon";
            dgvMon.Size = new Size(476, 140);
            dgvMon.AllowUserToAddRows = false;
            dgvMon.AllowUserToDeleteRows = false;
            dgvMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMon.BackgroundColor = Color.White;
            dgvMon.MultiSelect = false;
            dgvMon.RowHeadersVisible = false;
            dgvMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMon.ReadOnly = true;
            //
            // colTenMon
            //
            colTenMon.Name = "colTenMon";
            colTenMon.DataPropertyName = "TenDV";
            colTenMon.FillWeight = 42F;
            colTenMon.ReadOnly = true;
            colTenMon.HeaderText = "Món / dịch vụ";
            //
            // colSL
            //
            colSL.Name = "colSL";
            colSL.DataPropertyName = "SoLuong";
            colSL.FillWeight = 10F;
            colSL.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSL.ReadOnly = true;
            colSL.HeaderText = "SL";
            //
            // colGia
            //
            colGia.Name = "colGia";
            colGia.DataPropertyName = "DonGia";
            colGia.FillWeight = 22F;
            colGia.DefaultCellStyle.Format = "N0";
            colGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colGia.ReadOnly = true;
            colGia.HeaderText = "Đơn giá";
            //
            // colTien
            //
            colTien.Name = "colTien";
            colTien.DataPropertyName = "ThanhTien";
            colTien.FillWeight = 26F;
            colTien.DefaultCellStyle.Format = "N0";
            colTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTien.ReadOnly = true;
            colTien.HeaderText = "Thành tiền";
            //
            // grpGiamGia
            //
            grpGiamGia.Controls.Add(cboKhuyenMai);
            grpGiamGia.Controls.Add(nudGiamGia);
            grpGiamGia.Controls.Add(lblD);
            grpGiamGia.Location = new Point(12, 408);
            grpGiamGia.Name = "grpGiamGia";
            grpGiamGia.Size = new Size(496, 62);
            grpGiamGia.TabStop = false;
            grpGiamGia.Text = "Giảm giá / Khuyến mãi";
            //
            // cboKhuyenMai
            //
            cboKhuyenMai.Items.AddRange(new object[] { "Không giảm giá", "Giờ vàng: giảm 20% tiền giờ", "Khách VIP: giảm 10% tổng hóa đơn", "Tự nhập số tiền giảm" });
            cboKhuyenMai.Location = new Point(14, 24);
            cboKhuyenMai.Name = "cboKhuyenMai";
            cboKhuyenMai.Size = new Size(300, 23);
            cboKhuyenMai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhuyenMai.SelectedIndexChanged += cboKhuyenMai_SelectedIndexChanged;
            //
            // nudGiamGia
            //
            nudGiamGia.Location = new Point(324, 24);
            nudGiamGia.Name = "nudGiamGia";
            nudGiamGia.Size = new Size(130, 23);
            nudGiamGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudGiamGia.TextAlign = HorizontalAlignment.Right;
            nudGiamGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudGiamGia.ThousandsSeparator = true;
            nudGiamGia.Enabled = false;
            nudGiamGia.ValueChanged += nudGiamGia_ValueChanged;
            //
            // lblD
            //
            lblD.Location = new Point(458, 28);
            lblD.Name = "lblD";
            lblD.AutoSize = true;
            lblD.Text = "đ";
            //
            // lblNhanTong
            //
            lblNhanTong.Location = new Point(26, 478);
            lblNhanTong.Name = "lblNhanTong";
            lblNhanTong.Size = new Size(220, 66);
            lblNhanTong.Text = "Tiền giờ chơi:\nTiền dịch vụ:\nGiảm giá:";
            //
            // lblGiaTriTong
            //
            lblGiaTriTong.Location = new Point(246, 478);
            lblGiaTriTong.Name = "lblGiaTriTong";
            lblGiaTriTong.Size = new Size(262, 66);
            lblGiaTriTong.TextAlign = ContentAlignment.TopRight;
            lblGiaTriTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiaTriTong.Text = "";
            //
            // lblTongTien
            //
            lblTongTien.Location = new Point(12, 546);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(496, 36);
            lblTongTien.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(220, 53, 69);
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            lblTongTien.BorderStyle = BorderStyle.FixedSingle;
            lblTongTien.BackColor = Color.FromArgb(255, 245, 230);
            lblTongTien.Text = "KHÁCH CẦN TRẢ: 0 đ";
            //
            // btnXacNhan
            //
            btnXacNhan.Location = new Point(190, 592);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(200, 42);
            btnXacNhan.BackColor = Color.FromArgb(40, 167, 69);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Text = "✔  Xác nhận thanh toán";
            btnXacNhan.Click += btnXacNhan_Click;
            //
            // btnHuy
            //
            btnHuy.Location = new Point(398, 592);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 42);
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            //
            // frmThanhToan
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 646);
            Controls.Add(grpGio);
            Controls.Add(grpDichVu);
            Controls.Add(grpGiamGia);
            Controls.Add(lblNhanTong);
            Controls.Add(lblGiaTriTong);
            Controls.Add(lblTongTien);
            Controls.Add(btnXacNhan);
            Controls.Add(btnHuy);
            Controls.Add(pnlTieuDe);
            Font = new Font("Segoe UI", 9F);
            AcceptButton = btnXacNhan;
            CancelButton = btnHuy;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "frmThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thanh toán";
            Load += frmThanhToan_Load;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            grpGio.ResumeLayout(false);
            grpGio.PerformLayout();
            grpDichVu.ResumeLayout(false);
            grpDichVu.PerformLayout();
            grpGiamGia.ResumeLayout(false);
            grpGiamGia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMon).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTieuDe;
        private Label lblTieuDe;
        private Label lblBan;
        private GroupBox grpGio;
        private Label lblNhanGio;
        private Label lblGiaTriGio;
        private RadioButton rdoBlock15;
        private RadioButton rdoTheoPhut;
        private GroupBox grpDichVu;
        private DataGridView dgvMon;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colTien;
        private GroupBox grpGiamGia;
        private ComboBox cboKhuyenMai;
        private NumericUpDown nudGiamGia;
        private Label lblD;
        private Label lblNhanTong;
        private Label lblGiaTriTong;
        private Label lblTongTien;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}
