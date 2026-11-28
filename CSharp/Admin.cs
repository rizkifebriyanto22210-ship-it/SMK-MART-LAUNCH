
using System;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        // =====================================
        // SAAT DASHBOARD ADMIN DIBUKA
        // =====================================
        private void Admin_Load(object sender, EventArgs e)
        {
            TampilkanLaporanPenjualan();
        }

        // =====================================
        // MENAMPILKAN LAPORAN PENJUALAN
        // =====================================
        private void TampilkanLaporanPenjualan()
        {
            LaporanPenjualan laporan = new LaporanPenjualan();

            laporan.TopLevel = false;
            laporan.FormBorderStyle = FormBorderStyle.None;
            laporan.Dock = DockStyle.Fill;

            tableLayoutPanel4.Controls.Clear();
            tableLayoutPanel4.Controls.Add(laporan);

            laporan.Show();
        }

        // =====================================
        // LOGOUT
        // =====================================
        private void button1_Click(object sender, EventArgs e)
        {
            DataStore.Log("Logout");
            Session.End();

            Form1 form1 = new Form1();
            form1.Show();

            this.Hide();
        }

        // =====================================
        // KELOLA AKUN
        // =====================================
        private void button2_Click(object sender, EventArgs e)
        {
            KelolaAkun kelolaAkun = new KelolaAkun();
            kelolaAkun.Show();

            this.Hide();
        }

        // =====================================
        // LAPORAN AKTIVITAS
        // =====================================
        private void button3_Click(object sender, EventArgs e)
        {
            LaporanAktivitas laporanAktivitas = new LaporanAktivitas();
            laporanAktivitas.Show();

            this.Hide();
        }

        // =====================================
        // KELOLA BARANG
        // =====================================
        private void button4_Click(object sender, EventArgs e)
        {
            KelolaBarng kelolaBarng = new KelolaBarng();
            kelolaBarng.Show();

            this.Hide();
        }

        // =====================================
        // LAPORAN PENJUALAN
        // =====================================
        private void button5_Click(object sender, EventArgs e)
        {
            TampilkanLaporanPenjualan();
        }

        // =====================================
        // FORM DITUTUP
        // =====================================
        private void Admin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // =====================================
        // EVENT KOSONG DARI DESIGNER
        // Dipertahankan agar tidak terjadi error
        // =====================================
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void menuStrip1_ItemClicked_2(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void kELOLToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void laporanPenjualanToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void laporanPenjualanToolStripMenuItem1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
