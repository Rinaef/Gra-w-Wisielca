using System;
using System.Windows.Forms;

namespace Gra_w_wisielca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void WczytajGranie(object sender, EventArgs e)
        {
            OknoGry WidokGry = new OknoGry();
            if (WidokGry.graMozeStartowac)
            {
                WidokGry.Show();
                this.Hide();
            }
            else
            {
                WidokGry.Dispose(); // opcjonalnie
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Pomoc StronaPomocy = new Pomoc();
            StronaPomocy.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Statystyki StronaStatystyk = new Statystyki();
            StronaStatystyk.Show();
            this.Hide();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}