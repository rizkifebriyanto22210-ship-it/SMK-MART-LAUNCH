from datetime import datetime

keranjang = []
keranjang_kasir = []


def menu_kasir():
    while True:
        print("\n========== MENU KASIR ==========")
        print("1. Lihat Barang")
        print("2. Tambah Barang ke Keranjang")
        print("3. Lihat Keranjang")
        print("4. Proses Pesanan")
        print("5. Riwayat Transaksi")
        print("6. Logout")

        pilihan = input("Pilih menu: ")

        if pilihan == "1":
            lihat_barang()

        elif pilihan == "2":
            tambah_keranjang_kasir()

        elif pilihan == "3":
            lihat_keranjang_kasir()

        elif pilihan == "4":
            bayar(keranjang_kasir)

        elif pilihan == "5":
            lihat_riwayat_transaksi()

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

def tambah_keranjang_kasir():
    print("\n========== TAMBAH BARANG KASIR ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        ditemukan = False

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5 and data[0].upper() == kode_cari:
                ditemukan = True

                nama = data[1]
                harga = int(data[2])
                stok = int(data[3])

                print("Nama barang :", nama)
                print(f"Harga       : Rp{harga:,}")
                print("Stok tersedia:", stok)

                jumlah = int(input("Masukkan jumlah: "))

                if jumlah <= 0:
                    print("Jumlah harus lebih dari 0.")
                    return

                jumlah_di_keranjang = 0

                for item in keranjang_kasir:
                    if item[0] == kode_cari:
                        jumlah_di_keranjang += item[3]

                if jumlah + jumlah_di_keranjang > stok:
                    print("Jumlah melebihi stok yang tersedia.")
                    return

                keranjang_kasir.append(
                    [kode_cari, nama, harga, jumlah]
                )

                print("Barang berhasil ditambahkan ke keranjang Kasir!")
                return

        if ditemukan == False:
            print("Barang tidak ditemukan.")

    except ValueError:
        print("Jumlah harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def lihat_keranjang_kasir():
    print("\n========== KERANJANG KASIR ==========")

    if len(keranjang_kasir) == 0:
        print("Keranjang Kasir masih kosong.")
        return

    total = 0

    print("-" * 70)
    print(f"{'Kode':<12}{'Nama Barang':<25}{'Harga':>10}{'Jumlah':>8}{'Subtotal':>15}")
    print("-" * 70)

    for barang in keranjang_kasir:
        kode = barang[0]
        nama = barang[1]
        harga = barang[2]
        jumlah = barang[3]
        subtotal = harga * jumlah

        total = total + subtotal

        print(
            f"{kode:<12}{nama:<25}{harga:>10,}"
            f"{jumlah:>8}{subtotal:>15,}"
        )

    print("-" * 70)
    print(f"{'TOTAL BELANJA':<55}Rp{total:>12,}")
    print("-" * 70)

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

def lihat_riwayat_transaksi():
    print("\n========== RIWAYAT TRANSAKSI SMK MART ==========")

    try:
        file = open("data/riwayat.txt", "r")
        isi = file.readlines()
        file.close()

        if len(isi) == 0:
            print("Belum ada transaksi.")
            return

        print("-" * 105)
        print(f"{'Tanggal':<20}{'Kode':<10}{'Nama Barang':<22}{'Harga':>10}{'Jumlah':>8}{'Subtotal':>14}{'Total':>14}")
        print("-" * 105)

        for transaksi in isi:
            data = transaksi.strip().split("|")

            if len(data) == 7:
                tanggal = data[0]
                kode = data[1]
                nama = data[2]
                harga = int(data[3])
                jumlah = int(data[4])
                subtotal = int(data[5])
                total = int(data[6])

                print(
                    f"{tanggal:<20}{kode:<10}{nama:<22}"
                    f"{harga:>10,}{jumlah:>8}{subtotal:>14,}{total:>14,}"
                )

        print("-" * 105)

    except FileNotFoundError:
        print("Belum ada riwayat transaksi.")


menu_kasir()
