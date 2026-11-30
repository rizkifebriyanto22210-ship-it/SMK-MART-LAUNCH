using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SMKmart
{
    public partial class Kasir : Form
    {
        private readonly Dictionary<string, int> keranjang = new(StringComparer.OrdinalIgnoreCase);
        private FlowLayoutPanel? daftarBarangPanel;
        private Label? ringkasanKeranjang;
        private Label? lblScan;
        private readonly System.Windows.Forms.Timer timerPesanScan = new() { Interval = 6000 };
        private const string PetunjukScan = "SIAP SCAN   |   ketik 5* lalu scan untuk beli 5 sekaligus";
        private readonly System.Windows.Forms.Timer timerUkuran = new() { Interval = 150 };

        public Kasir()
        {
            InitializeComponent();
            Bantu.CegahEnterTurun(this);
            Load += Kasir_Load;
            FormClosed += (_, _) =>
            {
                timerUkuran.Dispose();
                timerPesanScan.Dispose();
                if (Fitur.Aktif("kasir.tutup_keluar_aplikasi")) Application.Exit();
            };

            Bantu.PasangCariTunda(textBox1, () => { if (Fitur.Aktif("kasir.cari_barang")) TampilkanBarang(textBox1.Text); });
            textBox1.KeyDown += TextBox1_KeyDown;
            Pemindai.Pasang(this, HasilScan);
            timerPesanScan.Tick += (_, _) => { timerPesanScan.Stop(); ResetPesanScan(); };
            textBox2.TextChanged += (_, _) => HitungKembalian();
            button1.Click += (_, _) => SetPembayaran(100000);
            button2.Click += (_, _) => SetPembayaran(50000);
            button3.Click += (_, _) => SetPembayaran(20000);
            button4.Click += (_, _) => SetPembayaran(10000);
            button5.Click += (_, _) => { if (Fitur.Aktif("kasir.batal")) KosongkanKeranjang(); };
            button6.Click += (_, _) => SelesaikanPembayaran();
            button7.Click += (_, _) => TampilkanRiwayat();
            button8.Click += (_, _) => TampilkanDaftarBarang();
            timerUkuran.Tick += (_, _) => { timerUkuran.Stop(); if (daftarBarangPanel != null) RefreshCart(); };
            flowLayoutPanel2.SizeChanged += (_, _) => { timerUkuran.Stop(); timerUkuran.Start(); };
        }

        private void TampilkanRiwayat()
        {
            if (!Fitur.Aktif("kasir.riwayat")) return;
            var baris = DataStore.BacaRiwayat().AsEnumerable().Reverse()
                .Select(t => new[] { t.Tanggal, t.Kode, t.NamaBarang, Bantu.Angka(t.Harga), t.Jumlah.ToString(), Bantu.Angka(t.Subtotal), Bantu.Angka(t.Total) })
                .ToList();
            InputDialog.ShowTable("Riwayat Transaksi", new[] { "Tanggal", "Kode", "Nama", "Harga", "Jumlah", "Subtotal", "Total" }, baris);
        }

        private void TampilkanDaftarBarang()
        {
            if (!Fitur.Aktif("kasir.lihat_barang")) return;
            var baris = DataStore.Barang.Where(b => !b.IsDihapus)
                .Select(b => new[] { b.Kode, b.NamaBarang, Bantu.Angka(b.Harga), b.Stok.ToString(), b.Status })
                .ToList();
            InputDialog.ShowTable("Daftar Barang", new[] { "Kode", "Nama Barang", "Harga", "Stok", "Status" }, baris);
        }

        private void Kasir_Load(object? sender, EventArgs e)
        {
            if (Fitur.Aktif("kasir.muat_data")) DataStore.Load();
            button6.Enabled = false;

            daftarBarangPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(0, 0, 64),
                Padding = new Padding(8),
                WrapContents = true
            };
            tableLayoutPanel2.Controls.Add(daftarBarangPanel, 0, 1);
            ringkasanKeranjang = new Label
            {
                Text = "0 jenis (0 unit)",
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(390, 5),
                Size = new Size(190, 28)
            };
            panel5.Controls.Add(ringkasanKeranjang);
            TampilkanBarang();
            RefreshCart();
            textBox1.PlaceholderText = "Scan barcode atau ketik kode / nama barang";
            lblScan = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(240, 7),
                Size = new Size(Math.Max(300, panel4.ClientSize.Width - 250), 26)
            };
            panel4.Controls.Add(lblScan);
            ResetPesanScan();
            ActiveControl = textBox1;
        }

        // Data barang ditampilkan pada area kiri, memakai kartu yang sudah ada.
        private void TampilkanBarang(string kataKunci = "")
        {
            if (daftarBarangPanel == null) return;
            daftarBarangPanel.SuspendLayout();
            HapusIsi(daftarBarangPanel);
            if (!Fitur.Aktif("kasir.tampil_barang")) { daftarBarangPanel.ResumeLayout(); return; }
            string cari = Fitur.Aktif("kasir.cari_barang") ? kataKunci.Trim() : string.Empty;
            foreach (var barang in DataStore.Barang.Where(x => !x.IsDihapus &&
                (cari.Length == 0 || x.Kode.Contains(cari, StringComparison.OrdinalIgnoreCase) ||
                 x.NamaBarang.Contains(cari, StringComparison.OrdinalIgnoreCase))))
            {
                var kartu = new CardBarang { DataBarang = barang, Margin = new Padding(8), Size = new Size(270, 145) };
                kartu.CardClicked += (_, dipilih) => TambahKeKeranjang(dipilih);
                daftarBarangPanel.Controls.Add(kartu);
            }
            daftarBarangPanel.ResumeLayout();
        }

        // ===================== SCAN BARCODE =====================
        // Scanner (OKE PS2-USB) terbaca sebagai keyboard. Pemindai membaca ketikan beruntun yang sangat cepat
        // diakhiri Enter, dari kotak mana pun yang sedang fokus, lalu memanggil HasilScan.
        private void HasilScan(string kode)
        {
            if (!Fitur.Aktif("kasir.scan")) return;
            int jumlah = 1;
            // Ketik "5*" di kotak cari lalu scan = beli 5 sekaligus
            if (Fitur.Aktif("kasir.scan_kalikan") && ActiveControl == textBox1)
            {
                var m = Regex.Match(textBox1.Text.Trim(), @"^(\d{1,3})\s*[*xX]$");
                if (m.Success) jumlah = Math.Max(1, int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
            }
            if (ProsesKode(kode, jumlah) && ActiveControl == textBox1) textBox1.Clear();
        }

        // Cadangan untuk scanner yang lambat atau kode yang diketik manual: Enter di kotak cari
        // dengan isi persis sama dengan Barcode/Kode barang = tambahkan ke keranjang.
        private void TextBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (!Fitur.Aktif("kasir.scan")) return;
            string teks = textBox1.Text.Trim();
            if (teks.Length == 0 || DataStore.CariDariScan(teks) == null) return; // bukan kode: anggap pencarian biasa
            if (ProsesKode(teks, 1)) textBox1.Clear();
        }

        private bool ProsesKode(string kode, int jumlah)
        {
            var barang = DataStore.CariDariScan(kode);
            if (barang == null) { TampilScan($"Kode tidak dikenal: {kode}  (daftarkan barcode di Kelola Barang / Gudang)", false); return false; }
            if (barang.IsDihapus) { TampilScan($"{barang.Kode} {barang.NamaBarang}: barang sudah dinonaktifkan", false); return false; }
            if (!Fitur.Aktif("kasir.tambah_keranjang")) return false;
            if (barang.Stok <= 0) { TampilScan($"{barang.Kode} {barang.NamaBarang}: STOK HABIS", false); return false; }

            int ada = keranjang.TryGetValue(barang.Kode, out var lama) ? lama : 0;
            int tambah = Math.Min(jumlah, barang.Stok - ada);
            if (tambah <= 0) { TampilScan($"{barang.Kode} {barang.NamaBarang}: stok hanya {barang.Stok}, semuanya sudah di keranjang", false); return false; }

            keranjang[barang.Kode] = ada + tambah;
            RefreshCart();

            string info = $"{barang.Kode}  {barang.NamaBarang}  +{tambah}  (keranjang: {ada + tambah})";
            if (tambah < jumlah) info += $"  - stok hanya {barang.Stok}";
            else if (barang.Stok <= barang.MinStok) info += "  - stok menipis";
            TampilScan(info, true);
            return true;
        }

        private void TampilScan(string teks, bool berhasil)
        {
            if (lblScan == null) return;
            lblScan.ForeColor = berhasil ? Color.FromArgb(34, 197, 94) : Color.FromArgb(248, 113, 113);
            lblScan.Text = teks;
            timerPesanScan.Stop();
            timerPesanScan.Start();
            if (!berhasil) System.Media.SystemSounds.Beep.Play();
        }

        private void ResetPesanScan()
        {
            if (lblScan == null) return;
            lblScan.ForeColor = Color.FromArgb(148, 163, 184);
            lblScan.Text = PetunjukScan;
        }

        private void TambahKeKeranjang(Barang barang)
        {
            if (!Fitur.Aktif("kasir.tambah_keranjang")) return;
            int jumlah = keranjang.TryGetValue(barang.Kode, out var lama) ? lama : 0;
            if (jumlah >= barang.Stok) { MessageBox.Show("Stok barang tidak mencukupi.", "Stok Habis"); return; }
            keranjang[barang.Kode] = jumlah + 1;
            RefreshCart();
        }

        private void RefreshCart()
        {
            flowLayoutPanel2.SuspendLayout();
            HapusIsi(flowLayoutPanel2);
            flowLayoutPanel2.WrapContents = false;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.AutoScroll = true;

            int jumlahItem = 0;
            decimal total = 0;
            int nomorUrut = 1;

            foreach (var item in keranjang.ToList())
            {
                var barang = DataStore.Barang.FirstOrDefault(x => x.Kode == item.Key && !x.IsDihapus);
                if (barang == null)
                {
                    keranjang.Remove(item.Key);
                    continue;
                }

                decimal subtotalItem = barang.Harga * item.Value;
                total += subtotalItem;
                jumlahItem += item.Value;

                int lebarKartu = Math.Max(260, flowLayoutPanel2.ClientSize.Width - 18);

                var kartu = new Panel
                {
                    Width = lebarKartu,
                    Height = 108,
                    BackColor = Color.FromArgb(13, 21, 46), // Warna kartu gelap #0D152E
                    Margin = new Padding(4, 4, 4, 8)
                };

                BentukKartu(kartu);

                // Efek sudut membulat (rounded) + garis tepi tipis seperti desain hijau
                kartu.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var rect = new Rectangle(0, 0, kartu.Width - 1, kartu.Height - 1);
                    using (var path = BuatRoundedPath(rect, 12))
                    using (var penBorder = new Pen(Color.FromArgb(30, 48, 86), 1.2f))
                    {
                        e.Graphics.DrawPath(penBorder, path);
                    }

                    // Garis pemisah tipis di tengah kartu (di atas tombol Hapus & +/-)
                    using (var penGaris = new Pen(Color.FromArgb(24, 38, 72), 1f))
                    {
                        e.Graphics.DrawLine(penGaris, 14, 66, kartu.Width - 14, 66);
                    }
                };

                // 1. Baris Atas Kiri: Nomor urut + Kode Barang (Warna Cyan)
                var lblKode = new Label
                {
                    Text = $"{nomorUrut}. {barang.Kode}",
                    ForeColor = Color.FromArgb(56, 189, 248),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Location = new Point(14, 10),
                    AutoSize = true
                };

                // 2. Baris Atas Kanan: Subtotal Item (Warna Hijau Terang)
                var lblSubtotal = new Label
                {
                    Text = $"Rp{subtotalItem:N0}".Replace(",", "."),
                    ForeColor = Color.FromArgb(34, 197, 94),
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(lebarKartu - 135, 9),
                    Size = new Size(120, 22)
                };

                // 3. Baris Tengah Kiri: Nama Barang (Putih Bold)
                var lblNama = new Label
                {
                    Text = barang.NamaBarang,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Location = new Point(14, 28),
                    Size = new Size(lebarKartu - 145, 20),
                    AutoEllipsis = true
                };

                // 4. Baris Tengah Kiri Bawah: Rincian "1 x Rp3.500"
                var lblRincian = new Label
                {
                    Text = $"{item.Value} x Rp{barang.Harga:N0}".Replace(",", "."),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                    Location = new Point(14, 47),
                    AutoSize = true
                };

                // 5. Bawah Kiri: Tombol "🗑 Hapus"
                var btnHapus = new Label
                {
                    Text = "Hapus",
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                    Location = new Point(14, 76),
                    AutoSize = true,
                    Cursor = Cursors.Hand
                };
                btnHapus.MouseEnter += (_, _) => btnHapus.ForeColor = Color.FromArgb(248, 113, 113);
                btnHapus.MouseLeave += (_, _) => btnHapus.ForeColor = Color.FromArgb(148, 163, 184);
                btnHapus.Click += (_, _) => { if (!Fitur.Aktif("kasir.hapus_item")) return; keranjang.Remove(barang.Kode); RefreshCart(); };

                // 6. Bawah Kanan: Stepper [ - ]  1  [ + ]
                int posXStepper = lebarKartu - 110;
                var btnKurang = BuatTombolStepper("−", new Point(posXStepper, 72));
                var lblQty = new Label
                {
                    Text = item.Value.ToString(),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(posXStepper + 30, 72),
                    Size = new Size(34, 26)
                };
                var btnTambah = BuatTombolStepper("+", new Point(posXStepper + 66, 72));

                btnKurang.Click += (_, _) => UbahJumlah(barang.Kode, -1);
                btnTambah.Click += (_, _) => UbahJumlah(barang.Kode, 1);

                kartu.Controls.AddRange(new Control[]
                {
                    lblKode, lblSubtotal, lblNama, lblRincian,
                    btnHapus, btnKurang, lblQty, btnTambah
                });

                flowLayoutPanel2.Controls.Add(kartu);
                nomorUrut++;
            }

            if (ringkasanKeranjang != null)
            {
                ringkasanKeranjang.Text = $"{keranjang.Count} jenis ({jumlahItem} unit)";
            }

            if (keranjang.Count == 0)
            {
                flowLayoutPanel2.Controls.Add(new Label
                {
                    Text = "Keranjang masih kosong\nKlik barang di sebelah kiri untuk menambahkan",
                    ForeColor = Color.FromArgb(148, 163, 184),
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Width = Math.Max(260, flowLayoutPanel2.ClientSize.Width - 18),
                    Height = 130,
                    Margin = new Padding(4)
                });
            }

            label5.Text = $"Rp{total:N0}".Replace(",", ".");
            flowLayoutPanel2.ResumeLayout();
            HitungKembalian();
        }

        // Lepas semua kontrol anak lalu Dispose (ditunda supaya aman bila dipanggil dari Click kontrol itu sendiri)
        private void HapusIsi(Control panel)
        {
            var lama = panel.Controls.Cast<Control>().ToList();
            panel.Controls.Clear();
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(new Action(() => { foreach (var c in lama) c.Dispose(); }));
            else
                foreach (var c in lama) c.Dispose();
        }

        // Sudut membulat dipasang sekali (dan saat ukuran berubah), bukan di setiap Paint
        private static void BentukKartu(Panel kartu)
        {
            void Atur()
            {
                using var path = BuatRoundedPath(new Rectangle(0, 0, kartu.Width, kartu.Height), 12);
                kartu.Region?.Dispose();
                kartu.Region = new Region(path);
            }
            kartu.SizeChanged += (_, _) => Atur();
            Atur();
        }

        private static Button BuatTombolStepper(string simbol, Point lokasi)
        {
            var tombol = new Button
            {
                Text = simbol,
                Width = 28,
                Height = 26,
                Location = lokasi,
                BackColor = Color.FromArgb(19, 31, 66),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                TabStop = false,
                Cursor = Cursors.Hand
            };
            tombol.FlatAppearance.BorderColor = Color.FromArgb(42, 65, 115);
            tombol.FlatAppearance.BorderSize = 1;
            tombol.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 50, 100);
            return tombol;
        }

        private static GraphicsPath BuatRoundedPath(Rectangle rect, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void UbahJumlah(string kode, int perubahan)
        {
            if (!Fitur.Aktif("kasir.ubah_jumlah")) return;
            var barang = DataStore.Barang.FirstOrDefault(x => x.Kode == kode);
            if (barang == null) return;
            int jumlah = (keranjang.TryGetValue(kode, out var nilai) ? nilai : 0) + perubahan;
            if (jumlah <= 0) keranjang.Remove(kode); else if (jumlah <= barang.Stok) keranjang[kode] = jumlah;
            RefreshCart();
        }

        private decimal TotalBelanja() => keranjang.Sum(x => (DataStore.Barang.FirstOrDefault(b => b.Kode == x.Key)?.Harga ?? 0) * x.Value);

        private void SetPembayaran(decimal nilai) { if (!Fitur.Aktif("kasir.tombol_uang")) return; textBox2.Text = nilai.ToString("0", CultureInfo.InvariantCulture); HitungKembalian(); }

        private static decimal BacaNominal(string teks)
        {
            string nilai = (teks ?? string.Empty).Trim().Replace("Rp", "", StringComparison.OrdinalIgnoreCase).Replace(" ", "");
            if (nilai.Contains('.') || nilai.Contains(','))
            {
                nilai = nilai.Replace(".", "").Replace(",", "");
            }
            return decimal.TryParse(nilai, NumberStyles.Number, CultureInfo.InvariantCulture, out var hasil) ? hasil : 0;
        }

        private void HitungKembalian()
        {
            if (!Fitur.Aktif("kasir.hitung_kembalian")) { button6.Enabled = false; return; }
            decimal pembayaran = BacaNominal(textBox2.Text);
            decimal selisih = pembayaran - TotalBelanja();
            label6.Text = selisih < 0 ? $"KURANG : Rp{Math.Abs(selisih):N0}" : $"KEMBALIAN : Rp{selisih:N0}";
            button6.Enabled = keranjang.Count > 0 && pembayaran >= TotalBelanja();
        }

        private void KosongkanKeranjang() { keranjang.Clear(); textBox2.Clear(); RefreshCart(); textBox1.Focus(); }

        private void SelesaikanPembayaran()
        {
            if (!Fitur.Aktif("kasir.bayar")) return;
            decimal total = TotalBelanja();
            var waktu = DateTime.Now;
            if (!button6.Enabled) { MessageBox.Show("Masukkan uang pembayaran yang cukup.", "Pembayaran"); return; }
            foreach (var item in keranjang.ToList())
            {
                var barang = DataStore.Barang.First(b => b.Kode == item.Key);
                barang.Stok -= item.Value;
                DataStore.TambahTransaksi(waktu, barang, item.Value, total);
                if (Fitur.Aktif("kasir.catat_aktivitas")) DataStore.Log($"Menjual {barang.NamaBarang} sebanyak {item.Value}");
            }
            DataStore.SaveBarang(); MessageBox.Show("Pembayaran berhasil.", "Selesai"); KosongkanKeranjang(); TampilkanBarang(textBox1.Text);
        }

        // Handler bawaan desain (dipakai di Kasir.Designer.cs)
        private void tableLayoutPanel2_Paint(object? sender, PaintEventArgs e)
        {
        }

        private void flowLayoutPanel2_Paint(object? sender, PaintEventArgs e)
        {
        }
    }
}