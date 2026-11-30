using System.Globalization;

namespace SMKmart
{
    public partial class Admin : Form
    {
        private bool siap;

        public Admin()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            Load += Admin_Load;
            FormClosed += (_, _) => Navigasi.Keluar("admin.tutup_keluar_aplikasi");
            button1.Click += (_, _) => Navigasi.Logout(this);
            Bantu.PasangCari(richTextBox1, TampilkanLaporan);
            dateTimePicker1.ValueChanged += (_, _) => TampilkanLaporan();
            dateTimePicker4.ValueChanged += (_, _) => TampilkanLaporan();
        }

        private void Admin_Load(object? sender, EventArgs e)
        {
            if (Fitur.Aktif("admin.muat_data")) DataStore.Load();
            Bantu.RapikanGrid(dataGridView1);

            // Rentang tanggal bawaan = dari transaksi paling awal sampai hari ini, supaya semua data langsung tampil
            var tanggal = DataStore.BacaRiwayat()
                .Select(t => TglTransaksi(t.Tanggal))
                .Where(d => d.HasValue)
                .Select(d => d!.Value.Date)
                .ToList();
            dateTimePicker1.Value = tanggal.Count > 0 ? tanggal.Min() : DateTime.Today;
            dateTimePicker4.Value = tanggal.Count > 0 && tanggal.Max() > DateTime.Today ? tanggal.Max() : DateTime.Today;

            siap = true;
            TampilkanLaporan();
        }

        private static DateTime? TglTransaksi(string teks)
            => DateTime.TryParseExact(teks, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        private void TampilkanLaporan()
        {
            if (!siap) return;
            dataGridView1.Rows.Clear();
            decimal pendapatan = 0;
            int unit = 0;
            var transaksi = new HashSet<string>();

            if (Fitur.Aktif("admin.tampil_laporan"))
            {
                string cari = Fitur.Aktif("admin.cari") ? richTextBox1.Text.Trim() : string.Empty;
                bool filter = Fitur.Aktif("admin.filter_tanggal");
                DateTime dari = dateTimePicker1.Value.Date, sampai = dateTimePicker4.Value.Date;
                if (dari > sampai) (dari, sampai) = (sampai, dari);

                var daftar = DataStore.BacaRiwayat();
                daftar.Reverse();
                foreach (var t in daftar)
                {
                    if (cari.Length > 0 &&
                        !t.Kode.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                        !t.NamaBarang.Contains(cari, StringComparison.OrdinalIgnoreCase)) continue;

                    if (filter)
                    {
                        var tgl = TglTransaksi(t.Tanggal);
                        if (tgl == null || tgl.Value.Date < dari || tgl.Value.Date > sampai) continue;
                    }

                    dataGridView1.Rows.Add(t.Tanggal, t.Kode, t.NamaBarang, t.Jumlah, Bantu.Angka(t.Subtotal));
                    pendapatan += t.Subtotal;
                    unit += t.Jumlah;
                    transaksi.Add(t.Tanggal);
                }
            }

            int jumlahTransaksi = transaksi.Count;
            label2.Text = "Rp. " + Bantu.Angka(pendapatan);
            label7.Text = Bantu.Angka(unit) + " Unit";
            label8.Text = jumlahTransaksi.ToString(CultureInfo.InvariantCulture);
            label6.Text = "Rp. " + Bantu.Angka(jumlahTransaksi > 0 ? pendapatan / jumlahTransaksi : 0);
        }

        // Laporan Penjualan = halaman ini, jadi tombolnya memuat ulang data
        private void button2_Click(object sender, EventArgs e)
        {
            if (!Fitur.Aktif("menu.laporan_penjualan")) return;
            if (Fitur.Aktif("admin.muat_data")) DataStore.Load();
            TampilkanLaporan();
        }

        private void button3_Click(object sender, EventArgs e) => Navigasi.KeKelolaAkun(this);

        private void button4_Click(object sender, EventArgs e) => Navigasi.KeKelolaBarang(this);

        private void button5_Click(object sender, EventArgs e) => Navigasi.KeLaporanAktivitas(this);
    }
}
