using System.Drawing;
using System.Windows.Forms;

namespace SMKmart
{
    // Halaman Gudang (hanya tampilan).
    // Dibuat lewat kode (tanpa Designer) supaya tidak butuh file .resx tambahan.
    public class Gudang : Form
    {
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel1;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel3;
        private Button button1;
        private TableLayoutPanel tableLayoutPanel2;
        private Button button4;
        private Button button3;
        private Button button2;
        private TextBox textBox1;
        private Panel panel3;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel4;
        private Label label1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Panel panel13;
        private Button button5;
        private ComboBox cmbScan = null!;
        private Label lblScan = null!;
        private System.Windows.Forms.Timer timerCari = null!;
        private readonly System.Windows.Forms.Timer timerPesan = new() { Interval = 8000 };

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            button5 = new Button();
            panel3 = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            panel13 = new Panel();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 13F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Size = new Size(1448, 753);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 0, 64);
            panel2.Controls.Add(tableLayoutPanel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(1442, 46);
            panel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 5;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(button4, 3, 0);
            tableLayoutPanel3.Controls.Add(button3, 2, 0);
            tableLayoutPanel3.Controls.Add(button2, 1, 0);
            tableLayoutPanel3.Controls.Add(button1, 0, 0);
            tableLayoutPanel3.Controls.Add(textBox1, 4, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(1442, 46);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 0, 64);
            button4.Dock = DockStyle.Fill;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(543, 3);
            button4.Name = "button4";
            button4.Size = new Size(174, 40);
            button4.TabIndex = 3;
            button4.Text = "RIWAYAT BARANG KELUAR";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 0, 64);
            button3.Dock = DockStyle.Fill;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(363, 3);
            button3.Name = "button3";
            button3.Size = new Size(174, 40);
            button3.TabIndex = 2;
            button3.Text = "RIWAYAT BARANG MASUK";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 0, 64);
            button2.Dock = DockStyle.Fill;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(183, 3);
            button2.Name = "button2";
            button2.Size = new Size(174, 40);
            button2.TabIndex = 1;
            button2.Text = "BARANG KELUAR";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 0, 64);
            button1.Dock = DockStyle.Fill;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(174, 40);
            button1.TabIndex = 0;
            button1.Text = "BARANG MASUK";
            button1.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(723, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Cari";
            textBox1.Size = new Size(716, 40);
            textBox1.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1442, 91);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel5, 1, 0);
            tableLayoutPanel2.Controls.Add(panel3, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1442, 91);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 5;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.Controls.Add(button5, 4, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(724, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.Size = new Size(715, 85);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // button5
            // 
            button5.BackColor = Color.Yellow;
            button5.Dock = DockStyle.Fill;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.Black;
            button5.Location = new Point(575, 20);
            button5.Name = "button5";
            button5.Size = new Size(137, 45);
            button5.TabIndex = 4;
            button5.Text = "KEMBALI";
            button5.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(tableLayoutPanel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(715, 85);
            panel3.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.0196075F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1.25874126F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.79021F));
            tableLayoutPanel4.Controls.Add(panel13, 1, 0);
            tableLayoutPanel4.Controls.Add(label1, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(715, 85);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Yellow;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(344, 85);
            label1.TabIndex = 0;
            label1.Text = "GUDANG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 152);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1442, 598);
            dataGridView1.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "Kode Barang";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Nama Barang";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Harga";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Stok";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Min Stok";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Status";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // panel13
            // 
            panel13.BackColor = Color.Yellow;
            panel13.Dock = DockStyle.Fill;
            panel13.Location = new Point(353, 3);
            panel13.Name = "panel13";
            panel13.Size = new Size(2, 79);
            panel13.TabIndex = 2;
            // 
            // Gudang
            // 
            BackColor = Color.Navy;
            ClientSize = new Size(1448, 753);
            Controls.Add(tableLayoutPanel1);
            Name = "Gudang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gudang";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            panel3.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);

        }

        public Gudang()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            Load += Gudang_Load;
            FormClosed += (_, _) => { if (Fitur.Aktif("gudang.tutup_keluar_aplikasi")) Application.Exit(); };
            timerCari = Bantu.PasangCariTunda(textBox1, () => { if (Fitur.Aktif("gudang.cari")) TampilkanStok(textBox1.Text); });
            button1.Click += (_, _) => UbahStok(true);
            button2.Click += (_, _) => UbahStok(false);
            button3.Click += (_, _) =>
            {
                if (Fitur.Aktif("gudang.riwayat_masuk"))
                    InputDialog.ShowTable("Riwayat Barang Masuk", new[] { "Tanggal", "Kode", "Nama", "Jumlah", "Stok Setelah", "Keterangan" }, DataStore.BacaBarangMasuk());
            };
            button4.Click += (_, _) =>
            {
                if (Fitur.Aktif("gudang.riwayat_keluar"))
                    InputDialog.ShowTable("Riwayat Barang Keluar", new[] { "Tanggal", "Kode", "Nama", "Jumlah", "Stok Setelah", "Keterangan" }, DataStore.BacaBarangKeluar());
            };
            button5.Click += button5_Click;

            BuatPanelScan();
            timerPesan.Tick += (_, _) => { timerPesan.Stop(); ResetPesan(); };
            FormClosed += (_, _) => timerPesan.Dispose();
            Pemindai.Pasang(this, HasilScanGudang);
        }

        private void Gudang_Load(object? sender, EventArgs e)
        {
            if (Fitur.Aktif("gudang.muat_data")) DataStore.Load();
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("Kode", "Kode");
                dataGridView1.Columns.Add("NamaBarang", "Nama Barang");
                dataGridView1.Columns.Add("Harga", "Harga");
                dataGridView1.Columns.Add("Stok", "Stok");
                dataGridView1.Columns.Add("MinStok", "Min Stok");
                dataGridView1.Columns.Add("Status", "Status");
            }
            TampilkanStok();
        }

        private void TampilkanStok(string kataKunci = "")
        {
            dataGridView1.Rows.Clear();
            if (!Fitur.Aktif("gudang.tampil_stok")) return;
            string cari = Fitur.Aktif("gudang.cari") ? kataKunci.Trim() : string.Empty;
            foreach (var b in DataStore.Barang.Where(x => !x.IsDihapus &&
                (cari.Length == 0 || x.Kode.Contains(cari, StringComparison.OrdinalIgnoreCase) || x.NamaBarang.Contains(cari, StringComparison.OrdinalIgnoreCase))))
                dataGridView1.Rows.Add(b.Kode, b.NamaBarang, $"Rp{b.Harga:N0}", b.Stok, b.MinStok, b.Status);
        }

        private void UbahStok(bool masuk)
        {
            if (!Fitur.Aktif(masuk ? "gudang.barang_masuk" : "gudang.barang_keluar")) return;
            var barang = BarangTerpilih();
            if (barang == null) return;
            ProsesStok(barang, masuk);
        }

        private Barang? BarangTerpilih()
        {
            var row = dataGridView1.CurrentRow;
            if (row == null) return null;
            return DataStore.Barang.FirstOrDefault(x => x.Kode == row.Cells[0].Value?.ToString());
        }

        // Dipakai tombol BARANG MASUK / KELUAR dan juga hasil scan
        private void ProsesStok(Barang barang, bool masuk)
        {
            if (!Fitur.Aktif(masuk ? "gudang.barang_masuk" : "gudang.barang_keluar")) return;
            var hasil = InputDialog.StockScan(masuk ? "Barang Masuk" : "Barang Keluar", barang, masuk);
            if (hasil == null) { PilihBaris(barang); Pesan("Dibatalkan, stok tidak berubah.", false); return; }

            int jumlah = hasil.Value.Jumlah;
            int stokLama = barang.Stok;
            barang.Stok += masuk ? jumlah : -jumlah;
            if (barang.Stok < 0) barang.Stok = 0;
            if (masuk) DataStore.TambahBarangMasuk(barang, jumlah, hasil.Value.Keterangan);
            else DataStore.TambahBarangKeluar(barang, jumlah, hasil.Value.Keterangan);
            DataStore.SaveBarang();
            if (Fitur.Aktif("gudang.catat_aktivitas"))
                DataStore.Log($"Barang {(masuk ? "masuk" : "keluar")} {barang.Kode} - {barang.NamaBarang} sebanyak {jumlah}");
            TampilkanStok(textBox1.Text);
            PilihBaris(barang);
            Pesan($"{(masuk ? "MASUK" : "KELUAR")}: {barang.Kode} {barang.NamaBarang}\nStok {stokLama} -> {barang.Stok}  ({(masuk ? "+" : "-")}{jumlah})", true);
        }

        // ===================== SCAN BARCODE =====================
        private void BuatPanelScan()
        {
            cmbScan = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold),
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                TabStop = false
            };
            cmbScan.Items.AddRange(new object[] { "SCAN: BARANG MASUK", "SCAN: BARANG KELUAR", "SCAN: CEK BARANG" });
            cmbScan.SelectedIndex = 0;
            // setelah memilih mode, lepaskan fokus supaya Enter dari scanner tidak membuka daftar pilihan lagi
            cmbScan.SelectionChangeCommitted += (_, _) => { ActiveControl = null; Pesan($"Mode scan: {cmbScan.Text.Replace("SCAN: ", "")}", true); };
            cmbScan.DropDownClosed += (_, _) => ActiveControl = null;
            tableLayoutPanel5.Controls.Add(cmbScan, 0, 1);
            tableLayoutPanel5.SetColumnSpan(cmbScan, 2);

            lblScan = new Label
            {
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(8, 0, 0, 0)
            };
            tableLayoutPanel5.Controls.Add(lblScan, 2, 0);
            tableLayoutPanel5.SetColumnSpan(lblScan, 2);
            tableLayoutPanel5.SetRowSpan(lblScan, 3);
            ResetPesan();
        }

        private void HasilScanGudang(string kode)
        {
            if (!Fitur.Aktif("gudang.scan")) return;
            var barang = DataStore.CariDariScan(kode);
            if (barang == null) { BarcodeBaru(kode); return; }
            if (barang.IsDihapus)
            {
                Pesan($"{barang.Kode} {barang.NamaBarang}\nbarang dinonaktifkan, tidak bisa diproses.", false);
                return;
            }

            // tampilkan semua barang dulu supaya baris hasil scan pasti terlihat dan terpilih
            if (textBox1.TextLength > 0) { textBox1.Clear(); timerCari.Stop(); TampilkanStok(); }
            PilihBaris(barang);

            switch (cmbScan.SelectedIndex)
            {
                case 0: ProsesStok(barang, true); break;
                case 1: ProsesStok(barang, false); break;
                default:
                    var terakhir = InputDialog.InfoBarang(barang, Detail, k =>
                    {
                        var b = DataStore.CariDariScan(k);
                        return b == null || b.IsDihapus ? null : b;
                    });
                    TampilkanStok(textBox1.Text);
                    PilihBaris(terakhir);
                    Pesan($"CEK: {terakhir.Kode} {terakhir.NamaBarang}\nStok {terakhir.Stok}  |  {terakhir.Status}", true);
                    break;
            }
        }

        // Kode yang belum dikenal: tawarkan memasangkannya ke barang yang sedang dipilih di tabel
        private void BarcodeBaru(string kode)
        {
            System.Media.SystemSounds.Beep.Play();
            var terpilih = BarangTerpilih();
            if (terpilih == null || terpilih.IsDihapus || !Fitur.Aktif("gudang.scan_daftar_barcode"))
            {
                Pesan($"Kode tidak dikenal:\n{kode}", false);
                return;
            }

            string pesan = $"Kode \"{kode}\" belum terdaftar.\n\nPasangkan sebagai barcode barang yang sedang dipilih di tabel?\n\n{terpilih.Kode} - {terpilih.NamaBarang}";
            if (terpilih.Barcode.Length > 0) pesan += $"\n\n(barang ini sudah punya barcode {terpilih.Barcode}, akan diganti)";
            var jawab = MessageBox.Show(pesan, "Barcode Baru", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (jawab != DialogResult.Yes) { Pesan($"Kode tidak dikenal:\n{kode}\n(tidak dipasangkan)", false); return; }

            terpilih.Barcode = kode;
            terpilih.TanggalDiedit = DateTime.Now;
            DataStore.SaveBarang();
            if (Fitur.Aktif("gudang.catat_aktivitas")) DataStore.Log($"Memasang barcode {kode} ke {terpilih.Kode} - {terpilih.NamaBarang}");
            Pesan($"Barcode terpasang:\n{terpilih.Kode} {terpilih.NamaBarang}", true);
        }

        private void PilihBaris(Barang barang)
        {
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if (!string.Equals(r.Cells[0].Value?.ToString(), barang.Kode, StringComparison.OrdinalIgnoreCase)) continue;
                dataGridView1.ClearSelection();
                r.Selected = true;
                dataGridView1.CurrentCell = r.Cells[0];
                try { dataGridView1.FirstDisplayedScrollingRowIndex = Math.Max(0, r.Index - 2); } catch { }
                return;
            }
        }

        // Rincian untuk mode Cek Barang
        private static string Detail(Barang b)
        {
            static string Terakhir(List<string[]> baris, string kode, string tanda)
            {
                var r = baris.LastOrDefault(x => x.Length > 3 && string.Equals(x[1], kode, StringComparison.OrdinalIgnoreCase));
                return r == null ? "belum ada" : $"{r[0]}  ({tanda}{r[3]})";
            }
            return string.Join("\n", new[]
            {
                $"Kode           : {b.Kode}",
                $"Barcode        : {(b.Barcode.Length == 0 ? "-" : b.Barcode)}",
                $"Nama           : {b.NamaBarang}",
                $"Kategori       : {b.Kategori}",
                $"Harga          : Rp{Bantu.Angka(b.Harga)}",
                $"Stok           : {b.Stok}  (minimal {b.MinStok})",
                $"Status         : {b.Status}",
                $"Masuk terakhir : {Terakhir(DataStore.BacaBarangMasuk(), b.Kode, "+")}",
                $"Keluar terakhir: {Terakhir(DataStore.BacaBarangKeluar(), b.Kode, "-")}"
            });
        }

        private void Pesan(string teks, bool ok)
        {
            lblScan.ForeColor = ok ? Color.FromArgb(34, 197, 94) : Color.FromArgb(248, 113, 113);
            lblScan.Text = teks;
            timerPesan.Stop();
            timerPesan.Start();
        }

        private void ResetPesan()
        {
            lblScan.ForeColor = Color.FromArgb(148, 163, 184);
            lblScan.Text = "Siap scan.\nPilih mode scan di sebelah kiri.";
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            if (!Fitur.Aktif("gudang.kembali")) return;
            if (Fitur.Aktif("gudang.catat_aktivitas")) DataStore.Log("Logout");
            Session.End();
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
