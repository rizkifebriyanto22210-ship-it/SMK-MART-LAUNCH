
import os
import shutil

file_gudang = "data/gudang.txt"
file_restock = "data/restock.txt"
file_backup = "data/restock_backup.txt"

header = "tanggal|kode|nama|jumlah_masuk|sisa_stok|harga_dus|isi_per_dus|modal_per_pcs|jenis\n"

try:
    with open(file_gudang, "r", encoding="utf-8") as file:
        daftar_barang = file.readlines()

    daftar_restock = [header]
    kode_tercatat = set()

    for baris in daftar_barang:
        data = baris.strip().split("|")

        if len(data) != 8:
            raise ValueError(f"Format barang tidak sesuai: {baris.strip()}")

        kode = data[0]
        nama = data[1]
        stok = int(data[3])

        if kode in kode_tercatat:
            raise ValueError(f"Kode barang duplikat: {kode}")

        if stok < 0:
            raise ValueError(f"Stok tidak boleh negatif: {kode}")

        kode_tercatat.add(kode)

        baris_restock = (
            f"STOK AWAL|{kode}|{nama}|{stok}|{stok}|0|0|0|STOK AWAL\n"
        )

        daftar_restock.append(baris_restock)

    if os.path.exists(file_restock):
        shutil.copy2(file_restock, file_backup)

    with open(file_restock, "w", encoding="utf-8") as file:
        file.writelines(daftar_restock)

    print("\n====================================")
    print("RESTOCK AWAL BERHASIL DIBUAT")
    print("====================================")
    print("Jumlah barang:", len(kode_tercatat))
    print("File:", file_restock)
    print("Backup:", file_backup)
    print("====================================")

except Exception as error:
    print("\nGAGAL MEMBUAT RESTOCK!")
    print("Penyebab:", error)
