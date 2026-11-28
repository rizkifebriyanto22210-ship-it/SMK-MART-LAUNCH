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

        public static (string Nama, decimal Harga, int Stok, int MinStok)? Product(Barang? current = null)
        {
            using var form = new Form { Text = current == null ? "Tambah Barang" : "Edit Barang", Width = 380, Height = 275, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var nama = AddText(form, "Nama Barang", current?.NamaBarang ?? "", 15);
            var harga = AddText(form, "Harga", (current?.Harga ?? 0).ToString(), 50);
            var stok = AddText(form, "Stok", (current?.Stok ?? 0).ToString(), 85);
            var min = AddText(form, "Min Stok", (current?.MinStok ?? 0).ToString(), 120);
            var ok = new Button { Text = "Simpan", DialogResult = DialogResult.OK, Left = 115, Top = 165, Width = 100 }; form.Controls.Add(ok); form.AcceptButton = ok;
            if (form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(nama.Text) && decimal.TryParse(harga.Text, out var h) && int.TryParse(stok.Text, out var s) && int.TryParse(min.Text, out var m)) return (nama.Text.Trim(), h, s, m);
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
