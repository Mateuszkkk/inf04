using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AktualizujWidok();
        }

        private void Usluga_Checked(object sender, RoutedEventArgs e)
        {
            AktualizujWidok();
        }

        private void Opcja_Changed(object sender, RoutedEventArgs e)
        {
            AktualizujWidok();
        }

        private void AktualizujWidok()
        {
            if (TxtNazwa == null || TxtOpis == null || TxtData == null || TxtCena == null || ImgUsluga == null) return;

            double cenaBazowa = ObliczCeneBazowa(out string nazwa, out string opis, out int dniDostawy, out string sciezkaGrafiki);
            double cenaDodatkowa = ObliczCeneDodatkowa();
            double cenaCalkowita = cenaBazowa + cenaDodatkowa;

            TxtNazwa.Text = nazwa;
            TxtOpis.Text = opis;
            TxtCena.Text = $"Cena: {cenaCalkowita:F2} zł";

            DateTime dataDostawy = DateTime.Now.AddDays(dniDostawy);
            string nazwaDnia = dataDostawy.ToString("dddd", new CultureInfo("pl-PL"));
            TxtData.Text = $"Szacowana dostawa: {nazwaDnia}, {dataDostawy:dd外 MMMM yyyy}".Replace("外", "");

            try
            {
                ImgUsluga.Source = new BitmapImage(new Uri($"pack://application:,,,/{sciezkaGrafiki}", UriKind.Absolute));
            }
            catch
            {
                ImgUsluga.Source = null;
            }
        }

        private double ObliczCeneBazowa(out string nazwa, out string opis, out int dniDostawy, out string sciezkaGrafiki)
        {
            if (RbPaczka != null && RbPaczka.IsChecked == true)
            {
                nazwa = "Paczka Standardowa";
                opis = "Czas dostawy: 3-5 dni robocze.";
                dniDostawy = 4;
                sciezkaGrafiki = "paczka.jpg";
                return 14.99;
            }
            else if (RbKurier != null && RbKurier.IsChecked == true)
            {
                nazwa = "Kurier Ekspresowy";
                opis = "Czas dostawy: do 24 godzin.";
                dniDostawy = 1;
                sciezkaGrafiki = "kurier.jpg";
                return 29.99;
            }
            else
            {
                nazwa = "List Tradycyjny";
                opis = "Czas dostawy: 5-7 dni roboczych.";
                dniDostawy = 6;
                sciezkaGrafiki = "list.jpg";
                return 4.99;
            }
        }

        private double ObliczCeneDodatkowa()
        {
            double suma = 0;
            if (CbUbezpieczenie != null && CbUbezpieczenie.IsChecked == true) suma += 3.00;
            if (CbOdbior != null && CbOdbior.IsChecked == true) suma += 1.50;
            return suma;
        }

        private void BtnZamow_Click(object sender, RoutedEventArgs e)
        {
            double cenaBazowa = ObliczCeneBazowa(out string nazwa, out _, out _, out _);
            double cenaDodatkowa = ObliczCeneDodatkowa();
            double cenaCalkowita = cenaBazowa + cenaDodatkowa;

            List<string> opcje = new List<string>();
            if (CbUbezpieczenie.IsChecked == true) opcje.Add("Ubezpieczenie");
            if (CbOdbior.IsChecked == true) opcje.Add("Potwierdzenie odbioru");

            string tekstOpcji = opcje.Count > 0 ? string.Join(", ", opcje) : "Brak";

            string komunikat = $"Potwierdzenie zamówienia\n" +
                               $"-------------------------\n" +
                               $"Usługa:  {nazwa}\n" +
                               $"Opcje:   {tekstOpcji}\n" +
                               $"Łącznie: {cenaCalkowita:F2} zł";

            MessageBox.Show(komunikat, "Zamówienie", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnResetuj_Click(object sender, RoutedEventArgs e)
        {
            RbList.IsChecked = true;
            CbUbezpieczenie.IsChecked = false;
            CbOdbior.IsChecked = false;
            AktualizujWidok();
        }
    }
}