using System.Text;

namespace SMKmart
{
    // Pembaca scanner barcode tipe "keyboard wedge" (mis. OKE PS2-USB V1.61).
    // Scanner mengetik isi barcode sangat cepat lalu menekan Enter. Kelas ini mengenali pola itu pada
    // sebuah form, dari kotak teks mana pun yang sedang fokus (atau tanpa fokus sama sekali), lalu:
    //   1. mengembalikan isi kotak teks seperti sebelum scan (kode tidak "nyasar" ke kotak),
    //   2. memanggil saatScan(kode).
    // Ketikan manusia lebih lambat dari JedaMaksMs per huruf, jadi tidak ikut terbaca sebagai scan.
    public sealed class Pemindai
    {
        public const int JedaMaksMs = 90;   // jeda maksimum antar huruf dalam satu scan
        public const int PanjangMin = 4;    // kode lebih pendek dari ini tidak dianggap scan

        private readonly Form form;
        private readonly Action<string> saatScan;
        private readonly StringBuilder buffer = new();
        private long terakhir;
        private TextBoxBase? kotak;
        private string teksAwal = string.Empty;

        public static Pemindai Pasang(Form form, Action<string> saatScan) => new Pemindai(form, saatScan);

        private Pemindai(Form form, Action<string> saatScan)
        {
            this.form = form;
            this.saatScan = saatScan;
            form.KeyPreview = true;
            form.KeyPress += OnKeyPress;
            form.KeyDown += OnKeyDown;
        }

        private void OnKeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            long sekarang = Environment.TickCount64;
            if (buffer.Length == 0 || sekarang - terakhir > JedaMaksMs)
            {
                // awal rangkaian ketikan baru: simpan isi kotak sebelum huruf pertama masuk
                buffer.Clear();
                kotak = form.ActiveControl as TextBoxBase;
                teksAwal = kotak?.Text ?? string.Empty;
            }
            buffer.Append(e.KeyChar);
            terakhir = sekarang;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            bool scan = buffer.Length >= PanjangMin && Environment.TickCount64 - terakhir <= JedaMaksMs;
            string kode = buffer.ToString().Trim();
            buffer.Clear();
            if (!scan) return; // Enter biasa dari keyboard

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (kotak != null && !kotak.IsDisposed && kotak.Text != teksAwal)
            {
                kotak.Text = teksAwal;
                kotak.SelectionStart = kotak.TextLength;
            }

            // dijalankan setelah event selesai, supaya aman membuka dialog di dalam saatScan
            form.BeginInvoke(new Action(() =>
            {
                if (!form.IsDisposed) saatScan(kode);
            }));
        }
    }
}
