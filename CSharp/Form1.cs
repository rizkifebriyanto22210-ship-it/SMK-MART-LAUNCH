
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class Form1 : Form
    {
        private CheckBox? showPassword;
        private Panel? rightPanel;
        private Panel? loginCard;

        public Form1()
        {
            InitializeComponent();

            // Ambil salinan logo dari resource lama.
            Image? logo = pictureBox4.Image == null
                ? null
                : (Image)pictureBox4.Image.Clone();

            // Bangun tampilan login baru.
            BuildLoginUI(logo);

            DataStore.Load();
        }

        private void BuildLoginUI(Image? logo)
        {
            SuspendLayout();

            Controls.Clear();

            Text = "SMK MART | Login";
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(900, 600);
            Size = new Size(1100, 720);
            FormBorderStyle = FormBorderStyle.Sizable;

            // =====================================
            // SPLIT CONTAINER
            // =====================================

            SplitContainer split = new SplitContainer
            {
                Name = "splitLogin",
                Dock = DockStyle.Fill,
                FixedPanel = FixedPanel.Panel1,
                IsSplitterFixed = false,
                BackColor = Color.White
            };

            Controls.Add(split);

            // =====================================
            // PANEL KIRI
            // =====================================

            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            split.Panel1.Controls.Add(leftPanel);

            PictureBox logoBox = new PictureBox
            {
                Size = new Size(220, 170),
                Location = new Point(50, 65),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = logo
            };

            leftPanel.Controls.Add(logoBox);

            Label lblBrand = new Label
            {
                Text = "SMK MART",
                Font = new Font("Segoe UI", 27, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 270),
                Size = new Size(320, 55)
            };

            leftPanel.Controls.Add(lblBrand);

            Label lblDescription = new Label
            {
                Text = "SISTEM MANAJEMEN MINIMARKET",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 325),
                Size = new Size(320, 35)
            };

            leftPanel.Controls.Add(lblDescription);

            Label lblFooter = new Label
            {
                Text = "Kelola stok dan transaksi dengan mudah.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 370),
                Size = new Size(320, 35)
            };

            leftPanel.Controls.Add(lblFooter);

            // =====================================
            // PANEL KANAN
            // =====================================

            rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            split.Panel2.Controls.Add(rightPanel);

            loginCard = new Panel
            {
                Size = new Size(390, 470),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            rightPanel.Controls.Add(loginCard);

            // Judul login
            Label lblWelcome = new Label
            {
                Text = "Selamat Datang!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 45),
                Size = new Size(350, 45)
            };

            loginCard.Controls.Add(lblWelcome);

            Label lblSubtitle = new Label
            {
                Text = "Silakan masuk ke akun SMK MART",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 90),
                Size = new Size(350, 30)
            };

            loginCard.Controls.Add(lblSubtitle);

            // Username
            Label lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(35, 145),
                AutoSize = true
            };

            loginCard.Controls.Add(lblUsername);

            textBox1 = new TextBox
            {
                Name = "textBox1",
                PlaceholderText = "Masukkan username",
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(35, 170),
                Size = new Size(320, 35)
            };

            loginCard.Controls.Add(textBox1);

            // Password
            Label lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(35, 225),
                AutoSize = true
            };

            loginCard.Controls.Add(lblPassword);

            textBox2 = new TextBox
            {
                Name = "textBox2",
                PlaceholderText = "Masukkan password",
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*',
                Location = new Point(35, 250),
                Size = new Size(320, 35)
            };

            loginCard.Controls.Add(textBox2);

            // Tampilkan password
            showPassword = new CheckBox
            {
                Text = "Tampilkan password",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(35, 295)
            };

            showPassword.CheckedChanged += (sender, e) =>
            {
                textBox2.PasswordChar =
                    showPassword.Checked ? '\0' : '*';
            };

            loginCard.Controls.Add(showPassword);

            // Tombol login
            button1 = new Button
            {
                Name = "button1",
                Text = "MASUK",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(35, 345),
                Size = new Size(320, 45),
                Cursor = Cursors.Hand
            };

            button1.FlatAppearance.BorderSize = 0;
            button1.Click += button1_Click;

            loginCard.Controls.Add(button1);

            Label lblCopyright = new Label
            {
                Text = "SMK MART Application",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Silver,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 420),
                Size = new Size(350, 25)
            };

            loginCard.Controls.Add(lblCopyright);

            // =====================================
            // POSISI PANEL DAN SPLITTER
            // =====================================

            rightPanel.Resize += (sender, e) =>
            {
                if (loginCard != null && rightPanel != null)
                {
                    loginCard.Left =
                        (rightPanel.ClientSize.Width - loginCard.Width) / 2;

                    loginCard.Top =
                        (rightPanel.ClientSize.Height - loginCard.Height) / 2;
                }
            };

            // Atur jarak splitter setelah form tampil
            Shown += (sender, e) =>
            {
                split.Panel1MinSize = 300;
                split.Panel2MinSize = 450;

                int jarakMinimal = split.Panel1MinSize;

                int jarakMaksimal =
                    split.Width -
                    split.Panel2MinSize -
                    split.SplitterWidth;

                if (jarakMaksimal >= jarakMinimal)
                {
                    split.SplitterDistance =
                        Math.Clamp(420, jarakMinimal, jarakMaksimal);
                }
            };

            // Enter untuk login
            textBox1.KeyDown += textBox1_KeyDown;
            textBox2.KeyDown += textBox1_KeyDown;

            ResumeLayout(true);
        }

        // =====================================
        // PROSES LOGIN
        // =====================================

        private void button1_Click(object? sender, EventArgs e)
        {
            DataStore.Load();

            var akun = DataStore.Login(
                textBox1.Text,
                textBox2.Text
            );

            if (akun == null)
            {
                MessageBox.Show(
                    "Username atau password salah, atau akun tidak aktif.",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            Session.Start(akun);
            DataStore.Log("Login");

            textBox2.Clear();

            Form tujuan;

            if (string.Equals(
                akun.Role,
                "Admin",
                StringComparison.OrdinalIgnoreCase))
            {
                tujuan = new Admin();
            }
            else if (string.Equals(
                akun.Role,
                "Gudang",
                StringComparison.OrdinalIgnoreCase))
            {
                tujuan = new Gudang();
            }
            else
            {
                tujuan = new Kasir();
            }

            tujuan.Show();
            Hide();
        }

        // =====================================
        // ENTER UNTUK LOGIN
        // =====================================

        private void textBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1.PerformClick();
            }
        }

        // =====================================
        // EVENT LAMA DARI DESIGNER
        // =====================================

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object? sender, EventArgs e)
        {
        }
    }
}
