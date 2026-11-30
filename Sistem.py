from datetime import datetime

import msvcrt

def validasi_data_barang(data):
    """
    Memvalidasi data gudang dengan format 9 kolom.
    Data lama 8 kolom otomatis diberi barcode kosong.
    """

    if len(data) == 8:
        data.append("")

    return len(data) == 9

DAFTAR_KATEGORI = [
    "Makanan Instan",
    "Snack dan Keripik",
    "Minuman",
    "Biskuit dan Wafer",
    "Roti dan Makanan Ringan",
    "Perlengkapan Mandi",
    "Perlengkapan Rumah Tangga",
    "Alat Tulis",
    "Bumbu dan Bahan Dapur",
    "Susu dan Produk Sarapan"
]

def input_password(prompt="Password : "):
    print(prompt, end="", flush=True)
    password = ""

    while True:
        karakter = msvcrt.getwch()

        if karakter == "\r":
            print()
            break

        elif karakter == "\b":
            if len(password) > 0:
                password = password[:-1]
                print("\b \b", end="", flush=True)

        elif karakter in ("\x00", "\xe0"):
            msvcrt.getwch()

        else:
            password += karakter
            print("*", end="", flush=True)

    return password


def daftar_akun():
    print("\n========== DAFTAR AKUN SMK MART ==========")
    print("1. Admin")
    print("2. Gudang")
    print("3. Kasir")

    pilihan = input("Pilih role: ")

    if pilihan == "1":
        role = "Admin"
        nama_file = "data/admin.txt"
    elif pilihan == "2":
        role = "Gudang"
        nama_file = "data/gudang_akun.txt"
    elif pilihan == "3":
        role = "Kasir"
        nama_file = "data/kasir.txt"
    else:
        print("Pilihan tidak valid!")
        return

    nama = input("Nama     : ")
    username = input("Username : ")
    password = input_password("Password : ")

    if nama == "" or username == "" or password == "":
        print("Semua data harus diisi!")
        return

    daftar_file = [
        "data/admin.txt",
        "data/gudang_akun.txt",
        "data/kasir.txt"
    ]

    for file_akun in daftar_file:
        file = open(file_akun, "r")
        isi = file.read()
        file.close()

        daftar_pengguna = isi.split("\n")

        for pengguna in daftar_pengguna:
            data = pengguna.split("|")

            if len(data) == 4 or len(data) == 5:
                if data[1] == username:
                    print("Username sudah pernah digunakan!")
                    return

    file = open(nama_file, "a")
    file.write(
        nama + "|" + username + "|" +
        password + "|" + role + "|Aktif\n"
    )
    file.close()

    print("\nPendaftaran berhasil!")
    print("Nama:", nama)
    print("Username:", username)
    print("Role:", role)
    print("Status: Aktif")


keranjang = []
keranjang_kasir = []

nama_pengguna_aktif = ""
role_aktif = ""


def login():
    global nama_pengguna_aktif, role_aktif

    print("\n========== LOGIN SMK MART ==========")

    username = input("Username : ").strip()
    password = input_password("Password : ")

    daftar_file = [
        "data/admin.txt",
        "data/gudang_akun.txt",
        "data/kasir.txt"
    ]

    for nama_file in daftar_file:
        try:
            with open(nama_file, "r") as file:
                isi = file.read()
        except FileNotFoundError:
            continue
        except OSError as e:
            print("Gagal membaca file akun:", e)
            return

        daftar_pengguna = isi.split("\n")

        for pengguna in daftar_pengguna:
            data = pengguna.strip().split("|")

            if len(data) == 4 or len(data) == 5:
                status = "Aktif"

                if len(data) == 5:
                    status = data[4]

                if data[1] == username and data[2] == password:

                    if status == "Tidak Aktif":
                        print("Akun kamu sudah tidak aktif!")
                        return

                    nama_pengguna_aktif = data[0]
                    role_aktif = data[3]

                    print("\nLogin berhasil!")
                    print("Selamat datang,", nama_pengguna_aktif)
                    print("Role:", role_aktif)

                    if role_aktif == "Admin":
                        catat_aktivitas(
                            "data/admin_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Login"
                        )
                        menu_admin()

                    elif role_aktif == "Gudang":
                        catat_aktivitas(
                            "data/gudang_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Login"
                        )
                        menu_gudang()

                    elif role_aktif == "Kasir":
                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Login"
                        )
                        menu_kasir()

                    return

    print("Username atau password salah!")


def menu_admin():
    while True:
        print("\n========== MENU ADMIN ==========")
        print("1. Kelola Akun")
        print("2. Kelola Barang")
        print("3. Laporan Penjualan")
        print("4. Laporan Seluruh Aktivitas")
        print("5. Logout")

        pilihan = input("Pilih menu: ").strip()

        if pilihan == "1":
            kelola_akun()

        elif pilihan == "2":
            while True:
                print("\n========== KELOLA BARANG ==========")
                print("1. Lihat Semua Barang")
                print("2. Tambah Barang")
                print("3. Edit Barang")
                print("4. Nonaktifkan Barang")
                print("5. Aktifkan Barang")
                print("6. Riwayat Perubahan Harga")
                print("7. Kembali")

                pilih_barang = input("Pilih menu: ").strip()

                if pilih_barang == "1":
                    lihat_semua_barang()

                elif pilih_barang == "2":
                    tambah_barang()

                elif pilih_barang == "3":
                    edit_barang()

                elif pilih_barang == "4":
                    hapus_barang()

                elif pilih_barang == "5":
                    aktifkan_barang()

                elif pilih_barang == "6":
                    lihat_riwayat_harga()

                elif pilih_barang == "7":
                    break

                else:
                    print("Pilihan tidak valid!")

        elif pilihan == "3":
            lihat_laporan()

        elif pilihan == "4":
            lihat_semua_aktivitas()

        elif pilihan == "5":
            print("Admin berhasil logout.")

            catat_aktivitas(
                "data/admin_aktivitas.txt",
                nama_pengguna_aktif,
                "Logout"
            )
            break

        else:
            print("Pilihan tidak valid!")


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
        print("2. Transaksi Penjualan")
        print("3. Riwayat Transaksi")
        print("4. Logout")

        pilihan = input("Pilih menu: ").strip()

        if pilihan == "1":
            lihat_barang()

        elif pilihan == "2":
            transaksi_penjualan()

        elif pilihan == "3":
            lihat_riwayat_transaksi()

        elif pilihan == "4":
            catat_aktivitas(
                "data/kasir_aktivitas.txt",
                nama_pengguna_aktif,
                "Logout"
            )

            print("Berhasil logout dari akun Kasir.")
            break

        else:
            print("Pilihan tidak valid.")




def lihat_barang():
    print("\n========== DAFTAR BARANG SMK MART ==========")
    print("\nPILIH KATEGORI BARANG")
    print("0. Semua Kategori")

    for i, kategori in enumerate(DAFTAR_KATEGORI, start=1):
        print(f"{i}. {kategori}")

    try:
        pilihan = int(input("\nPilih kategori: "))

        if pilihan < 0 or pilihan > len(DAFTAR_KATEGORI):
            print("Pilihan kategori tidak tersedia.")
            return

    except ValueError:
        print("Masukkan angka yang valid.")
        return

    if pilihan == 0:
        kategori_dipilih = "Semua Kategori"
    else:
        kategori_dipilih = DAFTAR_KATEGORI[pilihan - 1]

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        kata_cari = input(
            "\nCari berdasarkan kode/nama/barcode (Enter untuk semua): "
        ).strip().lower()

        daftar_per_kategori = {}

        for kategori in DAFTAR_KATEGORI:
            daftar_per_kategori[kategori] = []

        for barang in isi:
            data = barang.rstrip("\n").split("|")

            if len(data) not in (8, 9):
                print("Ada data barang dengan format tidak valid.")
                continue

            # Mendukung data lama 8 kolom.
            if len(data) == 8:
                data.append("")

            if data[5] != "Aktif":
                continue

            kategori = data[7]
            kode = data[0]
            nama = data[1]
            barcode = data[8]

            if pilihan != 0 and kategori != kategori_dipilih:
                continue

            if (
                kata_cari == ""
                or kata_cari in kode.lower()
                or kata_cari in nama.lower()
                or kata_cari in barcode.lower()
            ):
                if kategori not in daftar_per_kategori:
                    daftar_per_kategori[kategori] = []

                daftar_per_kategori[kategori].append(data)

        ada_barang = False

        for kategori, daftar in daftar_per_kategori.items():
            if len(daftar) == 0:
                continue

            print(f"\n[KATEGORI: {kategori.upper()}]")
            print("-" * 110)

            print(
                f"{'Kode':<12}"
                f"{'Nama Barang':<27}"
                f"{'Harga':>14}"
                f"{'Stok':>10}"
                f"{'Min Stok':>12}"
                f"{'Barcode':>25}"
            )

            print("-" * 110)

            for data in daftar:
                print(
                    f"{data[0]:<12}"
                    f"{data[1]:<27}"
                    f"{int(data[2]):>14,}"
                    f"{int(data[3]):>10}"
                    f"{int(data[4]):>12}"
                    f"{data[8]:>25}"
                )

                ada_barang = True

            print("-" * 110)

        if not ada_barang:
            print("Barang tidak ditemukan.")

    except ValueError:
        print("Data barang tidak valid.")

    except FileNotFoundError:
        print("File data/gudang.txt belum ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)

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


def lihat_riwayat_transaksi():
    print("\n========== RIWAYAT TRANSAKSI SMK MART ==========")

    try:
        with open("data/riwayat.txt", "r") as file:
            isi = file.readlines()

        ada_transaksi = False

        print("-" * 105)
        print(f"{'Tanggal':<20}{'Kode':<10}{'Nama Barang':<22}{'Harga':>10}{'Jumlah':>8}{'Subtotal':>14}{'Total':>14}")
        print("-" * 105)

        for transaksi in isi:
            data = transaksi.strip().split("|")

            if len(data) == 7 or len(data) == 8:
                status = "Aktif"

                if len(data) == 8:
                    status = data[7]

                if status == "Aktif":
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

                    ada_transaksi = True

        if ada_transaksi == False:
            print("Belum ada transaksi aktif.")

        print("-" * 105)

    except FileNotFoundError:
        print("Belum ada riwayat transaksi.")

    except ValueError:
        print("Data riwayat transaksi tidak valid.")

def barang_masuk():
    from decimal import Decimal

    print("\n========== BARANG MASUK ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        jumlah_dus = int(input("Masukkan jumlah dus: "))
        isi_per_dus = int(input("Masukkan isi pcs per dus: "))
        harga_dus = int(input("Masukkan harga beli per dus: "))

        if jumlah_dus <= 0 or isi_per_dus <= 0 or harga_dus <= 0:
            print("Jumlah dus, isi per dus, dan harga harus lebih dari 0.")
            return

        jumlah = jumlah_dus * isi_per_dus
        modal_per_pcs = Decimal(harga_dus) / Decimal(isi_per_dus)

        print("\n========== RINCIAN PEMBELIAN ==========")
        print("Jumlah Dus       :", jumlah_dus)
        print("Isi per Dus      :", isi_per_dus, "pcs")
        print("Total Barang     :", jumlah, "pcs")
        print(f"Harga per Dus    : Rp{harga_dus:,}")
        print(f"Modal per Pcs    : Rp{modal_per_pcs:,.2f}")
        print(f"Total Pembelian  : Rp{harga_dus * jumlah_dus:,}")

        # Membaca data gudang.
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        # Membaca data restock.
        with open("data/restock.txt", "r") as file:
            isi_restock = file.readlines()

        daftar_barang = []
        ditemukan = False
        barang_tidak_aktif = False

        nama_barang = ""
        stok_baru = 0

        for barang in isi:
            data = barang.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Ada data barang yang formatnya tidak valid.")
                print("Data gudang tidak diubah.")
                return

            if data[0].strip().upper() == kode_cari:

                if data[5].strip().lower() in ("nonaktif", "tidak aktif"):
                    barang_tidak_aktif = True

                elif data[5].strip().lower() == "aktif":

                    if ditemukan:
                        print("Kode barang ditemukan lebih dari satu kali.")
                        return

                    ditemukan = True
                    nama_barang = data[1]

                    try:
                        stok_lama = int(data[3])

                    except ValueError:
                        print("Data stok tidak valid.")
                        return

                    if stok_lama < 0:
                        print("Data stok tidak valid.")
                        return

                    stok_baru = stok_lama + jumlah
                    data[3] = str(stok_baru)

                    print("\nNama Barang      :", nama_barang)
                    print("Stok Sebelumnya  :", stok_lama)
                    print("Jumlah Masuk     :", jumlah, "pcs")
                    print("Stok Setelahnya  :", stok_baru)

            daftar_barang.append(data)

        if barang_tidak_aktif:
            print("Barang tersebut berstatus Nonaktif.")
            print("Aktifkan barang terlebih dahulu melalui menu Admin.")
            return

        if ditemukan == False:
            print("Barang tidak ditemukan di daftar stok.")

            pilihan = input(
                "Apakah kamu ingin menambahkan barang baru? (y/n): "
            ).strip().lower()

            if pilihan == "y":
                tambah_barang()

            elif pilihan == "n":
                print("Kembali ke menu Gudang.")

            else:
                print("Pilihan tidak valid.")

            return

        # Memeriksa format data restock.
        for baris in isi_restock:

            if baris.strip() == "":
                continue

            data_restock = baris.strip().split("|")

            if data_restock[0] == "tanggal":
                continue

            if len(data_restock) != 9:
                print("Format data restock tidak valid.")
                print("Barang masuk dibatalkan.")
                return

            try:
                int(data_restock[3])
                int(data_restock[4])
                int(data_restock[5])
                int(data_restock[6])
                Decimal(data_restock[7])

            except ValueError:
                print("Ada angka yang tidak valid di file restock.txt.")
                return

        # Konfirmasi barang masuk.
        konfirmasi = input(
            "\nYakin ingin menyimpan barang masuk? (y/n): "
        ).strip().lower()

        if konfirmasi == "n":
            print("Barang masuk dibatalkan.")
            return

        elif konfirmasi != "y":
            print("Pilihan tidak valid.")
            return

        tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

        # Menambahkan kelompok pembelian baru.
        with open("data/restock.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode_cari}|{nama_barang}|"
                f"{jumlah}|{jumlah}|{harga_dus}|"
                f"{isi_per_dus}|{modal_per_pcs}|RESTOCK\n"
            )

        # Memperbarui stok keseluruhan.
        # Seluruh 9 kolom tetap dipertahankan.
        with open("data/gudang.txt", "w") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")

        # Menyimpan riwayat barang masuk.
        with open("data/riwayat_barang_masuk.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode_cari}|{nama_barang}|"
                f"{jumlah}|{stok_baru}|{modal_per_pcs}\n"
            )

        # Mencatat aktivitas Gudang.
        catat_aktivitas(
            "data/gudang_aktivitas.txt",
            nama_pengguna_aktif,
            "Barang masuk " + kode_cari + " - " + nama_barang
            + " sebanyak " + str(jumlah)
            + " pcs | " + str(jumlah_dus) + " dus"
            + " | Modal per pcs: Rp" + str(modal_per_pcs)
        )

        print("\nBarang masuk berhasil!")
        print("Nama Barang      :", nama_barang)
        print("Jumlah Dus       :", jumlah_dus)
        print("Isi per Dus      :", isi_per_dus, "pcs")
        print("Total Masuk      :", jumlah, "pcs")
        print("Stok Sekarang    :", stok_baru)
        print(f"Harga per Dus    : Rp{harga_dus:,}")
        print(f"Modal per Pcs    : Rp{modal_per_pcs:,.2f}")
        print(f"Total Pembelian  : Rp{harga_dus * jumlah_dus:,}")

    except ValueError:
        print("Jumlah dus, isi per dus, dan harga harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt atau data/restock.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)


def tambah_barang():
    print("\n========== TAMBAH BARANG ==========")

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        nomor_terakhir = 0
        daftar_kode = []
        daftar_barcode = []

        # Periksa seluruh barang yang sudah tersimpan.
        for barang in isi:
            data = barang.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Ada data barang yang formatnya tidak valid.")
                return

            kode_lama = data[0].strip().upper()
            barcode_lama = data[8].strip()

            if kode_lama.startswith("BRG"):
                nomor = kode_lama[3:]

                if nomor.isdigit():
                    nomor = int(nomor)
                    daftar_kode.append(kode_lama)

                    if nomor > nomor_terakhir:
                        nomor_terakhir = nomor

            if barcode_lama:
                daftar_barcode.append(barcode_lama)

        # Buat kode barang otomatis.
        nomor_berikutnya = nomor_terakhir + 1
        kode = "BRG" + str(nomor_berikutnya).zfill(3)

        while kode in daftar_kode:
            nomor_berikutnya += 1
            kode = "BRG" + str(nomor_berikutnya).zfill(3)

        print("Kode Barang Otomatis:", kode)

        # Input nama.
        nama = input("Masukkan nama barang: ").strip()

        if not nama or "|" in nama:
            print("Nama barang tidak valid.")
            return

        # Input harga dan stok.
        harga = int(input("Masukkan harga jual: Rp"))
        harga_modal = int(input("Masukkan harga modal: Rp"))
        stok = int(input("Masukkan stok awal: "))
        min_stok = int(input("Masukkan stok minimum: "))

        if harga <= 0 or harga_modal <= 0:
            print("Harga harus lebih dari 0.")
            return

        if stok < 0 or min_stok < 0:
            print("Stok tidak boleh negatif.")
            return

        # Pilih kategori.
        print("\n========== PILIH KATEGORI ==========")

        for i, kategori in enumerate(DAFTAR_KATEGORI, start=1):
            print(f"{i}. {kategori}")

        pilihan = input("Pilih nomor kategori: ").strip()

        if not pilihan.isdigit():
            print("Pilihan kategori harus berupa angka.")
            return

        nomor_kategori = int(pilihan)

        if nomor_kategori < 1 or nomor_kategori > len(DAFTAR_KATEGORI):
            print("Nomor kategori tidak tersedia.")
            return

        kategori = DAFTAR_KATEGORI[nomor_kategori - 1]

        # Input barcode.
        barcode = input(
            "Scan/masukkan barcode (Enter jika belum ada): "
        ).strip()

        if "|" in barcode:
            print("Barcode tidak valid.")
            return

        if barcode and barcode in daftar_barcode:
            print("Barcode sudah digunakan barang lain.")
            return

        # Konfirmasi.
        print("\n========== KONFIRMASI BARANG ==========")
        print("Kode Barang  :", kode)
        print("Nama Barang  :", nama)
        print("Harga Jual   : Rp", harga)
        print("Harga Modal  : Rp", harga_modal)
        print("Stok Awal    :", stok)
        print("Stok Minimum :", min_stok)
        print("Kategori     :", kategori)
        print("Barcode      :", barcode if barcode else "Belum diatur")

        konfirmasi = input(
            "\nApakah kamu yakin ingin menambahkan barang? (y/n): "
        ).strip().lower()

        if konfirmasi != "y":
            print("Penambahan barang dibatalkan.")
            return

        verifikasi = input(
            "Ketik TAMBAH untuk melanjutkan: "
        ).strip()

        if verifikasi != "TAMBAH":
            print("Verifikasi salah. Penambahan dibatalkan.")
            return

        # Susunan wajib 9 kolom.
        data_baru = [
            kode,
            nama,
            str(harga),
            str(stok),
            str(min_stok),
            "Aktif",
            str(harga_modal),
            kategori,
            barcode
        ]

        if len(data_baru) != 9:
            print("Kesalahan: data barang bukan 9 kolom.")
            return

        # Simpan barang.
        with open("data/gudang.txt", "a") as file:

            # Cegah data baru menempel pada baris sebelumnya.
            if isi and not isi[-1].endswith("\n"):
                file.write("\n")

            file.write("|".join(data_baru) + "\n")

        catat_aktivitas(
            "data/admin_aktivitas.txt",
            nama_pengguna_aktif,
            "Menambahkan barang " + kode + " - " + nama +
            " (Kategori: " + kategori + ")"
        )

        print("\nBarang berhasil ditambahkan!")
        print("Kode Barang:", kode)
        print("Jumlah kolom:", len(data_baru))

    except ValueError:
        print("Harga, stok, dan pilihan kategori harus berupa angka.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)


def edit_barang():
    print("\n========== EDIT BARANG ==========")

    kode_cari = input(
        "Masukkan kode barang yang ingin diedit: "
    ).strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        daftar_barang = []
        ditemukan = False
        perubahan = {}

        daftar_barcode = []

        # Mengumpulkan barcode milik barang lain.
        for barang in isi:
            data = barang.strip().split("|")

            if len(data) not in (8, 9):
                print("Ada data barang dengan format tidak valid.")
                return

            if len(data) == 9 and data[8].strip():
                if data[0].upper() != kode_cari:
                    daftar_barcode.append(data[8].strip())

        for barang in isi:
            data = barang.strip().split("|")

            # Data lama otomatis diberi kolom barcode kosong.
            if len(data) == 8:
                data.append("")

            if data[0].upper() == kode_cari and data[5] == "Aktif":
                ditemukan = True

                print("\nData barang saat ini:")
                print("Kode         :", data[0])
                print("Nama         :", data[1])
                print("Harga jual   : Rp", data[2])
                print("Stok         :", data[3])
                print("Stok minimum :", data[4])
                print("Harga modal  : Rp", data[6])
                print("Kategori     :", data[7])
                print("Barcode      :", data[8] if data[8] else "-")

                nama_lama = data[1]
                harga_lama = int(data[2])
                stok_lama = int(data[3])
                min_stok_lama = int(data[4])
                modal_lama = int(data[6])
                kategori_lama = data[7]
                barcode_lama = data[8]

                print("\nTekan Enter untuk mempertahankan data lama.")

                nama_baru = input("Nama barang baru: ").strip()
                harga_input = input("Harga jual baru: ").strip()
                stok_input = input("Stok baru: ").strip()
                min_stok_input = input("Stok minimum baru: ").strip()
                modal_input = input("Harga modal baru: ").strip()

                if nama_baru != "":
                    if "|" in nama_baru:
                        print("Nama barang tidak valid.")
                        return

                    data[1] = nama_baru

                if harga_input != "":
                    harga = int(harga_input)

                    if harga <= 0:
                        print("Harga jual harus lebih dari 0.")
                        return

                    data[2] = str(harga)

                if stok_input != "":
                    stok = int(stok_input)

                    if stok < 0:
                        print("Stok tidak boleh negatif.")
                        return

                    data[3] = str(stok)

                if min_stok_input != "":
                    min_stok = int(min_stok_input)

                    if min_stok < 0:
                        print("Stok minimum tidak boleh negatif.")
                        return

                    data[4] = str(min_stok)

                if modal_input != "":
                    modal = int(modal_input)

                    if modal <= 0:
                        print("Harga modal harus lebih dari 0.")
                        return

                    data[6] = str(modal)

                # INPUT BARCODE
                print("\n========== EDIT BARCODE ==========")
                print("Barcode lama:", barcode_lama if barcode_lama else "-")
                print("Scan barcode baru atau ketik manual.")
                print("Tekan Enter untuk mempertahankan barcode lama.")
                print("Ketik HAPUS untuk menghapus barcode.")

                barcode_input = input("Barcode baru: ").strip()

                if barcode_input.upper() == "HAPUS":
                    data[8] = ""

                elif barcode_input != "":
                    if "|" in barcode_input:
                        print("Barcode tidak valid.")
                        return

                    if barcode_input in daftar_barcode:
                        print("Barcode sudah digunakan barang lain.")
                        return

                    data[8] = barcode_input

                print("\n========== UBAH KATEGORI ==========")
                print("Kategori lama:", kategori_lama)
                print("Tekan Enter jika tidak ingin mengubah kategori.")

                for i, kategori in enumerate(DAFTAR_KATEGORI, start=1):
                    print(str(i) + ". " + kategori)

                kategori_input = input(
                    "Pilih nomor kategori baru: "
                ).strip()

                if kategori_input != "":
                    if not kategori_input.isdigit():
                        print("Pilihan kategori harus berupa angka.")
                        return

                    nomor_kategori = int(kategori_input)

                    if nomor_kategori < 1 or nomor_kategori > len(DAFTAR_KATEGORI):
                        print("Nomor kategori tidak tersedia.")
                        return

                    data[7] = DAFTAR_KATEGORI[nomor_kategori - 1]

                perubahan = {
                    "nama_lama": nama_lama,
                    "nama_baru": data[1],
                    "harga_lama": harga_lama,
                    "harga_baru": int(data[2]),
                    "stok_lama": stok_lama,
                    "stok_baru": int(data[3]),
                    "min_stok_lama": min_stok_lama,
                    "min_stok_baru": int(data[4]),
                    "modal_lama": modal_lama,
                    "modal_baru": int(data[6]),
                    "kategori_lama": kategori_lama,
                    "kategori_baru": data[7],
                    "barcode_lama": barcode_lama,
                    "barcode_baru": data[8]
                }

            daftar_barang.append(data)

        if not ditemukan:
            print("Barang aktif tidak ditemukan.")
            return

        print("\n========== PERUBAHAN BARANG ==========")
        print("Nama         :", perubahan["nama_lama"], "->", perubahan["nama_baru"])
        print("Harga jual   : Rp", perubahan["harga_lama"], "-> Rp", perubahan["harga_baru"])
        print("Harga modal  : Rp", perubahan["modal_lama"], "-> Rp", perubahan["modal_baru"])
        print("Stok         :", perubahan["stok_lama"], "->", perubahan["stok_baru"])
        print("Stok minimum :", perubahan["min_stok_lama"], "->", perubahan["min_stok_baru"])
        print("Kategori     :", perubahan["kategori_lama"], "->", perubahan["kategori_baru"])
        print("Barcode      :", perubahan["barcode_lama"] or "-", "->", perubahan["barcode_baru"] or "-")

        konfirmasi = input(
            "\nApakah kamu yakin ingin mengedit barang ini? (y/n): "
        ).strip().lower()

        if konfirmasi == "n":
            print("Edit barang dibatalkan.")
            return

        elif konfirmasi != "y":
            print("Pilihan tidak valid. Edit barang dibatalkan.")
            return

        verifikasi = input("Ketik EDIT untuk melanjutkan: ").strip()

        if verifikasi != "EDIT":
            print("Verifikasi salah. Edit barang dibatalkan.")
            return

        with open("data/gudang.txt", "w") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")

        if perubahan["harga_lama"] != perubahan["harga_baru"] or perubahan["modal_lama"] != perubahan["modal_baru"]:
            tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

            with open("data/riwayat_harga.txt", "a") as file:
                if perubahan["harga_lama"] != perubahan["harga_baru"]:
                    file.write(
                        tanggal + "|" + kode_cari + "|" +
                        perubahan["nama_baru"] + "|Harga Jual|" +
                        str(perubahan["harga_lama"]) + "|" +
                        str(perubahan["harga_baru"]) + "|" +
                        nama_pengguna_aktif + "\n"
                    )

                if perubahan["modal_lama"] != perubahan["modal_baru"]:
                    file.write(
                        tanggal + "|" + kode_cari + "|" +
                        perubahan["nama_baru"] + "|Harga Modal|" +
                        str(perubahan["modal_lama"]) + "|" +
                        str(perubahan["modal_baru"]) + "|" +
                        nama_pengguna_aktif + "\n"
                    )

        catat_aktivitas(
            "data/admin_aktivitas.txt",
            nama_pengguna_aktif,
            "Mengedit barang " + kode_cari +
            " - " + perubahan["nama_lama"] +
            " menjadi " + perubahan["nama_baru"] +
            " | Barcode lama: " + (perubahan["barcode_lama"] or "-") +
            " | Barcode baru: " + (perubahan["barcode_baru"] or "-") +
            " | Harga jual lama: Rp" + str(perubahan["harga_lama"]) +
            " | Harga jual baru: Rp" + str(perubahan["harga_baru"]) +
            " | Modal lama: Rp" + str(perubahan["modal_lama"]) +
            " | Modal baru: Rp" + str(perubahan["modal_baru"]) +
            " | Kategori lama: " + perubahan["kategori_lama"] +
            " | Kategori baru: " + perubahan["kategori_baru"]
        )

        print("\nBarang berhasil diperbarui!")

    except ValueError:
        print("Harga, stok, dan pilihan kategori harus berupa angka bulat.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)


def hapus_barang():
    print("\n========== NONAKTIFKAN BARANG ==========")

    kode_cari = input("Masukkan kode barang: ").strip().upper()

    if kode_cari == "":
        print("Kode barang tidak boleh kosong.")
        return

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        daftar_barang = []
        ditemukan = False
        nama_barang = ""

        for barang in isi:
            data = barang.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Format data barang tidak valid.")
                return

            if data[0].strip().upper() == kode_cari:
                if data[5].strip().lower() == "aktif":
                    ditemukan = True
                    nama_barang = data[1]

                    print("\nBarang yang akan dinonaktifkan:")
                    print("Kode :", data[0])
                    print("Nama :", data[1])
                    print("Stok :", data[3])
                    print("Barcode :", data[8] if data[8] else "-")

                    data[5] = "Nonaktif"

                else:
                    print("Barang sudah tidak aktif.")
                    return

            daftar_barang.append(data)

        if ditemukan == False:
            print("Barang aktif tidak ditemukan.")
            return

        konfirmasi = input(
            "\nYakin ingin menonaktifkan barang? (y/n): "
        ).strip().lower()

        if konfirmasi != "y":
            print("Penonaktifan dibatalkan.")
            return

        verifikasi = input(
            "Ketik ulang kode barang untuk konfirmasi: "
        ).strip().upper()

        if verifikasi != kode_cari:
            print("Kode barang tidak cocok!")
            print("Penonaktifan dibatalkan.")
            return

        with open("data/gudang.txt", "w") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")

        catat_aktivitas(
            "data/admin_aktivitas.txt",
            nama_pengguna_aktif,
            "Menonaktifkan barang " + kode_cari + " - " + nama_barang
        )

        print("Barang berhasil dinonaktifkan!")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan:", e)

def aktifkan_barang():
    print("\n========== AKTIFKAN BARANG ==========")

    daftar_barang = []

    try:
        with open("data/gudang.txt", "r") as file:
            for baris in file:
                if not baris.strip():
                    continue

                data = baris.rstrip("\r\n").split("|")

                if not validasi_data_barang(data):
                    print("Format data barang tidak valid.")
                    print("Proses pengaktifan dibatalkan.")
                    return

                daftar_barang.append(data)

        # Tampilkan daftar barang nonaktif.
        print("\n========== DAFTAR BARANG NONAKTIF ==========")

        ada_barang = False

        for data in daftar_barang:
            status = data[5].strip().lower()

            if status in ("nonaktif", "tidak aktif"):
                print(
                    f"{data[0]} - {data[1]} "
                    f"| Stok: {data[3]} "
                    f"| Barcode: {data[8] if data[8] else '-'}"
                )
                ada_barang = True

        if not ada_barang:
            print("Tidak ada barang nonaktif.")
            return

        # Input kode barang.
        kode = input(
            "\nMasukkan kode barang yang ingin diaktifkan: "
        ).strip().upper()

        if kode == "":
            print("Kode barang tidak boleh kosong.")
            return

        ditemukan = False
        nama_barang = ""

        # Cari barang berdasarkan kode.
        for data in daftar_barang:
            if data[0].strip().upper() == kode:
                if data[5].strip().lower() in ("nonaktif", "tidak aktif"):
                    ditemukan = True
                    nama_barang = data[1]
                    break

                elif data[5].strip().lower() == "aktif":
                    print("Barang tersebut sudah aktif.")
                    return

        if not ditemukan:
            print("Barang tidak ditemukan atau sudah aktif.")
            return

        # Konfirmasi.
        print("\n========== KONFIRMASI PENGAKTIFAN ==========")
        print("Kode Barang :", kode)
        print("Nama Barang :", nama_barang)

        konfirmasi = input(
            "\nYakin ingin mengaktifkan barang ini? (y/n): "
        ).strip().lower()

        if konfirmasi != "y":
            print("Pengaktifan barang dibatalkan.")
            return

        verifikasi = input(
            "Ketik ulang kode barang untuk konfirmasi: "
        ).strip().upper()

        if verifikasi != kode:
            print("Kode barang tidak cocok.")
            print("Pengaktifan dibatalkan.")
            return

        # Ubah status menjadi Aktif.
        for data in daftar_barang:
            if data[0].strip().upper() == kode:
                data[5] = "Aktif"
                break

        # Simpan seluruh data dengan 9 kolom.
        with open("data/gudang.txt", "w") as file:
            for data in daftar_barang:
                file.write("|".join(data) + "\n")

        # Catat aktivitas.
        catat_aktivitas(
            "data/admin_aktivitas.txt",
            nama_pengguna_aktif,
            "Mengaktifkan barang " + kode + " - " + nama_barang
        )

        print("\nBarang berhasil diaktifkan!")
        print("Kode Barang :", kode)
        print("Nama Barang :", nama_barang)
        print("Status      : Aktif")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan file:", e)


def kelola_akun():
    while True:
        print("\n========== KELOLA AKUN ==========")
        print("1. Daftar Akun")
        print("2. Lihat Akun")
        print("3. Nonaktifkan Akun")
        print("4. Aktifkan Akun")
        print("5. Kembali")

        pilihan_akun = input("Pilih menu: ")

        if pilihan_akun == "1":
            daftar_akun()

        elif pilihan_akun == "2":
            lihat_akun()

        elif pilihan_akun == "3":
            hapus_akun()

        elif pilihan_akun == "4":
            aktifkan_akun()

        elif pilihan_akun == "5":
            break

        else:
            print("Pilihan tidak valid!")


def lihat_akun():
    print("\n========== DAFTAR AKUN ==========")

    daftar_file = [
        "data/admin.txt",
        "data/gudang_akun.txt",
        "data/kasir.txt"
    ]

    print("-" * 75)
    print(f"{'Nama':<20}{'Username':<18}{'Role':<15}{'Status':<15}")
    print("-" * 75)

    jumlah = 0

    for nama_file in daftar_file:
        try:
            file = open(nama_file, "r")
            isi = file.readlines()
            file.close()

            for pengguna in isi:
                data = pengguna.strip().split("|")

                if len(data) == 4 or len(data) == 5:
                    status = "Aktif"

                    if len(data) == 5:
                        status = data[4]

                    print(
                        f"{data[0]:<20}"
                        f"{data[1]:<18}"
                        f"{data[3]:<15}"
                        f"{status:<15}"
                    )

                    jumlah += 1

        except FileNotFoundError:
            print("File tidak ditemukan:", nama_file)

    print("-" * 75)

    if jumlah == 0:
        print("Belum ada akun terdaftar.")


def hapus_akun():
    print("\n========== NONAKTIFKAN AKUN ==========")

    username_cari = input("Masukkan username: ").strip()

    if username_cari == "":
        print("Username tidak boleh kosong.")
        return

    daftar_file = [
        "data/admin.txt",
        "data/gudang_akun.txt",
        "data/kasir.txt"
    ]

    ditemukan = False
    nama_file_ditemukan = ""
    data_ditemukan = []

    for nama_file in daftar_file:
        try:
            with open(nama_file, "r") as file:
                isi = file.readlines()

        except FileNotFoundError:
            continue

        for pengguna in isi:
            data = pengguna.strip().split("|")

            if len(data) in (4, 5) and data[1] == username_cari:
                ditemukan = True
                nama_file_ditemukan = nama_file
                data_ditemukan = data
                break

        if ditemukan:
            break

    if ditemukan == False:
        print("Akun tidak ditemukan.")
        return

    print("\nAkun yang ditemukan:")
    print("Nama     :", data_ditemukan[0])
    print("Username :", data_ditemukan[1])
    print("Role     :", data_ditemukan[3])

    if data_ditemukan[3] == "Admin":
        print("Akun Admin tidak boleh dinonaktifkan melalui fitur ini.")
        return

    status = "Aktif"

    if len(data_ditemukan) == 5:
        status = data_ditemukan[4]

    if status == "Tidak Aktif":
        print("Akun sudah tidak aktif.")
        return

    konfirmasi = input(
        "Yakin ingin menonaktifkan akun? (y/n): "
    ).strip().lower()

    if konfirmasi != "y":
        print("Penonaktifan akun dibatalkan.")
        return

    if len(data_ditemukan) == 4:
        data_ditemukan.append("Aktif")

    data_ditemukan[4] = "Tidak Aktif"

    try:
        with open(nama_file_ditemukan, "r") as file:
            isi = file.readlines()

        with open(nama_file_ditemukan, "w") as file:
            for pengguna in isi:
                data = pengguna.strip().split("|")

                if len(data) in (4, 5) and data[1] == username_cari:
                    file.write("|".join(data_ditemukan) + "\n")
                else:
                    file.write(pengguna)

    except OSError as e:
        print("Gagal memperbarui akun:", e)
        return

    catat_aktivitas(
        "data/admin_aktivitas.txt",
        nama_pengguna_aktif,
        "Menonaktifkan akun " + username_cari
    )

    print("Akun berhasil dinonaktifkan!")


from decimal import Decimal, InvalidOperation

def lihat_laporan():
    print("\n========== LAPORAN PENJUALAN SMK MART ==========")

    try:
        with open("data/riwayat.txt", "r") as file:
            isi = file.readlines()

        if len(isi) == 0:
            print("Belum ada transaksi penjualan.")
            return

        total_pendapatan = 0
        total_barang = 0
        total_modal = Decimal("0")
        total_keuntungan = Decimal("0")
        transaksi_tanpa_modal = 0

        print("-" * 120)
        print(
            f"{'Tanggal':<20}"
            f"{'Kode':<10}"
            f"{'Nama Barang':<22}"
            f"{'Jumlah':>8}"
            f"{'Subtotal':>15}"
            f"{'Modal':>20}"
            f"{'Keuntungan':>15}"
        )
        print("-" * 120)

        for transaksi in isi:
            if not transaksi.strip():
                continue

            data = transaksi.strip().split("|")

            if len(data) < 7:
                print("Data transaksi tidak lengkap:", transaksi.strip())
                continue

            tanggal = data[0]
            kode = data[1]
            nama = data[2]
            jumlah = int(data[4])
            subtotal = int(data[5])

            total_barang += jumlah
            total_pendapatan += subtotal

            modal = Decimal("0")
            status_modal_diketahui = False

            if len(data) == 11:
                status_modal = data[10].strip()

                if status_modal != "Belum diketahui":
                    modal = Decimal(data[9])
                    status_modal_diketahui = True

            elif len(data) == 7 or len(data) == 8 or len(data) == 9:
                status_modal_diketahui = False

            else:
                print("Format riwayat tidak dikenali:", kode)
                continue

            if status_modal_diketahui:
                keuntungan = max(
                    Decimal("0"),
                    Decimal(subtotal) - modal
                )

                total_modal += modal
                total_keuntungan += keuntungan

                print(
                    f"{tanggal:<20}"
                    f"{kode:<10}"
                    f"{nama:<22}"
                    f"{jumlah:>8}"
                    f"{subtotal:>15,}"
                    f"{modal:>20,.0f}"
                    f"{keuntungan:>15,.0f}"
                )

            else:
                transaksi_tanpa_modal += 1

                print(
                    f"{tanggal:<20}"
                    f"{kode:<10}"
                    f"{nama:<22}"
                    f"{jumlah:>8}"
                    f"{subtotal:>15,}"
                    f"{'Tidak diketahui':>20}"
                    f"{'0':>15}"
                )

        print("-" * 120)

        print("\n========== RINGKASAN PENJUALAN ==========")

        print("Total barang terjual :", total_barang)
        print(f"Total pendapatan     : Rp{total_pendapatan:,}")
        print(f"Total modal terdata  : Rp{total_modal:,.0f}")
        print(f"Keuntungan terdata   : Rp{total_keuntungan:,.0f}")
        print("Transaksi tanpa modal:", transaksi_tanpa_modal)

        print("\nCatatan:")
        print("- Riwayat lama tidak digunakan untuk menghitung modal.")
        print("- Modal transaksi baru dihitung berdasarkan sistem FIFO.")
        print("- Keuntungan tidak akan ditampilkan dalam angka negatif.")
        print("- Modal yang belum diketahui tidak dimasukkan ke total modal.")
        print("- Keuntungan terdata bukan berarti keuntungan keseluruhan.")

        print("-" * 120)

    except FileNotFoundError:
        print("File data/riwayat.txt belum ditemukan.")

    except (ValueError, InvalidOperation, IndexError):
        print("Data transaksi tidak valid.")



def rincian_pembelian(daftar_keranjang):
    print("\n========== RINCIAN PEMBELIAN ==========")

    if not daftar_keranjang:
        print("Keranjang masih kosong.")
        return

    total = 0

    print("-" * 65)
    print(f"{'No':<5}{'Nama Barang':<22}{'Harga':>12}{'Jumlah':>8}{'Subtotal':>15}")
    print("-" * 65)

    for nomor, barang in enumerate(daftar_keranjang, start=1):
        kode, nama, harga, jumlah = barang
        subtotal = harga * jumlah
        total += subtotal

        print(
            f"{nomor:<5}{nama:<22}{harga:>12,}"
            f"{jumlah:>8}{subtotal:>15,}"
        )

    print("-" * 65)
    print(f"{'TOTAL PEMBELIAN':<47}Rp{total:>15,}")
    print("=" * 65)

def lihat_keranjang_kasir():
    if not keranjang_kasir:
        print("\nKeranjang masih kosong.")
        return

    rincian_pembelian(keranjang_kasir)

    while True:
        print("\n========== KELOLA KERANJANG ==========")
        print("1. Ubah jumlah barang")
        print("2. Hapus barang")
        print("3. Kembali")

        pilihan = input("Pilih menu: ").strip()

        if pilihan == "1":
            try:
                nomor = int(input("Pilih nomor barang: "))

                if nomor < 1 or nomor > len(keranjang_kasir):
                    print("Nomor barang tidak valid.")
                    continue

                barang = keranjang_kasir[nomor - 1]

                jumlah_baru = int(
                    input("Masukkan jumlah baru: ")
                )

                if jumlah_baru <= 0:
                    print("Jumlah harus lebih dari 0.")
                    continue

                # Baca stok gudang.
                with open("data/gudang.txt", "r") as file:
                    isi = file.readlines()

                stok = None

                for baris in isi:
                    if not baris.strip():
                        continue

                    data = baris.rstrip("\r\n").split("|")

                    if not validasi_data_barang(data):
                        print("Format data gudang tidak valid.")
                        stok = None
                        break

                    if data[0].strip().upper() == barang[0].strip().upper():
                        if data[5].strip().lower() != "aktif":
                            print("Barang sudah tidak aktif.")
                            stok = None
                            break

                        try:
                            stok = int(data[3])
                        except ValueError:
                            print("Data stok barang tidak valid.")
                            stok = None

                        break

                if stok is None:
                    print("Barang tidak ditemukan atau stok tidak valid.")
                    continue

                # Hitung jumlah barang lain dengan kode yang sama.
                jumlah_barang_lain = sum(
                    item[3]
                    for item in keranjang_kasir
                    if item is not barang
                    and item[0].strip().upper() == barang[0].strip().upper()
                )

                if jumlah_baru + jumlah_barang_lain > stok:
                    print("Jumlah melebihi stok tersedia.")
                    print("Stok tersedia:", stok)
                    continue

                konfirmasi = input(
                    "Yakin ingin mengubah jumlah? (y/n): "
                ).strip().lower()

                if konfirmasi != "y":
                    print("Perubahan dibatalkan.")
                    continue

                verifikasi = input(
                    "Ketik EDIT untuk melanjutkan: "
                ).strip()

                if verifikasi != "EDIT":
                    print("Verifikasi salah.")
                    continue

                barang[3] = jumlah_baru

                catat_aktivitas(
                    "data/kasir_aktivitas.txt",
                    nama_pengguna_aktif,
                    "Mengubah jumlah " + barang[1] +
                    " menjadi " + str(jumlah_baru)
                )

                print("Jumlah barang berhasil diubah!")

                rincian_pembelian(keranjang_kasir)

            except ValueError:
                print("Masukkan angka bulat yang valid.")

            except FileNotFoundError:
                print("File data/gudang.txt tidak ditemukan.")

            except OSError as e:
                print("Terjadi kesalahan file:", e)

        elif pilihan == "2":
            try:
                nomor = int(input("Pilih nomor barang: "))

                if nomor < 1 or nomor > len(keranjang_kasir):
                    print("Nomor barang tidak valid.")
                    continue

                barang = keranjang_kasir[nomor - 1]

                konfirmasi = input(
                    "Yakin ingin menghapus barang ini? (y/n): "
                ).strip().lower()

                if konfirmasi != "y":
                    print("Penghapusan dibatalkan.")
                    continue

                verifikasi = input(
                    "Ketik HAPUS untuk melanjutkan: "
                ).strip()

                if verifikasi != "HAPUS":
                    print("Verifikasi salah.")
                    continue

                keranjang_kasir.remove(barang)

                catat_aktivitas(
                    "data/kasir_aktivitas.txt",
                    nama_pengguna_aktif,
                    "Menghapus " + barang[1] + " dari keranjang"
                )

                print("Barang berhasil dihapus!")

                if not keranjang_kasir:
                    print("Keranjang sekarang kosong.")
                    return

                rincian_pembelian(keranjang_kasir)

            except ValueError:
                print("Masukkan angka yang valid.")

        elif pilihan == "3":
            return

        else:
            print("Pilihan tidak valid.")

def lihat_stok():
    print("\n========== LAPORAN STOK BARANG ==========")
    print("\nPILIH KATEGORI BARANG")
    print("0. Semua Kategori")

    for i, kategori in enumerate(DAFTAR_KATEGORI, start=1):
        print(f"{i}. {kategori}")

    try:
        pilihan = int(input("\nPilih kategori: "))

        if pilihan < 0 or pilihan > len(DAFTAR_KATEGORI):
            print("Pilihan kategori tidak tersedia.")
            return

    except ValueError:
        print("Masukkan angka yang valid.")
        return

    if pilihan == 0:
        kategori_dipilih = "Semua Kategori"
    else:
        kategori_dipilih = DAFTAR_KATEGORI[pilihan - 1]

    try:
        with open("data/gudang.txt", "r") as file:
            data_barang = file.readlines()

        if len(data_barang) == 0:
            print("Data barang masih kosong.")
            return

        daftar_per_kategori = {}

        for kategori in DAFTAR_KATEGORI:
            daftar_per_kategori[kategori] = []

        for baris in data_barang:
            data = baris.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Ada data barang yang formatnya tidak valid.")
                continue

            kategori = data[7].strip()

            if pilihan != 0 and kategori != kategori_dipilih:
                continue

            try:
                stok = int(data[3])
                min_stok = int(data[4])
            except ValueError:
                print(f"Stok barang {data[0]} tidak valid.")
                continue

            if stok < 0 or min_stok < 0:
                print(f"Data stok barang {data[0]} tidak valid.")
                continue

            if kategori not in daftar_per_kategori:
                daftar_per_kategori[kategori] = []

            daftar_per_kategori[kategori].append(data)

        ada_barang = False
        ada_peringatan = False

        for kategori, daftar in daftar_per_kategori.items():

            if len(daftar) == 0:
                continue

            print(f"\n[KATEGORI: {kategori.upper()}]")
            print("-" * 115)

            print(
                f"{'Kode':<12}"
                f"{'Nama Barang':<25}"
                f"{'Stok':>8}"
                f"{'Min. Stok':>12}"
                f"{'Status':>15}"
                f"{'Barcode':>20}"
            )

            print("-" * 115)

            for data in daftar:
                stok = int(data[3])
                min_stok = int(data[4])
                status_barang = data[5]

                if stok <= min_stok and status_barang == "Aktif":
                    status = "STOK MINIMUM!"
                    ada_peringatan = True
                else:
                    status = status_barang

                print(
                    f"{data[0]:<12}"
                    f"{data[1]:<25}"
                    f"{stok:>8}"
                    f"{min_stok:>12}"
                    f"{status:>15}"
                    f"{(data[8] if data[8] else '-'):>20}"
                )

                ada_barang = True

            print("-" * 115)

        if not ada_barang:
            print("Tidak ada barang dalam kategori tersebut.")

        print("\n========== PERINGATAN STOK MINIMUM ==========")

        if ada_peringatan:
            for kategori, daftar in daftar_per_kategori.items():
                for data in daftar:
                    stok = int(data[3])
                    min_stok = int(data[4])

                    if stok <= min_stok and data[5] == "Aktif":
                        print(
                            f"PERINGATAN: {data[1]} ({data[0]}) "
                            f"tersedia {stok} barang, "
                            f"batas minimum {min_stok}."
                        )
        else:
            print("Tidak ada stok minimum pada kategori yang dipilih.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print(f"Gagal membaca data stok: {e}")


def catat_barang_masuk(kode, nama, jumlah, stok_akhir, harga_modal):
    tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

    try:
        with open("data/barang_masuk.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode}|{nama}|{jumlah}|"
                f"{stok_akhir}|{harga_modal}\n"
            )

        print("Riwayat barang masuk berhasil dicatat.")

    except OSError as e:
        print(f"Gagal mencatat riwayat barang masuk: {e}")

def lihat_riwayat_barang_masuk():
    from decimal import Decimal, InvalidOperation

    print("\n========== RIWAYAT BARANG MASUK ==========")

    daftar_file = [
        "data/barang_masuk.txt",
        "data/riwayat_barang_masuk.txt"
    ]

    semua_riwayat = []
    file_ditemukan = False

    try:
        for nama_file in daftar_file:
            try:
                with open(nama_file, "r") as file:
                    semua_riwayat.extend(file.readlines())
                    file_ditemukan = True

            except FileNotFoundError:
                continue

        if not file_ditemukan:
            print("File riwayat barang masuk belum tersedia.")
            return

        if len(semua_riwayat) == 0:
            print("Belum ada riwayat barang masuk.")
            return

        print("-" * 115)
        print(
            f"{'Tanggal':<21}{'Kode':<10}"
            f"{'Nama Barang':<25}{'Jumlah':>10}"
            f"{'Stok Akhir':>15}{'Harga Modal':>18}"
        )
        print("-" * 115)

        for baris in semua_riwayat:
            if baris.strip() == "":
                continue

            data = baris.strip().split("|")

            if len(data) == 5:
                harga_modal = "Tidak tersedia"

            elif len(data) == 6:
                try:
                    nilai_modal = Decimal(data[5].strip())

                    if not nilai_modal.is_finite() or nilai_modal < 0:
                        raise InvalidOperation

                    harga_modal = f"{nilai_modal:,.2f}"

                except (InvalidOperation, ValueError):
                    print(
                        "Harga modal pada catatan tidak valid:",
                        data[1] if len(data) > 1 else "Tidak diketahui"
                    )
                    continue

            else:
                print("Ada catatan dengan format tidak valid.")
                continue

            tanggal = data[0]
            kode = data[1]
            nama = data[2]
            jumlah = data[3]
            stok_akhir = data[4]

            print(
                f"{tanggal:<21}{kode:<10}"
                f"{nama:<25}{jumlah:>10}"
                f"{stok_akhir:>15}{harga_modal:>18}"
            )

        print("-" * 115)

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

        print("-" * 120)
        print(
            f"{'Tanggal':<21}"
            f"{'Kode':<10}"
            f"{'Nama Barang':<25}"
            f"{'Jumlah':>10}"
            f"{'Stok Akhir':>15}"
            f"{'Alasan':<30}"
        )
        print("-" * 120)

        for baris in data_barang:
            if baris.strip() == "":
                continue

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
                f"{tanggal:<21}"
                f"{kode:<10}"
                f"{nama:<25}"
                f"{jumlah:>10}"
                f"{stok_akhir:>15}"
                f"{alasan:<30}"
            )

        print("-" * 120)

    except FileNotFoundError:
        print("File data/barang_keluar.txt belum tersedia.")

    except OSError as e:
        print("Gagal membaca riwayat barang keluar:", e)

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
        barang_tidak_aktif = False
        nama_barang = ""
        stok_baru = 0

        for baris in isi:
            data = baris.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Format data barang tidak valid.")
                print("Barang keluar dibatalkan.")
                return

            kode_barang = data[0].strip().upper()
            status = data[5].strip().lower()

            if kode_barang == kode_cari:

                if status in ("nonaktif", "tidak aktif"):
                    barang_tidak_aktif = True

                elif status == "aktif":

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

        if barang_tidak_aktif:
            print("Barang berstatus Nonaktif.")
            print("Aktifkan barang terlebih dahulu melalui menu Admin.")
            return

        if not ditemukan:
            print("Barang aktif tidak ditemukan.")
            return

        konfirmasi = input(
            "\nYakin ingin mengeluarkan barang? (y/n): "
        ).strip().lower()

        if konfirmasi == "n":
            print("Barang keluar dibatalkan.")
            return

        elif konfirmasi != "y":
            print("Pilihan tidak valid.")
            return

        tanggal = datetime.now().strftime("%d-%m-%Y %H:%M:%S")

        with open("data/barang_keluar.txt", "a") as file:
            file.write(
                f"{tanggal}|{kode_cari}|{nama_barang}|{jumlah}|"
                f"{stok_baru}|{alasan}\n"
            )

        with open("data/gudang.txt", "w") as file:
            file.writelines(daftar_barang)

        print("\nBarang keluar berhasil.")
        print("Nama barang  :", nama_barang)
        print("Jumlah keluar:", jumlah)
        print("Stok sekarang:", stok_baru)
        print("Riwayat barang keluar berhasil dicatat.")

        catat_aktivitas(
            "data/gudang_aktivitas.txt",
            nama_pengguna_aktif,
            "Barang keluar " + kode_cari +
            " - " + nama_barang +
            " sebanyak " + str(jumlah) +
            ". Alasan: " + alasan
        )

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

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

    data_masuk = []
    data_keluar = []

    # Membaca riwayat barang masuk lama dan baru.
    daftar_file_masuk = [
        "data/barang_masuk.txt",
        "data/riwayat_barang_masuk.txt"
    ]

    for nama_file in daftar_file_masuk:
        try:
            with open(nama_file, "r") as file:
                isi = file.readlines()

            for baris in isi:
                if not baris.strip():
                    continue

                data = baris.rstrip("\r\n").split("|")

                # Format lama 5 kolom atau format baru 6 kolom.
                if len(data) not in (5, 6):
                    continue

                try:
                    jumlah = int(data[3])

                    if jumlah < 0:
                        continue

                    total_barang_masuk += jumlah
                    data_masuk.append(data)

                except ValueError:
                    continue

        except FileNotFoundError:
            continue

        except OSError as e:
            print("Gagal membaca", nama_file, ":", e)

    # Membaca riwayat barang keluar.
    try:
        with open("data/barang_keluar.txt", "r") as file:
            isi = file.readlines()

        for baris in isi:
            if not baris.strip():
                continue

            data = baris.rstrip("\r\n").split("|")

            if len(data) == 6:
                try:
                    jumlah = int(data[3])

                    if jumlah < 0:
                        continue

                    total_barang_keluar += jumlah
                    data_keluar.append(data)

                except ValueError:
                    continue

    except FileNotFoundError:
        pass

    except OSError as e:
        print("Gagal membaca data barang keluar:", e)

    # Ringkasan aktivitas.
    print("\n--- RINGKASAN AKTIVITAS ---")
    print("Total jumlah barang masuk :", total_barang_masuk)
    print("Total jumlah barang keluar:", total_barang_keluar)

    # Menampilkan stok terkini.
    print("\n--- STOK BARANG SAAT INI ---")

    try:
        with open("data/gudang.txt", "r") as file:
            data_stok = file.readlines()

        if not data_stok:
            print("Belum ada data barang.")

        else:
            print("-" * 85)
            print(
                f"{'Kode':<10} "
                f"{'Nama Barang':<25} "
                f"{'Stok':<10} "
                f"{'Min. Stok':<12} "
                f"{'Status':<12}"
            )
            print("-" * 85)

            for baris in data_stok:
                if not baris.strip():
                    continue

                data = baris.rstrip("\r\n").split("|")

                if not validasi_data_barang(data):
                    continue

                try:
                    stok = int(data[3])
                    min_stok = int(data[4])
                except ValueError:
                    continue

                print(
                    f"{data[0]:<10} "
                    f"{data[1]:<25} "
                    f"{stok:<10} "
                    f"{min_stok:<12} "
                    f"{data[5]:<12}"
                )

            print("-" * 85)

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Gagal membaca data gudang:", e)

    # Riwayat barang masuk.
    print("\n--- RIWAYAT BARANG MASUK ---")

    if not data_masuk:
        print("Belum ada riwayat barang masuk.")

    else:
        for data in data_masuk:
            print(
                f"Tanggal: {data[0]} | "
                f"Kode: {data[1]} | "
                f"Barang: {data[2]} | "
                f"Jumlah: {data[3]}"
            )

    # Riwayat barang keluar.
    print("\n--- RIWAYAT BARANG KELUAR ---")

    if not data_keluar:
        print("Belum ada riwayat barang keluar.")

    else:
        for data in data_keluar:
            print(
                f"Tanggal: {data[0]} | "
                f"Kode: {data[1]} | "
                f"Barang: {data[2]} | "
                f"Jumlah: {data[3]} | "
                f"Alasan: {data[5]}"
            )

    print("\n========== LAPORAN SELESAI ==========")


def catat_aktivitas(nama_file, nama, aktivitas):
    tanggal = datetime.now().strftime("%d-%m-%Y")

    try:
        try:
            with open(nama_file, "r") as file:
                isi = file.read()

        except FileNotFoundError:
            isi = ""

        with open(nama_file, "a") as file:

            if isi != "" and not isi.endswith("\n"):
                file.write("\n")

            file.write(
                tanggal + "|" + nama + "|" + aktivitas + "\n"
            )

    except OSError as e:
        print("Gagal mencatat aktivitas:", e)


def aktifkan_akun():
    print("\n========== AKTIFKAN KEMBALI AKUN ==========")

    username_cari = input("Masukkan username: ").strip()

    if username_cari == "":
        print("Username tidak boleh kosong.")
        return

    daftar_file = [
        "data/admin.txt",
        "data/gudang_akun.txt",
        "data/kasir.txt"
    ]

    ditemukan = False
    nama_file_ditemukan = ""

    for nama_file in daftar_file:
        file = open(nama_file, "r")
        isi = file.readlines()
        file.close()

        for pengguna in isi:
            data = pengguna.strip().split("|")

            if len(data) == 5 and data[1] == username_cari:
                ditemukan = True
                nama_file_ditemukan = nama_file
                break

        if ditemukan:
            break

    if ditemukan == False:
        print("Akun tidak ditemukan atau belum memiliki status.")
        return

    if data[4] == "Aktif":
        print("Akun sudah aktif.")
        return

    print("\nAkun yang ditemukan:")
    print("Nama     :", data[0])
    print("Username :", data[1])
    print("Role     :", data[3])
    print("Status   :", data[4])

    konfirmasi = input(
        "Yakin ingin mengaktifkan akun ini? (y/n): "
    ).strip().lower()

    if konfirmasi != "y":
        print("Pengaktifan akun dibatalkan.")
        return

    file = open(nama_file_ditemukan, "r")
    isi = file.readlines()
    file.close()

    file = open(nama_file_ditemukan, "w")

    for pengguna in isi:
        data_baris = pengguna.strip().split("|")

        if len(data_baris) == 5 and data_baris[1] == username_cari:
            data_baris[4] = "Aktif"
            file.write("|".join(data_baris) + "\n")
        else:
            file.write(pengguna)

    file.close()

    catat_aktivitas(
        "data/admin_aktivitas.txt",
        nama_pengguna_aktif,
        "Mengaktifkan akun " + username_cari
    )

    print("Akun berhasil diaktifkan kembali!")


def lihat_semua_aktivitas():
    print("\n========== LAPORAN SELURUH AKTIVITAS ==========")

    daftar_file = [
        ("AKTIVITAS ADMIN", "data/admin_aktivitas.txt"),
        ("AKTIVITAS GUDANG", "data/gudang_aktivitas.txt"),
        ("AKTIVITAS KASIR", "data/kasir_aktivitas.txt")
    ]

    for judul, nama_file in daftar_file:
        print("\n" + "=" * 65)
        print(judul)
        print("=" * 65)

        try:
            with open(nama_file, "r") as file:
                isi = file.readlines()

            if len(isi) == 0:
                print("Belum ada aktivitas.")
                continue

            print("-" * 65)
            print(f"{'Tanggal':<15}{'Nama':<20}{'Aktivitas'}")
            print("-" * 65)

            for aktivitas in isi:
                data = aktivitas.strip().split("|")

                if len(data) == 3:
                    print(f"{data[0]:<15}{data[1]:<20}{data[2]}")
                else:
                    print(aktivitas.strip())

        except FileNotFoundError:
            print("File aktivitas tidak ditemukan.")

    print("\n" + "=" * 65)

def transaksi_penjualan():
    from decimal import Decimal, InvalidOperation

    print("\n========== TRANSAKSI PENJUALAN ==========")

    try:
        while True:
            with open("data/gudang.txt", "r") as file:
                isi = file.readlines()

            kata_cari = input(
                "\nMasukkan kode/nama barang atau scan barcode: "
            ).strip().lower()

            if kata_cari == "":
                print("Kode/nama/barcode tidak boleh kosong.")
                continue

            hasil_pencarian = []
            barcode_cocok = None

            for baris in isi:
                data = baris.rstrip("\r\n").split("|")

                if len(data) == 8:
                    data.append("")

                if len(data) != 9:
                    continue

                if data[5].strip().lower() != "aktif":
                    continue

                barcode = data[8].strip().lower()

                if barcode and barcode == kata_cari:
                    barcode_cocok = data
                    break

                if (
                    kata_cari in data[0].lower()
                    or kata_cari in data[1].lower()
                    or (barcode and kata_cari in barcode)
                ):
                    hasil_pencarian.append(data)

            if barcode_cocok is not None:
                hasil_pencarian = [barcode_cocok]

            if not hasil_pencarian:
                print("Barang tidak ditemukan atau tidak aktif!")
                continue

            if barcode_cocok is None:
                print("\n========== HASIL PENCARIAN ==========")

                for nomor, data in enumerate(hasil_pencarian, start=1):
                    print(
                        f"{nomor}. {data[0]} - {data[1]} "
                        f"| Harga: Rp{int(data[2]):,} "
                        f"| Stok: {data[3]}"
                    )

                try:
                    nomor_pilihan = int(
                        input("\nPilih nomor barang: ")
                    )

                    if (
                        nomor_pilihan < 1
                        or nomor_pilihan > len(hasil_pencarian)
                    ):
                        print("Nomor barang tidak valid.")
                        continue

                except ValueError:
                    print("Masukkan nomor yang valid.")
                    continue

            else:
                nomor_pilihan = 1
                print("\nBarcode berhasil dikenali!")
                print("Barang:", barcode_cocok[1])

            data_pilihan = hasil_pencarian[nomor_pilihan - 1]

            kode_cari = data_pilihan[0]
            nama = data_pilihan[1]

            try:
                harga = int(data_pilihan[2])
                stok = int(data_pilihan[3])

                if harga < 0 or stok < 0:
                    print("Data harga atau stok tidak valid.")
                    continue

            except ValueError:
                print("Data harga atau stok barang tidak valid.")
                continue

            print("\n========== RINCIAN BARANG ==========")
            print("Kode barang  :", kode_cari)
            print("Nama barang  :", nama)
            print(f"Harga        : Rp{harga:,}")
            print("Stok tersedia:", stok)

            barang_di_keranjang = None

            for item in keranjang_kasir:
                if item[0].upper() == kode_cari.upper():
                    barang_di_keranjang = item
                    break

            # =====================================
            # SCAN BARCODE: OTOMATIS TAMBAH 1
            # =====================================

            if barcode_cocok is not None:

                if stok <= 0:
                    print("Stok barang habis!")

                elif barang_di_keranjang is not None:

                    jumlah_baru = barang_di_keranjang[3] + 1

                    if jumlah_baru > stok:
                        print("Stok tidak mencukupi.")
                        print("Stok tersedia:", stok)
                        print(
                            "Jumlah di keranjang:",
                            barang_di_keranjang[3]
                        )

                    else:
                        barang_di_keranjang[3] = jumlah_baru

                        print("\nBarang berhasil ditambahkan!")
                        print("Jumlah sekarang:", jumlah_baru)

                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Scan barcode " + kode_cari +
                            " - " + nama +
                            " | Jumlah sekarang: " + str(jumlah_baru)
                        )

                else:
                    keranjang_kasir.append(
                        [kode_cari, nama, harga, 1, 0]
                    )

                    print("\nBarang berhasil masuk keranjang!")
                    print("Jumlah sekarang: 1")

                    catat_aktivitas(
                        "data/kasir_aktivitas.txt",
                        nama_pengguna_aktif,
                        "Scan barcode " + kode_cari +
                        " - " + nama +
                        " sebanyak 1 ke keranjang"
                    )

            # =====================================
            # PENCARIAN MANUAL
            # =====================================

            elif barang_di_keranjang is not None:

                print("\nBarang sudah ada di keranjang.")
                print("Jumlah sebelumnya:", barang_di_keranjang[3])

                print("\n1. Ubah jumlah barang")
                print("2. Tambahkan jumlah barang")
                print("3. Kembali")

                pilihan = input("Pilih menu: ").strip()

                if pilihan == "1":
                    try:
                        jumlah_baru = int(
                            input(
                                "Masukkan jumlah baru (0 untuk menghapus): "
                            )
                        )

                        if jumlah_baru < 0:
                            print("Jumlah tidak boleh negatif.")
                            continue

                        if jumlah_baru == 0:
                            konfirmasi = input(
                                "Yakin ingin menghapus barang ini? (y/n): "
                            ).strip().lower()

                            if konfirmasi != "y":
                                print("Penghapusan dibatalkan.")
                                continue

                            verifikasi = input(
                                "Ketik HAPUS untuk melanjutkan: "
                            ).strip()

                            if verifikasi != "HAPUS":
                                print("Verifikasi salah.")
                                continue

                            keranjang_kasir.remove(
                                barang_di_keranjang
                            )

                            catat_aktivitas(
                                "data/kasir_aktivitas.txt",
                                nama_pengguna_aktif,
                                "Menghapus " + nama +
                                " dari keranjang"
                            )

                            print("Barang berhasil dihapus.")
                            continue

                        if jumlah_baru > stok:
                            print("Jumlah melebihi stok tersedia.")
                            print("Stok tersedia:", stok)
                            continue

                        konfirmasi = input(
                            "Yakin ingin mengubah jumlah? (y/n): "
                        ).strip().lower()

                        if konfirmasi != "y":
                            print("Perubahan dibatalkan.")
                            continue

                        verifikasi = input(
                            "Ketik EDIT untuk melanjutkan: "
                        ).strip()

                        if verifikasi != "EDIT":
                            print("Verifikasi salah.")
                            continue

                        barang_di_keranjang[3] = jumlah_baru

                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Mengubah jumlah " + nama +
                            " menjadi " + str(jumlah_baru)
                        )

                        print("Jumlah barang berhasil diubah.")

                    except ValueError:
                        print("Masukkan angka bulat yang valid.")

                elif pilihan == "2":
                    try:
                        tambahan = int(
                            input("Masukkan jumlah tambahan: ")
                        )

                        if tambahan <= 0:
                            print("Jumlah harus lebih dari 0.")
                            continue

                        jumlah_baru = (
                            barang_di_keranjang[3] + tambahan
                        )

                        if jumlah_baru > stok:
                            print("Jumlah melebihi stok tersedia.")
                            print("Stok tersedia:", stok)
                            continue

                        konfirmasi = input(
                            "Yakin ingin menambahkan jumlah? (y/n): "
                        ).strip().lower()

                        if konfirmasi != "y":
                            print("Penambahan dibatalkan.")
                            continue

                        verifikasi = input(
                            "Ketik EDIT untuk melanjutkan: "
                        ).strip()

                        if verifikasi != "EDIT":
                            print("Verifikasi salah.")
                            continue

                        barang_di_keranjang[3] = jumlah_baru

                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Menambahkan jumlah " + nama +
                            " menjadi " + str(jumlah_baru)
                        )

                        print("Jumlah barang berhasil ditambahkan.")

                    except ValueError:
                        print("Masukkan angka bulat yang valid.")

                elif pilihan == "3":
                    print("Kembali.")

                else:
                    print("Pilihan tidak valid.")
                    continue

            # =====================================
            # BARANG BARU DARI PENCARIAN MANUAL
            # =====================================

            else:
                try:
                    jumlah = int(input("Masukkan jumlah: "))

                    if jumlah <= 0:
                        print("Jumlah harus lebih dari 0.")
                        continue

                    if jumlah > stok:
                        print("Jumlah melebihi stok tersedia.")
                        print("Stok tersedia:", stok)
                        continue

                    konfirmasi = input(
                        "Yakin ingin menambahkan barang? (y/n): "
                    ).strip().lower()

                    if konfirmasi != "y":
                        print("Penambahan barang dibatalkan.")
                        continue

                    keranjang_kasir.append(
                        [kode_cari, nama, harga, jumlah, 0]
                    )

                    catat_aktivitas(
                        "data/kasir_aktivitas.txt",
                        nama_pengguna_aktif,
                        "Menambahkan " + nama +
                        " sebanyak " + str(jumlah) +
                        " ke keranjang"
                    )

                    print("Barang berhasil ditambahkan!")

                except ValueError:
                    print("Masukkan angka bulat yang valid.")
                    continue

            # =====================================
            # PILIH LANJUT SCAN ATAU PEMBAYARAN
            # =====================================

            if not keranjang_kasir:
                print("Keranjang masih kosong.")
            else:
                print("\n========== KERANJANG ==========")

                total_sementara = 0

                for nomor, item in enumerate(
                    keranjang_kasir, start=1
                ):
                    subtotal = item[2] * item[3]
                    total_sementara += subtotal

                    print(
                        f"{nomor}. {item[1]} | "
                        f"{item[3]} x Rp{item[2]:,} | "
                        f"Subtotal: Rp{subtotal:,}"
                    )

                print(f"Total sementara: Rp{total_sementara:,}")

            tambah_lagi = input(
                "\nScan/tambahkan barang lagi? (y/n): "
            ).strip().lower()

            if tambah_lagi == "y":
                continue

            elif tambah_lagi == "n":
                break

            else:
                print("Pilihan tidak valid.")

        if not keranjang_kasir:
            print("Tidak ada barang untuk diproses.")
            return

        # =====================================
        # PEMBAYARAN
        # =====================================

        while True:
            total = 0

            print("\n")
            print("=" * 48)
            print("                 SMK MART")
            print("             MINIMARKET SEKOLAH")
            print("               RINCIAN BELANJA")
            print("=" * 48)

            for nomor, barang in enumerate(
                keranjang_kasir, start=1
            ):
                subtotal = barang[2] * barang[3]
                total += subtotal

                print(f"\n{nomor}. {barang[1]}")
                print(
                    f"   {barang[3]} x Rp{barang[2]:,}"
                    f"{'Rp' + format(subtotal, ','):>30}"
                )

            print("-" * 48)
            print(f"{'TOTAL BELANJA':<28}Rp{total:>17,}")
            print("=" * 48)

            print("\n========== PEMBAYARAN ==========")

            while True:
                try:
                    uang = int(
                        input(
                            "Masukkan uang pembayaran (0 untuk batal): Rp"
                        )
                    )

                    if uang == 0:
                        print("Pembayaran dibatalkan.")
                        print("Keranjang tetap tersimpan.")
                        return

                    if uang < 0:
                        print("Uang pembayaran tidak boleh negatif.")
                        continue

                    break

                except ValueError:
                    print("Masukkan angka bulat yang valid.")

            kembalian = uang - total
            ubah_keranjang = False

            if uang >= total:
                print("\nUang pembayaran mencukupi.")
                print(f"Kembalian: Rp{kembalian:,}")

                print("\n1. Lanjutkan pembayaran")
                print("2. Ubah barang di keranjang")
                print("3. Masukkan uang kembali")
                print("4. Batalkan pembayaran")

                pilihan = input("Pilih menu: ").strip()

                if pilihan == "1":
                    pass

                elif pilihan == "2":
                    ubah_keranjang = True

                elif pilihan == "3":
                    continue

                elif pilihan == "4":
                    print("Pembayaran dibatalkan.")
                    print("Keranjang tetap tersimpan.")
                    return

                else:
                    print("Pilihan tidak valid.")
                    continue

            else:
                kurang = total - uang

                print("\nUang pembayaran tidak mencukupi.")
                print(f"Total pembelian : Rp{total:,}")
                print(f"Uang pembayaran : Rp{uang:,}")
                print(f"Uang kurang     : Rp{kurang:,}")

                print("\n1. Ubah barang di keranjang")
                print("2. Masukkan uang kembali")
                print("3. Batalkan pembayaran")

                pilihan = input("Pilih menu: ").strip()

                if pilihan == "1":
                    ubah_keranjang = True

                elif pilihan == "2":
                    continue

                elif pilihan == "3":
                    print("Pembayaran dibatalkan.")
                    print("Keranjang tetap tersimpan.")
                    return

                else:
                    print("Pilihan tidak valid.")
                    continue

            # =====================================
            # EDIT KERANJANG SAAT PEMBAYARAN
            # =====================================

            if ubah_keranjang:
                print("\n========== UBAH BARANG ==========")

                for nomor, barang in enumerate(
                    keranjang_kasir, start=1
                ):
                    subtotal = barang[2] * barang[3]

                    print(
                        str(nomor) + ". " + barang[1] +
                        " | Jumlah: " + str(barang[3]) +
                        " | Subtotal: Rp" + f"{subtotal:,}"
                    )

                try:
                    nomor_barang = int(
                        input(
                            "\nPilih nomor barang yang ingin diubah: "
                        )
                    )

                    if (
                        nomor_barang < 1
                        or nomor_barang > len(keranjang_kasir)
                    ):
                        print("Nomor barang tidak valid.")
                        continue

                    barang_dipilih = keranjang_kasir[
                        nomor_barang - 1
                    ]

                    print("\nBarang dipilih:", barang_dipilih[1])
                    print("Jumlah sekarang:", barang_dipilih[3])

                    jumlah_baru = int(
                        input(
                            "Masukkan jumlah baru (0 untuk menghapus): "
                        )
                    )

                    if jumlah_baru < 0:
                        print("Jumlah tidak boleh negatif.")
                        continue

                    konfirmasi = input(
                        "Yakin ingin melanjutkan perubahan? (y/n): "
                    ).strip().lower()

                    if konfirmasi != "y":
                        print("Perubahan dibatalkan.")
                        continue

                    if jumlah_baru == 0:
                        verifikasi = input(
                            "Ketik HAPUS untuk melanjutkan: "
                        ).strip()

                        if verifikasi != "HAPUS":
                            print("Verifikasi salah.")
                            continue

                        keranjang_kasir.remove(barang_dipilih)

                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Menghapus " + barang_dipilih[1] +
                            " dari keranjang saat pembayaran"
                        )

                        print("Barang berhasil dihapus.")

                    else:
                        verifikasi = input(
                            "Ketik EDIT untuk melanjutkan: "
                        ).strip()

                        if verifikasi != "EDIT":
                            print("Verifikasi salah.")
                            continue

                        with open("data/gudang.txt", "r") as file:
                            isi_gudang = file.readlines()

                        stok_tersedia = None

                        for baris in isi_gudang:
                            data = baris.rstrip("\r\n").split("|")

                            if len(data) == 8:
                                data.append("")

                            if len(data) != 9:
                                continue

                            if (
                                data[0].upper()
                                == barang_dipilih[0].upper()
                                and data[5].strip().lower() == "aktif"
                            ):
                                stok_tersedia = int(data[3])
                                break

                        if stok_tersedia is None:
                            print(
                                "Barang tidak ditemukan atau sudah tidak aktif."
                            )
                            continue

                        jumlah_barang_lain = 0

                        for item in keranjang_kasir:
                            if (
                                item[0].upper()
                                == barang_dipilih[0].upper()
                                and item is not barang_dipilih
                            ):
                                jumlah_barang_lain += item[3]

                        if (
                            jumlah_baru + jumlah_barang_lain
                            > stok_tersedia
                        ):
                            print("Jumlah melebihi stok tersedia.")
                            print("Stok tersedia:", stok_tersedia)
                            continue

                        barang_dipilih[3] = jumlah_baru

                        catat_aktivitas(
                            "data/kasir_aktivitas.txt",
                            nama_pengguna_aktif,
                            "Mengubah jumlah " + barang_dipilih[1] +
                            " menjadi " + str(jumlah_baru) +
                            " saat pembayaran"
                        )

                        print("Jumlah barang berhasil diubah.")

                    if not keranjang_kasir:
                        print("Keranjang sekarang kosong.")
                        return

                except ValueError:
                    print("Masukkan angka bulat yang valid.")

                continue

            # =====================================
            # KONFIRMASI PEMBAYARAN
            # =====================================

            konfirmasi = input(
                "\nApakah yakin ingin menyelesaikan pembayaran? (y/n): "
            ).strip().lower()

            if konfirmasi != "y":
                print("Pembayaran dibatalkan.")
                print("Keranjang tetap tersimpan.")
                return

            verifikasi = input(
                "Ketik BAYAR untuk menyelesaikan pembayaran: "
            ).strip()

            if verifikasi != "BAYAR":
                print("Verifikasi salah. Pembayaran dibatalkan.")
                return

            # =====================================
            # MEMBACA DATA GUDANG DAN RESTOCK
            # =====================================

            with open("data/gudang.txt", "r") as file:
                isi = file.readlines()

            with open("data/restock.txt", "r") as file:
                isi_restock = file.readlines()

            daftar_barang = []

            for baris in isi:
                data = baris.rstrip("\r\n").split("|")

                if len(data) == 8:
                    data.append("")

                if len(data) != 9:
                    print("Ada data barang dengan format tidak valid.")
                    print("Pembayaran dibatalkan.")
                    return

                try:
                    harga_barang = int(data[2])
                    stok_barang = int(data[3])

                    if harga_barang < 0 or stok_barang < 0:
                        print("Data harga atau stok gudang tidak valid.")
                        return

                except ValueError:
                    print("Data harga atau stok gudang tidak valid.")
                    return

                daftar_barang.append(data)

            daftar_restock = []

            for baris in isi_restock:
                if baris.strip() == "":
                    continue

                data = baris.strip().split("|")

                if data[0].lower() == "tanggal":
                    continue

                if len(data) != 9:
                    print("Format data restock tidak valid.")
                    print("Pembayaran dibatalkan.")
                    return

                try:
                    jumlah_masuk = int(data[3])
                    sisa_stok = int(data[4])
                    harga_dus = int(data[5])
                    isi_per_dus = int(data[6])
                    modal_per_pcs = Decimal(data[7])

                    if (
                        jumlah_masuk < 0
                        or sisa_stok < 0
                        or sisa_stok > jumlah_masuk
                        or harga_dus < 0
                        or isi_per_dus < 0
                        or not modal_per_pcs.is_finite()
                        or modal_per_pcs < 0
                    ):
                        print("Ada data restock yang tidak valid.")
                        return

                except (ValueError, InvalidOperation):
                    print("Ada angka yang tidak valid di restock.txt.")
                    return

                daftar_restock.append(data)

            # =====================================
            # VALIDASI STOK DAN RESTOCK
            # =====================================

            for barang in keranjang_kasir:
                kode = barang[0].upper()
                jumlah_total = sum(
                    item[3]
                    for item in keranjang_kasir
                    if item[0].upper() == kode
                )

                data_gudang = None

                for data in daftar_barang:
                    if data[0].upper() == kode:
                        if data_gudang is not None:
                            print("Kode barang terduplikasi di gudang.")
                            return

                        data_gudang = data

                if data_gudang is None:
                    print("Barang", barang[1], "tidak ditemukan di gudang.")
                    return

                if data_gudang[5].strip().lower() != "aktif":
                    print("Barang", barang[1], "sudah tidak aktif.")
                    return

                stok_gudang = int(data_gudang[3])

                if stok_gudang < jumlah_total:
                    print("Stok", barang[1], "tidak mencukupi.")
                    print("Stok tersedia:", stok_gudang)
                    print("Jumlah diminta:", jumlah_total)
                    return

                total_sisa_restock = 0

                for batch in daftar_restock:
                    if batch[1].upper() == kode:
                        total_sisa_restock += int(batch[4])

                if total_sisa_restock != stok_gudang:
                    print("\nStok gudang dan data restock tidak cocok!")
                    print("Barang:", barang[1])
                    print("Stok gudang:", stok_gudang)
                    print("Stok restock:", total_sisa_restock)
                    print("Pembayaran dibatalkan agar data tidak rusak.")
                    return

            # =====================================
            # PERHITUNGAN MODAL FIFO
            # =====================================

            hasil_modal = []

            for barang in keranjang_kasir:
                kode = barang[0].upper()
                jumlah_jual = barang[3]
                jumlah_belum_terpenuhi = jumlah_jual

                modal_total = Decimal("0")
                modal_diketahui = True

                for batch in daftar_restock:

                    if (
                        batch[1].upper() == kode
                        and jumlah_belum_terpenuhi > 0
                    ):
                        sisa_batch = int(batch[4])

                        if sisa_batch <= 0:
                            continue

                        jumlah_diambil = min(
                            sisa_batch,
                            jumlah_belum_terpenuhi
                        )

                        modal_batch = Decimal(batch[7])

                        batch[4] = str(
                            sisa_batch - jumlah_diambil
                        )

                        if modal_batch <= 0:
                            modal_diketahui = False
                        else:
                            modal_total += (
                                modal_batch * jumlah_diambil
                            )

                        jumlah_belum_terpenuhi -= jumlah_diambil

                if jumlah_belum_terpenuhi > 0:
                    print("Stok FIFO", barang[1], "tidak mencukupi.")
                    print("Pembayaran dibatalkan.")
                    return

                if modal_diketahui:
                    status_modal = "Diketahui"
                else:
                    modal_total = Decimal("0")
                    status_modal = "Belum diketahui"

                hasil_modal.append(
                    [modal_total, status_modal]
                )

            # =====================================
            # PENGURANGAN STOK GUDANG
            # =====================================

            for data in daftar_barang:
                jumlah_total = sum(
                    barang[3]
                    for barang in keranjang_kasir
                    if barang[0].upper() == data[0].upper()
                )

                if jumlah_total > 0:
                    data[3] = str(
                        int(data[3]) - jumlah_total
                    )

            tanggal = datetime.now().strftime(
                "%d-%m-%Y %H:%M:%S"
            )

            # =====================================
            # SIMPAN RIWAYAT TRANSAKSI
            # =====================================

            with open("data/riwayat.txt", "a") as file:
                for nomor, barang in enumerate(keranjang_kasir):
                    subtotal = barang[2] * barang[3]

                    modal_total = hasil_modal[nomor][0]
                    status_modal = hasil_modal[nomor][1]

                    file.write(
                        tanggal + "|" +
                        barang[0] + "|" +
                        barang[1] + "|" +
                        str(barang[2]) + "|" +
                        str(barang[3]) + "|" +
                        str(subtotal) + "|" +
                        str(total) + "|" +
                        "0|Aktif|" +
                        str(modal_total) + "|" +
                        status_modal + "\n"
                    )

            # =====================================
            # SIMPAN RESTOCK
            # =====================================

            with open("data/restock.txt", "w") as file:
                file.write(
                    "tanggal|kode|nama|jumlah_masuk|sisa_stok|"
                    "harga_dus|isi_per_dus|modal_per_pcs|jenis\n"
                )

                for data in daftar_restock:
                    file.write("|".join(data) + "\n")

            # =====================================
            # SIMPAN GUDANG 9 KOLOM
            # =====================================

            with open("data/gudang.txt", "w") as file:
                for data in daftar_barang:
                    file.write("|".join(data) + "\n")

            # =====================================
            # CATAT AKTIVITAS
            # =====================================

            catat_aktivitas(
                "data/kasir_aktivitas.txt",
                nama_pengguna_aktif,
                "Memproses pembayaran dengan total Rp" + str(total)
            )

            # =====================================
            # CETAK STRUK
            # =====================================

            kembalian = uang - total

            print("\n")
            print("=" * 48)
            print("                 SMK MART")
            print("             MINIMARKET SEKOLAH")
            print("               STRUK PEMBELIAN")
            print("=" * 48)

            print("Tanggal :", tanggal)
            print("Kasir   :", nama_pengguna_aktif)

            print("-" * 48)
            print("DETAIL BELANJA")
            print("-" * 48)

            for barang in keranjang_kasir:
                subtotal = barang[2] * barang[3]

                print(f"\n{barang[1]}")
                print(
                    f"{barang[3]} x Rp{barang[2]:,}"
                    f"{'Rp' + format(subtotal, ','):>30}"
                )

            print("-" * 48)
            print(f"{'TOTAL BELANJA':<28}Rp{total:>17,}")
            print(f"{'UANG TUNAI':<28}Rp{uang:>17,}")
            print(f"{'KEMBALIAN':<28}Rp{kembalian:>17,}")
            print("=" * 48)

            print("              TERIMA KASIH")
            print("        SELAMAT BERBELANJA KEMBALI!")
            print("=" * 48)

            keranjang_kasir.clear()
            return

    except ValueError:
        print("Data barang atau transaksi tidak valid.")

    except FileNotFoundError:
        print(
            "File data/gudang.txt atau data/restock.txt tidak ditemukan."
        )

    except OSError as e:
        print("Terjadi kesalahan saat menyimpan data:", e)


def lihat_barang_berdasarkan_status(status_dicari):
    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        status_target = status_dicari.strip().lower()

        print(
            "\n========== DAFTAR BARANG "
            + status_dicari.upper()
            + " =========="
        )

        ditemukan = False

        print("-" * 100)
        print(
            f"{'Kode':<10}"
            f"{'Nama Barang':<25}"
            f"{'Harga':>12}"
            f"{'Stok':>10}"
            f"{'Min Stok':>12}"
            f"{'Barcode':>20}"
        )
        print("-" * 100)

        for baris in isi:
            if not baris.strip():
                continue

            data = baris.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print("Ada data barang dengan format tidak valid.")
                continue

            status_barang = data[5].strip().lower()

            if status_barang != status_target:
                continue

            try:
                harga = int(data[2])
                stok = int(data[3])
                min_stok = int(data[4])

            except ValueError:
                print("Data barang", data[0], "tidak valid.")
                continue

            ditemukan = True

            print(
                f"{data[0]:<10}"
                f"{data[1]:<25}"
                f"{harga:>12,}"
                f"{stok:>10}"
                f"{min_stok:>12}"
                f"{(data[8] if data[8] else '-'):>20}"
            )

        print("-" * 100)

        if not ditemukan:
            print(
                "Belum ada barang dengan status",
                status_dicari + "."
            )

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except OSError as e:
        print("Terjadi kesalahan saat membaca data:", e)

def lihat_semua_barang():
    print("\n========== DAFTAR SELURUH BARANG ==========")
    print("\nPILIH KATEGORI BARANG")
    print("0. Semua Kategori")

    for i, kategori in enumerate(DAFTAR_KATEGORI, start=1):
        print(f"{i}. {kategori}")

    try:
        pilihan = int(input("\nPilih kategori: "))

        if pilihan < 0 or pilihan > len(DAFTAR_KATEGORI):
            print("Pilihan kategori tidak tersedia.")
            return

    except ValueError:
        print("Masukkan angka yang valid.")
        return

    if pilihan == 0:
        kategori_dipilih = "Semua Kategori"
    else:
        kategori_dipilih = DAFTAR_KATEGORI[pilihan - 1]

    try:
        with open("data/gudang.txt", "r") as file:
            isi = file.readlines()

        daftar_per_kategori = {}

        for kategori in DAFTAR_KATEGORI:
            daftar_per_kategori[kategori] = []

        for nomor, baris in enumerate(isi, start=1):
            data = baris.rstrip("\r\n").split("|")

            if not validasi_data_barang(data):
                print(
                    f"Format barang pada baris {nomor} "
                    "tidak valid."
                )
                continue

            # Data lama 8 kolom akan mendapat barcode kosong.
            kategori = data[7].strip()

            if pilihan != 0 and kategori != kategori_dipilih:
                continue

            if kategori not in daftar_per_kategori:
                daftar_per_kategori[kategori] = []

            daftar_per_kategori[kategori].append(data)

        ditemukan = False

        for kategori, daftar in daftar_per_kategori.items():

            if not daftar:
                continue

            print(f"\n[KATEGORI: {kategori.upper()}]")
            print("-" * 165)

            print(
                f"{'Kode':<12}"
                f"{'Nama Barang':<25}"
                f"{'Harga Jual':>13}"
                f"{'Stok':>8}"
                f"{'Min Stok':>12}"
                f"{'Harga Modal':>17}"
                f"{'Status':>15}"
                f"{'Kategori':>25}"
                f"{'Barcode':>20}"
            )

            print("-" * 165)

            for data in daftar:
                print(
                    f"{data[0]:<12}"
                    f"{data[1]:<25}"
                    f"{int(data[2]):>13,}"
                    f"{int(data[3]):>8}"
                    f"{int(data[4]):>12}"
                    f"{int(data[6]):>17,}"
                    f"{data[5]:>15}"
                    f"{data[7]:>25}"
                    f"{(data[8] if data[8].strip() else '-'):>20}"
                )

                ditemukan = True

            print("-" * 165)

        if not ditemukan:
            print("Belum ada data barang dalam kategori tersebut.")

    except FileNotFoundError:
        print("File data/gudang.txt tidak ditemukan.")

    except ValueError:
        print("Data barang di gudang tidak valid.")

    except OSError as e:
        print("Gagal membaca data barang:", e)



def lihat_riwayat_harga():
    print("\n========== RIWAYAT PERUBAHAN HARGA ==========")

    try:
        with open("data/riwayat_harga.txt", "r") as file:
            riwayat = file.readlines()

        if len(riwayat) == 0:
            print("Belum ada riwayat perubahan harga.")
            return

        print("-" * 125)
        print(
            f"{'Tanggal':<21}"
            f"{'Kode':<10}"
            f"{'Nama Barang':<22}"
            f"{'Jenis Harga':<15}"
            f"{'Harga Lama':>15}"
            f"{'Harga Baru':>15}"
            f"{'Pengguna':>15}"
        )
        print("-" * 125)

        for baris in riwayat:
            data = baris.strip().split("|")

            if len(data) != 7:
                print("Ada catatan riwayat dengan format tidak valid.")
                continue

            try:
                harga_lama = int(data[4])
                harga_baru = int(data[5])
            except ValueError:
                print(f"Data harga {data[1]} tidak valid.")
                continue

            print(
                f"{data[0]:<21}"
                f"{data[1]:<10}"
                f"{data[2]:<22}"
                f"{data[3]:<15}"
                f"{harga_lama:>15,}"
                f"{harga_baru:>15,}"
                f"{data[6]:>15}"
            )

        print("-" * 125)

    except FileNotFoundError:
        print("Belum ada file riwayat perubahan harga.")

    except OSError as e:
        print("Gagal membaca riwayat harga:", e)


print("===================================")
print("             SMK MART")
print("===================================")

while True:
    print("\nMENU UTAMA")
    print("1. Login")
    print("2. Keluar")

    pilihan = input("Pilih menu: ")

    if pilihan == "1":
        login()

    elif pilihan == "2":
        print("Terima kasih telah menggunakan SMK MART.")
        break

    else:
        print("Pilihan tidak valid.")


