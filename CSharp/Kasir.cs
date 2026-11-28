
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class Kasir : Form
    {
        private readonly Dictionary<string, int> keranjang =
            new(StringComparer.OrdinalIgnoreCase);

        private FlowLayoutPanel daftarBarangPanel;
        private Label ringkasanKeranjang;

        private readonly Color navy = Color.FromArgb(15, 23, 42);
        private readonly Color navySecondary = Color.FromArgb(29, 48, 77);
        private readonly Color background = Color.FromArgb(243, 245, 249);
        private readonly Color yellow = Color.FromArgb(250, 204, 21);
        private readonly Color white = Color.White;
        private readonly Color textDark = Color.FromArgb(30, 41, 59);
        private readonly Color textMuted = Color.FromArgb(100, 116, 139);

        public Kasir()
        {
            InitializeComponent();

            BangunTampilan();
        }

        // =========================================
        // MEMBUAT TAMPILAN KASIR
        // =========================================

        private void BangunTampilan()
        {
            Controls.Clear();

            Text = "SMK MART - Kasir";
            BackColor = background;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(950, 600);
            Font = new Font("Segoe UI", 9F);

            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            // HEADER
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = navy,
                Padding = new Padding(24, 10, 24, 10)
            };

            Label judul = new Label
            {
                Text = "SMK MART",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = yellow,
                Dock = DockStyle.Left,
                Width = 240,
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel menuHeader = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 380,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = navy
            };

            button8.Text = "LIHAT BARANG";
            button8.BackColor = navySecondary;
            button8.ForeColor = white;
            button8.Size = new Size(155, 42);

            button7.Text = "RIWAYAT TRANSAKSI";
            button7.BackColor = navySecondary;
            button7.ForeColor = white;
            button7.Size = new Size(190, 42);

            button7.FlatStyle = FlatStyle.Flat;
            button8.FlatStyle = FlatStyle.Flat;
            button7.FlatAppearance.BorderSize = 0;
            button8.FlatAppearance.BorderSize = 0;

            menuHeader.Controls.Add(button8);
            menuHeader.Controls.Add(button7);

            header.Controls.Add(menuHeader);
            header.Controls.Add(judul);

            // AREA UTAMA
            TableLayoutPanel areaUtama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(18),
                BackColor = background
            };

            areaUtama.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 58F));

            areaUtama.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 42F));

            // =====================================
            // PANEL DAFTAR BARANG
            // =====================================

            Panel panelBarang = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = white,
                Padding = new Padding(18),
                Margin = new Padding(0, 0, 10, 0)
            };

            TableLayoutPanel layoutBarang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = white
            };

            layoutBarang.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

            layoutBarang.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52));

            layoutBarang.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Label judulBarang = new Label
            {
                Text = "DAFTAR BARANG",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = textDark,
                Dock = DockStyle.Fill
            };

            textBox1.Dock = DockStyle.Fill;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            daftarBarangPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = background,
                Padding = new Padding(8),
                WrapContents = true
            };

            layoutBarang.Controls.Add(judulBarang, 0, 0);
            layoutBarang.Controls.Add(textBox1, 0, 1);
            layoutBarang.Controls.Add(daftarBarangPanel, 0, 2);

            panelBarang.Controls.Add(layoutBarang);

            // =====================================
            // PANEL TRANSAKSI
            // =====================================

            Panel panelTransaksi = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = white,
                Padding = new Padding(16),
                Margin = new Padding(10, 0, 0, 0)
            };

            TableLayoutPanel layoutTransaksi = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                BackColor = white
            };

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 43));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            layoutTransaksi.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            // HEADER KERANJANG
            Panel headerKeranjang = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = white
            };

            Label judulKeranjang = new Label
            {
                Text = "KERANJANG BELANJA",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = textDark,
                Dock = DockStyle.Left,
                Width = 230
            };

            ringkasanKeranjang = new Label
            {
                Text = "0 jenis (0 unit)",
                Font = new Font("Segoe UI", 9F),
                ForeColor = textMuted,
                Dock = DockStyle.Right,
                Width = 150,
                TextAlign = ContentAlignment.MiddleRight
            };

            headerKeranjang.Controls.Add(ringkasanKeranjang);
            headerKeranjang.Controls.Add(judulKeranjang);

            // DAFTAR KERANJANG
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.WrapContents = false;
            flowLayoutPanel2.BackColor = background;
            flowLayoutPanel2.Padding = new Padding(5);

            // TOTAL BELANJA
            Panel panelTotal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = navy,
                Padding = new Padding(12)
            };

            label4.Text = "TOTAL BELANJA";
            label4.ForeColor = white;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Dock = DockStyle.Left;
            label4.Width = 180;

            label5.Text = "Rp0";
            label5.ForeColor = yellow;
            label5.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            label5.Dock = DockStyle.Right;
            label5.Width = 200;
            label5.TextAlign = ContentAlignment.MiddleRight;

            panelTotal.Controls.Add(label5);
            panelTotal.Controls.Add(label4);

            // PEMBAYARAN
            textBox2.Dock = DockStyle.Fill;
            textBox2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBox2.BorderStyle = BorderStyle.FixedSingle;

            // NOMINAL CEPAT
            FlowLayoutPanel nominalPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = white,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight
            };

            Button[] tombolNominal =
            {
                button1, button2, button3, button4
            };

            string[] nominal =
            {
                "100.000", "50.000", "20.000", "10.000"
            };

            foreach (Button tombol in tombolNominal)
            {
                tombol.Size = new Size(105, 36);
                tombol.BackColor = navySecondary;
                tombol.ForeColor = white;
                tombol.FlatStyle = FlatStyle.Flat;
                tombol.FlatAppearance.BorderSize = 0;
                nominalPanel.Controls.Add(tombol);
            }

            for (int i = 0; i < tombolNominal.Length; i++)
            {
                tombolNominal[i].Text = nominal[i];
            }

            // KEMBALIAN
            label6.Text = "KEMBALIAN : Rp0";
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = textDark;
            label6.Dock = DockStyle.Fill;

            // TOMBOL AKSI
            FlowLayoutPanel aksiPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = white
            };

            button5.Text = "BATAL";
            button5.Size = new Size(115, 43);
            button5.BackColor = Color.FromArgb(220, 53, 69);
            button5.ForeColor = white;

            button6.Text = "SELESAIKAN PEMBAYARAN";
            button6.Size = new Size(310, 43);
            button6.BackColor = yellow;
            button6.ForeColor = navy;

            button5.FlatStyle = FlatStyle.Flat;
            button6.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.BorderSize = 0;

            aksiPanel.Controls.Add(button5);
            aksiPanel.Controls.Add(button6);

            layoutTransaksi.Controls.Add(headerKeranjang, 0, 0);
            layoutTransaksi.Controls.Add(flowLayoutPanel2, 0, 1);
            layoutTransaksi.Controls.Add(panelTotal, 0, 2);
            layoutTransaksi.Controls.Add(textBox2, 0, 3);
            layoutTransaksi.Controls.Add(nominalPanel, 0, 4);
            layoutTransaksi.Controls.Add(label6, 0, 5);
            layoutTransaksi.Controls.Add(aksiPanel, 0, 6);

            panelTransaksi.Controls.Add(layoutTransaksi);

            areaUtama.Controls.Add(panelBarang, 0, 0);
            areaUtama.Controls.Add(panelTransaksi, 1, 0);

            root.Controls.Add(areaUtama);
            root.Controls.Add(header);

            Controls.Add(root);
        }

        // =========================================
        // LOAD FORM
        // =========================================

        private void Kasir_Load(object sender, EventArgs e)
        {
            DataStore.Load();

            textBox1.TextChanged += (_, _) =>
                TampilkanBarang(textBox1.Text);

            textBox2.TextChanged += (_, _) =>
                HitungKembalian();

            button1.Click += (_, _) => SetPembayaran(100000);
            button2.Click += (_, _) => SetPembayaran(50000);
            button3.Click += (_, _) => SetPembayaran(20000);
            button4.Click += (_, _) => SetPembayaran(10000);

            button5.Click += (_, _) => KosongkanKeranjang();
            button6.Click += (_, _) => SelesaikanPembayaran();

            TampilkanBarang();
            RefreshCart();
        }

        // =========================================
        // MENAMPILKAN BARANG
        // =========================================

        private void TampilkanBarang(string kataKunci = "")
        {
            daftarBarangPanel.SuspendLayout();
            daftarBarangPanel.Controls.Clear();

            string cari = kataKunci.Trim();

            var daftar = DataStore.Barang.Where(x =>
                !x.IsDihapus &&
                (cari.Length == 0 ||
                 x.Kode.Contains(cari, StringComparison.OrdinalIgnoreCase) ||
                 x.NamaBarang.Contains(cari, StringComparison.OrdinalIgnoreCase)));

            foreach (var barang in daftar)
            {
                Panel kartu = new Panel
                {
                    Size = new Size(230, 125),
                    BackColor = white,
                    Margin = new Padding(7),
                    Padding = new Padding(10)
                };

                Label nama = new Label
                {
                    Text = barang.NamaBarang,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = textDark,
                    Location = new Point(10, 8),
                    Size = new Size(205, 25),
                    AutoEllipsis = true
                };

                Label kode = new Label
                {
                    Text = barang.Kode,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = textMuted,
                    Location = new Point(10, 35),
                    Size = new Size(205, 20)
                };

                Label harga = new Label
                {
                    Text = "Rp" + barang.Harga.ToString("N0"),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = navySecondary,
                    Location = new Point(10, 58),
                    Size = new Size(205, 23)
                };

                Label stok = new Label
                {
                    Text = "Stok: " + barang.Stok,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = textMuted,
                    Location = new Point(10, 82),
                    Size = new Size(75, 22)
                };

                Button tambah = new Button
                {
                    Text = "TAMBAH",
                    Location = new Point(105, 80),
                    Size = new Size(110, 32),
                    BackColor = yellow,
                    ForeColor = navy,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                tambah.FlatAppearance.BorderSize = 0;

                tambah.Click += (_, _) =>
                    TambahKeKeranjang(barang);

                kartu.Controls.Add(nama);
                kartu.Controls.Add(kode);
                kartu.Controls.Add(harga);
                kartu.Controls.Add(stok);
                kartu.Controls.Add(tambah);

                daftarBarangPanel.Controls.Add(kartu);
            }

            daftarBarangPanel.ResumeLayout();
        }

        // =========================================
        // TAMBAH BARANG KE KERANJANG
        // =========================================

        private void TambahKeKeranjang(Barang barang)
        {
            if (barang.IsDihapus || barang.Stok <= 0)
            {
                MessageBox.Show(
                    "Barang tidak tersedia atau stok habis.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int jumlah = keranjang.TryGetValue(barang.Kode, out int lama)
                ? lama
                : 0;

            if (jumlah >= barang.Stok)
            {
                MessageBox.Show(
                    "Stok barang tidak mencukupi.",
                    "Stok Habis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            keranjang[barang.Kode] = jumlah + 1;

            RefreshCart();
        }

        // =========================================
        // REFRESH KERANJANG
        // =========================================

        private void RefreshCart()
        {
            flowLayoutPanel2.SuspendLayout();
            flowLayoutPanel2.Controls.Clear();

            int jumlahItem = 0;
            decimal total = 0;

            foreach (var item in keranjang.ToList())
            {
                var barang = DataStore.Barang.FirstOrDefault(x =>
                    x.Kode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)
                    && !x.IsDihapus);

                if (barang == null)
                {
                    keranjang.Remove(item.Key);
                    continue;
                }

                decimal subtotal = barang.Harga * item.Value;

                total += subtotal;
                jumlahItem += item.Value;

                Panel kartu = new Panel
                {
                    Width = Math.Max(250, flowLayoutPanel2.ClientSize.Width - 35),
                    Height = 95,
                    BackColor = white,
                    Margin = new Padding(4),
                    Padding = new Padding(8)
                };

                Label nama = new Label
                {
                    Text = barang.NamaBarang,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = textDark,
                    Location = new Point(10, 5),
                    Size = new Size(190, 22),
                    AutoEllipsis = true
                };

                Label rincian = new Label
                {
                    Text = $"{item.Value} x Rp{barang.Harga:N0}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = textMuted,
                    Location = new Point(10, 30),
                    Size = new Size(190, 20)
                };

                Label subtotalLabel = new Label
                {
                    Text = "Rp" + subtotal.ToString("N0"),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = navySecondary,
                    Location = new Point(10, 55),
                    Size = new Size(140, 22)
                };

                Button kurang = new Button
                {
                    Text = "−",
                    Size = new Size(30, 28),
                    Location = new Point(kartu.Width - 115, 55),
                    BackColor = navySecondary,
                    ForeColor = white,
                    FlatStyle = FlatStyle.Flat
                };

                Button tambah = new Button
                {
                    Text = "+",
                    Size = new Size(30, 28),
                    Location = new Point(kartu.Width - 51, 55),
                    BackColor = yellow,
                    ForeColor = navy,
                    FlatStyle = FlatStyle.Flat
                };

                Label qty = new Label
                {
                    Text = item.Value.ToString(),
                    Size = new Size(30, 28),
                    Location = new Point(kartu.Width - 83, 55),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };

                Button hapus = new Button
                {
                    Text = "HAPUS",
                    Size = new Size(70, 25),
                    Location = new Point(kartu.Width - 85, 7),
                    BackColor = Color.FromArgb(220, 53, 69),
                    ForeColor = white,
                    FlatStyle = FlatStyle.Flat
                };

                string kodeBarang = barang.Kode;

                kurang.Click += (_, _) => UbahJumlah(kodeBarang, -1);
                tambah.Click += (_, _) => UbahJumlah(kodeBarang, 1);

                hapus.Click += (_, _) =>
                {
                    keranjang.Remove(kodeBarang);
                    RefreshCart();
                };

                kartu.Controls.Add(nama);
                kartu.Controls.Add(rincian);
                kartu.Controls.Add(subtotalLabel);
                kartu.Controls.Add(kurang);
                kartu.Controls.Add(qty);
                kartu.Controls.Add(tambah);
                kartu.Controls.Add(hapus);

                flowLayoutPanel2.Controls.Add(kartu);
            }

            ringkasanKeranjang.Text =
                $"{keranjang.Count} jenis ({jumlahItem} unit)";

            if (keranjang.Count == 0)
            {
                flowLayoutPanel2.Controls.Add(new Label
                {
                    Text = "Keranjang masih kosong.\nPilih barang untuk memulai transaksi.",
                    ForeColor = textMuted,
                    Font = new Font("Segoe UI", 9F),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = Math.Max(250, flowLayoutPanel2.ClientSize.Width - 35),
                    Height = 100
                });
            }

            label5.Text =
                "Rp" + total.ToString("N0");

            flowLayoutPanel2.ResumeLayout();

            HitungKembalian();
        }

        // =========================================
        // UBAH JUMLAH BARANG
        // =========================================

        private void UbahJumlah(string kode, int perubahan)
        {
            var barang = DataStore.Barang.FirstOrDefault(x =>
                x.Kode.Equals(kode, StringComparison.OrdinalIgnoreCase)
                && !x.IsDihapus);

            if (barang == null) return;

            int jumlah = (keranjang.TryGetValue(kode, out int nilai)
                ? nilai
                : 0) + perubahan;

            if (jumlah <= 0)
            {
                keranjang.Remove(kode);
            }
            else if (jumlah <= barang.Stok)
            {
                keranjang[kode] = jumlah;
            }
            else
            {
                MessageBox.Show(
                    "Jumlah melebihi stok yang tersedia.",
                    "Stok Tidak Cukup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            RefreshCart();
        }

        // =========================================
        // TOTAL BELANJA
        // =========================================

        private decimal TotalBelanja()
        {
            return keranjang.Sum(item =>
            {
                var barang = DataStore.Barang.FirstOrDefault(x =>
                    x.Kode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)
                    && !x.IsDihapus);

                return (barang?.Harga ?? 0) * item.Value;
            });
        }

        // =========================================
        // PEMBAYARAN
        // =========================================

        private void SetPembayaran(decimal nilai)
        {
            textBox2.Text = nilai.ToString("0", CultureInfo.InvariantCulture);
            HitungKembalian();
        }

        private static decimal BacaNominal(string teks)
        {
            string nilai = (teks ?? string.Empty)
                .Trim()
                .Replace("Rp", "", StringComparison.OrdinalIgnoreCase)
                .Replace(" ", "");

            nilai = nilai.Replace(".", "").Replace(",", "");

            return decimal.TryParse(
                nilai,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal hasil)
                ? hasil
                : 0;
        }

        private void HitungKembalian()
        {
            decimal pembayaran = BacaNominal(textBox2.Text);
            decimal total = TotalBelanja();
            decimal selisih = pembayaran - total;

            if (selisih < 0)
            {
                label6.Text =
                    "KURANG : Rp" +
                    Math.Abs(selisih).ToString("N0");
            }
            else
            {
                label6.Text =
                    "KEMBALIAN : Rp" +
                    selisih.ToString("N0");
            }

            button6.Enabled =
                keranjang.Count > 0 &&
                total > 0 &&
                pembayaran >= total;
        }

        // =========================================
        // KOSONGKAN KERANJANG
        // =========================================

        private void KosongkanKeranjang()
        {
            if (keranjang.Count == 0) return;

            DialogResult hasil = MessageBox.Show(
                "Yakin ingin membatalkan transaksi ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes) return;

            keranjang.Clear();
            textBox2.Clear();

            RefreshCart();
        }

        // =========================================
        // SELESAIKAN PEMBAYARAN
        // =========================================

        private void SelesaikanPembayaran()
        {
            decimal total = TotalBelanja();
            decimal pembayaran = BacaNominal(textBox2.Text);

            if (keranjang.Count == 0 || pembayaran < total || total <= 0)
            {
                MessageBox.Show(
                    "Masukkan uang pembayaran yang cukup.",
                    "Pembayaran",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            foreach (var item in keranjang)
            {
                var barang = DataStore.Barang.FirstOrDefault(x =>
                    x.Kode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)
                    && !x.IsDihapus);

                if (barang == null || barang.Stok < item.Value)
                {
                    MessageBox.Show(
                        "Stok barang tidak mencukupi. Periksa kembali keranjang.",
                        "Transaksi Dibatalkan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    TampilkanBarang(textBox1.Text);
                    RefreshCart();
                    return;
                }
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Total belanja: Rp" + total.ToString("N0") +
                "\nPembayaran: Rp" + pembayaran.ToString("N0") +
                "\n\nLanjutkan pembayaran?",
                "Konfirmasi Pembayaran",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            foreach (var item in keranjang.ToList())
            {
                var barang = DataStore.Barang.First(x =>
                    x.Kode.Equals(item.Key, StringComparison.OrdinalIgnoreCase)
                    && !x.IsDihapus);

                barang.Stok -= item.Value;

                DataStore.TambahTransaksi(
                    DateTime.Now,
                    barang,
                    item.Value,
                    total);

                DataStore.Log(
                    $"Menjual {barang.NamaBarang} sebanyak {item.Value}");
            }

            DataStore.SaveBarang();

            decimal kembalian = pembayaran - total;

            MessageBox.Show(
                "Pembayaran berhasil!\n\n" +
                "Total: Rp" + total.ToString("N0") +
                "\nBayar: Rp" + pembayaran.ToString("N0") +
                "\nKembalian: Rp" + kembalian.ToString("N0"),
                "Transaksi Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            keranjang.Clear();
            textBox2.Clear();

            TampilkanBarang(textBox1.Text);
            RefreshCart();
        }

        // =========================================
        // NAVIGASI
        // =========================================

        private void button7_Click(object sender, EventArgs e)
        {
            RiwayatTransaksi riwayatTransaksi = new RiwayatTransaksi();
            riwayatTransaksi.Show();
            Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            LihatBarang lihatBarang = new LihatBarang();
            lihatBarang.Show();
            Hide();
        }

        // =========================================
        // EVENT DESIGNER LAMA
        // =========================================

        private void Kasir_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label7_Click(object sender, EventArgs e) { }

        private void panel3_Paint(object sender, PaintEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void panel15_Paint(object sender, PaintEventArgs e) { }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }

        private void panel26_Paint(object sender, PaintEventArgs e) { }

        private void panel19_Paint(object sender, PaintEventArgs e) { }

        private void button2_Click(object sender, EventArgs e) { }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e) { }
    }
}
