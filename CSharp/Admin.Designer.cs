
namespace SMKmart
{
    partial class Admin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem kELOLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem laporanPenjualanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem laporanPenjualanToolStripMenuItem1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panel1 = new System.Windows.Forms.Panel();
            panel2 = new System.Windows.Forms.Panel();
            panel6 = new System.Windows.Forms.Panel();

            pictureBox2 = new System.Windows.Forms.PictureBox();

            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();

            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            button5 = new System.Windows.Forms.Button();

            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();

            menuStrip1 = new System.Windows.Forms.MenuStrip();
            kELOLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            laporanPenjualanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            laporanPenjualanToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();

            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();

            menuStrip1.SuspendLayout();
            SuspendLayout();

            // FORM
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1200, 720);
            MinimumSize = new System.Drawing.Size(1000, 650);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Text = "SMK MART - Admin";

            Load += Admin_Load;
            FormClosed += Admin_FormClosed;

            // PANEL SIDEBAR
            panel1.BackColor = System.Drawing.Color.FromArgb(25, 38, 59);
            panel1.Dock = System.Windows.Forms.DockStyle.Left;
            panel1.Width = 250;
            panel1.Name = "panel1";

            // LOGO
            pictureBox2.Location = new System.Drawing.Point(65, 35);
            pictureBox2.Size = new System.Drawing.Size(120, 100);
            pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox2.BackColor = System.Drawing.Color.Transparent;
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Click += pictureBox2_Click;

            // JUDUL SIDEBAR
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            label2.ForeColor = System.Drawing.Color.White;
            label2.Location = new System.Drawing.Point(55, 145);
            label2.Text = "SMK MART";

            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            label3.ForeColor = System.Drawing.Color.FromArgb(190, 200, 215);
            label3.Location = new System.Drawing.Point(83, 178);
            label3.Text = "ADMIN PANEL";

            // BUTTON KELOLA AKUN
            button2.BackColor = System.Drawing.Color.FromArgb(43, 59, 82);
            button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.ForeColor = System.Drawing.Color.White;
            button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button2.Location = new System.Drawing.Point(20, 240);
            button2.Size = new System.Drawing.Size(210, 48);
            button2.Text = "   Kelola Akun";
            button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button2.Cursor = System.Windows.Forms.Cursors.Hand;
            button2.Click += button2_Click;

            // BUTTON KELOLA BARANG
            button4.BackColor = System.Drawing.Color.FromArgb(43, 59, 82);
            button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 0;
            button4.ForeColor = System.Drawing.Color.White;
            button4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button4.Location = new System.Drawing.Point(20, 300);
            button4.Size = new System.Drawing.Size(210, 48);
            button4.Text = "   Kelola Barang";
            button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button4.Cursor = System.Windows.Forms.Cursors.Hand;
            button4.Click += button4_Click;

            // BUTTON LAPORAN AKTIVITAS
            button3.BackColor = System.Drawing.Color.FromArgb(43, 59, 82);
            button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.ForeColor = System.Drawing.Color.White;
            button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button3.Location = new System.Drawing.Point(20, 360);
            button3.Size = new System.Drawing.Size(210, 48);
            button3.Text = "   Laporan Aktivitas";
            button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button3.Cursor = System.Windows.Forms.Cursors.Hand;
            button3.Click += button3_Click;

            // BUTTON LAPORAN PENJUALAN
            button5.BackColor = System.Drawing.Color.FromArgb(43, 59, 82);
            button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button5.ForeColor = System.Drawing.Color.White;
            button5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button5.Location = new System.Drawing.Point(20, 420);
            button5.Size = new System.Drawing.Size(210, 48);
            button5.Text = "   Laporan Penjualan";
            button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button5.Cursor = System.Windows.Forms.Cursors.Hand;
            button5.Click += button5_Click;

            // BUTTON LOGOUT
            button1.BackColor = System.Drawing.Color.FromArgb(190, 55, 55);
            button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.ForeColor = System.Drawing.Color.White;
            button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button1.Location = new System.Drawing.Point(20, 600);
            button1.Size = new System.Drawing.Size(210, 45);
            button1.Text = "   Logout";
            button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button1.Cursor = System.Windows.Forms.Cursors.Hand;
            button1.Click += button1_Click;

            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button1);

            // PANEL HEADER
            panel2.BackColor = System.Drawing.Color.White;
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Height = 85;
            panel2.Padding = new System.Windows.Forms.Padding(30, 0, 20, 0);
            panel2.Name = "panel2";
            panel2.Paint += panel2_Paint;

            // TITLE
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.FromArgb(25, 38, 59);
            label1.Location = new System.Drawing.Point(30, 20);
            label1.Text = "Dashboard Admin";
            label1.Name = "label1";
            label1.Click += label1_Click;

            panel2.Controls.Add(label1);

            // PANEL KONTEN
            panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            panel6.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            panel6.Padding = new System.Windows.Forms.Padding(30);
            panel6.Name = "panel6";
            panel6.Paint += panel6_Paint;

            // TABLE LAYOUT UTAMA
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;

            tableLayoutPanel2.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            tableLayoutPanel2.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            // TABLE LAYOUT KONTEN
            tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.BackColor = System.Drawing.Color.White;
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.Paint += tableLayoutPanel4_Paint;

            tableLayoutPanel4.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            tableLayoutPanel4.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 0);
            panel6.Controls.Add(tableLayoutPanel2);

            // MENU STRIP
            menuStrip1.BackColor = System.Drawing.Color.White;
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Visible = false;

            kELOLToolStripMenuItem.Text = "Kelola";
            kELOLToolStripMenuItem.Click += kELOLToolStripMenuItem_Click;

            laporanPenjualanToolStripMenuItem.Text = "Laporan";
            laporanPenjualanToolStripMenuItem.Click += laporanPenjualanToolStripMenuItem_Click;

            laporanPenjualanToolStripMenuItem1.Text = "Laporan Penjualan";
            laporanPenjualanToolStripMenuItem1.Click += laporanPenjualanToolStripMenuItem1_Click;

            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                kELOLToolStripMenuItem,
                laporanPenjualanToolStripMenuItem,
                laporanPenjualanToolStripMenuItem1
            });

            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            menuStrip1.ItemClicked += menuStrip1_ItemClicked_1;
            menuStrip1.ItemClicked += menuStrip1_ItemClicked_2;

            // SUSUN FORM
            Controls.Add(panel6);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);

            panel1.ResumeLayout(false);
            panel1.PerformLayout();

            panel2.ResumeLayout(false);
            panel2.PerformLayout();

            panel6.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
