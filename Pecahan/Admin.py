def menu_admin():
    while True:
        print("\n========== MENU ADMIN ==========")
        print("1. Kelola Akun")
        print("2. Kelola Barang")
        print("3. Laporan Penjualan")
        print("4. Laporan Aktivitas Gudang")
        print("5. Logout")

        pilihan = input("Pilih menu: ")

        if pilihan == "1":
            kelola_akun()

        elif pilihan == "2":
            print("\n=== KELOLA BARANG ===")
            print("1. Tambah Barang")
            print("2. Edit Barang")
            print("3. Hapus Barang")

            pilihan_barang = input("Pilih menu: ")

            if pilihan_barang == "1":
                tambah_barang()

            elif pilihan_barang == "2":
                edit_barang()

            elif pilihan_barang == "3":
                hapus_barang()

            else:
                print("Pilihan tidak valid.")

        elif pilihan == "3":
            lihat_laporan()

        elif pilihan == "4":
            laporan_aktivitas_gudang()

        elif pilihan == "5":
            print("Logout berhasil.")
            break

        else:
            print("Pilihan tidak valid.")


def kelola_akun():
    while True:
        print("\n========== KELOLA AKUN ==========")
        print("1. Lihat Akun")
        print("2. Hapus Akun")
        print("3. Kembali")

        pilihan_akun = input("Pilih menu: ")

        if pilihan_akun == "1":
            lihat_akun()

        elif pilihan_akun == "2":
            hapus_akun()

        elif pilihan_akun == "3":
            break

        else:
            print("Pilihan tidak valid.")

def lihat_akun():
    print("\n========== DAFTAR AKUN ==========")

    try:
        file = open("data/pengguna.txt", "r")
        isi = file.readlines()
        file.close()

        if len(isi) == 0:
            print("Belum ada akun terdaftar.")
            return

        print("-" * 65)
        print(f"{'Nama':<22}{'Username':<18}{'Role':<15}")
        print("-" * 65)

        for pengguna in isi:
            data = pengguna.strip().split("|")

            if len(data) == 4:
                print(f"{data[0]:<22}{data[1]:<18}{data[3]:<15}")

        print("-" * 65)

    except FileNotFoundError:
        print("File data/pengguna.txt tidak ditemukan.")

def hapus_akun():
    print("\n========== HAPUS AKUN ==========")

    username_cari = input("Masukkan username akun yang ingin dihapus: ").strip()

    if username_cari == "":
        print("Username tidak boleh kosong.")
        return

    try:
        file = open("data/pengguna.txt", "r")
        isi = file.readlines()
        file.close()

        daftar_pengguna = []
        ditemukan = False

        for pengguna in isi:
            data = pengguna.strip().split("|")

            if len(data) == 4:
                if data[1] == username_cari:
                    ditemukan = True

                    print("\nAkun yang akan dihapus:")
                    print("Nama     :", data[0])
                    print("Username :", data[1])
                    print("Role     :", data[3])

                    if data[3] == "Admin":
                        print("Akun Admin tidak boleh dihapus melalui fitur ini.")
                        return

                else:
                    daftar_pengguna.append(pengguna)

            else:
                daftar_pengguna.append(pengguna)

        if ditemukan == False:
            print("Akun tidak ditemukan.")
            return

        konfirmasi = input("Yakin ingin menghapus akun ini? (y/n): ").strip().lower()

        if konfirmasi != "y":
            print("Penghapusan akun dibatalkan.")
            return

        file = open("data/pengguna.txt", "w")

        for pengguna in daftar_pengguna:
            file.write(pengguna)

        file.close()

        print("Akun berhasil dihapus!")

    except FileNotFoundError:
        print("File data/pengguna.txt tidak ditemukan.")

def tambah_barang():
    print("\n========== TAMBAH BARANG ==========")

    kode = input("Masukkan kode barang: ").strip().upper()
    nama = input("Masukkan nama barang: ").strip()

    if kode == "" or nama == "":
        print("Kode dan nama barang tidak boleh kosong.")
        return

    try:
        harga = int(input("Masukkan harga barang: Rp"))
        stok = int(input("Masukkan stok awal: "))
        min_stok = int(input("Masukkan stok minimum: "))

        if harga <= 0 or stok < 0 or min_stok < 0:
            print("Harga harus lebih dari 0, stok dan stok minimum tidak boleh negatif.")
            return

        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5 and data[0].upper() == kode:
                print("Kode barang sudah terdaftar.")
                return

        file = open("data/gudang.txt", "a")
        file.write(
            kode + "|" +
            nama + "|" +
            str(harga) + "|" +
            str(stok) + "|" +
            str(min_stok) + "\n"
        )
        file.close()

        print("Barang berhasil ditambahkan!")

    except ValueError:
        print("Harga dan stok harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def edit_barang():
    print("\n========== EDIT BARANG ==========")

    kode_cari = input("Masukkan kode barang yang ingin diedit: ").strip().upper()

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        daftar_barang = []
        ditemukan = False

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                if data[0].upper() == kode_cari:
                    ditemukan = True

                    print("\nData barang saat ini:")
                    print("Kode          :", data[0])
                    print("Nama          :", data[1])
                    print("Harga         : Rp", data[2])
                    print("Stok          :", data[3])
                    print("Stok minimum  :", data[4])

                    print("\nMasukkan data baru.")
                    print("Tekan Enter jika ingin mempertahankan data lama.")

                    nama_baru = input("Nama barang baru: ").strip()
                    harga_baru = input("Harga baru: ").strip()
                    stok_baru = input("Stok baru: ").strip()
                    min_stok_baru = input("Stok minimum baru: ").strip()

                    if nama_baru != "":
                        data[1] = nama_baru

                    if harga_baru != "":
                        harga = int(harga_baru)
                        if harga <= 0:
                            print("Harga harus lebih dari 0.")
                            return
                        data[2] = str(harga)

                    if stok_baru != "":
                        stok = int(stok_baru)
                        if stok < 0:
                            print("Stok tidak boleh negatif.")
                            return
                        data[3] = str(stok)

                    if min_stok_baru != "":
                        min_stok = int(min_stok_baru)
                        if min_stok < 0:
                            print("Stok minimum tidak boleh negatif.")
                            return
                        data[4] = str(min_stok)

                daftar_barang.append(data)

        if ditemukan == False:
            print("Barang tidak ditemukan.")
            return

        file = open("data/gudang.txt", "w")

        for data in daftar_barang:
            file.write("|".join(data) + "\n")

        file.close()

        print("\nBarang berhasil diperbarui!")

    except ValueError:
        print("Harga dan stok harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def hapus_barang():
    print("\n========== HAPUS BARANG ==========")

    kode_cari = input("Masukkan kode barang yang ingin dihapus: ").strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        file = open("data/gudang.txt", "r")
        isi = file.readlines()
        file.close()

        daftar_barang = []
        ditemukan = False

        for barang in isi:
            data = barang.strip().split("|")

            if len(data) == 5:
                if data[0].upper() == kode_cari:
                    ditemukan = True
                    print("\nBarang yang akan dihapus:")
                    print("Kode  :", data[0])
                    print("Nama  :", data[1])
                    print("Harga : Rp", data[2])
                    print("Stok  :", data[3])
                else:
                    daftar_barang.append(data)

        if ditemukan == False:
            print("Barang tidak ditemukan.")
            return

        konfirmasi = input("Yakin ingin menghapus barang ini? (y/n): ").strip().lower()

        if konfirmasi != "y":
            print("Penghapusan barang dibatalkan.")
            return

        file = open("data/gudang.txt", "w")

        for data in daftar_barang:
            file.write("|".join(data) + "\n")

        file.close()

        print("Barang berhasil dihapus!")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

def lihat_laporan():
    print("\n========== LAPORAN PENJUALAN SMK MART ==========")

    try:
        file = open("data/riwayat.txt", "r")
        isi = file.readlines()
        file.close()

        if len(isi) == 0:
            print("Belum ada transaksi penjualan.")
            return

        total_pendapatan = 0
        total_barang = 0

        print("-" * 90)
        print(f"{'Tanggal':<20}{'Kode':<10}{'Nama Barang':<22}{'Jumlah':>8}{'Subtotal':>15}")
        print("-" * 90)

        for transaksi in isi:
            data = transaksi.strip().split("|")

            if len(data) == 7:
                tanggal = data[0]
                kode = data[1]
                nama = data[2]
                jumlah = int(data[4])
                subtotal = int(data[5])

                total_barang = total_barang + jumlah
                total_pendapatan = total_pendapatan + subtotal

                print(
                    f"{tanggal:<20}{kode:<10}{nama:<22}"
                    f"{jumlah:>8}{subtotal:>15,}"
                )

        print("-" * 90)
        print("Total barang terjual :", total_barang)
        print(f"Total pendapatan     : Rp{total_pendapatan:,}")
        print("-" * 90)

    except FileNotFoundError:
        print("File data/riwayat.txt belum ditemukan.")

    except ValueError:
        print("Data transaksi tidak valid.")

def laporan_aktivitas_gudang():
    print("\n========== LAPORAN AKTIVITAS GUDANG ==========")

    total_barang_masuk = 0
    total_barang_keluar = 0

    try:
        with open("data/barang_masuk.txt", "r") as file:
            data_masuk = file.readlines()

        for baris in data_masuk:
            data = baris.strip().split("|")

            if len(data) == 5:
                try:
                    total_barang_masuk += int(data[3])
                except ValueError:
                    continue

    except FileNotFoundError:
        data_masuk = []

    try:
        with open("data/barang_keluar.txt", "r") as file:
            data_keluar = file.readlines()

        for baris in data_keluar:
            data = baris.strip().split("|")

            if len(data) == 6:
                try:
                    total_barang_keluar += int(data[3])
                except ValueError:
                    continue

    except FileNotFoundError:
        data_keluar = []

    print("\n--- RINGKASAN AKTIVITAS ---")
    print("Total jumlah barang masuk :", total_barang_masuk)
    print("Total jumlah barang keluar:", total_barang_keluar)

    print("\n--- STOK BARANG SAAT INI ---")

    try:
        with open("data/gudang.txt", "r") as file:
            data_stok = file.readlines()

        if len(data_stok) == 0:
            print("Belum ada data barang.")

        else:
            print("-" * 65)
            print(
                f"{'Kode':<10} {'Nama Barang':<25} "
                f"{'Stok':<10} {'Min. Stok':<10}"
            )
            print("-" * 65)

            for baris in data_stok:
                data = baris.strip().split("|")

                if len(data) != 5:
                    continue

                try:
                    stok = int(data[3])
                    min_stok = int(data[4])
                except ValueError:
                    continue

                print(
                    f"{data[0]:<10} {data[1]:<25} "
                    f"{stok:<10} {min_stok:<10}"
                )

            print("-" * 65)

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    print("\n--- RIWAYAT BARANG MASUK ---")

    if len(data_masuk) == 0:
        print("Belum ada riwayat barang masuk.")
    else:
        for baris in data_masuk:
            data = baris.strip().split("|")

            if len(data) == 5:
                print(
                    f"Tanggal: {data[0]} | "
                    f"Barang: {data[2]} | "
                    f"Jumlah: {data[3]}"
                )

    print("\n--- RIWAYAT BARANG KELUAR ---")

    if len(data_keluar) == 0:
        print("Belum ada riwayat barang keluar.")
    else:
        for baris in data_keluar:
            data = baris.strip().split("|")

            if len(data) == 6:
                print(
                    f"Tanggal: {data[0]} | "
                    f"Barang: {data[2]} | "
                    f"Jumlah: {data[3]} | "
                    f"Alasan: {data[5]}"
                )

    print("\n========== LAPORAN SELESAI ==========")

menu_admin()