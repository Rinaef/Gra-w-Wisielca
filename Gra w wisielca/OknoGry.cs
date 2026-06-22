using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Gra_w_wisielca
{
    public partial class OknoGry : Form
    {
        private List<string> haslaLatwe = new List<string>(File.ReadAllLines($"hasla\\haslaLatwe.txt"));
        private List<string> haslaSrednie = new List<string>(File.ReadAllLines($"hasla\\haslaSrednie.txt"));
        private List<string> haslaTrudne = new List<string>(File.ReadAllLines($"hasla\\haslaTrudne.txt"));

        private List<string> dostepneLatwe;
        private List<string> dostepneSrednie;
        private List<string> dostepneTrudne;

        private string prawdziweHaslo;
        private int zycia = 11;
        private int wygranePodRzad = 0;
        private readonly string sciezkaStatystyk = "statystyki.txt";
        private readonly string sciezkaZapisu = "stan_gry.txt";

        private string nick;
        public bool graMozeStartowac { get; private set; } = false;
        private string poziomTrudnosci;
        private string userId;

        public OknoGry()
        {
            InitializeComponent();

            dostepneLatwe = haslaLatwe.ToList();
            dostepneSrednie = haslaSrednie.ToList();
            dostepneTrudne = haslaTrudne.ToList();

            AktualizujObrazekWisielca();
            if (File.Exists(sciezkaZapisu))
            {
                if (MessageBox.Show("Czy chcesz kontynuować poprzednią grę?", "Wczytaj", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    WczytajStanGry();
                    AktualizujStatystykiNaEkranie();
                    graMozeStartowac = true;
                }
                else
                {
                    // Wczytaj dane z zapisu, aby zapisać statystykę przed usunięciem zapisu
                    var linie = File.ReadAllLines(sciezkaZapisu);
                    var mapa = linie.Select(l => l.Split('=')).ToDictionary(x => x[0], x => x[1]);

                    nick = mapa["nick"];
                    userId = mapa.ContainsKey("userId") ? mapa["userId"] : Guid.NewGuid().ToString();
                    wygranePodRzad = int.Parse(mapa["wygrane"]);

                    ZapiszStatystyke(); // Zapisz statystykę przed skasowaniem zapisu
                    File.Delete(sciezkaZapisu); // Usuń zapisany stan gry
                    wygranePodRzad = 0;

                    // Rozpocznij nową grę
                    var wynikPrompta = Prompt.ShowDialog("Podaj swój nick:", "Nick gracza");
                    if (wynikPrompta.HasValue)
                    {
                        nick = wynikPrompta.Value.nick;
                        poziomTrudnosci = wynikPrompta.Value.trudnosc;
                        AktualizujPoziomTrudnosciNaEkranie();
                        userId = Guid.NewGuid().ToString();
                        ResetujGre();
                        graMozeStartowac = true;
                    }
                    else
                    {
                        graMozeStartowac = false;
                        Close(); // lub Hide()
                    }

                }

            }
            else
            {
                var wynikPrompta = Prompt.ShowDialog("Podaj swój nick:", "Nick gracza");
                if (wynikPrompta.HasValue)
                {
                    nick = wynikPrompta.Value.nick;
                    poziomTrudnosci = wynikPrompta.Value.trudnosc;
                    AktualizujPoziomTrudnosciNaEkranie();
                    userId = Guid.NewGuid().ToString();
                    ResetujGre();
                    graMozeStartowac = true;
                }
                else
                {
                    graMozeStartowac = false;
                    Close(); // lub Hide()
                }

            }
        }

        private void LosujHaslo()
        {
            Random rnd = new Random();
            List<string> zrodloHasel;

            switch (poziomTrudnosci)
            {
                case "Łatwy": zrodloHasel = dostepneLatwe; break;
                case "Średni": zrodloHasel = dostepneSrednie; break;
                case "Trudny": zrodloHasel = dostepneTrudne; break;
                default: zrodloHasel = dostepneLatwe; break;
            }

            if (zrodloHasel.Count == 0)
            {
                MessageBox.Show("Wykorzystano wszystkie hasła. Lista zostanie zresetowana.");
                ResetujListeHasel();
                LosujHaslo();
                return;
            }

            int indeks = rnd.Next(zrodloHasel.Count);
            prawdziweHaslo = zrodloHasel[indeks];
            zrodloHasel.RemoveAt(indeks);
        }

        private void ResetujListeHasel()
        {
            dostepneLatwe = haslaLatwe.ToList();
            dostepneSrednie = haslaSrednie.ToList();
            dostepneTrudne = haslaTrudne.ToList();
        }

        private void UkryjHaslo()
        {
            label1.Text = string.Join(" ", prawdziweHaslo.Select(c => "_"));
        }

        public void ResetujGre(bool zachowajZycie = false)
        {
            listBox1.Items.Clear();
            LosujHaslo();
            UkryjHaslo();
            textBox1.Clear();

            if (!zachowajZycie)
                zycia = 11;

            AktualizujLicznikZyc();
            AktualizujStatystykiNaEkranie();
            AktualizujObrazekWisielca();
        }

        private void AktualizujLicznikZyc()
        {
            labelZycia.Text = $"Życia: {zycia}";
        }

        private void AktualizujHaslo(string trafionaLitera)
        {
            string[] aktualne = label1.Text.Split(' ');

            for (int i = 0; i < prawdziweHaslo.Length; i++)
            {
                if (char.ToUpper(prawdziweHaslo[i]) == trafionaLitera[0])
                    aktualne[i] = trafionaLitera;
            }

            label1.Text = string.Join(" ", aktualne);

            if (!label1.Text.Contains("_"))
            {
                MessageBox.Show("Wygrałeś! Gratulacje!");
                wygranePodRzad++;

                switch (poziomTrudnosci)
                {
                    case "Średni": zycia = Math.Min(zycia + 4, 11); break;
                    case "Trudny": zycia = Math.Min(zycia + 2, 11); break;
                    default: zycia = 11; break;
                }
                ResetujGre(zachowajZycie: true);
            }
        }

        private void ZapiszStatystyke()
        {
            if (wygranePodRzad > 0)
            {
                string nowyWpis = $"{DateTime.Now} {nick} Rekord {wygranePodRzad}";
                List<string> linie = new List<string>();

                if (File.Exists(sciezkaStatystyk))
                {
                    linie = File.ReadAllLines(sciezkaStatystyk).ToList();
                    int index = linie.FindIndex(l => l.StartsWith($"{userId},"));
                    if (index >= 0)
                        linie[index] = nowyWpis;
                    else
                        linie.Add(nowyWpis);
                }
                else
                {
                    linie.Add(nowyWpis);
                }

                File.WriteAllLines(sciezkaStatystyk, linie);
            }
        }
        private void AktualizujObrazekWisielca()
        {
            string sciezkaObrazka = Path.Combine($"Images\\wisielec{zycia}.png");

            if (File.Exists(sciezkaObrazka))
            {
                pictureBox2.Image = Image.FromFile(sciezkaObrazka);
            }
            else
            {
                pictureBox2.Image = null;
            }
            pictureBox2.Invalidate();
        }
        private void AktualizujPoziomTrudnosciNaEkranie()
        {
            label4.Text = $"Poziom: {poziomTrudnosci}";
        }

        private void ZapiszStanGry()
        {
            using (StreamWriter sw = new StreamWriter(sciezkaZapisu))
            {
                sw.WriteLine($"nick={nick}");
                sw.WriteLine($"poziom={poziomTrudnosci}");
                sw.WriteLine($"zycia={zycia}");
                sw.WriteLine($"wygrane={wygranePodRzad}");
                sw.WriteLine($"haslo={prawdziweHaslo}");
                sw.WriteLine($"ukryte={label1.Text}");
                sw.WriteLine($"litery={string.Join(",", listBox1.Items.Cast<string>())}");
                sw.WriteLine($"userId={userId}");
            }
        }

        private void WczytajStanGry()
        {
            var linie = File.ReadAllLines(sciezkaZapisu);
            var mapa = linie.Select(l => l.Split('=')).ToDictionary(x => x[0], x => x[1]);

            nick = mapa["nick"];
            poziomTrudnosci = mapa["poziom"];
            zycia = int.Parse(mapa["zycia"]);
            wygranePodRzad = int.Parse(mapa["wygrane"]);
            prawdziweHaslo = mapa["haslo"];
            label1.Text = mapa["ukryte"];
            userId = mapa.ContainsKey("userId") ? mapa["userId"] : Guid.NewGuid().ToString();

            listBox1.Items.Clear();
            foreach (var litera in mapa["litery"].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                listBox1.Items.Add(litera);

            AktualizujLicznikZyc();
            AktualizujObrazekWisielca();
            AktualizujPoziomTrudnosciNaEkranie();

        }

        private void AktualizujStatystykiNaEkranie()
        {
            label2.Text = $"Wygrane {wygranePodRzad}";
            label3.Text = $"{nick}";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string wpisanyTekst = textBox1.Text.Trim();

            if (wpisanyTekst.Length > 1 || (wpisanyTekst.Length == 1 && !char.IsLetter(wpisanyTekst[0])))
            {
                MessageBox.Show("Wpisz jedną poprawną literkę (A-Z).");
                textBox1.Clear();
                return;
            }

            if (wpisanyTekst.Length == 1)
            {
                string literka = wpisanyTekst.ToUpper();

                if (!listBox1.Items.Contains(literka))
                {
                    listBox1.Items.Add(literka);
                    if (prawdziweHaslo.ToUpper().Contains(literka))
                    {
                        MessageBox.Show($"Brawo! Litera \"{literka}\" występuje w haśle.");
                        AktualizujHaslo(literka);
                    }
                    else
                    {
                        zycia--;
                        AktualizujLicznikZyc();
                        AktualizujObrazekWisielca();

                        if (zycia <= 0)
                        {
                            MessageBox.Show($"Przegrałeś! Hasło to: {prawdziweHaslo}");
                            ZapiszStatystyke();
                            wygranePodRzad = 0;
                            ResetujGre();

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Ta literka została już dodana!");
                }

                textBox1.Clear();
            }

            ZapiszStanGry();
        }

        // PRZYCISK "WRÓĆ DO MENU" (PAUZA)
        private void button1_Click(object sender, EventArgs e)
        {
            ZapiszStanGry();
            Form1 widok = new Form1();
            widok.Show();
            this.Hide();
        }

        // PRZYCISK "ZAKOŃCZ GRĘ" (KOŃCZY I ZAPISUJE STATYSTYKĘ)
        private void button2_Click(object sender, EventArgs e)
        {
            ZapiszStatystyke();
            File.Delete(sciezkaZapisu); // Usuń plik zapisu, by nie kontynuować
            wygranePodRzad = 0;
            Form1 widok = new Form1();
            widok.Show();
            this.Hide();
        }
    }
    public static class Prompt
    {
        public static (string nick, string trudnosc)? ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 350,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label nickLabel = new Label() { Left = 10, Top = 20, Text = text, AutoSize = true };

            TextBox nickBox = new TextBox()
            {
                Left = 10,
                Top = 45,
                Width = 300,
                MaxLength = 14 // Ograniczenie długości nicka
            };

            Label levelLabel = new Label() { Left = 10, Top = 80, Text = "Wybierz poziom trudności:", AutoSize = true };
            ComboBox levelBox = new ComboBox() { Left = 10, Top = 105, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            levelBox.Items.AddRange(new string[] { "Łatwy", "Średni", "Trudny" });
            levelBox.SelectedIndex = 0;

            Button confirmation = new Button() { Text = "OK", Left = 240, Width = 70, Top = 140, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(nickLabel);
            prompt.Controls.Add(nickBox);
            prompt.Controls.Add(levelLabel);
            prompt.Controls.Add(levelBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string nick = string.IsNullOrWhiteSpace(nickBox.Text) ? "Anonek" : nickBox.Text;
                string poziom = levelBox.SelectedItem.ToString();
                return (nick, poziom);
            }
            else
            {
                return null;
            }
        }
    }
}