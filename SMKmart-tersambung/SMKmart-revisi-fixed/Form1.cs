namespace SMKmart
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            if (Fitur.Aktif("login.muat_data")) DataStore.Load();
            textBox1.KeyDown += TekanEnter;
            textBox2.KeyDown += TekanEnter;
            FormClosed += (_, _) => Navigasi.Keluar("login.tutup_keluar_aplikasi");
        }

        private void TekanEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && Fitur.Aktif("login.enter"))
            {
                e.SuppressKeyPress = true;
                if (sender == textBox1) textBox2.Focus();
                else button1.PerformClick();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Fitur.Aktif("login.tombol_masuk")) return;

            DataStore.Load();
            var akun = DataStore.Login(textBox1.Text, textBox2.Text);
            if (akun == null)
            {
                MessageBox.Show("Username atau password salah, atau akun tidak aktif.", "Login Gagal");
                return;
            }

            string role = akun.Role;
            string flagHalaman = "login.buka_kasir";
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)) flagHalaman = "login.buka_admin";
            else if (string.Equals(role, "Gudang", StringComparison.OrdinalIgnoreCase)) flagHalaman = "login.buka_gudang";

            if (!Fitur.Aktif(flagHalaman))
            {
                MessageBox.Show("Halaman untuk role " + role + " dimatikan lewat data\\fitur.txt.", "Fitur Dimatikan");
                return;
            }

            Session.Start(akun);
            if (Fitur.Aktif("login.catat_aktivitas")) DataStore.Log("Login");
            textBox2.Clear();

            Form tujuan;
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)) tujuan = new Admin();
            else if (string.Equals(role, "Gudang", StringComparison.OrdinalIgnoreCase)) tujuan = new Gudang();
            else tujuan = new Kasir();

            tujuan.Show();
            this.Hide();
        }
    }
}
