using GLS_CLI;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace GLS_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            FrissitTabla();
        }

        private void FrissitTabla()
        {
            dtgAdatok.ItemsSource = null;
            dtgAdatok.ItemsSource = Program.lista;
        }

        private bool Validalas()
        {
            if (string.IsNullOrWhiteSpace(datum.Text) ||
                string.IsNullOrWhiteSpace(nev.Text) ||
                string.IsNullOrWhiteSpace(km.Text) ||
                string.IsNullOrWhiteSpace(csomagSzam.Text) ||
                string.IsNullOrWhiteSpace(fogasztas.Text))
            {
                return false;
            }

            if (!DateTime.TryParse(datum.Text, out _))
            {
                return false;
            }

            if (!int.TryParse(km.Text, out int kmErtek) || kmErtek <= 0)
            {
                return false;
            }

            if (!int.TryParse(csomagSzam.Text, out int csomagErtek) || csomagErtek <= 0)
            {
                return false;
            }

            if (!int.TryParse(fogasztas.Text, out int fogyasztasErtek) || fogyasztasErtek <= 0)
            {
                return false;
            }

            return true;
        }

        private void btnFelvitel_Click(object sender, RoutedEventArgs e)
        {
            if (!Validalas())
            {
                MessageBox.Show("Hibás vagy hiányzó adatok!", "Hiba");
                return;
            }

            DateTime ujDatum = DateTime.Parse(datum.Text);

            if (Program.lista.Any(x => x.Datum.Date == ujDatum.Date))
            {
                MessageBox.Show("Már rögzítettek adatot a kiválasztott dátumra!");
                return;
            }

            Program.lista.Add(new AutoAdatok(
                ujDatum,
                nev.Text,
                int.Parse(km.Text),
                int.Parse(csomagSzam.Text),
                int.Parse(fogasztas.Text)
            ));

            FrissitTabla();
        }

        private void btnModositas_Click(object sender, RoutedEventArgs e)
        {
            if (!Validalas())
            {
                MessageBox.Show("Hibás vagy hiányzó adatok!", "Hiba");
                return;
            }

            if (dtgAdatok.SelectedItem is not AutoAdatok kijelolt)
            {
                MessageBox.Show("Nincs kijelölt rekord!", "Hiba");
                return;
            }

            DateTime ujDatum = DateTime.Parse(datum.Text);

            if (Program.lista.Any(x => x != kijelolt && x.Datum.Date == ujDatum.Date))
            {
                MessageBox.Show("Már rögzítettek adatot a kiválasztott dátumra!");
                return;
            }

            int index = Program.lista.IndexOf(kijelolt);

            Program.lista[index] = new AutoAdatok(
                ujDatum,
                nev.Text,
                int.Parse(km.Text),
                int.Parse(csomagSzam.Text),
                int.Parse(fogasztas.Text)
            );

            FrissitTabla();
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = "gls.txt";
                sfd.Filter = "Szövegfájl (*.txt)|*.txt|Minden fájl (*.*)|*.*";

                if (sfd.ShowDialog() == true)
                {
                    using StreamWriter sw = new StreamWriter(sfd.FileName);

                    foreach (var item in Program.lista)
                    {
                        sw.WriteLine(item.ToString());
                    }

                    MessageBox.Show("Sikeres Mentés!");
                }
            }
            catch
            {
                MessageBox.Show("Hiba a mentés során!", "Hiba");
            }
        }

        private void dtgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgAdatok.SelectedItem is AutoAdatok kijelolt)
            {

                datum.Text = kijelolt.Datum.ToString("yyyy.MM.dd");

                nev.Text = kijelolt.SoforTeljesNeve;

            }
        }
    }
}