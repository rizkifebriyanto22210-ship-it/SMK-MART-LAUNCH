# Panduan data TXT SMKmart

Semua data ada di folder `data` (otomatis disalin ke folder .exe saat build/run, perubahan data
tersimpan di `bin\Debug\net8.0-windows\data`). Format: teks UTF-8, satu baris satu data, dipisah `|`.

| File | Kolom |
|---|---|
| akun.txt | Id\|Nama\|Username\|Password\|Role\|Status\|Dibuat\|Diedit\|Dihapus |
| barang.txt | Kode\|Nama\|Harga\|Stok\|MinStok\|Status\|HargaModal\|Kategori\|Dibuat\|Diedit\|Dihapus |
| riwayat.txt | Tanggal\|Kode\|Nama\|Harga\|Jumlah\|Subtotal\|Total |
| barang_masuk.txt / barang_keluar.txt | Tanggal\|Kode\|Nama\|Jumlah\|StokSetelah\|Keterangan |
| riwayat_harga.txt | Tanggal\|Kode\|Nama\|Jenis\|Lama\|Baru\|Oleh |
| admin_aktivitas.txt / gudang_aktivitas.txt / kasir_aktivitas.txt | Tanggal\|Nama\|Aktivitas |

Akun bawaan: Admin / Admin123, Kasir / Kasir123, Gudang / Gudang123.
File lama yang tidak dipakai lagi ada di `data\arsip`.
