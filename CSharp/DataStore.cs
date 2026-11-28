using System.Globalization;
using System.Text;

namespace SMKmart
{
    // ===================== MODEL =====================
    public class Akun
    {
        public string Id { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Kasir";
        public bool IsDihapus { get; set; }
        public DateTime TanggalDibuat { get; set; }
        public DateTime? TanggalDiedit { get; set; }
        public DateTime? TanggalDihapus { get; set; }
    }

    public class Barang
    {
        public string Kode { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }
        public int MinStok { get; set; }
        public decimal HargaModal { get; set; }
        public string Kategori { get; set; } = "Umum";
        public bool IsDihapus { get; set; }
        public DateTime TanggalDibuat { get; set; }
        public DateTime? TanggalDiedit { get; set; }
        public DateTime? TanggalDihapus { get; set; }

        public string Status => IsDihapus ? "Dihapus" : (Stok <= MinStok ? "Stok Menipis" : "Aktif");
    }

    public class Transaksi
    {
        public string Tanggal { get; set; } = string.Empty;
        public string Kode { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Jumlah { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
    }

    public class Aktivitas
    {
        public string Tanggal { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string Teks { get; set; } = string.Empty;
    }

    // Menyimpan siapa yang sedang login (dipakai untuk catatan aktivitas)
    public static class Session
    {
        public static string Username { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;

        public static void Start(Akun akun) { Username = akun.Username; Role = akun.Role; }
        public static void End() { Username = string.Empty; Role = string.Empty; }
    }

    // ===================== PENYIMPANAN TXT =====================
    // Semua data ada di folder "data" (di sebelah file .exe), format teks dipisah tanda "|".
    //   akun.txt          Id|Nama|Username|Password|Role|Status|Dibuat|Diedit|Dihapus
    //   barang.txt        Kode|Nama|Harga|Stok|MinStok|Status|HargaModal|Kategori|Dibuat|Diedit|Dihapus
    //   riwayat.txt       Tanggal|Kode|Nama|Harga|Jumlah|Subtotal|Total
    //   barang_masuk.txt  Tanggal|Kode|Nama|Jumlah|StokSetelah|Keterangan
    //   barang_keluar.txt Tanggal|Kode|Nama|Jumlah|StokSetelah|Keterangan
    //   riwayat_harga.txt Tanggal|Kode|Nama|Jenis|Lama|Baru|Oleh
    //   admin_aktivitas.txt / gudang_aktivitas.txt / kasir_aktivitas.txt   Tanggal|Nama|Aktivitas
    public static class DataStore
    {
        private const char Sep = '|';
        private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        private const string LogDateFormat = "dd-MM-yyyy";
        private const string TransaksiDateFormat = "dd-MM-yyyy HH:mm:ss";

        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        private static readonly object Gate = new object();
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string Folder { get; } = Path.Combine(AppContext.BaseDirectory, "data");

        private static string AkunFile => Path.Combine(Folder, "akun.txt");
        private static string BarangFile => Path.Combine(Folder, "barang.txt");
        private static string RiwayatFile => Path.Combine(Folder, "riwayat.txt");
        private static string MasukFile => Path.Combine(Folder, "barang_masuk.txt");
        private static string KeluarFile => Path.Combine(Folder, "barang_keluar.txt");
        private static string HargaFile => Path.Combine(Folder, "riwayat_harga.txt");

        public static List<Akun> Akun { get; private set; } = new List<Akun>();
        public static List<Barang> Barang { get; private set; } = new List<Barang>();

        // ---------- load / save ----------
        public static void Load()
        {
            lock (Gate)
            {
                try { Directory.CreateDirectory(Folder); } catch { }

                var akun = new List<Akun>();
                foreach (var f in ReadRows(AkunFile, 9))
                {
                    if (f[0].Length == 0 || f[2].Length == 0) continue;
                    akun.Add(new Akun
                    {
                        Id = f[0],
                        Nama = f[1],
                        Username = f[2],
                        Password = f[3],
                        Role = f[4].Length == 0 ? "Kasir" : f[4],
                        IsDihapus = IsDeleted(f[5]),
                        TanggalDibuat = ParseDate(f[6]) ?? DateTime.Now,
                        TanggalDiedit = ParseDate(f[7]),
                        TanggalDihapus = ParseDate(f[8])
                    });
                }
                Akun = akun;

                var barang = new List<Barang>();
                foreach (var f in ReadRows(BarangFile, 11))
                {
                    if (f[0].Length == 0) continue;
                    barang.Add(new Barang
                    {
                        Kode = f[0],
                        NamaBarang = f[1],
                        Harga = Dec(f[2]),
                        Stok = Int(f[3]),
                        MinStok = Int(f[4]),
                        IsDihapus = IsDeleted(f[5]),
                        HargaModal = Dec(f[6]),
                        Kategori = f[7].Length == 0 ? "Umum" : f[7],
                        TanggalDibuat = ParseDate(f[8]) ?? DateTime.Now,
                        TanggalDiedit = ParseDate(f[9]),
                        TanggalDihapus = ParseDate(f[10])
                    });
                }
                Barang = barang;

                // Kalau file akun kosong/hilang, buat akun admin bawaan supaya tetap bisa login.
                if (Akun.Count == 0)
                {
                    Akun.Add(new Akun { Id = "A001", Nama = "Admin", Username = "Admin", Password = "Admin123", Role = "Admin", TanggalDibuat = DateTime.Now });
                    if (!File.Exists(AkunFile) || new FileInfo(AkunFile).Length == 0) SaveAkun();
                }
            }
        }

        public static void SaveAkun()
        {
            var lines = Akun.Select(a => string.Join("|",
                Clean(a.Id), Clean(a.Nama), Clean(a.Username), Clean(a.Password), Clean(a.Role),
                a.IsDihapus ? "Dihapus" : "Aktif",
                FormatDate(a.TanggalDibuat), FormatDate(a.TanggalDiedit), FormatDate(a.TanggalDihapus)));
            WriteAll(AkunFile, lines);
        }

        public static void SaveBarang()
        {
            var lines = Barang.Select(b => string.Join("|",
                Clean(b.Kode), Clean(b.NamaBarang),
                b.Harga.ToString(Inv), b.Stok.ToString(Inv), b.MinStok.ToString(Inv),
                b.IsDihapus ? "Dihapus" : "Aktif",
                b.HargaModal.ToString(Inv), Clean(b.Kategori),
                FormatDate(b.TanggalDibuat), FormatDate(b.TanggalDiedit), FormatDate(b.TanggalDihapus)));
            WriteAll(BarangFile, lines);
        }

        public static string NextAccountId()
        {
            int max = 0;
            foreach (var a in Akun)
                if (a.Id.Length > 1 && int.TryParse(a.Id.Substring(1), NumberStyles.Integer, Inv, out var n) && n > max) max = n;
            return "A" + (max + 1).ToString("D3");
        }

        public static string NextProductCode()
        {
            int max = 0;
            foreach (var b in Barang)
                if (b.Kode.StartsWith("BRG", StringComparison.OrdinalIgnoreCase) && int.TryParse(b.Kode.Substring(3), NumberStyles.Integer, Inv, out var n) && n > max) max = n;
            return "BRG" + (max + 1).ToString("D3");
        }

        // ---------- login ----------
        public static Akun? Login(string username, string password)
        {
            string user = (username ?? string.Empty).Trim();
            foreach (var a in Akun)
                if (!a.IsDihapus && string.Equals(a.Username, user, StringComparison.OrdinalIgnoreCase) && a.Password == (password ?? string.Empty))
                    return a;
            return null;
        }

        // ---------- aktivitas ----------
        private static string AktivitasFile(string role)
        {
            string name = "kasir_aktivitas.txt";
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)) name = "admin_aktivitas.txt";
            else if (string.Equals(role, "Gudang", StringComparison.OrdinalIgnoreCase)) name = "gudang_aktivitas.txt";
            return Path.Combine(Folder, name);
        }

        public static void Log(string teks)
        {
            if (Session.Username.Length == 0) return;
            AppendLine(AktivitasFile(Session.Role),
                DateTime.Now.ToString(LogDateFormat, Inv) + "|" + Clean(Session.Username) + "|" + Clean(teks));
        }

        public static List<Aktivitas> BacaAktivitas(string role)
        {
            var hasil = new List<Aktivitas>();
            foreach (var f in ReadRows(AktivitasFile(role), 3, 3))
                hasil.Add(new Aktivitas { Tanggal = f[0], Nama = f[1], Teks = f[2] });
            return hasil;
        }

        // ---------- transaksi penjualan ----------
        public static List<Transaksi> BacaRiwayat()
        {
            var hasil = new List<Transaksi>();
            foreach (var f in ReadRows(RiwayatFile, 7))
                hasil.Add(new Transaksi
                {
                    Tanggal = f[0], Kode = f[1], NamaBarang = f[2],
                    Harga = Dec(f[3]), Jumlah = Int(f[4]), Subtotal = Dec(f[5]), Total = Dec(f[6])
                });
            return hasil;
        }

        public static void TambahTransaksi(DateTime waktu, Barang barang, int jumlah, decimal totalTransaksi)
        {
            AppendLine(RiwayatFile, string.Join("|",
                waktu.ToString(TransaksiDateFormat, Inv), Clean(barang.Kode), Clean(barang.NamaBarang),
                barang.Harga.ToString(Inv), jumlah.ToString(Inv),
                (barang.Harga * jumlah).ToString(Inv), totalTransaksi.ToString(Inv)));
        }

        // ---------- barang masuk / keluar ----------
        public static void TambahBarangMasuk(Barang barang, int jumlah, string keterangan)
            => AppendLine(MasukFile, StokLine(barang, jumlah, keterangan));

        public static void TambahBarangKeluar(Barang barang, int jumlah, string keterangan)
            => AppendLine(KeluarFile, StokLine(barang, jumlah, keterangan));

        public static List<string[]> BacaBarangMasuk() => ReadRows(MasukFile, 6);
        public static List<string[]> BacaBarangKeluar() => ReadRows(KeluarFile, 6);

        private static string StokLine(Barang b, int jumlah, string ket)
            => string.Join("|", DateTime.Now.ToString(TransaksiDateFormat, Inv), Clean(b.Kode), Clean(b.NamaBarang),
                jumlah.ToString(Inv), b.Stok.ToString(Inv), ket.Trim().Length == 0 ? "-" : Clean(ket));

        // ---------- riwayat harga ----------
        public static void TambahRiwayatHarga(Barang b, string jenis, decimal lama, decimal baru)
            => AppendLine(HargaFile, string.Join("|", DateTime.Now.ToString(TransaksiDateFormat, Inv), Clean(b.Kode),
                Clean(b.NamaBarang), Clean(jenis), lama.ToString(Inv), baru.ToString(Inv),
                Session.Username.Length == 0 ? "-" : Clean(Session.Username)));

        public static List<string[]> BacaRiwayatHarga() => ReadRows(HargaFile, 7);

        // ===================== HELPER =====================
        private static List<string[]> ReadRows(string file, int minFields, int maxFields = int.MaxValue)
        {
            var rows = new List<string[]>();
            try
            {
                if (!File.Exists(file)) return rows;
                foreach (var raw in File.ReadAllLines(file, Utf8))
                {
                    string line = raw.Trim('\uFEFF', '\r', '\n');
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = maxFields == int.MaxValue ? line.Split(Sep) : line.Split(Sep, maxFields);
                    if (parts.Length < minFields) Array.Resize(ref parts, minFields);
                    for (int i = 0; i < parts.Length; i++) parts[i] = (parts[i] ?? string.Empty).Trim();
                    rows.Add(parts);
                }
            }
            catch { }
            return rows;
        }

        private static void WriteAll(string file, IEnumerable<string> lines)
        {
            lock (Gate)
            {
                try
                {
                    Directory.CreateDirectory(Folder);
                    string tmp = file + ".tmp";
                    File.WriteAllLines(tmp, lines, Utf8);
                    File.Move(tmp, file, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menyimpan data ke " + Path.GetFileName(file) + ":\n" + ex.Message, "Kesalahan Data");
                }
            }
        }

        private static void AppendLine(string file, string line)
        {
            lock (Gate)
            {
                try
                {
                    Directory.CreateDirectory(Folder);
                    File.AppendAllText(file, line + Environment.NewLine, Utf8);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menulis data ke " + Path.GetFileName(file) + ":\n" + ex.Message, "Kesalahan Data");
                }
            }
        }

        private static string Clean(string? s)
            => (s ?? string.Empty).Replace("|", "/").Replace("\r", " ").Replace("\n", " ").Trim();

        private static bool IsDeleted(string s)
            => string.Equals(s, "Dihapus", StringComparison.OrdinalIgnoreCase) || string.Equals(s, "Nonaktif", StringComparison.OrdinalIgnoreCase);

        private static decimal Dec(string s)
            => decimal.TryParse(s, NumberStyles.Number, Inv, out var v) ? v : 0m;

        private static int Int(string s)
            => int.TryParse(s, NumberStyles.Integer, Inv, out var v) ? v : 0;

        private static DateTime? ParseDate(string s)
        {
            if (DateTime.TryParseExact(s, DateTimeFormat, Inv, DateTimeStyles.None, out var d)) return d;
            return null;
        }

        private static string FormatDate(DateTime? d) => d.HasValue ? d.Value.ToString(DateTimeFormat, Inv) : "-";
    }
}
