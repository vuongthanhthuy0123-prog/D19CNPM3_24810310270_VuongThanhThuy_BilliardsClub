namespace BilliardsClub.GUI
{
    using BilliardsClub.BUS;
    using BilliardsClub.DTO;

    // Quản lý menu dịch vụ (đồ uống, đồ ăn, phụ kiện) và nhập thêm hàng vào kho
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS bus = new MenuDichVuBUS();
        private MenuDichVuDTO dangChon;
        private bool dangNap;

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void frmQuanLyMenu_Load(object sender, EventArgs e)
        {
            dgvMenu.AutoGenerateColumns = false;
            cboLoaiDV.Items.AddRange(MenuDichVuBUS.CAC_LOAI);
            dangNap = true;
            cboLocLoai.Items.Add("(Tất cả)");
            cboLocLoai.Items.AddRange(MenuDichVuBUS.CAC_LOAI);
            cboLocLoai.SelectedIndex = 0;
            dangNap = false;
            TaiDanhSach();
            LamMoi();
        }

        private void TaiDanhSach()
        {
            try
            {
                dangNap = true;
                string loai = cboLocLoai.SelectedIndex <= 0 ? "" : cboLocLoai.Text;
                dgvMenu.DataSource = bus.TimKiem(txtTimKiem.Text, loai);
                dgvMenu.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dangNap = false; }
        }

        private void LamMoi()
        {
            errorProvider1.Clear();
            dangChon = null;
            txtTenDV.Text = "";
            txtDonGia.Text = "";
            cboLoaiDV.SelectedIndex = 0;
            nudTonKho.Value = 0;
            lblMonNhap.Text = "(chọn 1 món trong bảng)";
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnNhapHang.Enabled = false;
            dgvMenu.ClearSelection();
            txtTenDV.Focus();
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || dgvMenu.CurrentRow == null || !dgvMenu.CurrentRow.Selected) return;
            MenuDichVuDTO dv = dgvMenu.CurrentRow.DataBoundItem as MenuDichVuDTO;
            if (dv == null) return;
            errorProvider1.Clear();
            dangChon = dv;
            txtTenDV.Text = dv.TenDV;
            cboLoaiDV.SelectedItem = dv.LoaiDV;
            txtDonGia.Text = dv.DonGia.ToString("0");
            nudTonKho.Value = Math.Min(nudTonKho.Maximum, dv.TonKho);
            lblMonNhap.Text = dv.TenDV + (dv.CoQuanLyKho ? "  (còn " + dv.TonKho + ")" : "  (không quản lý kho)");
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnNhapHang.Enabled = dv.CoQuanLyKho;
        }

        // Tô đỏ Đồ ăn / Đồ uống sắp hết hàng
        private void dgvMenu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MenuDichVuDTO dv = dgvMenu.Rows[e.RowIndex].DataBoundItem as MenuDichVuDTO;
            if (dv != null && dv.CoQuanLyKho && dv.TonKho <= ThongKeBUS.NGUONG_TON_KHO)
            {
                e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                e.CellStyle.Font = new Font(dgvMenu.Font, FontStyle.Bold);
            }
        }

        private void cboLoaiDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool phuKien = cboLoaiDV.Text == MenuDichVuDTO.PHU_KIEN;
            nudTonKho.Enabled = !phuKien;
            if (phuKien) nudTonKho.Value = 0;
        }

        private MenuDichVuDTO DocDuLieu()
        {
            errorProvider1.Clear();
            bool hopLe = true;
            if (txtTenDV.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTenDV, "Nhập tên dịch vụ.");
                hopLe = false;
            }
            decimal gia;
            if (!decimal.TryParse(txtDonGia.Text.Replace(".", "").Replace(",", "").Trim(), out gia) || gia < 0)
            {
                errorProvider1.SetError(txtDonGia, "Đơn giá phải là số >= 0.");
                hopLe = false;
            }
            if (!hopLe) return null;
            return new MenuDichVuDTO
            {
                MaDV = dangChon == null ? 0 : dangChon.MaDV,
                TenDV = txtTenDV.Text.Trim(),
                LoaiDV = cboLoaiDV.Text,
                DonGia = gia,
                TonKho = (int)nudTonKho.Value
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MenuDichVuDTO dv = DocDuLieu();
            if (dv == null) return;
            string loi = bus.Them(dv);
            if (loi != "") { MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            TaiDanhSach();
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            MenuDichVuDTO dv = DocDuLieu();
            if (dv == null) return;
            string loi = bus.Sua(dv);
            if (loi != "") { MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            TaiDanhSach();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dangChon == null) return;
            if (MessageBox.Show("Xóa \"" + dangChon.TenDV + "\" khỏi menu?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            string loi = bus.Xoa(dangChon.MaDV);
            if (loi != "") { MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            TaiDanhSach();
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            if (dangChon == null) return;
            int sl = (int)nudNhap.Value;
            string loi = bus.NhapHang(dangChon, sl);
            if (loi != "") { MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            MessageBox.Show("Đã nhập thêm " + sl + " \"" + dangChon.TenDV + "\" vào kho.", "Nhập kho",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSach();
            LamMoi();
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (!dangNap) TaiDanhSach();
        }
    }
}
