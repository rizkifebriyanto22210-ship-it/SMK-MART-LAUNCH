namespace SMKmart
{
    internal static class InputDialog
    {
        public static (string Nama, string Username, string Role, string Password)? Account(Akun? current = null)
        {
            using var form = new Form { Text = current == null ? "Tambah Akun" : "Edit Akun", Width = 360, Height = 275, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var nama = AddText(form, "Nama", current?.Nama ?? "", 15);
            var username = AddText(form, "Username", current?.Username ?? "", 50);
            var role = new ComboBox { Left = 115, Top = 85, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            role.Items.AddRange(new object[] { "Admin", "Kasir", "Gudang" }); role.SelectedItem = current?.Role ?? "Kasir";
            if (role.SelectedIndex < 0) role.SelectedIndex = 1;
            form.Controls.Add(new Label { Text = "Role", Left = 15, Top = 88, Width = 90 }); form.Controls.Add(role);
            var password = AddText(form, current == null ? "Password" : "Password baru", "", 120);
            password.UseSystemPasswordChar = true;
            var ok = new Button { Text = "Simpan", DialogResult = DialogResult.OK, Left = 115, Top = 160, Width = 100 };
            form.Controls.Add(ok); form.AcceptButton = ok; form.CancelButton = new Button { DialogResult = DialogResult.Cancel };

            if (form.ShowDialog() != DialogResult.OK) return null;
            if (string.IsNullOrWhiteSpace(nama.Text) || string.IsNullOrWhiteSpace(username.Text)) return null;
            if (current == null && string.IsNullOrWhiteSpace(password.Text)) return null;
            return (nama.Text.Trim(), username.Text.Trim(), role.Text, password.Text);
        }

        public static (string Nama, decimal Harga, int Stok, int MinStok, string Barcode)? Product(Barang? current = null)
        {
            using var form = new Form { Text = current == null ? "Tambah Barang" : "Edit Barang", ClientSize = new Size(365, 255), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var nama = AddText(form, "Nama Barang", current?.NamaBarang ?? "", 15);
            var harga = AddText(form, "Harga", (current?.Harga ?? 0).ToString(), 50);
            var stok = AddText(form, "Stok", (current?.Stok ?? 0).ToString(), 85);
            var min = AddText(form, "Min Stok", (current?.MinStok ?? 0).ToString(), 120);
            var barcode = AddText(form, "Barcode", current?.Barcode ?? "", 155);
            form.Controls.Add(new Label { Text = "Klik kolom Barcode lalu scan barang (boleh dikosongkan, nanti scan memakai Kode barang).", Left = 115, Top = 180, Width = 235, Height = 32, ForeColor = Color.Gray });
            var ok = new Button { Text = "Simpan", DialogResult = DialogResult.OK, Left = 115, Top = 218, Width = 100 }; form.Controls.Add(ok); form.AcceptButton = ok;

            // Scanner menekan Enter setelah membaca barcode: jangan langsung menyimpan, cukup pindah ke tombol Simpan.
            barcode.Enter += (_, _) => form.AcceptButton = null;
            barcode.Leave += (_, _) => form.AcceptButton = ok;
            barcode.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; e.Handled = true; ok.Focus(); } };

            if (form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(nama.Text) && decimal.TryParse(harga.Text, out var h) && int.TryParse(stok.Text, out var s) && int.TryParse(min.Text, out var m)) return (nama.Text.Trim(), h, s, m, barcode.Text.Trim());
            return null;
        }

        // Dialog jumlah untuk barang masuk / keluar di gudang
        public static (int Jumlah, string Keterangan)? Stock(string title, string namaBarang, bool butuhAlasan)
        {
            using var form = new Form { Text = title, Width = 380, Height = butuhAlasan ? 235 : 195, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            form.Controls.Add(new Label { Text = namaBarang, Left = 15, Top = 15, Width = 330 });
            var jumlah = AddText(form, "Jumlah", "1", 45);
            TextBox? alasan = butuhAlasan ? AddText(form, "Alasan", "", 80) : null;
            var ok = new Button { Text = "Simpan", DialogResult = DialogResult.OK, Left = 115, Top = butuhAlasan ? 120 : 85, Width = 100 };
            form.Controls.Add(ok); form.AcceptButton = ok;
            if (form.ShowDialog() == DialogResult.OK && int.TryParse(jumlah.Text, out var j) && j > 0)
                return (j, alasan == null ? "" : alasan.Text.Trim());
            return null;
        }

        // Dialog barang masuk / keluar dari scan: menampilkan identitas barang, hasil stok, dan
        // scan barang yang sama sekali lagi = jumlah +1 (cocok untuk menghitung barang datang satu per satu).
        public static (int Jumlah, string Keterangan)? StockScan(string title, Barang barang, bool masuk)
        {
            using var form = new Form { Text = title, ClientSize = new Size(420, 300), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            form.Controls.Add(new Label { Text = $"{barang.Kode} - {barang.NamaBarang}", Left = 15, Top = 12, Width = 390, Height = 24, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoEllipsis = true });
            string barcodeTeks = barang.Barcode.Length == 0 ? "-" : barang.Barcode;
            form.Controls.Add(new Label
            {
                Text = $"Kategori      : {barang.Kategori}\nBarcode       : {barcodeTeks}\nHarga         : Rp{Bantu.Angka(barang.Harga)}\nStok sekarang : {barang.Stok}  (minimal {barang.MinStok})\nStatus        : {barang.Status}",
                Left = 15, Top = 40, Width = 390, Height = 92, Font = new Font("Consolas", 9.5F)
            });

            int y = 142;
            var jumlah = AddText(form, "Jumlah", "1", y);
            TextBox? alasan = masuk ? null : AddText(form, "Alasan", "", y + 35);
            y += masuk ? 35 : 70;
            var lblSetelah = new Label { Left = 115, Top = y, Width = 290, Height = 22, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var lblHint = new Label { Text = "Scan barang yang sama lagi untuk menambah jumlah +1.\nTekan Enter untuk menyimpan.", Left = 15, Top = y + 26, Width = 390, Height = 36, ForeColor = Color.Gray };
            var lblPesan = new Label { Left = 15, Top = y + 64, Width = 390, Height = 20, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            var simpan = new Button { Text = "Simpan", Left = 115, Top = y + 92, Width = 100 };
            var batal = new Button { Text = "Batal", Left = 225, Top = y + 92, Width = 100, DialogResult = DialogResult.Cancel };
            form.Controls.AddRange(new Control[] { lblSetelah, lblHint, lblPesan, simpan, batal });
            form.CancelButton = batal;
            form.ClientSize = new Size(420, y + 137);

            int? hasilJumlah = null;
            string hasilAlasan = string.Empty;

            void Pesan(string teks, bool ok) { lblPesan.ForeColor = ok ? Color.SeaGreen : Color.Firebrick; lblPesan.Text = teks; }
            void Perbarui()
            {
                if (int.TryParse(jumlah.Text.Trim(), out var j) && j > 0)
                {
                    int setelah = masuk ? barang.Stok + j : barang.Stok - j;
                    lblSetelah.Text = $"Stok setelah: {setelah}";
                    lblSetelah.ForeColor = setelah < 0 ? Color.Firebrick : Color.Black;
                }
                else { lblSetelah.Text = "Stok setelah: -"; lblSetelah.ForeColor = Color.Gray; }
            }

            jumlah.TextChanged += (_, _) => Perbarui();
            void EnterSimpan(object? s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; simpan.PerformClick(); } }
            jumlah.KeyDown += EnterSimpan;
            if (alasan != null) alasan.KeyDown += EnterSimpan;

            simpan.Click += (_, _) =>
            {
                if (!int.TryParse(jumlah.Text.Trim(), out var j) || j <= 0) { Pesan("Jumlah harus berupa angka lebih dari 0.", false); jumlah.Focus(); jumlah.SelectAll(); return; }
                if (!masuk && j > barang.Stok) { Pesan($"Stok hanya {barang.Stok}, tidak bisa mengeluarkan {j}.", false); jumlah.Focus(); jumlah.SelectAll(); return; }
                hasilJumlah = j;
                hasilAlasan = alasan?.Text.Trim() ?? string.Empty;
                form.DialogResult = DialogResult.OK;
            };

            // Scan di dalam dialog: barang yang sama = +1, barang lain ditolak
            Pemindai.Pasang(form, kode =>
            {
                bool sama = string.Equals(kode, barang.Kode, StringComparison.OrdinalIgnoreCase)
                    || (barang.Barcode.Length > 0 && string.Equals(kode, barang.Barcode, StringComparison.OrdinalIgnoreCase));
                if (!sama)
                {
                    System.Media.SystemSounds.Beep.Play();
                    Pesan($"Kode {kode} bukan barang ini ({barang.Kode}).", false);
                    return;
                }
                int sekarang = int.TryParse(jumlah.Text.Trim(), out var j) && j > 0 ? j : 1;
                jumlah.Text = (sekarang + 1).ToString();
                jumlah.Focus(); jumlah.SelectAll();
                Pesan($"Terscan lagi: jumlah menjadi {sekarang + 1}.", true);
            });

            Perbarui();
            form.Shown += (_, _) => { jumlah.Focus(); jumlah.SelectAll(); };
            form.ShowDialog();
            if (hasilJumlah.HasValue) return (hasilJumlah.Value, hasilAlasan);
            return null;
        }

        // Kartu informasi barang untuk mode "Cek Barang": scan barang lain di dalam dialog akan berganti isi.
        // Mengembalikan barang terakhir yang ditampilkan.
        public static Barang InfoBarang(Barang awal, Func<Barang, string> detail, Func<string, Barang?> cari)
        {
            var terakhir = awal;
            using var form = new Form { Text = "Info Barang  (scan barang lain untuk berganti)", ClientSize = new Size(470, 300), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var lbl = new Label { Left = 15, Top = 15, Width = 440, Height = 215, Font = new Font("Consolas", 10F), Text = detail(awal) };
            var lblPesan = new Label { Left = 15, Top = 235, Width = 440, Height = 20, ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            // Tombol tanpa fokus dan tanpa AcceptButton supaya Enter dari scanner sampai ke Pemindai
            var tutup = new Button { Text = "Tutup (Esc)", Left = 185, Top = 262, Width = 100, DialogResult = DialogResult.Cancel, TabStop = false };
            form.Controls.AddRange(new Control[] { lbl, lblPesan, tutup });
            form.CancelButton = tutup;
            Pemindai.Pasang(form, kode =>
            {
                var b = cari(kode);
                if (b == null) { System.Media.SystemSounds.Beep.Play(); lblPesan.Text = $"Kode tidak dikenal: {kode}"; return; }
                terakhir = b;
                lbl.Text = detail(b);
                lblPesan.Text = string.Empty;
            });
            form.ShowDialog();
            return terakhir;
        }

        // Tampilkan tabel sederhana (dipakai untuk riwayat harga)
        public static void ShowTable(string title, string[] headers, List<string[]> rows)
        {
            using var form = new Form { Text = title, Width = 900, Height = 520, StartPosition = FormStartPosition.CenterParent };
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            foreach (var h in headers) grid.Columns.Add(h, h);
            foreach (var r in rows) grid.Rows.Add(r.Take(headers.Length).Cast<object>().ToArray());
            form.Controls.Add(grid);
            form.ShowDialog();
        }

        private static TextBox AddText(Form form, string label, string value, int top)
        {
            form.Controls.Add(new Label { Text = label, Left = 15, Top = top + 3, Width = 90 });
            var box = new TextBox { Left = 115, Top = top, Width = 220, Text = value }; form.Controls.Add(box); return box;
        }
    }
}
