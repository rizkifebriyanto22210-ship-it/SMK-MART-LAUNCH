using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SMKmart
{
    public class CardBarang : UserControl
    {
        private Barang? _dataBarang;
        private bool _isHovered = false;

        private readonly Color BgNormal = Color.FromArgb(8, 12, 36);
        private readonly Color BgHover = Color.FromArgb(14, 22, 58);
        private readonly Color BorderNormal = Color.FromArgb(28, 42, 85);
        private readonly Color BorderHover = Color.FromArgb(0, 210, 235);
        private readonly Color BadgeBg = Color.FromArgb(16, 32, 68);
        private readonly Color BadgeText = Color.FromArgb(30, 200, 240);
        private readonly Color PriceGreen = Color.FromArgb(34, 197, 94);
        private readonly Color MutedText = Color.FromArgb(148, 163, 184);

        public event EventHandler<Barang>? CardClicked;

        public Barang? DataBarang
        {
            get => _dataBarang;
            set
            {
                _dataBarang = value;
                Invalidate();
            }
        }

        public CardBarang()
        {
            this.Size = new Size(270, 145);
            this.Cursor = Cursors.Hand;
            this.DoubleBuffered = true;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && _dataBarang != null)
            {
                CardClicked?.Invoke(this, _dataBarang);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_dataBarang == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = this.Parent?.BackColor ?? Color.FromArgb(0, 0, 64);
            g.Clear(parentBg);

            int radius = 14;
            Rectangle rectCard = new Rectangle(1, 1, this.Width - 3, this.Height - 3);

            using (GraphicsPath pathCard = GetRoundedPath(rectCard, radius))
            using (SolidBrush brushBg = new SolidBrush(_isHovered ? BgHover : BgNormal))
            using (Pen penBorder = new Pen(_isHovered ? BorderHover : BorderNormal, _isHovered ? 1.5f : 1f))
            {
                g.FillPath(brushBg, pathCard);
                g.DrawPath(penBorder, pathCard);
            }

            Rectangle rectBadge = new Rectangle(16, 16, 78, 24);
            using (GraphicsPath pathBadge = GetRoundedPath(rectBadge, 6))
            using (SolidBrush brushBadge = new SolidBrush(BadgeBg))
            using (SolidBrush brushBadgeText = new SolidBrush(BadgeText))
            using (Font fontBadge = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                g.FillPath(brushBadge, pathBadge);

                StringFormat sfCenter = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(_dataBarang.Kode, fontBadge, brushBadgeText, rectBadge, sfCenter);
            }

            Rectangle rectNama = new Rectangle(16, 46, this.Width - 32, 28);
            using (Font fontNama = new Font("Segoe UI", 11.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(
                    g,
                    _dataBarang.NamaBarang,
                    fontNama,
                    rectNama,
                    Color.White,
                    TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter
                );
            }

            using (Font fontLabel = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (Font fontHarga = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (SolidBrush brushLabel = new SolidBrush(MutedText))
            using (SolidBrush brushHarga = new SolidBrush(PriceGreen))
            {
                g.DrawString("Harga", fontLabel, brushLabel, 16, 86);

                string hargaFormatted = $"Rp{_dataBarang.Harga:N0}".Replace(",", ".");
                g.DrawString(hargaFormatted, fontHarga, brushHarga, 16, 104);
            }

            using (Font fontLabel = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (Font fontStok = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (SolidBrush brushLabel = new SolidBrush(MutedText))
            {
                StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far };
                int rightX = this.Width - 16;

                g.DrawString("Stok", fontLabel, brushLabel, rightX, 86, sfRight);
                g.DrawString($"{_dataBarang.Stok} unit", fontStok, brushLabel, rightX, 106, sfRight);
            }
        }

        private void InitializeComponent()
        {

        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}