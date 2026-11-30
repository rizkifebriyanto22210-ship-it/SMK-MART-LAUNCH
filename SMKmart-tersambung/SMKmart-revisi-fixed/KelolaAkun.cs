using System.Globalization;

namespace SMKmart
{
    public partial class KelolaAkun : Form
    {
        public KelolaAkun()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            Load += KelolaAkun_Load;
            FormClosed += (_, _) => Navigasi.Keluar("kelolaakun.tutup_keluar_aplikasi");
            button1.Click += (_, _) => Navigasi.Logout(this);
            button6.Click += TambahAkun;
            button8.Click += EditAkun;
            button9.Click += HapusAkun;
            button7.Click += AktifkanAkun;
            button10.Click += LihatPassword;
            Bantu.PasangCari(richTextBox1, RefreshGrid);
        }

        private void KelolaAkun_Load(object? sender, EventArgs e)
        {
            if (Fitur.Aktif("kelolaakun.muat_data")) DataStore.Load();
            Bantu.RapikanGrid(dataGridView1);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();
            if (!Fitur.Aktif("kelolaakun.tampil")) return;
            string cari = Fitur.Aktif("kelolaakun.cari") ? richTextBox1.Text.Trim() : string.Empty;
            foreach (var a in DataStore.Akun)
            {
                string status = a.IsDihapus ? "Dihapus" : "Aktif";
                if (cari.Length > 0 &&
                    !a.Id.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                    !a.Nama.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                    !a.Username.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                    !a.Role.Contains(cari, StringComparison.OrdinalIgnoreCase) &&
                    !status.Contains(cari, StringComparison.OrdinalIgnoreCase)) continue;
                dataGridView1.Rows.Add(a.Id, a.Nama, a.Username, a.Role, status,
                    Format(a.TanggalDibuat), Format(a.TanggalDiedit), Format(a.TanggalDihapus));
            }
        }

        private void TambahAkun(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolaakun.tambah")) return;
            var v = InputDialog.Account();
            if (v == null) return;
            var x = v.Value;
            if (UsernameDipakai(x.Username, null)) { MessageBox.Show("Username sudah dipakai.", "Tambah Akun"); return; }
            var akun = new Akun { Id = DataStore.NextAccountId(), Nama = x.Nama, Username = x.Username, Password = x.Password, Role = x.Role, TanggalDibuat = DateTime.Now };
            DataStore.Akun.Add(akun);
            DataStore.SaveAkun();
            Catat("Menambahkan akun " + akun.Username + " (" + akun.Role + ")");
            RefreshGrid();
        }

        private void EditAkun(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolaakun.edit")) return;
            var a = Terpilih(); if (a == null) return;
            var v = InputDialog.Account(a);
            if (v == null) return;
            var x = v.Value;
            if (UsernameDipakai(x.Username, a)) { MessageBox.Show("Username sudah dipakai.", "Edit Akun"); return; }
            a.Nama = x.Nama; a.Username = x.Username; a.Role = x.Role;
            if (!string.IsNullOrEmpty(x.Password)) a.Password = x.Password;
            a.TanggalDiedit = DateTime.Now;
            DataStore.SaveAkun();
            Catat("Mengedit akun " + a.Username);
            RefreshGrid();
        }

        private void HapusAkun(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolaakun.hapus")) return;
            var a = Terpilih(); if (a == null) return;
            if (string.Equals(a.Username, Session.Username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Akun yang sedang dipakai tidak bisa dihapus.", "Hapus Akun");
                return;
            }
            a.IsDihapus = true; a.TanggalDihapus = DateTime.Now;
            DataStore.SaveAkun();
            Catat("Menonaktifkan akun " + a.Username);
            RefreshGrid();
        }

        private void AktifkanAkun(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolaakun.aktifkan")) return;
            var a = Terpilih(); if (a == null) return;
            a.IsDihapus = false; a.TanggalDihapus = null; a.TanggalDiedit = DateTime.Now;
            DataStore.SaveAkun();
            Catat("Mengaktifkan akun " + a.Username);
            RefreshGrid();
        }

        private void LihatPassword(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("kelolaakun.lihat_password")) return;
            var a = Terpilih(); if (a == null) return;
            MessageBox.Show("Username : " + a.Username + "\nPassword : " + a.Password, "Lihat Password");
        }

        private bool UsernameDipakai(string username, Akun? kecuali)
            => DataStore.Akun.Any(x => x != kecuali && string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));

        private Akun? Terpilih()
        {
            var baris = dataGridView1.CurrentRow;
            var akun = baris == null ? null : DataStore.Akun.FirstOrDefault(x => x.Id == baris.Cells[0].Value?.ToString());
            if (akun == null) MessageBox.Show("Pilih akun pada tabel terlebih dahulu.", "Kelola Akun");
            return akun;
        }

        private static void Catat(string teks)
        {
            if (Fitur.Aktif("kelolaakun.catat_aktivitas")) DataStore.Log(teks);
        }

        private static string Format(DateTime? nilai)
            => nilai?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-";

        private void button2_Click(object sender, EventArgs e) => Navigasi.KeAdmin(this);

        // Kelola Akun = halaman ini, jadi tombolnya memuat ulang data
        private void button3_Click(object sender, EventArgs e)
        {
            if (!Fitur.Aktif("menu.kelola_akun")) return;
            if (Fitur.Aktif("kelolaakun.muat_data")) DataStore.Load();
            RefreshGrid();
        }

        private void button4_Click(object sender, EventArgs e) => Navigasi.KeKelolaBarang(this);

        private void button5_Click(object sender, EventArgs e) => Navigasi.KeLaporanAktivitas(this);
    }
}
