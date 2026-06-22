using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gra_w_wisielca
{
    public partial class Statystyki : Form
    {
        private readonly string sciezkaStatystyk = "statystyki.txt";

        public Statystyki()
        {
            InitializeComponent();
            this.Load += Statystyki_Load;
        }

        private void Statystyki_Load(object sender, EventArgs e)
        {
            listBoxStatystyki.Items.Clear();

            if (File.Exists(sciezkaStatystyk))
            {
                var linie = File.ReadAllLines(sciezkaStatystyk);

                var posortowane = linie
                    .Select(linia => new
                    {
                        Tekst = linia,
                        Rekord = WyciagnijLiczbeWygranych(linia)
                    })
                    .OrderByDescending(x => x.Rekord)
                    .Select(x => x.Tekst);

                foreach (var wpis in posortowane)
                {
                    listBoxStatystyki.Items.Add(wpis);
                }
            }
            else
            {
                listBoxStatystyki.Items.Add("Brak danych.");
            }
        }

        private int WyciagnijLiczbeWygranych(string linia)
        {
            // Oczekiwany format: "... , Rekord X"
            var match = Regex.Match(linia, @"Rekord (\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int liczba))
            {
                return liczba;
            }
            return 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Widok = new Form1();
            Widok.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBoxStatystyki.Items.Clear();

            if (File.Exists(sciezkaStatystyk))
            {
                File.WriteAllText(sciezkaStatystyk, string.Empty); // Czyści zawartość pliku
            }
        }
    }
}