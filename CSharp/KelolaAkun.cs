using System.Globalization;

namespace SMKmart
{
    public partial class KelolaAkun : Form
    {
        public KelolaAkun() { InitializeComponent(); FormClosed += KelolaAkun_FormClosed; }
        private void KelolaAkun_Load(object sender, EventArgs e)
        {
            DataStore.Load(); button2.Text = "LIHAT AKUN"; button3.Text = "AKTIFKAN AKUN"; button4.Text = "HAPUS AKUN";
            AddDateColumns(); RefreshGrid();
            button2.Click += (_, _) => { DataStore.Load(); RefreshGrid(); }; button3.Click += ActivateAccount; button4.Click += DeleteAccount; button5.Click += AddAccount; button6.Click += EditAccount;
        }
        private void AddDateColumns() { AddColumn("TanggalDibuat", "Tanggal Dibuat"); AddColumn("TanggalDiedit", "Tanggal Diedit"); AddColumn("TanggalDihapus", "Tanggal Dihapus"); }
        private void AddColumn(string name, string header) { if (!dataGridView1.Columns.Contains(name)) dataGridView1.Columns.Add(name, header); }
        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (var a in DataStore.Akun) dataGridView1.Rows.Add(a.Id, a.Nama, a.Username, a.Role, a.IsDihapus ? "Dihapus" : "Aktif", Format(a.TanggalDibuat), Format(a.TanggalDiedit), Format(a.TanggalDihapus));
        }
        private void AddAccount(object? sender, EventArgs e)
        {
            var v = InputDialog.Account(); if (v == null) return; var x = v.Value;
            if (UsernameDipakai(x.Username, null)) { MessageBox.Show("Username sudah dipakai.", "Tambah Akun"); return; }
            var akun = new Akun { Id = DataStore.NextAccountId(), Nama = x.Nama, Username = x.Username, Password = x.Password, Role = x.Role, TanggalDibuat = DateTime.Now };
            DataStore.Akun.Add(akun); DataStore.SaveAkun(); DataStore.Log("Menambahkan akun " + akun.Username + " (" + akun.Role + ")"); RefreshGrid();
        }
        private void EditAccount(object? sender, EventArgs e)
        {
            var a = Selected(); if (a == null) return; var v = InputDialog.Account(a); if (v == null) return; var x = v.Value;
            if (UsernameDipakai(x.Username, a)) { MessageBox.Show("Username sudah dipakai.", "Edit Akun"); return; }
            a.Nama = x.Nama; a.Username = x.Username; a.Role = x.Role; if (!string.IsNullOrEmpty(x.Password)) a.Password = x.Password; a.TanggalDiedit = DateTime.Now;
            DataStore.SaveAkun(); DataStore.Log("Mengedit akun " + a.Username); RefreshGrid();
        }
        private void DeleteAccount(object? sender, EventArgs e)
        {
            var a = Selected(); if (a == null) return;
            if (string.Equals(a.Username, Session.Username, StringComparison.OrdinalIgnoreCase)) { MessageBox.Show("Akun yang sedang dipakai tidak bisa dihapus.", "Hapus Akun"); return; }
            a.IsDihapus = true; a.TanggalDihapus = DateTime.Now; DataStore.SaveAkun(); DataStore.Log("Menonaktifkan akun " + a.Username); RefreshGrid();
        }
        private void ActivateAccount(object? sender, EventArgs e)
        {
            var a = Selected(); if (a == null) return;
            a.IsDihapus = false; a.TanggalDihapus = null; a.TanggalDiedit = DateTime.Now; DataStore.SaveAkun(); DataStore.Log("Mengaktifkan akun " + a.Username); RefreshGrid();
        }
        private bool UsernameDipakai(string username, Akun? kecuali) => DataStore.Akun.Any(x => x != kecuali && string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        private Akun? Selected() => dataGridView1.CurrentRow == null ? null : DataStore.Akun.FirstOrDefault(x => x.Id == dataGridView1.CurrentRow.Cells[0].Value?.ToString());
        private static string Format(DateTime? value) => value?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-";
        private void button1_Click(object sender, EventArgs e) { new Admin().Show(); Hide(); }
        private void KelolaAkun_FormClosed(object? sender, FormClosedEventArgs e) { Application.Exit(); }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void bindingSource1_CurrentChanged(object sender, EventArgs e) { }
    }
}
