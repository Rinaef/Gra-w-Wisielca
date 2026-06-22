using System;
using System.Windows.Forms;

namespace Gra_w_wisielca
{
    public partial class Pomoc : Form
    {
        public Pomoc()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Widok = new Form1();
            Widok.Show();
            this.Hide();
        }
    }
}
