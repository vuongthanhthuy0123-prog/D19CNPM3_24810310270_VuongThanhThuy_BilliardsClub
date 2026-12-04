using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BilliardsClub.GUI.BieuDo
{
    // Một dãy số liệu của biểu đồ cột (ví dụ: "Tiền giờ chơi")
    public class DaySoLieu
    {
        public string Ten { get; set; }
        public Color Mau { get; set; }
        public double[] GiaTri { get; set; }
    }

    // BIỂU ĐỒ CỘT tự vẽ bằng GDI+ (không cần cài thêm thư viện biểu đồ).
    // XepChong = true: các dãy chồng lên nhau trong 1 cột; false: các cột đứng cạnh nhau.
    public class BieuDoCot : Control
    {
        private string[] nhan = new string[0];
        private List<DaySoLieu> cacDay = new List<DaySoLieu>();

        [DefaultValue("")]
        public string TieuDe { get; set; } = "";

        [DefaultValue(true)]
        public bool XepChong { get; set; } = true;

        [DefaultValue("")]
        public string DonVi { get; set; } = "";          // ví dụ "đ" hoặc "HĐ"

        public BieuDoCot()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 8.5F);
        }

        public void DatDuLieu(string[] nhanTrucX, List<DaySoLieu> dsDay)
        {
            nhan = nhanTrucX ?? new string[0];
            cacDay = dsDay ?? new List<DaySoLieu>();
            Invalidate();
        }

        // 1.250.000 -> "1,3tr";  45.000 -> "45k"
        public static string RutGon(double v)
        {
            if (Math.Abs(v) >= 1000000) return (v / 1000000).ToString("0.#") + "tr";
            if (Math.Abs(v) >= 1000) return (v / 1000).ToString("0.#") + "k";
            return v.ToString("0.#");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float rongTieuDe;
            using (Font fTieuDe = new Font("Segoe UI", 10F, FontStyle.Bold))
            {
                g.DrawString(TieuDe, fTieuDe, Brushes.Black, 8, 6);
                rongTieuDe = g.MeasureString(TieuDe, fTieuDe).Width;
            }

            // Chú thích: nằm bên phải tiêu đề, nếu không đủ chỗ thì xuống dòng dưới tiêu đề
            float rongChuThich = cacDay.Sum(d => g.MeasureString(d.Ten, Font).Width + 20);
            bool xuongDong = 8 + rongTieuDe + 16 + rongChuThich > Width - 10;
            float yCT = xuongDong ? 28 : 8;
            float xCT = Width - 10;
            for (int i = cacDay.Count - 1; i >= 0; i--)
            {
                SizeF sz = g.MeasureString(cacDay[i].Ten, Font);
                xCT -= sz.Width + 20;
                using (SolidBrush b = new SolidBrush(cacDay[i].Mau)) g.FillRectangle(b, xCT, yCT + 2, 12, 12);
                g.DrawString(cacDay[i].Ten, Font, Brushes.DimGray, xCT + 15, yCT);
            }
            float lePhanTren = xuongDong ? 54 : 36;

            if (nhan.Length == 0 || cacDay.Count == 0)
            {
                g.DrawString("(Chưa có dữ liệu)", Font, Brushes.Gray, Width / 2f - 50, Height / 2f);
                return;
            }

            // Giá trị lớn nhất trên trục Y
            double max = 0;
            for (int i = 0; i < nhan.Length; i++)
            {
                if (XepChong) max = Math.Max(max, cacDay.Sum(d => i < d.GiaTri.Length ? d.GiaTri[i] : 0));
                else foreach (DaySoLieu d in cacDay) if (i < d.GiaTri.Length) max = Math.Max(max, d.GiaTri[i]);
            }
            if (max <= 0) max = 1;
            double buoc = BuocDep(max / 4);
            max = Math.Ceiling(max / buoc) * buoc;

            RectangleF vung = new RectangleF(58, lePhanTren, Width - 72, Height - lePhanTren - 42);
            if (vung.Width < 20 || vung.Height < 20) return;

            // Lưới + nhãn trục Y
            using (Pen pLuoi = new Pen(Color.Gainsboro))
            {
                for (double v = 0; v <= max + buoc / 2; v += buoc)
                {
                    float y = vung.Bottom - (float)(v / max) * vung.Height;
                    g.DrawLine(pLuoi, vung.Left, y, vung.Right, y);
                    string s = RutGon(v);
                    SizeF sz = g.MeasureString(s, Font);
                    g.DrawString(s, Font, Brushes.DimGray, vung.Left - sz.Width - 4, y - sz.Height / 2);
                }
            }
            g.DrawLine(Pens.Gray, vung.Left, vung.Bottom, vung.Right, vung.Bottom);

            // Cột
            float oRong = vung.Width / nhan.Length;
            float cotRong = Math.Max(2, oRong * 0.7f);
            int buocNhan = Math.Max(1, (int)Math.Ceiling(nhan.Length / (vung.Width / 48f)));
            for (int i = 0; i < nhan.Length; i++)
            {
                float x0 = vung.Left + i * oRong + (oRong - cotRong) / 2;
                if (XepChong)
                {
                    float yDuoi = vung.Bottom;
                    foreach (DaySoLieu d in cacDay)
                    {
                        double v = i < d.GiaTri.Length ? d.GiaTri[i] : 0;
                        float h = (float)(v / max) * vung.Height;
                        using (SolidBrush b = new SolidBrush(d.Mau)) g.FillRectangle(b, x0, yDuoi - h, cotRong, h);
                        yDuoi -= h;
                    }
                }
                else
                {
                    float w = cotRong / cacDay.Count;
                    for (int k = 0; k < cacDay.Count; k++)
                    {
                        double v = i < cacDay[k].GiaTri.Length ? cacDay[k].GiaTri[i] : 0;
                        float h = (float)(v / max) * vung.Height;
                        using (SolidBrush b = new SolidBrush(cacDay[k].Mau)) g.FillRectangle(b, x0 + k * w, vung.Bottom - h, w - 1, h);
                        if (nhan.Length <= 8 && v > 0)
                        {
                            string s = RutGon(v) + DonVi;
                            SizeF sz = g.MeasureString(s, Font);
                            g.DrawString(s, Font, Brushes.Black, x0 + k * w + (w - sz.Width) / 2, vung.Bottom - h - sz.Height);
                        }
                    }
                }

                if (i % buocNhan == 0)
                {
                    SizeF sz = g.MeasureString(nhan[i], Font);
                    g.DrawString(nhan[i], Font, Brushes.DimGray, vung.Left + i * oRong + (oRong - sz.Width) / 2, vung.Bottom + 4);
                }
            }
        }

        // Làm tròn bước lưới về 1, 2, 5 × 10^n
        private static double BuocDep(double tho)
        {
            if (tho <= 0) return 1;
            double mu = Math.Pow(10, Math.Floor(Math.Log10(tho)));
            double r = tho / mu;
            return (r <= 1 ? 1 : r <= 2 ? 2 : r <= 5 ? 5 : 10) * mu;
        }
    }
}
