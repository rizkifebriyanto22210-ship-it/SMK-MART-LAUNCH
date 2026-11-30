using System.Globalization;

namespace SMKmart
{
    // Fungsi bantu yang dipakai banyak halaman
    public static class Bantu
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string Angka(decimal nilai) => nilai.ToString("N0", Inv).Replace(",", ".");

        // Grid hanya untuk dibaca: tidak ada baris kosong "baru", tidak bisa diedit, satu baris terpilih penuh.
        public static void RapikanGrid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Semua kotak teks (TextBox & RichTextBox) di sebuah form: Enter tidak membuat baris baru,
        // dan teks yang di-paste tidak boleh membawa baris baru. Jadi tidak ada tulisan yang "turun" dan tersembunyi.
        public static void CegahEnterTurun(Control induk)
        {
            foreach (Control c in induk.Controls)
            {
                if (c is TextBoxBase kotak) PasangCegahEnter(kotak);
                if (c.HasChildren) CegahEnterTurun(c);
            }
        }

        private static void PasangCegahEnter(TextBoxBase kotak)
        {
            if (kotak is TextBox tb) tb.AcceptsReturn = false;
            kotak.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) e.SuppressKeyPress = true;
            };
            kotak.TextChanged += (_, _) =>
            {
                if (kotak.Text.IndexOfAny(new[] { '\r', '\n' }) < 0) return;
                int posisi = kotak.SelectionStart;
                kotak.Text = kotak.Text.Replace("\r", "").Replace("\n", "");
                kotak.SelectionStart = Math.Min(posisi, kotak.Text.Length);
            };
        }

        // Kotak cari berbasis RichTextBox: Enter tidak membuat baris baru, ketik langsung memfilter.
        public static void PasangCari(RichTextBox kotak, Action cari)
        {
            kotak.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; cari(); }
            };
            kotak.TextChanged += (_, _) => cari();
        }

        // Pencarian yang menunggu sebentar setelah ketikan terakhir. Penting untuk scanner: barcode masuk
        // belasan huruf dalam sekejap, jadi daftar tidak perlu digambar ulang di setiap huruf.
        public static System.Windows.Forms.Timer PasangCariTunda(TextBoxBase kotak, Action cari, int jedaMs = 150)
        {
            var timer = new System.Windows.Forms.Timer { Interval = jedaMs };
            timer.Tick += (_, _) => { timer.Stop(); cari(); };
            kotak.TextChanged += (_, _) => { timer.Stop(); timer.Start(); };
            kotak.Disposed += (_, _) => timer.Dispose();
            return timer;
        }

        // Isi grid aktivitas. peran = null berarti gabungan semua peran.
        public static void IsiAktivitas(DataGridView grid, string? peran, string cari)
        {
            RapikanGrid(grid);
            if (grid.Columns.Count == 0)
            {
                grid.Columns.Add("Tanggal", "Tanggal");
                if (peran == null) grid.Columns.Add("Peran", "Peran");
                grid.Columns.Add("Nama", "Nama");
                grid.Columns.Add("Aktivitas", "Aktivitas");
            }

            grid.Rows.Clear();
            var daftarPeran = peran == null ? new[] { "Admin", "Gudang", "Kasir" } : new[] { peran };
            var baris = new List<(DateTime? tgl, object[] isi)>();

            foreach (string p in daftarPeran)
            {
                var data = DataStore.BacaAktivitas(p);
                data.Reverse();
                foreach (var a in data)
                {
                    if (cari.Length > 0 &&
                        !a.Tanggal.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                        !a.Nama.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                        !a.Teks.Contains(cari, StringComparison.OrdinalIgnoreCase)) continue;

                    DateTime? tgl = DateTime.TryParseExact(a.Tanggal, "dd-MM-yyyy", Inv, DateTimeStyles.None, out var d) ? d : null;
                    object[] isi = peran == null
                        ? new object[] { a.Tanggal, p, a.Nama, a.Teks }
                        : new object[] { a.Tanggal, a.Nama, a.Teks };
                    baris.Add((tgl, isi));
                }
            }

            foreach (var b in baris.OrderByDescending(x => x.tgl))
                grid.Rows.Add(b.isi);
        }
    }

    // Pindah halaman + logout, semuanya bisa dimatikan lewat saklar "menu.*" di fitur.txt
    public static class Navigasi
    {
        private static void Ke(Form asal, Func<Form> buat, string saklar)
        {
            if (!Fitur.Aktif(saklar)) return;
            var tujuan = buat();
            tujuan.Show();
            asal.Hide();
        }

        public static void KeAdmin(Form asal) => Ke(asal, () => new Admin(), "menu.laporan_penjualan");
        public static void KeKelolaAkun(Form asal) => Ke(asal, () => new KelolaAkun(), "menu.kelola_akun");
        public static void KeKelolaBarang(Form asal) => Ke(asal, () => new KelolaBarang(), "menu.kelola_barang");
        public static void KeLaporanAktivitas(Form asal) => Ke(asal, () => new LaporanAktivitas(), "menu.laporan_aktivitas");
        public static void KeAktivitasAdmin(Form asal) => Ke(asal, () => new AktivitasAdmin(), "menu.aktivitas_admin");
        public static void KeAktivitasKasir(Form asal) => Ke(asal, () => new AktivitasKasir(), "menu.aktivitas_kasir");
        public static void KeAktivitasGudang(Form asal) => Ke(asal, () => new AktivitasGudang(), "menu.aktivitas_gudang");

        public static void Logout(Form asal)
        {
            if (!Fitur.Aktif("menu.logout")) return;
            if (Fitur.Aktif("menu.catat_aktivitas")) DataStore.Log("Logout");
            Session.End();
            Ke(asal, () => new Form1(), "menu.logout");
        }

        // Dipanggil saat form ditutup lewat tombol X
        public static void Keluar(string saklar)
        {
            if (Fitur.Aktif(saklar)) Application.Exit();
        }
    }
}
