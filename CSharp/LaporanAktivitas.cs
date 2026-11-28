
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class LaporanAktivitas : Form
    {
        private readonly Color navy = Color.FromArgb(28, 43, 65);
        private readonly Color background = Color.FromArgb(244, 246, 249);
        private readonly Color yellow = Color.FromArgb(245, 178, 35);
        private readonly Color activeColor = Color.FromArgb(52, 83, 66);

        private DataGridView gridAktivitas;
        private Button btnAdmin;
        private Button btnGudang;
        private Button btnKasir;

        public LaporanAktivitas()
        {
            InitializeComponent();
            FormClosed += LaporanAktivitas_FormClosed;
        }

        private void LaporanAktivitas_Load(object sender, EventArgs e)
        {
            BangunTampilan();
            TampilkanAktivitas("Admin");
        }

        // ==========================================
        // MEMBANGUN TAMPILAN
        // ==========================================

        private void BangunTampilan()
        {
            BackColor = background;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(900, 600);

            // HAPUS AREA TABEL LAMA
            Controls.Remove(tableLayoutPanel1);

            // SIDEBAR
            panel1.Dock = DockStyle.Left;
            panel1.Width = 245;
            panel1.BackColor = navy;

            pictureBox4.Location = new Point(20, 20);
            pictureBox4.Size = new Size(205, 170);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;

            button1.Text = "KEMBALI";
            button1.Size = new Size(215, 45);
            button1.Location = new Point(15, panel1.ClientSize.Height - 60);
            button1.Anchor = AnchorStyles.Bottom |
                             AnchorStyles.Left |
                             AnchorStyles.Right;
            button1.BackColor = yellow;
            button1.ForeColor = navy;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Label lblMenu = new Label
            {
                Text = "MENU AKTIVITAS",
                Location = new Point(20, 215),
                Size = new Size(205, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            panel1.Controls.Add(lblMenu);

            btnAdmin = BuatTombolMenu("AKTIVITAS ADMIN");
            btnAdmin.Location = new Point(15, 255);
            btnAdmin.Click += (s, e) => TampilkanAktivitas("Admin");

            btnGudang = BuatTombolMenu("AKTIVITAS GUDANG");
            btnGudang.Location = new Point(15, 310);
            btnGudang.Click += (s, e) => TampilkanAktivitas("Gudang");

            btnKasir = BuatTombolMenu("AKTIVITAS KASIR");
            btnKasir.Location = new Point(15, 365);
            btnKasir.Click += (s, e) => TampilkanAktivitas("Kasir");

            panel1.Controls.Add(btnAdmin);
            panel1.Controls.Add(btnGudang);
            panel1.Controls.Add(btnKasir);

            // HEADER
            panel2.Dock = DockStyle.Top;
            panel2.Height = 100;
            panel2.BackColor = Color.White;

            label1.Text = "Laporan Aktivitas";
            label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            label1.ForeColor = navy;
            label1.BackColor = Color.White;
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Dock = DockStyle.Fill;
            label1.Padding = new Padding(30, 0, 0, 0);

            // TABEL BARU
            gridAktivitas = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 10),
                EnableHeadersVisualStyles = false
            };

            // HEADER TABEL
            gridAktivitas.ColumnHeadersDefaultCellStyle.BackColor = navy;
            gridAktivitas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridAktivitas.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            gridAktivitas.ColumnHeadersHeight = 45;

            // ISI TABEL
            gridAktivitas.DefaultCellStyle.BackColor = Color.White;
            gridAktivitas.DefaultCellStyle.ForeColor = navy;
            gridAktivitas.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 230);
            gridAktivitas.DefaultCellStyle.SelectionForeColor = navy;
            gridAktivitas.DefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
            gridAktivitas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            gridAktivitas.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            // KOLOM
            gridAktivitas.Columns.Add("Tanggal", "Tanggal");
            gridAktivitas.Columns.Add("Nama", "Nama");
            gridAktivitas.Columns.Add("Aktivitas", "Aktivitas");

            gridAktivitas.Columns["Tanggal"].FillWeight = 25;
            gridAktivitas.Columns["Nama"].FillWeight = 40;
            gridAktivitas.Columns["Aktivitas"].FillWeight = 65;

            gridAktivitas.Columns["Tanggal"].MinimumWidth = 150;
            gridAktivitas.Columns["Nama"].MinimumWidth = 200;
            gridAktivitas.Columns["Aktivitas"].MinimumWidth = 250;

            // AREA UTAMA
            // Tambahkan tabel terlebih dahulu, kemudian header dan sidebar.
            // Dock Fill akan mengisi ruang yang tersisa.
            Controls.Add(gridAktivitas);
            Controls.Add(panel2);
            Controls.Add(panel1);

            // Urutan docking WinForms
            panel1.Dock = DockStyle.Left;
            panel2.Dock = DockStyle.Top;
            gridAktivitas.Dock = DockStyle.Fill;

            panel1.BringToFront();
            panel2.BringToFront();

            AturMenuAktif("Admin");
        }

        // ==========================================
        // TOMBOL MENU
        // ==========================================

        private Button BuatTombolMenu(string teks)
        {
            return new Button
            {
                Text = teks,
                Size = new Size(215, 45),
                BackColor = navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand,
                FlatAppearance =
                {
                    BorderSize = 0
                }
            };
        }

        // ==========================================
        // MENAMPILKAN DATA
        // ==========================================

        private void TampilkanAktivitas(string role)
        {
            if (gridAktivitas == null)
                return;

            gridAktivitas.Rows.Clear();

            var daftar = DataStore.BacaAktivitas(role);
            daftar.Reverse();

            foreach (var a in daftar)
            {
                gridAktivitas.Rows.Add(
                    a.Tanggal,
                    a.Nama,
                    a.Teks
                );
            }

            label1.Text = "Aktivitas " + role;

            AturMenuAktif(role);
        }

        // ==========================================
        // MENU AKTIF
        // ==========================================

        private void AturMenuAktif(string role)
        {
            if (btnAdmin == null ||
                btnGudang == null ||
                btnKasir == null)
                return;

            btnAdmin.BackColor = navy;
            btnGudang.BackColor = navy;
            btnKasir.BackColor = navy;

            btnAdmin.ForeColor = Color.White;
            btnGudang.ForeColor = Color.White;
            btnKasir.ForeColor = Color.White;

            if (role == "Admin")
                btnAdmin.BackColor = activeColor;
            else if (role == "Gudang")
                btnGudang.BackColor = activeColor;
            else if (role == "Kasir")
                btnKasir.BackColor = activeColor;
        }

        // ==========================================
        // RESPONSIVE
        // ==========================================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (panel1 == null || button1 == null)
                return;

            button1.Location = new Point(
                15,
                panel1.ClientSize.Height - 60
            );
        }

        // ==========================================
        // KEMBALI KE ADMIN
        // ==========================================

        private void button1_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            admin.Show();
            Hide();
        }

        // ==========================================
        // EVENT DESIGNER LAMA
        // ==========================================

        private void label1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button2_Click_1(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox6_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void LaporanAktivitas_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
