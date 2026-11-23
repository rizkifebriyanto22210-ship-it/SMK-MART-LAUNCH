from datetime import datetime


def daftar_akun():
    print("\n=== DAFTAR AKUN SMK MART ===")

    nama = input("Nama     : ")
    username = input("Username : ")
    password = input("Password : ")

    file = open("data/pengguna.txt", "r")
    isi = file.read()
    file.close()

    daftar_pengguna = isi.split("\n")

    for pengguna in daftar_pengguna:
        data = pengguna.split("|")

        if len(data) == 4 and data[1] == username:
            print("Username sudah digunakan!")
            return

    file = open("data/pengguna.txt", "a")
    file.write(nama + "|" + username + "|" + password + "|Pembeli\n")
    file.close()

    print("Pendaftaran berhasil!")
    print("Role: Pembeli")


keranjang = []
keranjang_kasir = []
pengguna_aktif = "Belum diketahui"


def catat_aktivitas(nama_file, aktivitas):
    """Menyimpan aktivitas berdasarkan role ke file TXT terpisah."""
    tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")
    try:
        with open("data/" + nama_file, "a", encoding="utf-8") as file:
            file.write(f"{tanggal}|{pengguna_aktif}|{aktivitas}\n")
    except OSError as e:
        print("Aktivitas gagal dicatat:", e)


def normalisasi_barang(data):
    """Format lama 5 kolom dianggap Aktif; format baru memiliki kolom status."""
    if len(data) == 5:
        data.append("Aktif")
    return data if len(data) == 6 else None


def buat_kode_barang():
    """Membuat kode BRG berikutnya berdasarkan nomor terbesar yang tersedia."""
    nomor_terbesar = 0
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            for baris in file:
                data = baris.strip().split("|")
                if len(data) >= 5 and data[0].upper().startswith("BRG"):
                    angka = data[0][3:]
                    if angka.isdigit():
                        nomor_terbesar = max(nomor_terbesar, int(angka))
    except FileNotFoundError:
        pass
    return "BRG" + str(nomor_terbesar + 1).zfill(3)


def login():
    global pengguna_aktif
    print("\n========== LOGIN SMK MART ==========")

    username = input("Username : ")
    password = input("Password : ")

    file = open("data/pengguna.txt", "r")
    isi = file.read()
    file.close()

    daftar_pengguna = isi.split("\n")

    for pengguna in daftar_pengguna:
        data = pengguna.split("|")

        
        if len(data) == 4:
            if data[1] == username and data[2] == password:
                pengguna_aktif = username
                print("\nLogin berhasil!")
                print("Selamat datang,", data[0])
                print("Role:", data[3])

                if data[3] == "Admin":
                    menu_admin()

                elif data[3] == "Pembeli":
                    menu_pembeli()

                elif data[3] == "Gudang":
                    menu_gudang()

                elif data[3] == "Kasir":
                    menu_kasir()

                else:
                    print("Role tidak dikenali.")

                return

    print("Username atau password salah!")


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


def menu_admin():
    while True:
        print("\n========== MENU ADMIN ==========")
        print("1. Kelola Akun")
        print("2. Kelola Barang")
        print("3. Laporan Penjualan")
        print("4. Laporan Aktivitas Gudang")
        print("5. Nonaktifkan Transaksi")
        print("6. Logout")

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
            nonaktifkan_transaksi()

        elif pilihan == "6":
            print("Logout berhasil.")
            break

        else:
            print("Pilihan tidak valid.")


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
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        print("-" * 82)
        print(f"{'Kode':<12}{'Nama Barang':<25}{'Harga':>12}{'Stok':>8}{'Min Stok':>12}{'Status':>13}")
        print("-" * 82)
        for barang in isi:
            data = normalisasi_barang(barang.strip().split("|"))
            if data and data[5] == "Aktif":
                print(f"{data[0]:<12}{data[1]:<25}{int(data[2]):>12,}{int(data[3]):>8}{int(data[4]):>12}{data[5]:>13}")
        print("-" * 82)
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")
    except ValueError:
        print("Ada data harga atau stok yang tidak valid.")


def cari_barang():
    print("\n========== CARI BARANG SMK MART ==========")
    kode_cari = input("Masukkan kode atau nama barang: ").strip().lower()
    ditemukan = False
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        for barang in isi:
            data = normalisasi_barang(barang.strip().split("|"))
            if data and data[5] == "Aktif" and (kode_cari == data[0].lower() or kode_cari in data[1].lower()):
                print("\nBarang ditemukan!")
                print("Kode Barang :", data[0])
                print("Nama Barang :", data[1])
                print(f"Harga       : Rp{int(data[2]):,}")
                print("Stok        :", data[3])
                print("Min Stok    :", data[4])
                ditemukan = True
        if not ditemukan:
            print("Barang tidak ditemukan atau sudah tidak aktif.")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")
    except ValueError:
        print("Data barang tidak valid.")


def tambah_keranjang():
    print("\n========== TAMBAH KE KERANJANG ==========")
    kode_cari = input("Masukkan kode barang: ").strip().upper()
    try:
        jumlah = int(input("Masukkan jumlah barang: "))
        if jumlah <= 0:
            print("Jumlah harus lebih dari 0.")
            return
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        for barang in isi:
            data = normalisasi_barang(barang.strip().split("|"))
            if data and data[0].upper() == kode_cari and data[5] == "Aktif":
                stok = int(data[3])
                if jumlah > stok:
                    print("Stok barang tidak mencukupi.")
                else:
                    keranjang.append([data[0], data[1], int(data[2]), jumlah])
                    print(data[1], "berhasil ditambahkan ke keranjang.")
                return
        print("Barang tidak ditemukan atau sudah tidak aktif.")
    except ValueError:
        print("Jumlah harus berupa angka bulat.")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")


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
    total = sum(barang[2] * barang[3] for barang in daftar_keranjang)
    while True:
        try:
            uang = int(input("Masukkan uang pembayaran (0 untuk batal): Rp"))
            if uang == 0:
                print("Pesanan dibatalkan.")
                return
            if uang < 0:
                print("Uang pembayaran tidak boleh negatif.")
            elif uang < total:
                print(f"Uang pembayaran tidak mencukupi. Uang kurang: Rp{total-uang:,}")
            else:
                break
        except ValueError:
            print("Masukkan angka bulat yang valid.")
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        daftar_barang = []
        for baris in isi:
            data = normalisasi_barang(baris.strip().split("|"))
            if data:
                daftar_barang.append(data)
        for barang in daftar_keranjang:
            jumlah_total = sum(item[3] for item in daftar_keranjang if item[0] == barang[0])
            cocok = next((data for data in daftar_barang if data[0] == barang[0] and data[5] == "Aktif"), None)
            if cocok is None:
                print("Barang", barang[1], "tidak ditemukan atau tidak aktif.")
                return
            if int(cocok[3]) < jumlah_total:
                print("Stok", cocok[1], "tidak mencukupi. Stok tersedia:", cocok[3])
                return
        for data in daftar_barang:
            jumlah_total = sum(item[3] for item in daftar_keranjang if item[0] == data[0])
            if jumlah_total and data[5] == "Aktif":
                data[3] = str(int(data[3]) - jumlah_total)
        tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")
        with open("data/riwayat.txt", "a", encoding="utf-8") as file:
            for barang in daftar_keranjang:
                subtotal = barang[2] * barang[3]
                file.write(f"{tanggal}|{barang[0]}|{barang[1]}|{barang[2]}|{barang[3]}|{subtotal}|{total}|Aktif\n")
        with open("data/gudang.txt", "w", encoding="utf-8") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")
        kembalian = uang - total
        print("\n" + "=" * 42)
        print("              SMK MART")
        print("           STRUK PEMBELIAN")
        print("=" * 42)
        print("Tanggal :", tanggal)
        print("-" * 42)
        for barang in daftar_keranjang:
            print(f"{barang[1]:<20}{barang[3]:>5}{barang[2]*barang[3]:>17,}")
        print("-" * 42)
        print(f"{'Total Belanja':<25}Rp{total:>14,}")
        print(f"{'Uang Bayar':<25}Rp{uang:>14,}")
        print(f"{'Kembalian':<25}Rp{kembalian:>14,}")
        print("=" * 42)
        print("     Terima kasih telah berbelanja!")
        print("=" * 42)
        if daftar_keranjang is keranjang_kasir:
            catat_aktivitas("kasir.txt", f"Memproses transaksi total Rp{total:,}")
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
        with open("data/riwayat.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        if not isi:
            print("Belum ada transaksi.")
            return
        print("-" * 120)
        print(f"{'Tanggal':<20}{'Kode':<10}{'Nama Barang':<22}{'Harga':>10}{'Jumlah':>8}{'Subtotal':>14}{'Total':>14}{'Status':>12}")
        print("-" * 120)
        for transaksi in isi:
            data = transaksi.strip().split("|")
            if len(data) == 7:
                data.append("Aktif")
            if len(data) == 8:
                print(f"{data[0]:<20}{data[1]:<10}{data[2]:<22}{int(data[3]):>10,}{int(data[4]):>8}{int(data[5]):>14,}{int(data[6]):>14,}{data[7]:>12}")
        print("-" * 120)
    except FileNotFoundError:
        print("Belum ada riwayat transaksi.")
    except ValueError:
        print("Data transaksi tidak valid.")


def barang_masuk():
    print("\n========== BARANG MASUK ==========")
    kode_cari = input("Masukkan kode barang: ").strip().upper()
    try:
        jumlah = int(input("Masukkan jumlah barang masuk: "))
        if jumlah <= 0:
            print("Jumlah barang harus lebih dari 0.")
            return
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        daftar_barang = []
        ditemukan = False
        nama_barang = ""
        stok_baru = 0
        for baris in isi:
            data = normalisasi_barang(baris.strip().split("|"))
            if not data:
                continue
            if data[0].upper() == kode_cari and data[5] == "Aktif":
                ditemukan = True
                nama_barang = data[1]
                stok_baru = int(data[3]) + jumlah
                data[3] = str(stok_baru)
            daftar_barang.append(data)
        if not ditemukan:
            print("Barang tidak ditemukan.")
            tambah = input("Mau menambahkan barang ke daftar? (y/n): ").strip().lower()
            if tambah != "y":
                return
            nama_barang = input("Nama barang: ").strip()
            if not nama_barang:
                print("Nama barang tidak boleh kosong.")
                return
            harga = int(input("Harga barang: Rp"))
            min_stok = int(input("Stok minimum: "))
            if harga <= 0 or min_stok < 0:
                print("Harga harus lebih dari 0 dan stok minimum tidak boleh negatif.")
                return
            kode_cari = buat_kode_barang()
            stok_baru = jumlah
            daftar_barang.append([kode_cari, nama_barang, str(harga), str(jumlah), str(min_stok), "Aktif"])
            print("Barang baru dibuat dengan kode:", kode_cari)
        with open("data/gudang.txt", "w", encoding="utf-8") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")
        print("Stok berhasil disimpan. Stok sekarang:", stok_baru)
        catat_barang_masuk(kode_cari, nama_barang, jumlah, stok_baru)
        catat_aktivitas("gudang_aktivitas.txt", f"Barang masuk {nama_barang} ({kode_cari}), jumlah {jumlah}, stok akhir {stok_baru}")
    except ValueError:
        print("Jumlah, harga, dan stok minimum harus berupa angka bulat.")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")
    except OSError as e:
        print("Terjadi kesalahan file:", e)


def tambah_barang():
    print("\n========== TAMBAH BARANG ==========")
    nama = input("Masukkan nama barang: ").strip()
    if not nama:
        print("Nama barang tidak boleh kosong.")
        return
    try:
        harga = int(input("Masukkan harga barang: Rp"))
        stok = int(input("Masukkan stok awal: "))
        min_stok = int(input("Masukkan stok minimum: "))
        if harga <= 0 or stok < 0 or min_stok < 0:
            print("Harga harus lebih dari 0, stok dan stok minimum tidak boleh negatif.")
            return
        kode = buat_kode_barang()
        with open("data/gudang.txt", "a", encoding="utf-8") as file:
            file.write(f"{kode}|{nama}|{harga}|{stok}|{min_stok}|Aktif\n")
        print("Barang berhasil ditambahkan!")
        print("Kode barang otomatis:", kode)
        catat_aktivitas("admin.txt", f"Menambahkan barang {nama} ({kode})")
    except ValueError:
        print("Harga dan stok harus berupa angka bulat.")
    except OSError as e:
        print("Gagal menyimpan barang:", e)


def edit_barang():
    print("\n========== EDIT BARANG ==========")
    kode_cari = input("Masukkan kode barang yang ingin diedit: ").strip().upper()
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        daftar_barang = []
        ditemukan = False
        for baris in isi:
            data = normalisasi_barang(baris.strip().split("|"))
            if not data:
                continue
            if data[0].upper() == kode_cari and data[5] == "Aktif":
                ditemukan = True
                print("Nama:", data[1], "| Harga:", data[2], "| Stok:", data[3], "| Min stok:", data[4])
                nama = input("Nama baru (Enter = tetap): ").strip()
                harga = input("Harga baru (Enter = tetap): ").strip()
                stok = input("Stok baru (Enter = tetap): ").strip()
                minimum = input("Stok minimum baru (Enter = tetap): ").strip()
                if nama:
                    data[1] = nama
                if harga:
                    if int(harga) <= 0:
                        print("Harga harus lebih dari 0.")
                        return
                    data[2] = str(int(harga))
                if stok:
                    if int(stok) < 0:
                        print("Stok tidak boleh negatif.")
                        return
                    data[3] = str(int(stok))
                if minimum:
                    if int(minimum) < 0:
                        print("Stok minimum tidak boleh negatif.")
                        return
                    data[4] = str(int(minimum))
            daftar_barang.append(data)
        if not ditemukan:
            print("Barang tidak ditemukan atau tidak aktif.")
            return
        with open("data/gudang.txt", "w", encoding="utf-8") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")
        print("Barang berhasil diperbarui!")
        catat_aktivitas("admin.txt", f"Mengedit barang {kode_cari}")
    except ValueError:
        print("Harga dan stok harus berupa angka bulat.")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")


def hapus_barang():
    print("\n========== NONAKTIFKAN BARANG ==========")
    kode_cari = input("Masukkan kode barang yang ingin dinonaktifkan: ").strip().upper()
    if not kode_cari:
        print("Kode barang tidak boleh kosong.")
        return
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        daftar_barang = []
        ditemukan = False
        for baris in isi:
            data = normalisasi_barang(baris.strip().split("|"))
            if not data:
                continue
            if data[0].upper() == kode_cari and data[5] == "Aktif":
                ditemukan = True
                print("Barang:", data[1], "| Kode:", data[0])
                if input("Yakin menonaktifkan barang? (y/n): ").strip().lower() == "y":
                    data[5] = "Tidak Aktif"
                else:
                    print("Proses dibatalkan.")
                    return
            daftar_barang.append(data)
        if not ditemukan:
            print("Barang tidak ditemukan atau sudah tidak aktif.")
            return
        with open("data/gudang.txt", "w", encoding="utf-8") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")
        print("Barang berhasil dinonaktifkan. Data tetap tersimpan.")
        catat_aktivitas("admin.txt", f"Menonaktifkan barang {kode_cari}")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")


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
        catat_aktivitas("admin.txt", f"Menghapus akun {username_cari}")

    except FileNotFoundError:
        print("File data/pengguna.txt tidak ditemukan.")


def lihat_laporan():
    print("\n========== LAPORAN PENJUALAN SMK MART ==========")
    try:
        with open("data/riwayat.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        if not isi:
            print("Belum ada transaksi penjualan.")
            return
        total_pendapatan = 0
        total_barang = 0
        print("-" * 95)
        print(f"{'Tanggal':<20}{'Kode':<10}{'Nama Barang':<22}{'Jumlah':>8}{'Subtotal':>15}{'Status':>12}")
        print("-" * 95)
        for transaksi in isi:
            data = transaksi.strip().split("|")
            if len(data) == 7:
                data.append("Aktif")
            if len(data) != 8:
                continue
            tanggal, kode, nama = data[0], data[1], data[2]
            jumlah, subtotal = int(data[4]), int(data[5])
            print(f"{tanggal:<20}{kode:<10}{nama:<22}{jumlah:>8}{subtotal:>15,}{data[7]:>12}")
            if data[7] == "Aktif":
                total_barang += jumlah
                total_pendapatan += subtotal
        print("-" * 95)
        print("Total barang terjual aktif:", total_barang)
        print(f"Total pendapatan aktif    : Rp{total_pendapatan:,}")
    except FileNotFoundError:
        print("File data/riwayat.txt belum ditemukan.")
    except ValueError:
        print("Data transaksi tidak valid.")


def tambah_keranjang_kasir():
    print("\n========== TAMBAH BARANG KASIR ==========")
    kode_cari = input("Masukkan kode barang: ").strip().upper()
    if not kode_cari:
        print("Kode barang tidak boleh kosong.")
        return
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        for barang in isi:
            data = normalisasi_barang(barang.strip().split("|"))
            if data and data[0].upper() == kode_cari and data[5] == "Aktif":
                nama, harga, stok = data[1], int(data[2]), int(data[3])
                print("Nama barang:", nama, "| Harga: Rp", f"{harga:,}", "| Stok:", stok)
                jumlah = int(input("Masukkan jumlah: "))
                if jumlah <= 0:
                    print("Jumlah harus lebih dari 0.")
                    return
                sudah = sum(item[3] for item in keranjang_kasir if item[0] == kode_cari)
                if jumlah + sudah > stok:
                    print("Jumlah melebihi stok yang tersedia.")
                    return
                keranjang_kasir.append([kode_cari, nama, harga, jumlah])
                print("Barang berhasil ditambahkan ke keranjang Kasir!")
                return
        print("Barang tidak ditemukan atau tidak aktif.")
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


def lihat_stok():
    print("\n=== LAPORAN STOK BARANG ===")
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            data_barang = file.readlines()
        if not data_barang:
            print("Data barang masih kosong.")
            return
        print("-" * 85)
        print(f"{'Kode':<10} {'Nama Barang':<25} {'Stok':<10} {'Min. Stok':<12} {'Status'}")
        print("-" * 85)
        ada_peringatan = False
        for baris in data_barang:
            data = normalisasi_barang(baris.strip().split("|"))
            if not data or data[5] != "Aktif":
                continue
            stok, minimum = int(data[3]), int(data[4])
            status = "STOK MINIMUM!" if stok <= minimum else "Aman"
            if stok <= minimum:
                ada_peringatan = True
            print(f"{data[0]:<10} {data[1]:<25} {stok:<10} {minimum:<12} {status}")
        print("-" * 85)
        print("\n=== PERINGATAN STOK MINIMUM ===")
        if ada_peringatan:
            for baris in data_barang:
                data = normalisasi_barang(baris.strip().split("|"))
                if data and data[5] == "Aktif" and int(data[3]) <= int(data[4]):
                    print(f"PERINGATAN: {data[1]} ({data[0]}) tersedia {data[3]} barang, batas minimum {data[4]}.")
        else:
            print("Semua stok barang berada di atas batas minimum.")
        kode = input("\nCari kode barang? (Enter untuk kembali): ").strip().upper()
        if kode:
            ada = any((d := normalisasi_barang(x.strip().split("|"))) and d[0].upper() == kode and d[5] == "Aktif" for x in data_barang)
            if not ada:
                print("Barang tidak ditemukan.")
                tambah = input("Mau menambahkan barang ke daftar? (y/n): ").strip().lower()
                if tambah == "y":
                    nama = input("Nama barang: ").strip()
                    harga = int(input("Harga barang: Rp"))
                    stok = int(input("Stok awal: "))
                    minimum = int(input("Stok minimum: "))
                    if not nama or harga <= 0 or stok < 0 or minimum < 0:
                        print("Data barang tidak valid.")
                        return
                    kode_baru = buat_kode_barang()
                    with open("data/gudang.txt", "a", encoding="utf-8") as file:
                        file.write(f"{kode_baru}|{nama}|{harga}|{stok}|{minimum}|Aktif\n")
                    print("Barang berhasil ditambahkan dengan kode:", kode_baru)
                    catat_aktivitas("gudang_aktivitas.txt", f"Menambahkan barang baru {nama} ({kode_baru}) dari pencarian stok")
    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")
    except ValueError:
        print("Data stok/harga harus berupa angka bulat.")
    except OSError as e:
        print("Gagal membaca atau menyimpan stok:", e)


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


def barang_keluar():
    print("\n========== BARANG KELUAR ==========")
    kode_cari = input("Masukkan kode barang: ").strip().upper()
    if not kode_cari:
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
    if not alasan:
        print("Alasan tidak boleh kosong.")
        return
    try:
        with open("data/gudang.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        daftar = []
        ditemukan = False
        nama, stok_baru = "", 0
        for baris in isi:
            data = normalisasi_barang(baris.strip().split("|"))
            if not data:
                continue
            if data[0].upper() == kode_cari and data[5] == "Aktif":
                if ditemukan:
                    print("Kode barang terduplikasi.")
                    return
                stok_lama = int(data[3])
                if jumlah > stok_lama:
                    print("Stok tidak mencukupi. Stok tersedia:", stok_lama)
                    return
                nama = data[1]
                stok_baru = stok_lama - jumlah
                data[3] = str(stok_baru)
                ditemukan = True
            daftar.append(data)
        if not ditemukan:
            print("Barang tidak ditemukan atau tidak aktif.")
            return
        with open("data/gudang.txt", "w", encoding="utf-8") as file:
            for data in daftar:
                file.write("|".join(data) + "\n")
        print("Barang keluar berhasil. Stok sekarang:", stok_baru)
        catat_barang_keluar(kode_cari, nama, jumlah, stok_baru, alasan)
        catat_aktivitas("gudang_aktivitas.txt", f"Barang keluar {nama} ({kode_cari}), jumlah {jumlah}, alasan {alasan}, stok akhir {stok_baru}")
    except (ValueError, FileNotFoundError) as e:
        print("Data barang tidak valid atau file gudang tidak ditemukan:", e)
    except OSError as e:
        print("Terjadi kesalahan file:", e)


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


def nonaktifkan_transaksi():
    print("\n========== NONAKTIFKAN TRANSAKSI ==========")
    tanggal_cari = input("Masukkan tanggal transaksi persis seperti di riwayat: ").strip()
    kode_cari = input("Masukkan kode barang dalam transaksi: ").strip().upper()
    if not tanggal_cari or not kode_cari:
        print("Tanggal dan kode barang wajib diisi.")
        return
    try:
        with open("data/riwayat.txt", "r", encoding="utf-8") as file:
            isi = file.readlines()
        hasil = []
        ditemukan = False
        for baris in isi:
            data = baris.strip().split("|")
            if len(data) == 7:
                data.append("Aktif")
            if len(data) == 8 and data[0] == tanggal_cari and data[1].upper() == kode_cari and data[7] == "Aktif":
                data[7] = "Tidak Aktif"
                ditemukan = True
            hasil.append("|".join(data) + "\n")
        if not ditemukan:
            print("Transaksi aktif dengan tanggal dan kode tersebut tidak ditemukan.")
            return
        if input("Yakin menonaktifkan catatan transaksi? (y/n): ").strip().lower() != "y":
            print("Proses dibatalkan.")
            return
        with open("data/riwayat.txt", "w", encoding="utf-8") as file:
            file.writelines(hasil)
        print("Transaksi dinonaktifkan. Catatan tetap tersimpan di riwayat.")
        catat_aktivitas("admin.txt", f"Menonaktifkan transaksi {tanggal_cari}, kode {kode_cari}")
    except OSError as e:
        print("Gagal memperbarui riwayat transaksi:", e)


print("===================================")
print("             SMK MART")
print("===================================")

while True:
    print("\nMENU UTAMA")
    print("1. Login")
    print("2. Daftar Akun")
    print("3. Keluar")

    pilihan = input("Pilih menu: ")

    if pilihan == "1":
        login()

    elif pilihan == "2":
        daftar_akun()

    elif pilihan == "3":
        print("Terima kasih telah menggunakan SMK MART.")
        break

    else:
        print("Pilihan tidak valid.")
