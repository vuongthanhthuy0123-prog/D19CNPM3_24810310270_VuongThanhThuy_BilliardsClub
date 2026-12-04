using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BilliardsClub.GUI.BieuDo
{
    public class LatCat
    {
        public string Ten { get; set; }
        public double GiaTri { get; set; }
        public Color Mau { get; set; }
    }

    // BIỂU ĐỒ TRÒN tự vẽ bằng GDI+: hiện tỷ trọng % của từng phần
    public class BieuDoTron : Control
    {
        private List<LatCat> cacLat = new List<LatCat>();

        [DefaultValue("")]
        public string TieuDe { get; set; } = "";

        public BieuDoTron()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
        }

        public void DatDuLieu(List<LatCat> ds)
        {
            cacLat = ds ?? new List<LatCat>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            using (Font fTieuDe = new Font("Segoe UI", 10F, FontStyle.Bold))
                g.DrawString(TieuDe, fTieuDe, Brushes.Black, 8, 6);

            double tong = cacLat.Sum(x => x.GiaTri);
            int chuThichCao = cacLat.Count * 22 + 6;
            float d = Math.Min(Width - 40, Height - 40 - chuThichCao);
            if (d < 30) return;
            RectangleF hinh = new RectangleF((Width - d) / 2, 34, d, d);

            if (tong <= 0)
            {
                g.DrawEllipse(Pens.Gainsboro, hinh);
                g.DrawString("(Chưa có dữ liệu)", Font, Brushes.Gray, hinh.Left + d / 2 - 50, hinh.Top + d / 2 - 8);
                return;
            }

            float goc = -90;
            using (Font fPhanTram = new Font("Segoe UI", 10F, FontStyle.Bold))
            {
                foreach (LatCat l in cacLat)
                {
                    float quet = (float)(l.GiaTri / tong * 360);
                    using (SolidBrush b = new SolidBrush(l.Mau)) g.FillPie(b, hinh.X, hinh.Y, hinh.Width, hinh.Height, goc, quet);
                    g.DrawPie(Pens.White, hinh.X, hinh.Y, hinh.Width, hinh.Height, goc, quet);
                    if (quet > 18)
                    {
                        double giua = (goc + quet / 2) * Math.PI / 180;
                        string s = (l.GiaTri / tong * 100).ToString("0.0") + "%";
                        SizeF sz = g.MeasureString(s, fPhanTram);
                        float cx = hinh.X + d / 2 + (float)Math.Cos(giua) * d * 0.3f;
                        float cy = hinh.Y + d / 2 + (float)Math.Sin(giua) * d * 0.3f;
                        g.DrawString(s, fPhanTram, Brushes.White, cx - sz.Width / 2, cy - sz.Height / 2);
                    }
                    goc += quet;
                }
            }

            // Chú thích bên dưới
            float y = hinh.Bottom + 10;
            foreach (LatCat l in cacLat)
            {
                using (SolidBrush b = new SolidBrush(l.Mau)) g.FillRectangle(b, 16, y + 3, 12, 12);
                g.DrawString(l.Ten + ": " + l.GiaTri.ToString("N0") + " đ (" + (l.GiaTri / tong * 100).ToString("0.0") + "%)",
                             Font, Brushes.Black, 34, y);
                y += 22;
            }
        }
    }
}
