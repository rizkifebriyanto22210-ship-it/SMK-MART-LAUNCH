from datetime import datetime

keranjang = []

def menu_pembeli():
    while True:
        print("\n========== MENU PEMBELI ==========")
        print("1. Lihat Barang")
        print("2. Cari Barang")
        print("3. Keranjang")
        print("4. Hapus Barang Dari Keranjang")
        print("5. Bayar")
        print("6. Logout")

        pilihan = input("Pilih menu: ")

        if pilihan == "1":
            lihat_barang()

        elif pilihan == "2":
            cari_barang()

        elif pilihan == "3":
            tambah_keranjang()

        elif pilihan == "4":
            hapus_keranjang()

        elif pilihan == "5":
            bayar(keranjang)

        elif pilihan == "6":
            break

        else:
            print("Pilihan tidak valid.")

def lihat_barang():
    print("\n==================== DAFTAR BARANG SMK MART ====================")

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        print("-" * 70)
        print(f"{'Kode':<12}{'Nama Barang':<25}{'Harga':>12}{'Stok':>8}{'Min Stok':>12}")
        print("-" * 70)

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                kode = data[0]
                nama = data[1]
                harga = int(data[2])
                stok = int(data[3])
                min_stok = int(data[4])

                print(f"{kode:<12}{nama:<25}{harga:>12,}{stok:>8}{min_stok:>12}")

        print("-" * 70)

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def cari_barang():
    print("\n========== CARI BARANG SMK MART ==========")

    kode_cari = input("Masukkan kode atau nama barang: ").strip().lower()
    ditemukan = False

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                kode = data[0]
                nama = data[1]
                harga = int(data[2])
                stok = int(data[3])
                min_stok = int(data[4])

                if kode_cari == kode.lower() or kode_cari in nama.lower():
                    print("\nBarang ditemukan!")
                    print("-" * 35)
                    print("Kode Barang :", kode)
                    print("Nama Barang :", nama)
                    print(f"Harga       : Rp{harga:,}")
                    print("Stok        :", stok)
                    print("Min Stok    :", min_stok)
                    print("-" * 35)

                    ditemukan = True

        if ditemukan == False:
            print("Barang tidak ditemukan.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def tambah_keranjang():
    print("\n========== TAMBAH KE KERANJANG ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()
    jumlah = int(input("Masukkan jumlah barang: "))

    ditemukan = False

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                kode = data[0]
                nama = data[1]
                harga = int(data[2])
                stok = int(data[3])

                if kode_cari == kode.upper():
                    ditemukan = True

                    if jumlah <= 0:
                        print("Jumlah harus lebih dari 0.")
                    elif jumlah > stok:
                        print("Stok barang tidak mencukupi.")
                    else:
                        keranjang.append([kode, nama, harga, jumlah])
                        print(nama, "berhasil ditambahkan ke keranjang.")

                    break

        if ditemukan == False:
            print("Barang tidak ditemukan.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def hapus_keranjang():
    print("\n========== HAPUS BARANG KERANJANG ==========")

    if len(keranjang) == 0:
        print("Keranjang masih kosong.")
        return

    lihat_keranjang()

    kode_cari = input("\nMasukkan kode barang yang ingin dihapus: ").strip().upper()
    ditemukan = False

    for barang in keranjang:
        if barang[0].upper() == kode_cari:
            keranjang.remove(barang)
            print("Barang berhasil dihapus dari keranjang.")
            ditemukan = True
            break

    if ditemukan == False:
        print("Barang tidak ditemukan di keranjang.")

def bayar(daftar_keranjang):
    if not daftar_keranjang:
        print("Keranjang masih kosong.")
        return

    total = 0

    for barang in daftar_keranjang:
        total = total + barang[2] * barang[3]

    while True:
        try:
            uang = int(input("Masukkan uang pembayaran (0 untuk batal): Rp"))

            if uang == 0:
                print("Pesanan dibatalkan.")
                return

            elif uang < 0:
                print("Uang pembayaran tidak boleh negatif.")

            elif uang < total:
                kurang = total - uang
                print("Uang pembayaran tidak mencukupi.")
                print(f"Uang kurang: Rp{kurang:,}")
                print("Silakan masukkan pembayaran kembali.")

            else:
                break

        except ValueError:
            print("Masukkan angka bulat yang valid.")

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        daftar_barang = []

        for baris in isi:
            data = baris.strip().split("|")

            if len(data) == 5:
                daftar_barang.append(data)

        for barang in daftar_keranjang:
            jumlah_total = 0

            for barang_lain in daftar_keranjang:
                if barang_lain[0] == barang[0]:
                    jumlah_total = jumlah_total + barang_lain[3]

            ditemukan = False

            for data in daftar_barang:
                if data[0] == barang[0]:
                    ditemukan = True
                    stok = int(data[3])

                    if stok < jumlah_total:
                        print("Stok", data[1], "tidak mencukupi.")
                        print("Stok tersedia:", stok)
                        print("Jumlah diminta:", jumlah_total)
                        return

                    break

            if ditemukan == False:
                print("Barang", barang[1], "tidak ditemukan di gudang.")
                return

        for data in daftar_barang:
            jumlah_total = 0

            for barang in daftar_keranjang:
                if barang[0] == data[0]:
                    jumlah_total = jumlah_total + barang[3]

            if jumlah_total > 0:
                data[3] = str(int(data[3]) - jumlah_total)

        tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

        with open("data/riwayat.txt", "a") as file:
            for barang in daftar_keranjang:
                subtotal = barang[2] * barang[3]

                file.write(
                    tanggal + "|" +
                    barang[0] + "|" +
                    barang[1] + "|" +
                    str(barang[2]) + "|" +
                    str(barang[3]) + "|" +
                    str(subtotal) + "|" +
                    str(total) + "\n"
                )

        with open("data/gudang.txt", "w") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")

        kembalian = uang - total

        print("\n")
        print("=" * 42)
        print("              SMK MART")
        print("           STRUK PEMBELIAN")
        print("=" * 42)
        print("Tanggal :", tanggal)
        print("-" * 42)
        print(f"{'Nama Barang':<20}{'Qty':>5}{'Subtotal':>17}")
        print("-" * 42)

        for barang in daftar_keranjang:
            subtotal = barang[2] * barang[3]
            print(f"{barang[1]:<20}{barang[3]:>5}{subtotal:>17,}")

        print("-" * 42)
        print(f"{'Total Belanja':<25}Rp{total:>14,}")
        print(f"{'Uang Bayar':<25}Rp{uang:>14,}")
        print(f"{'Kembalian':<25}Rp{kembalian:>14,}")
        print("=" * 42)
        print("     Terima kasih telah berbelanja!")
        print("=" * 42)

        daftar_keranjang.clear()

    except ValueError:
        print("Data barang di gudang tidak valid.")

    except FileNotFoundError:
        print("File data/gudang.txt atau data/riwayat.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan saat menyimpan data:", e)

def lihat_keranjang():
    print("\n========== KERANJANG PEMBELI ==========")

    if len(keranjang) == 0:
        print("Keranjang masih kosong.")
        return

    total = 0

    print("-" * 60)
    print(f"{'Nama Barang':<22}{'Harga':>12}{'Jumlah':>8}{'Subtotal':>15}")
    print("-" * 60)

    for barang in keranjang:
        nama = barang[1]
        harga = barang[2]
        jumlah = barang[3]
        subtotal = harga * jumlah
        total = total + subtotal

        print(f"{nama:<22}{harga:>12,}{jumlah:>8}{subtotal:>15,}")

    print("-" * 60)
    print(f"{'TOTAL':>42}{total:>18,}")
    print("-" * 60) 
