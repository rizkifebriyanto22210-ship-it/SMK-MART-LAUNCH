from datetime import datetime

def menu_gudang():
    while True:
        print("\n====== MENU PETUGAS GUDANG ======")
        print("1. Lihat Stok")
        print("2. Barang Masuk")
        print("3. Riwayat Barang Masuk")
        print("4. Barang Keluar")
        print("5. Riwayat Barang Keluar")
        print("6. Logout")

        pilihan = input("Pilih menu: ")

        if pilihan == "1":
            lihat_stok()

        elif pilihan == "2":
            barang_masuk()

        elif pilihan == "3":
            lihat_riwayat_barang_masuk()

        elif pilihan == "4":
            barang_keluar()

        elif pilihan == "5":
            lihat_riwayat_barang_keluar()

        elif pilihan == "6":
            print("Logout berhasil.")
            break

        else:
            print("Pilihan tidak valid.")

def lihat_stok():
    print("\n=== LAPORAN STOK BARANG ===")

    try:
        with open("data/gudang.txt", "r") as file:
            data_barang = file.readlines()

        if len(data_barang) == 0:
            print("Data barang masih kosong.")
            return

        print("-" * 85)
        print(
            f"{'Kode':<10} {'Nama Barang':<25} "
            f"{'Stok':<10} {'Min. Stok':<12} {'Status'}"
        )
        print("-" * 85)

        ada_peringatan = False

        for baris in data_barang:
            data = baris.strip().split("|")

            if len(data) != 5:
                print("Ada data barang yang formatnya tidak valid.")
                continue

            kode = data[0]
            nama = data[1]

            try:
                stok = int(data[3])
                min_stok = int(data[4])
            except ValueError:
                print(f"Stok barang {kode} tidak valid.")
                continue

            if stok < 0 or min_stok < 0:
                print(f"Data stok barang {kode} tidak valid.")
                continue

            if stok <= min_stok:
                status = "STOK MINIMUM!"
                ada_peringatan = True
            else:
                status = "Aman"

            print(
                f"{kode:<10} {nama:<25} "
                f"{stok:<10} {min_stok:<12} {status}"
            )

        print("-" * 85)

        print("\n=== PERINGATAN STOK MINIMUM ===")

        if ada_peringatan:
            for baris in data_barang:
                data = baris.strip().split("|")

                if len(data) != 5:
                    continue

                try:
                    stok = int(data[3])
                    min_stok = int(data[4])
                except ValueError:
                    continue

                if stok >= 0 and min_stok >= 0 and stok <= min_stok:
                    print(
                        f"PERINGATAN: {data[1]} ({data[0]}) "
                        f"tersedia {stok} barang, "
                        f"batas minimum {min_stok}."
                    )
        else:
            print("Semua stok barang berada di atas batas minimum.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print(f"Gagal membaca data stok: {e}")

def barang_masuk():
    print("\n========== BARANG MASUK ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()

    try:
        jumlah = int(input("Masukkan jumlah barang masuk: "))

        if jumlah <= 0:
            print("Jumlah barang harus lebih dari 0.")
            return

        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        daftar_barang = []
        ditemukan = False
        nama_barang = ""
        stok_baru = 0

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                if data[0].upper() == kode_cari:
                    nama_barang = data[1]

                    try:
                        stok_lama = int(data[3])
                    except ValueError:
                        print("Data stok barang tidak valid.")
                        return

                    stok_baru = stok_lama + jumlah
                    data[3] = str(stok_baru)

                    ditemukan = True

                    print("Nama Barang :", nama_barang)
                    print("Stok berhasil ditambahkan.")
                    print("Stok sekarang:", stok_baru)

                daftar_barang.append(data)

        if ditemukan == False:
            print("Barang tidak ditemukan.")


        file = open("data/gudang.txt", "w")

        for data in daftar_barang:
            file.write("|".join(data) + "\n")

        file.close()
        print("Data stok berhasil disimpan.")

        catat_barang_masuk(
            kode_cari,
            nama_barang,
            jumlah,
            stok_baru
        )

    except ValueError:
        print("Jumlah harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)

def lihat_riwayat_barang_masuk():
    print("\n========== RIWAYAT BARANG MASUK ==========")

    try:
        with open("data/barang_masuk.txt", "r") as file:
            data_masuk = file.readlines()

        if len(data_masuk) == 0:
            print("Belum ada riwayat barang masuk.")
            return

        print("-" * 95)
        print(
            f"{'Tanggal':<21}{'Kode':<10}"
            f"{'Nama Barang':<25}{'Jumlah':>10}{'Stok Akhir':>15}"
        )
        print("-" * 95)

        for baris in data_masuk:
            data = baris.strip().split("|")

            if len(data) != 5:
                print("Ada catatan dengan format tidak valid.")
                continue

            tanggal = data[0]
            kode = data[1]
            nama = data[2]
            jumlah = data[3]
            stok_akhir = data[4]

            print(
                f"{tanggal:<21}{kode:<10}"
                f"{nama:<25}{jumlah:>10}{stok_akhir:>15}"
            )

        print("-" * 95)

    except FileNotFoundError:
        print("File data/barang_masuk.txt belum tersedia.")

    except OSError as e:
        print("Gagal membaca riwayat:", e)

def barang_keluar():
    print("\n========== BARANG KELUAR ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        jumlah = int(input("Masukkan jumlah barang keluar: "))

        if jumlah <= 0:
            print("Jumlah harus lebih dari 0.")
            return

    except ValueError:
        print("Jumlah harus berupa angka bulat.")
        return

    alasan = input("Alasan barang keluar: ").strip()

    if alasan == "":
        print("Alasan tidak boleh kosong.")
        return

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        daftar_barang = []
        ditemukan = False
        nama_barang = ""
        stok_baru = 0

        for baris in isi:
            data = baris.strip().split("|")

            if len(data) == 5 and data[0].upper() == kode_cari:
                if ditemukan:
                    print("Kode barang terduplikasi.")
                    return

                try:
                    stok_lama = int(data[3])
                except ValueError:
                    print("Data stok barang tidak valid.")
                    return

                if stok_lama < 0:
                    print("Data stok barang tidak valid.")
                    return

                if jumlah > stok_lama:
                    print("Stok tidak mencukupi.")
                    print("Stok tersedia:", stok_lama)
                    return

                nama_barang = data[1]
                stok_baru = stok_lama - jumlah
                data[3] = str(stok_baru)
                ditemukan = True

                daftar_barang.append("|".join(data) + "\n")
            else:
                daftar_barang.append(baris)

        if not ditemukan:
            print("Barang tidak ditemukan.")
            return

        with open("data/gudang.txt", "w") as file:
            file.writelines(daftar_barang)

        print("\nBarang keluar berhasil.")
        print("Nama barang :", nama_barang)
        print("Jumlah keluar:", jumlah)
        print("Stok sekarang:", stok_baru)

        catat_barang_keluar(
            kode_cari,
            nama_barang,
            jumlah,
            stok_baru,
            alasan
        )

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")
    except OSError as e:
        print("Terjadi kesalahan file:", e)

def lihat_riwayat_barang_keluar():
    print("\n========== RIWAYAT BARANG KELUAR ==========")

    try:
        with open("data/barang_keluar.txt", "r") as file:
            data_barang = file.readlines()

        if len(data_barang) == 0:
            print("Belum ada riwayat barang keluar.")
            return

        print("-" * 110)
        print(
            f"{'Tanggal':<20} {'Kode':<10} {'Nama Barang':<22} "
            f"{'Jumlah':<10} {'Stok Akhir':<12} {'Alasan'}"
        )
        print("-" * 110)

        for baris in data_barang:
            data = baris.strip().split("|")

            if len(data) != 6:
                print("Ada data riwayat dengan format tidak valid.")
                continue

            tanggal = data[0]
            kode = data[1]
            nama = data[2]
            jumlah = data[3]
            stok_akhir = data[4]
            alasan = data[5]

            print(
                f"{tanggal:<20} {kode:<10} {nama:<22} "
                f"{jumlah:<10} {stok_akhir:<12} {alasan}"
            )

        print("-" * 110)

    except FileNotFoundError:
        print("File data/barang_keluar.txt belum tersedia.")
    except OSError as e:
        print("Gagal membaca riwayat barang keluar:", e)

def catat_barang_keluar(kode, nama, jumlah, stok_akhir, alasan):
    tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

    try:
        with open("data/barang_keluar.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode}|{nama}|{jumlah}|"
                f"{stok_akhir}|{alasan}\n"
            )

        print("Riwayat barang keluar berhasil dicatat.")

    except OSError as e:
        print("Gagal mencatat riwayat barang keluar:", e)

def catat_barang_masuk(kode, nama, jumlah, stok_akhir):
    tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

    try:
        with open("data/barang_masuk.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode}|{nama}|"
                f"{jumlah}|{stok_akhir}\n"
            )

        print("Riwayat barang masuk berhasil dicatat.")

    except OSError as e:
        print(f"Gagal mencatat riwayat barang masuk: {e}")

menu_gudang()