using System.Globalization;

namespace SMKmart
{
    public partial class KelolaBarang : Form
    {
        public KelolaBarang()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            Load += KelolaBarang_Load;
            FormClosed += (_, _) => Navigasi.Keluar("kelolabarang.tutup_keluar_aplikasi");
            button1.Click += (_, _) => Navigasi.Logout(this);
            button9.Click += TambahBarang;
            button7.Click += EditBarang;
            button8.Click += NonaktifkanBarang;
            button6.Click += AktifkanBarang;
            button10.Click += LihatRiwayatHarga;
        }

        private void KelolaBarang_Load(object? sender, EventArgs e)
        {
            if (Fitur.Aktif("kelolabarang.muat_data")) DataStore.Load();
            Bantu.RapikanGrid(dataGridView1);
            if (dataGridView1.Columns.Count < 9) dataGridView1.Columns.Add("Barcode", "Barcode");
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();
            if (Fitur.Aktif("kelolabarang.tampil"))
            {
                foreach (var b in DataStore.Barang)
                    dataGridView1.Rows.Add(b.Kode, b.NamaBarang, Bantu.Angka(b.Harga), b.Stok, b.MinStok, b.Status,
                        Format(b.TanggalDiedit), Format(b.TanggalDihapus), b.Barcode);
            }
            RefreshRingkasan();
        }

        // Kartu ringkasan di atas tabel
        private void RefreshRingkasan()
        {
            var aktif = DataStore.Barang.Where(b => !b.IsDihapus).ToList();
            label2.Text = DataStore.Barang.Count.ToString(CultureInfo.InvariantCulture);                       // Total Barang
            label7.Text = aktif.Count.ToString(CultureInfo.InvariantCulture);                                   // Barang Aktif
            label8.Text = aktif.Count(b => b.Stok > 0 && b.Stok <= b.MinStok).ToString(CultureInfo.InvariantCulture); // Stok Menipis
            label6.Text = aktif.Count(b => b.Stok <= 0).ToString(CultureInfo.InvariantCulture);                // Stok Habis
        }

        private void TambahBarang(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolabarang.tambah")) return;
            var v = InputDialog.Product();
            if (v == null) return;
            var x = v.Value;
            if (BarcodeBentrok(x.Barcode, null)) return;
            var b = new Barang { Kode = DataStore.NextProductCode(), NamaBarang = x.Nama, Harga = x.Harga, Stok = x.Stok, MinStok = x.MinStok, Barcode = x.Barcode, TanggalDibuat = DateTime.Now };
            DataStore.Barang.Add(b);
            DataStore.SaveBarang();
            Catat("Menambahkan barang " + b.Kode + " - " + b.NamaBarang);
            RefreshGrid();
        }

        private void EditBarang(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolabarang.edit")) return;
            var b = Terpilih(); if (b == null) return;
            var v = InputDialog.Product(b);
            if (v == null) return;
            var x = v.Value;
            if (BarcodeBentrok(x.Barcode, b)) return;
            decimal hargaLama = b.Harga;
            string barcodeLama = b.Barcode;
            b.NamaBarang = x.Nama; b.Harga = x.Harga; b.Stok = x.Stok; b.MinStok = x.MinStok; b.Barcode = x.Barcode; b.TanggalDiedit = DateTime.Now;
            DataStore.SaveBarang();
            if (hargaLama != b.Harga) DataStore.TambahRiwayatHarga(b, "Harga Jual", hargaLama, b.Harga);
            Catat("Mengedit barang " + b.Kode + " - " + b.NamaBarang);
            if (barcodeLama != b.Barcode) Catat("Mengubah barcode " + b.Kode + " menjadi " + (b.Barcode.Length == 0 ? "(kosong)" : b.Barcode));
            RefreshGrid();
        }

        // Barcode harus unik, dan tidak boleh sama dengan Kode barang lain (supaya scan tidak ambigu)
        private static bool BarcodeBentrok(string barcode, Barang? kecuali)
        {
            if (barcode.Length == 0) return false;
            var lain = DataStore.Barang.FirstOrDefault(x => x != kecuali &&
                (string.Equals(x.Barcode, barcode, StringComparison.OrdinalIgnoreCase) || string.Equals(x.Kode, barcode, StringComparison.OrdinalIgnoreCase)));
            if (lain == null) return false;
            MessageBox.Show($"Barcode \"{barcode}\" sudah dipakai oleh {lain.Kode} - {lain.NamaBarang}.\nData belum disimpan.", "Barcode Bentrok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }

        private void NonaktifkanBarang(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolabarang.nonaktifkan")) return;
            var b = Terpilih(); if (b == null) return;
            b.IsDihapus = true; b.TanggalDihapus = DateTime.Now;
            DataStore.SaveBarang();
            Catat("Menonaktifkan barang " + b.Kode + " - " + b.NamaBarang);
            RefreshGrid();
        }

        private void AktifkanBarang(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolabarang.aktifkan")) return;
            var b = Terpilih(); if (b == null) return;
            b.IsDihapus = false; b.TanggalDihapus = null; b.TanggalDiedit = DateTime.Now;
            DataStore.SaveBarang();
            Catat("Mengaktifkan barang " + b.Kode + " - " + b.NamaBarang);
            RefreshGrid();
        }

        private void LihatRiwayatHarga(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolabarang.riwayat_harga")) return;
            InputDialog.ShowTable("Riwayat Perubahan Harga",
                new[] { "Tanggal", "Kode", "Nama Barang", "Jenis", "Harga Lama", "Harga Baru", "Oleh" },
                DataStore.BacaRiwayatHarga());
        }

        private Barang? Terpilih()
        {
            var baris = dataGridView1.CurrentRow;
            var barang = baris == null ? null : DataStore.Barang.FirstOrDefault(x => x.Kode == baris.Cells[0].Value?.ToString());
            if (barang == null) MessageBox.Show("Pilih barang pada tabel terlebih dahulu.", "Kelola Barang");
            return barang;
        }

        private static void Catat(string teks)
        {
            if (Fitur.Aktif("kelolabarang.catat_aktivitas")) DataStore.Log(teks);
        }

        private static string Format(DateTime? nilai)
            => nilai?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-";

        private void button2_Click(object sender, EventArgs e) => Navigasi.KeAdmin(this);

        private void button3_Click(object sender, EventArgs e) => Navigasi.KeKelolaAkun(this);

        // Kelola Barang = halaman ini, jadi tombolnya memuat ulang data
        private void button4_Click(object sender, EventArgs e)
        {
            if (!Fitur.Aktif("menu.kelola_barang")) return;
            if (Fitur.Aktif("kelolabarang.muat_data")) DataStore.Load();
            RefreshGrid();
        }

        private void button5_Click(object sender, EventArgs e) => Navigasi.KeLaporanAktivitas(this);
    }
}
