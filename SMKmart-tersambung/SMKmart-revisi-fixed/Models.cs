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
        public string Barcode { get; set; } = string.Empty; // isi barcode di kemasan (boleh kosong, kalau kosong scan memakai Kode)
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

}
