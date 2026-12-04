namespace BilliardsClub.GUI
{
    using BilliardsClub.BUS;
    using BilliardsClub.DTO;
    using BilliardsClub.GUI.BieuDo;

    // PHÂN HỆ BÁO CÁO & THỐNG KÊ KINH DOANH (theo khoảng Từ ngày - Đến ngày)
    public partial class frmStatistics : Form
    {
        private static readonly Color MAU_GIO = Color.FromArgb(0, 105, 217);
        private static readonly Color MAU_DV = Color.DarkOrange;
        private static readonly Color MAU_DO = Color.FromArgb(220, 53, 69);

        private readonly ThongKeBUS bus = new ThongKeBUS();
        private List<MenuDichVuDTO> dsSapHet = new List<MenuDichVuDTO>();
        private int soHoaDonKhungDongNhat = -1;

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void frmStatistics_Load(object sender, EventArgs e)
        {
            foreach (DataGridView g in new[] { dgvTheoNgay, dgvTheoBan, dgvTheoLoai, dgvKhungGio, dgvTopDV, dgvTonKho })
                g.AutoGenerateColumns = false;
            dgvKhungGio.CellFormatting += dgvKhungGio_CellFormatting;

            // Tự bố trí lại các bảng / biểu đồ theo kích thước thật của cửa sổ (đúng với mọi độ phân giải, mọi mức phóng chữ)
            foreach (TabPage tab in tabThongKe.TabPages)
                foreach (Control c in tab.Controls) c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tabThongKe.SizeChanged += (s, ev) => BoTri();
            Shown += (s, ev) => BoTri();
            BoTri();
            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-29);   // mặc định 30 ngày gần nhất
            XemThongKe();
        }

        // ======================= BỐ TRÍ GIAO DIỆN THEO KÍCH THƯỚC CỬA SỔ =======================
        private void BoTri()
        {
            Rectangle vung = tabThongKe.DisplayRectangle;
            int W = vung.Width - 8, H = vung.Height - 8;             // trừ phần viền của TabPage
            if (W < 200 || H < 200) return;
            float k = DeviceDpi / 96f;
            int m = (int)(8 * k), dongTieuDe = (int)(22 * k);

            // ---- Tab 1: 4 thẻ KPI + bảng theo ngày + biểu đồ cột + biểu đồ tròn ----
            int kpiH = (int)(78 * k), kpiW = (W - 5 * m) / 4;
            Panel[] the = { pnlDoanhThu, pnlTienGio, pnlTienDV, pnlSoKhach };
            Label[] giaTri = { lblDoanhThu, lblTienGio, lblTienDV, lblSoKhach };
            for (int i = 0; i < 4; i++)
            {
                the[i].SetBounds(m + i * (kpiW + m), m, kpiW, kpiH);
                giaTri[i].Width = kpiW - giaTri[i].Left - 4;
            }
            int y = 2 * m + kpiH, h = H - y - m;
            int bangW = (int)(W * 0.37), tronW = (int)(W * 0.21);
            dgvTheoNgay.SetBounds(m, y, bangW, h);
            bdCoCau.SetBounds(W - m - tronW, y, tronW, h);
            bdDoanhThuNgay.SetBounds(2 * m + bangW, y, W - bangW - tronW - 4 * m, h);

            // ---- Tab 2: bảng theo bàn + theo loại bàn (trái), khung giờ + biểu đồ (phải) ----
            int traiW = (int)(W * 0.55), phaiX = 2 * m + traiW, phaiW = W - phaiX - m;
            int conLai = H - 3 * m - 2 * dongTieuDe;
            lblTheoBan.Location = new Point(m, m);
            dgvTheoBan.SetBounds(m, m + dongTieuDe, traiW, (int)(conLai * 0.62));
            lblTheoLoai.Location = new Point(m, dgvTheoBan.Bottom + m);
            dgvTheoLoai.SetBounds(m, lblTheoLoai.Top + dongTieuDe, traiW, H - m - (lblTheoLoai.Top + dongTieuDe));
            lblKhungGio.Location = new Point(phaiX, m);
            dgvKhungGio.SetBounds(phaiX, m + dongTieuDe, phaiW, (int)(130 * k));
            bdKhungGio.SetBounds(phaiX, dgvKhungGio.Bottom + m, phaiW, H - m - (dgvKhungGio.Bottom + m));

            // ---- Tab 3: top 5 + biểu đồ (trái), cảnh báo tồn kho + nút xuất CSV (phải) ----
            int nuaW = (W - 3 * m) / 2, x3 = 2 * m + nuaW;
            lblTop.Location = new Point(m, m);
            dgvTopDV.SetBounds(m, m + dongTieuDe, nuaW, (int)(170 * k));
            bdTopDV.SetBounds(m, dgvTopDV.Bottom + m, nuaW, H - m - (dgvTopDV.Bottom + m));
            lblTonKho.Location = new Point(x3, m);
            int nutH = (int)(40 * k);
            btnXuatCSV.SetBounds(x3, H - m - nutH, Math.Min(nuaW, (int)(280 * k)), nutH);
            dgvTonKho.SetBounds(x3, m + dongTieuDe, W - x3 - m, btnXuatCSV.Top - m - (m + dongTieuDe));
        }

        private void btn7Ngay_Click(object sender, EventArgs e) { DatKhoang(DateTime.Today.AddDays(-6), DateTime.Today); }
        private void btn30Ngay_Click(object sender, EventArgs e) { DatKhoang(DateTime.Today.AddDays(-29), DateTime.Today); }
        private void btnThangNay_Click(object sender, EventArgs e)
        {
            DatKhoang(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
        }

        private void DatKhoang(DateTime tu, DateTime den)
        {
            dtpTuNgay.Value = tu;
            dtpDenNgay.Value = den;
            XemThongKe();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            XemThongKe();
        }

        private void XemThongKe()
        {
            DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
            string loi = bus.KiemTraKhoangNgay(tu, den);
            if (loi != "") { MessageBox.Show(loi, "Khoảng ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                Cursor = Cursors.WaitCursor;
                lblKhoang.Text = "Từ " + tu.ToString("dd/MM/yyyy") + " đến " + den.ToString("dd/MM/yyyy") +
                                 " (" + ((den - tu).Days + 1) + " ngày)";
                HienCoCauDoanhThu(tu, den);
                HienHieuSuat(tu, den);
                HienDichVu(tu, den);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        // ---------- 3.1 Cơ cấu doanh thu ----------
        private void HienCoCauDoanhThu(DateTime tu, DateTime den)
        {
            TongQuanDTO tq = bus.TongQuan(tu, den);
            lblDoanhThu.Text = tq.DoanhThu.ToString("N0") + " đ";
            lblTienGio.Text = tq.TienGioChoi.ToString("N0") + " đ";
            lblTienDV.Text = tq.TienDichVu.ToString("N0") + " đ";
            lblSoKhach.Text = tq.SoHoaDon.ToString("N0") + " lượt";

            List<DoanhThuNgayDTO> theoNgay = bus.DoanhThuTheoNgay(tu, den);
            dgvTheoNgay.DataSource = theoNgay;
            bdDoanhThuNgay.DatDuLieu(theoNgay.Select(x => x.Ngay.ToString("dd/MM")).ToArray(), new List<DaySoLieu>
            {
                new DaySoLieu { Ten = "Tiền giờ", Mau = MAU_GIO, GiaTri = theoNgay.Select(x => (double)x.TienGioChoi).ToArray() },
                new DaySoLieu { Ten = "Tiền dịch vụ", Mau = MAU_DV, GiaTri = theoNgay.Select(x => (double)x.TienDichVu).ToArray() }
            });
            bdCoCau.DatDuLieu(new List<LatCat>
            {
                new LatCat { Ten = "Tiền giờ", GiaTri = (double)tq.TienGioChoi, Mau = MAU_GIO },
                new LatCat { Ten = "Dịch vụ", GiaTri = (double)tq.TienDichVu, Mau = MAU_DV }
            });
        }

        // ---------- 3.2 Hiệu suất bàn & khung giờ vàng ----------
        private void HienHieuSuat(DateTime tu, DateTime den)
        {
            List<HieuSuatBanDTO> theoBan = bus.HieuSuatTheoBan(tu, den);
            dgvTheoBan.DataSource = theoBan;
            dgvTheoLoai.DataSource = bus.HieuSuatTheoLoaiBan(theoBan);

            List<KhungGioDTO> khungGio = bus.TheoKhungGio(tu, den);
            dgvKhungGio.DataSource = khungGio;
            bdKhungGio.DatDuLieu(khungGio.Select(x => x.KhungGio).ToArray(), new List<DaySoLieu>
            {
                new DaySoLieu { Ten = "Số hóa đơn", Mau = Color.FromArgb(11, 61, 46), GiaTri = khungGio.Select(x => (double)x.SoHoaDon).ToArray() }
            });
            soHoaDonKhungDongNhat = khungGio.Count == 0 ? -1 : khungGio.Max(x => x.SoHoaDon);
            dgvKhungGio.Invalidate();
        }

        // ---------- 3.3 Top dịch vụ & cảnh báo tồn kho ----------
        private void HienDichVu(DateTime tu, DateTime den)
        {
            List<TopDichVuDTO> top = bus.Top5DichVu(tu, den);
            dgvTopDV.DataSource = top;
            bdTopDV.DatDuLieu(top.Select(x => x.TenDV.Length > 14 ? x.TenDV.Substring(0, 13) + "…" : x.TenDV).ToArray(), new List<DaySoLieu>
            {
                new DaySoLieu { Ten = "Số lượng bán", Mau = MAU_DV, GiaTri = top.Select(x => (double)x.SoLuongBan).ToArray() }
            });

            dsSapHet = bus.SapHetHang();
            dgvTonKho.DataSource = dsSapHet;
            btnXuatCSV.Enabled = dsSapHet.Count > 0;
            lblTonKho.Text = "⚠ Cảnh báo sắp hết hàng (Đồ ăn, Đồ uống có Tồn kho ≤ " + ThongKeBUS.NGUONG_TON_KHO + "): " +
                             dsSapHet.Count + " mặt hàng";
        }

        // Khung giờ vàng (đông khách nhất) in đậm, chữ xanh
        private void dgvKhungGio_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            KhungGioDTO k = dgvKhungGio.Rows[e.RowIndex].DataBoundItem as KhungGioDTO;
            if (k != null && k.SoHoaDon == soHoaDonKhungDongNhat)
            {
                e.CellStyle.Font = new Font(dgvKhungGio.Font, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.FromArgb(11, 61, 46);
            }
        }

        // Tô màu đỏ nổi bật các dòng sắp hết hàng
        private void dgvTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MenuDichVuDTO dv = dgvTonKho.Rows[e.RowIndex].DataBoundItem as MenuDichVuDTO;
            if (dv == null || dv.TonKho > ThongKeBUS.NGUONG_TON_KHO) return;
            e.CellStyle.BackColor = Color.FromArgb(255, 228, 230);
            e.CellStyle.ForeColor = MAU_DO;
            e.CellStyle.SelectionBackColor = MAU_DO;
            e.CellStyle.SelectionForeColor = Color.White;
            if (dgvTonKho.Columns[e.ColumnIndex].Name == "colTonTK")
                e.CellStyle.Font = new Font(dgvTonKho.Font, FontStyle.Bold);
        }

        private void btnXuatCSV_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu báo cáo nhập hàng";
                sfd.Filter = "Tệp CSV (*.csv)|*.csv";
                sfd.FileName = "BaoCaoNhapHang_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    bus.XuatCsvNhapHang(dsSapHet, sfd.FileName);
                    MessageBox.Show("Đã xuất " + dsSapHet.Count + " mặt hàng cần nhập ra file:\n" + sfd.FileName,
                        "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không ghi được file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
