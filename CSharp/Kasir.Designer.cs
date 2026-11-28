
namespace SMKmart
{
    partial class Kasir
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();

            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();

            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();

            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // FORM KASIR
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Name = "Kasir";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SMK MART - Kasir";

            // BUTTON NOMINAL 1
            this.button1.Name = "button1";
            this.button1.Text = "100.000";

            // BUTTON NOMINAL 2
            this.button2.Name = "button2";
            this.button2.Text = "50.000";

            // BUTTON NOMINAL 3
            this.button3.Name = "button3";
            this.button3.Text = "20.000";

            // BUTTON NOMINAL 4
            this.button4.Name = "button4";
            this.button4.Text = "10.000";

            // BUTTON BATAL
            this.button5.Name = "button5";
            this.button5.Text = "BATAL";

            // BUTTON SELESAIKAN
            this.button6.Name = "button6";
            this.button6.Text = "SELESAIKAN PEMBAYARAN";

            // BUTTON RIWAYAT
            this.button7.Name = "button7";
            this.button7.Text = "RIWAYAT TRANSAKSI";
            this.button7.Click += new System.EventHandler(this.button7_Click);

            // BUTTON LIHAT BARANG
            this.button8.Name = "button8";
            this.button8.Text = "LIHAT BARANG";
            this.button8.Click += new System.EventHandler(this.button8_Click);

            // TEXTBOX PENCARIAN
            this.textBox1.Name = "textBox1";

            // TEXTBOX PEMBAYARAN
            this.textBox2.Name = "textBox2";

            // KERANJANG
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";

            // LABEL TOTAL
            this.label4.Name = "label4";
            this.label4.Text = "TOTAL BELANJA";

            // LABEL NOMINAL TOTAL
            this.label5.Name = "label5";
            this.label5.Text = "Rp0";

            // LABEL KEMBALIAN
            this.label6.Name = "label6";
            this.label6.Text = "KEMBALIAN : Rp0";

            // EVENT FORM
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Kasir_FormClosed);
            this.Load += new System.EventHandler(this.Kasir_Load);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}
