using System.Globalization;
using System.Text;

namespace SMKmart
{
    // Saklar fitur: baca data\fitur.txt, format  nama=true / nama=false
    //  - "kasir=false"        -> semua fungsi kasir mati
    //  - "kasir.bayar=false"  -> hanya fungsi bayar yang mati
    //  - nama yang tidak ada di file dianggap true
    // File dibaca ulang otomatis kalau diubah, jadi bisa diganti saat aplikasi berjalan.
    public static class Fitur
    {
        private static readonly object Gate = new object();
        private static Dictionary<string, bool> nilai = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        private static DateTime terakhirDibaca = DateTime.MinValue;

        public static string Berkas => Path.Combine(AppContext.BaseDirectory, "data", "fitur.txt");

        public static bool Aktif(string nama)
        {
            lock (Gate)
            {
                Muat();
                int titik = nama.IndexOf('.');
                if (titik > 0 && !Cek(nama.Substring(0, titik))) return false;
                return Cek(nama);
            }
        }

        private static bool Cek(string nama) => !nilai.TryGetValue(nama, out var v) || v;

        private static void Muat()
        {
            try
            {
                if (!File.Exists(Berkas))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Berkas)!);
                    File.WriteAllText(Berkas, Bawaan, new UTF8Encoding(false));
                }

                DateTime waktu = File.GetLastWriteTimeUtc(Berkas);
                if (waktu == terakhirDibaca) return;

                var baru = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                foreach (string mentah in File.ReadAllLines(Berkas))
                {
                    string baris = mentah.Trim('\uFEFF', ' ', '\t');
                    if (baris.Length == 0 || baris.StartsWith("#")) continue;
                    int sama = baris.IndexOf('=');
                    if (sama <= 0) continue;
                    string kunci = baris.Substring(0, sama).Trim();
                    string isi = baris.Substring(sama + 1).Trim().ToLower(CultureInfo.InvariantCulture);
                    baru[kunci] = !(isi == "false" || isi == "0" || isi == "off" || isi == "mati" || isi == "tidak" || isi == "no");
                }
                nilai = baru;
                terakhirDibaca = waktu;
            }
            catch
            {
                // kalau file bermasalah, semua fitur dianggap menyala
            }
        }

        public const string Bawaan = @"# ============================================================
#  SAKLAR FITUR SMKmart
#  true  = fungsi tersambung (jalan)
#  false = fungsi diputus (tombol/aksi tidak melakukan apa-apa)
#  Saklar induk (tanpa titik, mis. kasir) mematikan semua fungsi di halamannya.
#  File ini dibaca ulang otomatis saat diubah, tidak perlu restart.
# ============================================================

# ---------- LOGIN (Form1) ----------
login=true
login.muat_data=true
login.tombol_masuk=true
login.enter=true
login.catat_aktivitas=true
login.buka_admin=true
login.buka_kasir=true
login.buka_gudang=true
login.tutup_keluar_aplikasi=true

# ---------- MENU ATAS ADMIN (dipakai di semua halaman admin) ----------
menu=true
menu.laporan_penjualan=true
menu.kelola_akun=true
menu.kelola_barang=true
menu.laporan_aktivitas=true
menu.aktivitas_admin=true
menu.aktivitas_kasir=true
menu.aktivitas_gudang=true
menu.logout=true
menu.catat_aktivitas=true

# ---------- ADMIN / LAPORAN PENJUALAN ----------
admin=true
admin.muat_data=true
admin.tampil_laporan=true
admin.cari=true
admin.filter_tanggal=true
admin.tutup_keluar_aplikasi=true

# ---------- KELOLA AKUN ----------
kelolaakun=true
kelolaakun.muat_data=true
kelolaakun.tampil=true
kelolaakun.cari=true
kelolaakun.tambah=true
kelolaakun.edit=true
kelolaakun.hapus=true
kelolaakun.aktifkan=true
kelolaakun.lihat_password=true
kelolaakun.catat_aktivitas=true
kelolaakun.tutup_keluar_aplikasi=true

# ---------- KELOLA BARANG ----------
kelolabarang=true
kelolabarang.muat_data=true
kelolabarang.tampil=true
kelolabarang.tambah=true
kelolabarang.edit=true
kelolabarang.nonaktifkan=true
kelolabarang.aktifkan=true
kelolabarang.riwayat_harga=true
kelolabarang.catat_aktivitas=true
kelolabarang.tutup_keluar_aplikasi=true

# ---------- LAPORAN AKTIVITAS (Seluruh / Admin / Kasir / Gudang) ----------
aktivitas=true
aktivitas.tampil=true
aktivitas.cari=true
aktivitas.tutup_keluar_aplikasi=true

# ---------- KASIR ----------
kasir=true
kasir.muat_data=true
kasir.tampil_barang=true
kasir.cari_barang=true
kasir.scan=true
kasir.scan_kalikan=true
kasir.tambah_keranjang=true
kasir.ubah_jumlah=true
kasir.hapus_item=true
kasir.tombol_uang=true
kasir.hitung_kembalian=true
kasir.batal=true
kasir.bayar=true
kasir.riwayat=true
kasir.lihat_barang=true
kasir.catat_aktivitas=true
kasir.tutup_keluar_aplikasi=true

# ---------- GUDANG ----------
gudang=true
gudang.muat_data=true
gudang.tampil_stok=true
gudang.cari=true
gudang.scan=true
gudang.scan_daftar_barcode=true
gudang.barang_masuk=true
gudang.barang_keluar=true
gudang.riwayat_masuk=true
gudang.riwayat_keluar=true
gudang.kembali=true
gudang.catat_aktivitas=true
gudang.tutup_keluar_aplikasi=true
";
    }
}
