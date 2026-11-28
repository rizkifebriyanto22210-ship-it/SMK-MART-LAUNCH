
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class LihatBarang : Form
    {
        private readonly Color navy = Color.FromArgb(28, 43, 65);
        private readonly Color background = Color.FromArgb(244, 246, 249);
        private readonly Color yellow = Color.FromArgb(245, 178, 35);
        private readonly Color green = Color.FromArgb(52, 83, 66);
        private readonly Color muted = Color.FromArgb(115, 125, 140);

        private Label lblTotalBarang;
        private Label lblStokMenipis;
        private Label lblStokHabis;
        private TextBox txtCari;

        public LihatBarang()
        {
            InitializeComponent();

            Load += LihatBarang_Load;
            FormClosed += (_, _) => Application.Exit();
        }

        // ==========================================
        // LOAD FORM
        // ==========================================

        private void LihatBarang_Load(object? sender, EventArgs e)
        {
            BangunTampilan();

            DataStore.Load();

            TampilkanBarang();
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
            panel1.Width = 245;
            panel1.BackColor = navy;

            pictureBox4.Location = new Point(20, 25);
            pictureBox4.Size = new Size(205, 170);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;

            // TOMBOL KEMBALI
            button1.Text = "KEMBALI";
            button1.Location = new Point(15, 0);
            button1.Size = new Size(215, 45);
            button1.Anchor = AnchorStyles.Bottom |
                             AnchorStyles.Left |
                             AnchorStyles.Right;
            button1.BackColor = yellow;
            button1.ForeColor = navy;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button1.TextAlign = ContentAlignment.MiddleCenter;

            // HEADER
            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White
            };

            Label lblJudul = new Label
            {
                Text = "Daftar Barang",
                Dock = DockStyle.Fill,
                ForeColor = navy,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(30, 0, 0, 0)
            };

            panelHeader.Controls.Add(lblJudul);

            // PANEL KONTEN
            Panel panelKonten = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(25)
            };

            // PANEL RINGKASAN
            FlowLayoutPanel panelRingkasan = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = background,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Panel cardTotal = BuatCard(
                "TOTAL BARANG",
                out lblTotalBarang,
                navy
            );

            Panel cardMenipis = BuatCard(
                "STOK MENIPIS",
                out lblStokMenipis,
                yellow
            );

            Panel cardHabis = BuatCard(
                "STOK HABIS",
                out lblStokHabis,
                Color.FromArgb(192, 57, 43)
            );

            panelRingkasan.Controls.Add(cardTotal);
            panelRingkasan.Controls.Add(cardMenipis);
            panelRingkasan.Controls.Add(cardHabis);

            // PANEL PENCARIAN
            Panel panelPencarian = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            Label lblCari = new Label
            {
                Text = "Cari Barang",
                AutoSize = true,
                Location = new Point(12, 21),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = navy
            };

            txtCari = new TextBox
            {
                Location = new Point(115, 15),
                Size = new Size(350, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Masukkan kode atau nama barang..."
            };

            txtCari.TextChanged += (s, e) => TampilkanBarang();

            panelPencarian.Controls.Add(lblCari);
            panelPencarian.Controls.Add(txtCari);

            // TABEL BARANG
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Font = new Font("Segoe UI", 10);

            // HEADER TABEL
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.ColumnHeadersHeight = 45;

            // ISI TABEL
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = navy;

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 230);

            dataGridView1.DefaultCellStyle.SelectionForeColor = navy;

            dataGridView1.DefaultCellStyle.Padding =
                new Padding(10, 8, 10, 8);

            dataGridView1.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            // LEBAR KOLOM
            dataGridView1.Columns["Kode"].FillWeight = 20;
            dataGridView1.Columns["NamaBarang"].FillWeight = 45;
            dataGridView1.Columns["Harga"].FillWeight = 25;
            dataGridView1.Columns["Stok"].FillWeight = 15;
            dataGridView1.Columns["MinStok"].FillWeight = 15;

            // LEBAR MINIMUM
            dataGridView1.Columns["Kode"].MinimumWidth = 110;
            dataGridView1.Columns["NamaBarang"].MinimumWidth = 200;
            dataGridView1.Columns["Harga"].MinimumWidth = 130;
            dataGridView1.Columns["Stok"].MinimumWidth = 90;
            dataGridView1.Columns["MinStok"].MinimumWidth = 100;

            // ALIGNMENT
            dataGridView1.Columns["Harga"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Stok"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["MinStok"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // SUSUN KONTROL KONTEN
            panelKonten.Controls.Add(dataGridView1);
            panelKonten.Controls.Add(panelPencarian);
            panelKonten.Controls.Add(panelRingkasan);

            // SUSUN KONTROL FORM
            Controls.Add(panelKonten);
            Controls.Add(panelHeader);
            Controls.Add(panel1);

            panel1.BringToFront();
            panelHeader.BringToFront();

            AturPosisiTombol();
        }

        // ==========================================
        // MEMBUAT CARD RINGKASAN
        // ==========================================

        private Panel BuatCard(
            string judul,
            out Label lblAngka,
            Color warna)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 90),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0),
                Padding = new Padding(12)
            };

            Label lblJudul = new Label
            {
                Text = judul,
                Location = new Point(12, 10),
                AutoSize = true,
                ForeColor = muted,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            lblAngka = new Label
            {
                Text = "0",
                Location = new Point(12, 35),
                AutoSize = true,
                ForeColor = warna,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };

            card.Controls.Add(lblJudul);
            card.Controls.Add(lblAngka);

            return card;
        }

        // ==========================================
        // MENAMPILKAN BARANG
        // ==========================================

        private void TampilkanBarang()
        {
            if (dataGridView1 == null)
                return;

            dataGridView1.Rows.Clear();

            string pencarian = txtCari?.Text.Trim() ?? "";

            int total = 0;
            int menipis = 0;
            int habis = 0;

            foreach (var barang in DataStore.Barang)
            {
                // HITUNG RINGKASAN
                total++;

                if (barang.Stok <= 0)
                    habis++;
                else if (barang.Stok <= barang.MinStok)
                    menipis++;

                // PENCARIAN
                if (!string.IsNullOrWhiteSpace(pencarian))
                {
                    bool cocokKode = barang.Kode.Contains(
                        pencarian,
                        StringComparison.OrdinalIgnoreCase
                    );

                    bool cocokNama = barang.NamaBarang.Contains(
                        pencarian,
                        StringComparison.OrdinalIgnoreCase
                    );

                    if (!cocokKode && !cocokNama)
                        continue;
                }

                // TAMPILKAN BARANG
                int index = dataGridView1.Rows.Add(
                    barang.Kode,
                    barang.NamaBarang,
                    barang.Harga.ToString("N0"),
                    barang.Stok,
                    barang.MinStok
                );

                // WARNA STOK
                if (barang.Stok <= 0)
                {
                    dataGridView1.Rows[index]
                        .Cells["Stok"].Style.ForeColor =
                        Color.FromArgb(192, 57, 43);

                    dataGridView1.Rows[index]
                        .Cells["Stok"].Style.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else if (barang.Stok <= barang.MinStok)
                {
                    dataGridView1.Rows[index]
                        .Cells["Stok"].Style.ForeColor =
                        Color.FromArgb(210, 140, 20);

                    dataGridView1.Rows[index]
                        .Cells["Stok"].Style.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);
                }
            }

            // UPDATE RINGKASAN
            if (lblTotalBarang != null)
                lblTotalBarang.Text = total.ToString();

            if (lblStokMenipis != null)
                lblStokMenipis.Text = menipis.ToString();

            if (lblStokHabis != null)
                lblStokHabis.Text = habis.ToString();
        }

        // ==========================================
        // POSISI TOMBOL KEMBALI
        // ==========================================

        private void AturPosisiTombol()
        {
            button1.Location = new Point(
                15,
                panel1.ClientSize.Height - 60
            );
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panel1 == null || button1 == null)
                return;

            AturPosisiTombol();
        }

        // ==========================================
        // KEMBALI KE KASIR
        // ==========================================

        private void button1_Click(object sender, EventArgs e)
        {
            Kasir kasirForm = new Kasir();
            kasirForm.Show();

            Hide();
        }

        // ==========================================
        // EVENT TABEL
        // ==========================================

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}
