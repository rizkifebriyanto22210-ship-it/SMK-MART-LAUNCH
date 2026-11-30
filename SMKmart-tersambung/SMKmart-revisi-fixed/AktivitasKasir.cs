namespace SMKmart
{
    public partial class AktivitasKasir : Form
    {
        public AktivitasKasir()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            FormClosed += (_, _) => Navigasi.Keluar("aktivitas.tutup_keluar_aplikasi");
            button1.Click += (_, _) => Navigasi.Logout(this);
            Bantu.PasangCari(richTextBox1, Tampilkan);
        }

        private void Tampilkan()
        {
            if (!Fitur.Aktif("aktivitas.tampil"))
            {
                dataGridView1.Rows.Clear();
                return;
            }
            string cari = Fitur.Aktif("aktivitas.cari") ? richTextBox1.Text.Trim() : string.Empty;
            Bantu.IsiAktivitas(dataGridView1, "Kasir", cari);
        }

        private void AktivitasKasir_Load(object sender, EventArgs e) => Tampilkan();

        private void button2_Click(object sender, EventArgs e) => Navigasi.KeAdmin(this);

        private void button3_Click(object sender, EventArgs e) => Navigasi.KeKelolaAkun(this);

        private void button4_Click(object sender, EventArgs e) => Navigasi.KeKelolaBarang(this);

        // Laporan Aktivitas = bagian halaman ini, jadi tombolnya memuat ulang data
        private void button5_Click(object sender, EventArgs e)
        {
            if (Fitur.Aktif("menu.laporan_aktivitas")) Tampilkan();
        }

        private void button6_Click(object sender, EventArgs e) => Navigasi.KeAktivitasGudang(this);

        private void button7_Click(object sender, EventArgs e) => Navigasi.KeLaporanAktivitas(this);

        private void button8_Click(object sender, EventArgs e)
        {
            if (Fitur.Aktif("menu.aktivitas_kasir")) Tampilkan();
        }

        private void button9_Click(object sender, EventArgs e) => Navigasi.KeAktivitasAdmin(this);
    }
}
