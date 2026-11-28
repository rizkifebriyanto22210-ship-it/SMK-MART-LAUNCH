using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMKmart
{
    public partial class AktivitasAdmin : Form
    {
        public AktivitasAdmin()
        {
            InitializeComponent();
            Load += AktivitasAdmin_Load;
            FormClosed += (_, _) => Application.Exit();
        }

        private void AktivitasAdmin_Load(object? sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            var daftar = DataStore.BacaAktivitas("Admin");
            daftar.Reverse();
            foreach (var a in daftar)
                dataGridView1.Rows.Add(a.Tanggal, a.Nama, a.Teks);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LaporanAktivitas laporanAktivitas = new LaporanAktivitas();
            laporanAktivitas.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AktivitasAdmin_Load_1(object sender, EventArgs e)
        {

        }
    }
}
