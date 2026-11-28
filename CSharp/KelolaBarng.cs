
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class KelolaBarng : Form
    {
        private readonly Color navy = Color.FromArgb(28, 43, 65);
        private readonly Color background = Color.FromArgb(244, 246, 249);
        private readonly Color yellow = Color.FromArgb(245, 178, 35);
        private readonly Color green = Color.FromArgb(39, 145, 104);
        private readonly Color muted = Color.FromArgb(115, 125, 140);

        private TextBox txtCari = new TextBox();

        private Label lblTotal = new Label();
        private Label lblAktif = new Label();
        private Label lblMenipis = new Label();
        private Label lblHabis = new Label();

        private Panel cardTotal = new Panel();
        private Panel cardAktif = new Panel();
        private Panel cardMenipis = new Panel();
        private Panel cardHabis = new Panel();

        private bool layoutSiap = false;

        public KelolaBarng()
        {
            InitializeComponent();
            FormClosed += KelolaBarang_FormClosed;
        }

        private void KelolaBarng_Load(object sender, EventArgs e)
        {
            DataStore.Load();

            BangunTampilan();

            button2.Text = "NONAKTIFKAN BARANG";
            button3.Text = "EDIT BARANG";
            button4.Text = "TAMBAH BARANG";
            button5.Text = "RIWAYAT HARGA";
            button6.Text = "AKTIFKAN BARANG";
            button1.Text = "KEMBALI";

            AddDateColumns();

            button2.Click += DeleteProduct;
            button3.Click += EditProduct;
            button4.Click += AddProduct;
            button5.Click += ShowPriceHistory;
            button6.Click += ActivateProduct;

            txtCari.TextChanged += (s, ev) => RefreshGrid();

            layoutSiap = true;
            AturLayout();

            RefreshGrid();
        }

        // ==========================================
        // MEMBANGUN TAMPILAN
        // ==========================================

        private void BangunTampilan()
        {
            BackColor = background;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);

            // SIDEBAR
            panel1.Dock = DockStyle.Left;
            panel1.Width = 225;
            panel1.BackColor = navy;

            pictureBox4.Size = new Size(190, 190);
            pictureBox4.Location = new Point(17, 20);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;

            button1.Parent = panel1;
            button1.Location = new Point(15, 0);
            button1.Size = new Size(195, 45);
            button1.BackColor = yellow;
            button1.ForeColor = navy;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            panel1.Controls.Add(button1);

            // HEADER
            panel2.Parent = this;
            panel2.BackColor = Color.White;
            panel2.Location = new Point(225, 0);
            panel2.Height = 90;
            panel2.Controls.Clear();

            label1.Text = "Kelola Barang";
            label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            label1.ForeColor = navy;
            label1.BackColor = Color.White;
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(30, 0);
            label1.Dock = DockStyle.Fill;

            panel2.Controls.Add(label1);

            // KARTU STATISTIK
            BuatCard(cardTotal, "TOTAL BARANG", lblTotal, navy);
            BuatCard(cardAktif, "BARANG AKTIF", lblAktif, green);
            BuatCard(cardMenipis, "STOK MENIPIS", lblMenipis, yellow);
            BuatCard(cardHabis, "STOK HABIS", lblHabis, Color.FromArgb(205, 75, 75));

            Controls.Add(cardTotal);
            Controls.Add(cardAktif);
            Controls.Add(cardMenipis);
            Controls.Add(cardHabis);

            // PENCARIAN
            Label lblCari = new Label
            {
                Text = "Cari barang",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = navy,
                AutoSize = true
            };

            txtCari.Font = new Font("Segoe UI", 11);
            txtCari.BorderStyle = BorderStyle.FixedSingle;
            txtCari.PlaceholderText = "Cari kode atau nama barang...";

            Controls.Add(lblCari);
            Controls.Add(txtCari);

            // TABEL
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(230, 233, 238);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);
            dataGridView1.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 70);
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 247);
            dataGridView1.DefaultCellStyle.SelectionForeColor = navy;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // PANEL AKSI
            pictureBox1.BackColor = Color.White;
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            pictureBox1.Controls.Clear();

            AturTombolAksi(button4, yellow, navy);
            AturTombolAksi(button3, Color.FromArgb(225, 235, 247), navy);
            AturTombolAksi(button6, Color.FromArgb(220, 241, 230), green);
            AturTombolAksi(button2, Color.FromArgb(250, 228, 228),
                Color.FromArgb(180, 55, 55));
            AturTombolAksi(button5, navy, Color.White);

            pictureBox1.Controls.Add(button4);
            pictureBox1.Controls.Add(button3);
            pictureBox1.Controls.Add(button6);
            pictureBox1.Controls.Add(button2);
            pictureBox1.Controls.Add(button5);

            Controls.Add(pictureBox1);

            // POSISI ULANG KONTROL
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);

            Resize += (s, e) =>
            {
                if (layoutSiap)
                    AturLayout();
            };
        }

        private void BuatCard(
            Panel panel,
            string judul,
            Label nilai,
            Color warna)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;

            Label lblJudul = new Label
            {
                Text = judul,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = muted,
                Location = new Point(18, 15),
                AutoSize = true
            };

            nilai.Text = "0";
            nilai.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            nilai.ForeColor = warna;
            nilai.Location = new Point(16, 42);
            nilai.AutoSize = true;

            panel.Controls.Add(lblJudul);
            panel.Controls.Add(nilai);
        }

        private void AturTombolAksi(
            Button tombol,
            Color warna,
            Color teks)
        {
            tombol.Parent = pictureBox1;
            tombol.BackColor = warna;
            tombol.ForeColor = teks;
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;
            tombol.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            tombol.TextAlign = ContentAlignment.MiddleCenter;
            tombol.Size = new Size(210, 42);
        }

        private void AturLayout()
        {
            int kiri = 255;
            int lebar = ClientSize.Width - kiri - 25;

            if (lebar < 650)
                return;

            panel2.Location = new Point(225, 0);
            panel2.Size = new Size(ClientSize.Width - 225, 90);

            int jarak = 15;
            int lebarCard = (lebar - (jarak * 3)) / 4;

            cardTotal.SetBounds(kiri, 115, lebarCard, 105);
            cardAktif.SetBounds(kiri + lebarCard + jarak,
                115, lebarCard, 105);
            cardMenipis.SetBounds(kiri + (lebarCard + jarak) * 2,
                115, lebarCard, 105);
            cardHabis.SetBounds(kiri + (lebarCard + jarak) * 3,
                115, lebarCard, 105);

            Control lblCari = Controls
                .OfType<Label>()
                .FirstOrDefault(x => x.Text == "Cari barang");

            if (lblCari != null)
                lblCari.Location = new Point(kiri, 240);

            txtCari.SetBounds(kiri, 265, lebar, 38);

            int lebarAksi = 245;
            int lebarTabel = lebar - lebarAksi - 15;

            dataGridView1.SetBounds(
                kiri,
                320,
                lebarTabel,
                ClientSize.Height - 345
            );

            pictureBox1.SetBounds(
                kiri + lebarTabel + 15,
                320,
                lebarAksi,
                300
            );

            int posisi = 15;

            foreach (Button tombol in pictureBox1.Controls.OfType<Button>())
            {
                tombol.SetBounds(15, posisi, lebarAksi - 30, 43);
                posisi += 54;
            }

            button1.Location = new Point(
                15,
                panel1.Height - 60
            );
        }

        // ==========================================
        // KOLOM DAN DATA BARANG
        // ==========================================

        private void AddDateColumns()
        {
            AddColumn("TanggalDibuat", "Tanggal Dibuat");
            AddColumn("TanggalDiedit", "Tanggal Diedit");
            AddColumn("TanggalDihapus", "Tanggal Dinonaktifkan");
        }

        private void AddColumn(string name, string header)
        {
            if (!dataGridView1.Columns.Contains(name))
                dataGridView1.Columns.Add(name, header);
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();

            string pencarian = txtCari.Text.Trim().ToLowerInvariant();

            var daftar = DataStore.Barang
                .Where(b =>
                    string.IsNullOrEmpty(pencarian) ||
                    b.Kode.ToLowerInvariant().Contains(pencarian) ||
                    b.NamaBarang.ToLowerInvariant().Contains(pencarian))
                .ToList();

            foreach (var b in daftar)
            {
                string status = b.IsDihapus ? "Tidak Aktif" : "Aktif";

                dataGridView1.Rows.Add(
                    b.Kode,
                    b.NamaBarang,
                    b.Harga.ToString("N0"),
                    b.Stok,
                    b.MinStok,
                    status,
                    Format(b.TanggalDibuat),
                    Format(b.TanggalDiedit),
                    Format(b.TanggalDihapus)
                );
            }

            // STATISTIK
            lblTotal.Text = DataStore.Barang.Count.ToString("N0");

            lblAktif.Text = DataStore.Barang
                .Count(b => !b.IsDihapus).ToString("N0");

            lblMenipis.Text = DataStore.Barang
                .Count(b => !b.IsDihapus &&
                            b.Stok > 0 &&
                            b.Stok <= b.MinStok)
                .ToString("N0");

            lblHabis.Text = DataStore.Barang
                .Count(b => !b.IsDihapus && b.Stok <= 0)
                .ToString("N0");
        }

        // ==========================================
        // TAMBAH BARANG
        // ==========================================

        private void AddProduct(object? sender, EventArgs e)
        {
            var v = InputDialog.Product();
            if (v == null) return;

            var x = v.Value;

            var b = new Barang
            {
                Kode = DataStore.NextProductCode(),
                NamaBarang = x.Nama,
                Harga = x.Harga,
                Stok = x.Stok,
                MinStok = x.MinStok,
                TanggalDibuat = DateTime.Now
            };

            DataStore.Barang.Add(b);
            DataStore.SaveBarang();

            DataStore.Log(
                "Menambahkan barang " + b.Kode +
                " - " + b.NamaBarang
            );

            RefreshGrid();
        }

        // ==========================================
        // EDIT BARANG
        // ==========================================

        private void EditProduct(object? sender, EventArgs e)
        {
            var b = Selected();
            if (b == null) return;

            var v = InputDialog.Product(b);
            if (v == null) return;

            var x = v.Value;
            decimal hargaLama = b.Harga;

            b.NamaBarang = x.Nama;
            b.Harga = x.Harga;
            b.Stok = x.Stok;
            b.MinStok = x.MinStok;
            b.TanggalDiedit = DateTime.Now;

            DataStore.SaveBarang();

            if (hargaLama != b.Harga)
            {
                DataStore.TambahRiwayatHarga(
                    b,
                    "Harga Jual",
                    hargaLama,
                    b.Harga
                );
            }

            DataStore.Log(
                "Mengedit barang " + b.Kode +
                " - " + b.NamaBarang
            );

            RefreshGrid();
        }

        // ==========================================
        // NONAKTIFKAN BARANG
        // ==========================================

        private void DeleteProduct(object? sender, EventArgs e)
        {
            var b = Selected();
            if (b == null) return;

            var konfirmasi = MessageBox.Show(
                "Nonaktifkan barang " + b.NamaBarang + "?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi != DialogResult.Yes)
                return;

            b.IsDihapus = true;
            b.TanggalDihapus = DateTime.Now;

            DataStore.SaveBarang();

            DataStore.Log(
                "Menonaktifkan barang " + b.Kode +
                " - " + b.NamaBarang
            );

            RefreshGrid();
        }

        // ==========================================
        // AKTIFKAN BARANG
        // ==========================================

        private void ActivateProduct(object? sender, EventArgs e)
        {
            var b = Selected();
            if (b == null) return;

            var konfirmasi = MessageBox.Show(
                "Aktifkan kembali barang " + b.NamaBarang + "?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi != DialogResult.Yes)
                return;

            b.IsDihapus = false;
            b.TanggalDihapus = null;
            b.TanggalDiedit = DateTime.Now;

            DataStore.SaveBarang();

            DataStore.Log(
                "Mengaktifkan barang " + b.Kode +
                " - " + b.NamaBarang
            );

            RefreshGrid();
        }

        // ==========================================
        // RIWAYAT HARGA
        // ==========================================

        private void ShowPriceHistory(object? sender, EventArgs e)
        {
            InputDialog.ShowTable(
                "Riwayat Perubahan Harga",
                new[]
                {
                    "Tanggal",
                    "Kode",
                    "Nama Barang",
                    "Jenis",
                    "Harga Lama",
                    "Harga Baru",
                    "Oleh"
                },
                DataStore.BacaRiwayatHarga()
            );
        }

        // ==========================================
        // FUNGSI PENDUKUNG
        // ==========================================

        private Barang? Selected()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            string? kode = dataGridView1.CurrentRow
                .Cells[0].Value?.ToString();

            if (string.IsNullOrEmpty(kode))
                return null;

            return DataStore.Barang
                .FirstOrDefault(x => x.Kode == kode);
        }

        private static string Format(DateTime? value)
        {
            return value?.ToString(
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture
            ) ?? "-";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Admin().Show();
            Hide();
        }

        private void KelolaBarang_FormClosed(
            object? sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}
