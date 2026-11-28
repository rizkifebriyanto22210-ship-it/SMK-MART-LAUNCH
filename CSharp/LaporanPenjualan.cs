
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class LaporanPenjualan : Form
    {
        private readonly Color navy = Color.FromArgb(25, 38, 59);
        private readonly Color background = Color.FromArgb(245, 247, 250);
        private readonly Color yellow = Color.FromArgb(244, 179, 35);
        private readonly Color green = Color.FromArgb(52, 83, 66);
        private readonly Color muted = Color.FromArgb(120, 130, 145);

        private DataGridView tabel = null!;
        private Label totalPendapatanLabel = null!;
        private Label totalBarangLabel = null!;
        private Label totalTransaksiLabel = null!;
        private Label rataRataLabel = null!;
        private Panel grafikPanel = null!;

        public LaporanPenjualan()
        {
            InitializeComponent();

            Controls.Clear();

            BangunTampilan();

            Load += LaporanPenjualan_Load;
        }

        // =========================================
        // MEMBANGUN TAMPILAN
        // =========================================
        private void BangunTampilan()
        {
            Text = "Laporan Penjualan - SMK MART";
            BackColor = background;
            Dock = DockStyle.Fill;
            MinimumSize = new Size(850, 600);

            Panel utama = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(25)
            };

            Controls.Add(utama);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = background
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            utama.Controls.Add(layout);

            // HEADER
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label judul = new Label
            {
                Text = "Laporan Penjualan",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            Label deskripsi = new Label
            {
                Text = "Ringkasan dan riwayat transaksi penjualan",
                Font = new Font("Segoe UI", 9),
                ForeColor = muted,
                AutoSize = true,
                Location = new Point(3, 43)
            };

            header.Controls.Add(judul);
            header.Controls.Add(deskripsi);

            layout.Controls.Add(header, 0, 0);

            // KARTU STATISTIK
            TableLayoutPanel statistik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = background,
                Padding = new Padding(0, 5, 0, 5)
            };

            for (int i = 0; i < 4; i++)
            {
                statistik.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            totalPendapatanLabel = BuatKartu(
                statistik, 0, "TOTAL PENDAPATAN", "Rp0", green);

            totalBarangLabel = BuatKartu(
                statistik, 1, "BARANG TERJUAL", "0 Unit", yellow);

            totalTransaksiLabel = BuatKartu(
                statistik, 2, "TOTAL TRANSAKSI", "0", navy);

            rataRataLabel = BuatKartu(
                statistik, 3, "RATA-RATA TRANSAKSI", "Rp0", green);

            layout.Controls.Add(statistik, 0, 1);

            // GRAFIK
            Panel grafikCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15),
                Margin = new Padding(0, 10, 0, 10)
            };

            Label grafikJudul = new Label
            {
                Text = "Tren Penjualan",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = navy,
                Dock = DockStyle.Top,
                Height = 30
            };

            grafikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            grafikPanel.Paint += GrafikPanel_Paint;

            grafikCard.Controls.Add(grafikPanel);
            grafikCard.Controls.Add(grafikJudul);

            layout.Controls.Add(grafikCard, 0, 2);

            // RIWAYAT PENJUALAN
            Panel tabelCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15),
                Margin = new Padding(0, 5, 0, 0)
            };

            Label tabelJudul = new Label
            {
                Text = "Riwayat Penjualan",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = navy,
                Dock = DockStyle.Top,
                Height = 35
            };

            tabel = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9),
                GridColor = Color.FromArgb(235, 238, 242)
            };

            tabel.ColumnHeadersDefaultCellStyle.BackColor = navy;
            tabel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabel.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            tabel.ColumnHeadersHeight = 40;

            tabel.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 244, 210);
            tabel.DefaultCellStyle.SelectionForeColor = navy;
            tabel.DefaultCellStyle.Padding = new Padding(5);
            tabel.RowTemplate.Height = 35;

            tabel.Columns.Add("Tanggal", "TANGGAL");
            tabel.Columns.Add("Kode", "KODE");
            tabel.Columns.Add("Nama", "NAMA BARANG");
            tabel.Columns.Add("Jumlah", "JUMLAH");
            tabel.Columns.Add("Subtotal", "SUBTOTAL");

            tabel.Columns["Tanggal"]!.FillWeight = 110;
            tabel.Columns["Kode"]!.FillWeight = 80;
            tabel.Columns["Nama"]!.FillWeight = 160;
            tabel.Columns["Jumlah"]!.FillWeight = 70;
            tabel.Columns["Subtotal"]!.FillWeight = 110;

            tabel.Columns["Jumlah"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            tabel.Columns["Subtotal"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            tabelCard.Controls.Add(tabel);
            tabelCard.Controls.Add(tabelJudul);

            layout.Controls.Add(tabelCard, 0, 3);
        }

        // =========================================
        // MEMBUAT KARTU STATISTIK
        // =========================================
        private Label BuatKartu(
            TableLayoutPanel parent,
            int kolom,
            string judul,
            string nilai,
            Color warna)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(12)
            };

            Label labelJudul = new Label
            {
                Text = judul,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = muted,
                Dock = DockStyle.Top,
                Height = 25
            };

            Label labelNilai = new Label
            {
                Text = nilai,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = warna,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            card.Controls.Add(labelNilai);
            card.Controls.Add(labelJudul);

            parent.Controls.Add(card, kolom, 0);

            return labelNilai;
        }

        // =========================================
        // MEMUAT DATA PENJUALAN
        // =========================================
        private void LaporanPenjualan_Load(
            object sender, EventArgs e)
        {
            MuatDataPenjualan();
        }

        private void MuatDataPenjualan()
        {
            tabel.Rows.Clear();

            var daftar = DataStore.BacaRiwayat();

            int totalBarang = 0;
            decimal totalPendapatan = 0;

            foreach (var t in daftar)
            {
                tabel.Rows.Add(
                    t.Tanggal,
                    t.Kode,
                    t.NamaBarang,
                    t.Jumlah,
                    t.Subtotal.ToString("N0")
                );

                totalBarang += t.Jumlah;
                totalPendapatan += t.Subtotal;
            }

            int totalTransaksi = daftar.Count();

            decimal rataRata = totalTransaksi > 0
                ? totalPendapatan / totalTransaksi
                : 0;

            totalPendapatanLabel.Text =
                "Rp" + totalPendapatan.ToString("N0");

            totalBarangLabel.Text =
                totalBarang.ToString("N0") + " Unit";

            totalTransaksiLabel.Text =
                totalTransaksi.ToString("N0");

            rataRataLabel.Text =
                "Rp" + rataRata.ToString("N0");

            grafikPanel.Invalidate();
        }

        // =========================================
        // GRAFIK PENJUALAN
        // =========================================
        private void GrafikPanel_Paint(
            object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            var daftar = DataStore.BacaRiwayat();

            var dataGrafik = daftar
                .Select(t =>
                {
                    DateTime tanggal;

                    bool valid = DateTime.TryParse(
                        Convert.ToString(t.Tanggal),
                        out tanggal
                    );

                    return new
                    {
                        Valid = valid,
                        Tanggal = tanggal.Date,
                        Subtotal = t.Subtotal
                    };
                })
                .Where(t => t.Valid)
                .GroupBy(t => t.Tanggal)
                .OrderBy(t => t.Key)
                .TakeLast(7)
                .Select(grup => new
                {
                    Tanggal = grup.Key,
                    Pendapatan = grup.Sum(x => x.Subtotal)
                })
                .ToList();

            int kiri = 55;
            int kanan = grafikPanel.Width - 25;
            int atas = 20;
            int bawah = grafikPanel.Height - 35;

            if (kanan <= kiri || bawah <= atas)
                return;

            using Pen gridPen = new Pen(
                Color.FromArgb(230, 234, 239), 1);

            using Pen garis = new Pen(yellow, 3);

            using Brush titikBrush = new SolidBrush(navy);
            using Brush teksBrush = new SolidBrush(muted);

            for (int i = 0; i < 4; i++)
            {
                int y = atas + (bawah - atas) * i / 3;

                g.DrawLine(gridPen, kiri, y, kanan, y);
            }

            if (dataGrafik.Count == 0)
            {
                using Font font = new Font("Segoe UI", 10);

                g.DrawString(
                    "Belum ada data penjualan untuk ditampilkan",
                    font,
                    teksBrush,
                    kiri,
                    atas + 30
                );

                return;
            }

            decimal maksimum = dataGrafik.Max(x => x.Pendapatan);

            if (maksimum <= 0)
                maksimum = 1;

            PointF[] titik = new PointF[dataGrafik.Count];

            for (int i = 0; i < dataGrafik.Count; i++)
            {
                float x = dataGrafik.Count == 1
                    ? (kiri + kanan) / 2f
                    : kiri + (kanan - kiri) *
                      i / (float)(dataGrafik.Count - 1);

                float y = bawah -
                    (float)(dataGrafik[i].Pendapatan / maksimum) *
                    (bawah - atas - 10);

                titik[i] = new PointF(x, y);

                string tanggal = dataGrafik[i].Tanggal.ToString("dd/MM");

                g.DrawString(
                    tanggal,
                    new Font("Segoe UI", 8),
                    teksBrush,
                    x - 17,
                    bawah + 7
                );
            }

            if (titik.Length > 1)
                g.DrawLines(garis, titik);

            foreach (PointF p in titik)
            {
                g.FillEllipse(
                    titikBrush,
                    p.X - 4,
                    p.Y - 4,
                    8,
                    8
                );
            }
        }

        // =========================================
        // KEMBALI KE ADMIN
        // =========================================
        private void button1_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            admin.Show();

            Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void LaporanPenjualan_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
