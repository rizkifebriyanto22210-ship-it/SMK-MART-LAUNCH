
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SMKmart
{
    public class Gudang : Form
    {
        private readonly Color navy = Color.FromArgb(16, 29, 54);
        private readonly Color navyLight = Color.FromArgb(29, 48, 77);
        private readonly Color yellow = Color.FromArgb(250, 204, 21);
        private readonly Color background = Color.FromArgb(243, 245, 249);
        private readonly Color textDark = Color.FromArgb(30, 41, 59);

        private DataGridView dataGridView1 = new DataGridView();

        private TextBox textBox1 = new TextBox();

        private Button button1 = new Button();
        private Button button2 = new Button();
        private Button button3 = new Button();
        private Button button4 = new Button();
        private Button button5 = new Button();

        private Label labelJumlah = new Label();

        public Gudang()
        {
            InitializeComponent();

            Load += Gudang_Load;

            textBox1.TextChanged += (_, _) =>
                TampilkanStok(textBox1.Text);

            button1.Click += (_, _) => UbahStok(true);
            button2.Click += (_, _) => UbahStok(false);

            button3.Click += (_, _) =>
                InputDialog.ShowTable(
                    "Riwayat Barang Masuk",
                    new[] { "Tanggal", "Kode", "Nama", "Jumlah",
                            "Stok Setelah", "Keterangan" },
                    DataStore.BacaBarangMasuk()
                );

            button4.Click += (_, _) =>
                InputDialog.ShowTable(
                    "Riwayat Barang Keluar",
                    new[] { "Tanggal", "Kode", "Nama", "Jumlah",
                            "Stok Setelah", "Keterangan" },
                    DataStore.BacaBarangKeluar()
                );
        }

        private void InitializeComponent()
        {
            Text = "SMK MART - Manajemen Gudang";
            Size = new Size(1448, 800);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = background;
            Font = new Font("Segoe UI", 10F);

            // ROOT LAYOUT
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = background
            };

            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            Controls.Add(root);

            // HEADER
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = navy,
                Padding = new Padding(30, 15, 25, 15)
            };

            Label title = new Label
            {
                Text = "SMK MART",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 15)
            };

            Label subtitle = new Label
            {
                Text = "INVENTORY MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 195, 215),
                AutoSize = true,
                Location = new Point(33, 50)
            };

            Label pageTitle = new Label
            {
                Text = "Manajemen Gudang",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = yellow,
                AutoSize = true,
                Location = new Point(33, 75)
            };

            button5 = CreateButton("←  KEMBALI", yellow, navy);
            button5.Size = new Size(145, 43);
            button5.Dock = DockStyle.Right;
            button5.Click += button5_Click;

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(pageTitle);
            header.Controls.Add(button5);

            // TOOLBAR
            Panel toolbar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22, 13, 22, 13)
            };

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 740,
                WrapContents = false,
                BackColor = Color.White,
                FlowDirection = FlowDirection.LeftToRight
            };

            button1 = CreateButton("＋  BARANG MASUK", navy, Color.White);
            button2 = CreateButton("－  BARANG KELUAR", navy, Color.White);
            button3 = CreateButton("◷  RIWAYAT MASUK", navyLight, Color.White);
            button4 = CreateButton("◷  RIWAYAT KELUAR", navyLight, Color.White);

            button1.Width = 165;
            button2.Width = 165;
            button3.Width = 180;
            button4.Width = 180;

            button1.Height = 48;
            button2.Height = 48;
            button3.Height = 48;
            button4.Height = 48;

            actions.Controls.Add(button1);
            actions.Controls.Add(button2);
            actions.Controls.Add(button3);
            actions.Controls.Add(button4);

            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 300,
                Height = 48,
                BackColor = background,
                Padding = new Padding(10, 5, 10, 5)
            };

            textBox1 = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11F),
                PlaceholderText = "Cari kode atau nama barang..."
            };

            searchPanel.Controls.Add(textBox1);

            toolbar.Controls.Add(actions);
            toolbar.Controls.Add(searchPanel);

            // TABLE CONTAINER
            Panel tableContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            Label tableTitle = new Label
            {
                Text = "Daftar Persediaan Barang",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = textDark,
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label tableSubtitle = new Label
            {
                Text = "Informasi stok dan status seluruh barang di gudang",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.TopLeft
            };

            dataGridView1 = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,

                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(235, 238, 243),

                Font = new Font("Segoe UI", 10F),
                RowTemplate = { Height = 42 }
            };

            // HEADER STYLE
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dataGridView1.ColumnHeadersHeight = 48;
            dataGridView1.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // ROW STYLE
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = textDark;
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 249);

            dataGridView1.DefaultCellStyle.SelectionForeColor = navy;
            dataGridView1.DefaultCellStyle.Padding =
                new Padding(8, 0, 8, 0);

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            dataGridView1.CellContentClick +=
                dataGridView1_CellContentClick;

            // TABLE COLUMNS
            dataGridView1.Columns.Add("Kode", "KODE BARANG");
            dataGridView1.Columns.Add("NamaBarang", "NAMA BARANG");
            dataGridView1.Columns.Add("Harga", "HARGA");
            dataGridView1.Columns.Add("Stok", "STOK");
            dataGridView1.Columns.Add("MinStok", "MINIMUM STOK");
            dataGridView1.Columns.Add("Status", "STATUS");

            tableContainer.Controls.Add(dataGridView1);
            tableContainer.Controls.Add(tableSubtitle);
            tableContainer.Controls.Add(tableTitle);

            // FOOTER
            Panel footer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = navy
            };

            labelJumlah = new Label
            {
                Text = "Total barang: 0",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Dock = DockStyle.Left,
                Width = 250,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            Label footerText = new Label
            {
                Text = "SMK MART | INVENTORY SYSTEM",
                ForeColor = Color.FromArgb(180, 195, 215),
                Font = new Font("Segoe UI", 8F),
                Dock = DockStyle.Right,
                Width = 280,
                TextAlign = ContentAlignment.MiddleCenter
            };

            footer.Controls.Add(labelJumlah);
            footer.Controls.Add(footerText);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(toolbar, 0, 1);
            root.Controls.Add(tableContainer, 0, 2);
            root.Controls.Add(footer, 0, 3);

            FormClosed += Gudang_FormClosed;
        }

        // BUTTON DESIGN
        private Button CreateButton(string text, Color back, Color fore)
        {
            Button btn = new Button
            {
                Text = text,
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(
                    Math.Min(back.R + 18, 255),
                    Math.Min(back.G + 18, 255),
                    Math.Min(back.B + 18, 255)
                );

            return btn;
        }

        // LOAD DATA
        private void Gudang_Load(object? sender, EventArgs e)
        {
            DataStore.Load();

            TampilkanStok();
        }

        // DISPLAY STOCK
        private void TampilkanStok(string kataKunci = "")
        {
            dataGridView1.Rows.Clear();

            string cari = kataKunci.Trim();

            var daftarBarang = DataStore.Barang
                .Where(x => !x.IsDihapus &&
                    (cari.Length == 0 ||
                    x.Kode.Contains(cari, StringComparison.OrdinalIgnoreCase) ||
                    x.NamaBarang.Contains(cari, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            foreach (var b in daftarBarang)
            {
                dataGridView1.Rows.Add(
                    b.Kode,
                    b.NamaBarang,
                    $"Rp{b.Harga:N0}",
                    b.Stok,
                    b.MinStok,
                    b.Status
                );
            }

            labelJumlah.Text = $"Total barang: {daftarBarang.Count}";
        }

        // STOCK IN / OUT
        private void UbahStok(bool masuk)
        {
            var row = dataGridView1.CurrentRow;

            if (row == null) return;

            var barang = DataStore.Barang.FirstOrDefault(
                x => x.Kode == row.Cells[0].Value?.ToString()
            );

            if (barang == null) return;

            var hasil = InputDialog.Stock(
                masuk ? "Barang Masuk" : "Barang Keluar",
                barang.NamaBarang,
                !masuk
            );

            if (hasil == null) return;

            barang.Stok += masuk
                ? hasil.Value.Jumlah
                : -hasil.Value.Jumlah;

            if (barang.Stok < 0)
                barang.Stok = 0;

            if (masuk)
            {
                DataStore.TambahBarangMasuk(
                    barang,
                    hasil.Value.Jumlah,
                    hasil.Value.Keterangan
                );
            }
            else
            {
                DataStore.TambahBarangKeluar(
                    barang,
                    hasil.Value.Jumlah,
                    hasil.Value.Keterangan
                );
            }

            DataStore.SaveBarang();

            DataStore.Log(
                $"Barang {(masuk ? "masuk" : "keluar")} " +
                $"{barang.Kode} - {barang.NamaBarang} " +
                $"sebanyak {hasil.Value.Jumlah}"
            );

            TampilkanStok(textBox1.Text);
        }

        // BACK BUTTON
        private void button5_Click(object? sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            Hide();
        }

        private void dataGridView1_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void Gudang_FormClosed(
            object? sender,
            FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
