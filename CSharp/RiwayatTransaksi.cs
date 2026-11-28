
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class RiwayatTransaksi : Form
    {
        private readonly Color navy = Color.FromArgb(28, 43, 65);
        private readonly Color background = Color.FromArgb(244, 246, 249);
        private readonly Color yellow = Color.FromArgb(245, 178, 35);

        public RiwayatTransaksi()
        {
            InitializeComponent();
            Load += RiwayatTransaksi_Load;
        }

        // ==========================================
        // LOAD FORM
        // ==========================================

        private void RiwayatTransaksi_Load(object? sender, EventArgs e)
        {
            BangunTampilan();
            TampilkanRiwayat();
        }

        // ==========================================
        // MEMBANGUN TAMPILAN
        // ==========================================

        private void BangunTampilan()
        {
            BackColor = background;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 600);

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
                Height = 100,
                BackColor = Color.White
            };

            Label lblJudul = new Label
            {
                Text = "Riwayat Transaksi",
                Dock = DockStyle.Fill,
                ForeColor = navy,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(30, 0, 0, 0)
            };

            panelHeader.Controls.Add(lblJudul);

            // PENGATURAN TABEL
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
                new Padding(8, 8, 8, 8);

            dataGridView1.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            // LEBAR KOLOM
            dataGridView1.Columns["Tanggal"].FillWeight = 25;
            dataGridView1.Columns["Kode"].FillWeight = 15;
            dataGridView1.Columns["NamaBarang"].FillWeight = 35;
            dataGridView1.Columns["Harga"].FillWeight = 20;
            dataGridView1.Columns["Jumlah"].FillWeight = 12;
            dataGridView1.Columns["Subtotal"].FillWeight = 22;
            dataGridView1.Columns["Total"].FillWeight = 22;

            // LEBAR MINIMUM
            dataGridView1.Columns["Tanggal"].MinimumWidth = 145;
            dataGridView1.Columns["Kode"].MinimumWidth = 100;
            dataGridView1.Columns["NamaBarang"].MinimumWidth = 180;
            dataGridView1.Columns["Harga"].MinimumWidth = 110;
            dataGridView1.Columns["Jumlah"].MinimumWidth = 80;
            dataGridView1.Columns["Subtotal"].MinimumWidth = 120;
            dataGridView1.Columns["Total"].MinimumWidth = 120;

            // FORMAT HARGA
            dataGridView1.Columns["Harga"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Subtotal"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Total"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Jumlah"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // SUSUN KONTROL
            Controls.Add(panelHeader);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);

            panel1.BringToFront();
            panelHeader.BringToFront();

            AturPosisiTombol();
        }

        // ==========================================
        // POSISI TOMBOL RESPONSIVE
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
        // MENAMPILKAN RIWAYAT TRANSAKSI
        // ==========================================

        private void TampilkanRiwayat()
        {
            dataGridView1.Rows.Clear();

            var daftar = DataStore.BacaRiwayat();

            daftar.Reverse();

            foreach (var t in daftar)
            {
                dataGridView1.Rows.Add(
                    t.Tanggal,
                    t.Kode,
                    t.NamaBarang,
                    t.Harga.ToString("N0"),
                    t.Jumlah,
                    t.Subtotal.ToString("N0"),
                    t.Total.ToString("N0")
                );
            }
        }

        // ==========================================
        // KEMBALI KE KASIR
        // ==========================================

        private void button1_Click(object sender, EventArgs e)
        {
            Kasir kasir = new Kasir();
            kasir.Show();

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

        // ==========================================
        // KETIKA FORM DITUTUP
        // ==========================================

        private void RiwayatTransaksi_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
