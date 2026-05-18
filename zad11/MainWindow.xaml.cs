using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Zadanie> wszystkieZadania;
        private ICollectionView widokZadan;

        public MainWindow()
        {
            InitializeComponent();
            InicjalizujDane();
        }

        private void InicjalizujDane()
        {
            wszystkieZadania = new ObservableCollection<Zadanie>
            {
                new Zadanie("Napisać testy jednostkowe", 2, new DateTime(2026, 06, 15), "W trakcie"),
                new Zadanie("Wdrożyć na serwer produkcyjny", 1, new DateTime(2026, 06, 20), "Nowe"),
                new Zadanie("Aktualizacja dokumentacji", 3, new DateTime(2026, 06, 01), "Zakończone")
            };

            widokZadan = CollectionViewSource.GetDefaultView(wszystkieZadania);
            widokZadan.Filter = FiltrujZadania;
            LstZadania.ItemsSource = widokZadan;

            CboPriorytet.SelectedIndex = 0;
            CboStatus.SelectedIndex = 0;
            DpTermin.SelectedDate = DateTime.Now;
        }

        private bool FiltrujZadania(object obj)
        {
            if (CboFiltr == null || CboFiltr.SelectedItem == null) return true;
            if (!(obj is Zadanie zadanie)) return false;

            string wybranyFiltr = (CboFiltr.SelectedItem as ComboBoxItem).Content.ToString();
            if (wybranyFiltr == "Wszystkie") return true;

            return zadanie.Status == wybranyFiltr;
        }

        private void TxtOpis_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (BtnDodaj != null)
            {
                BtnDodaj.IsEnabled = TxtOpis.Text.Trim().Length >= 10;
            }
        }

        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            string opis = TxtOpis.Text.Trim();
            int priorytet = Convert.ToInt32((CboPriorytet.SelectedItem as ComboBoxItem).Content);
            DateTime termin = DpTermin.SelectedDate ?? DateTime.Now;
            string status = (CboStatus.SelectedItem as ComboBoxItem).Content.ToString();

            Zadanie nowe = new Zadanie(opis, priorytet, termin, status);
            wszystkieZadania.Add(nowe);

            TxtOpis.Clear();
            CboPriorytet.SelectedIndex = 0;
            CboStatus.SelectedIndex = 0;
            DpTermin.SelectedDate = DateTime.Now;
            LstZadania.SelectedItem = null;
        }

        private void LstZadania_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstZadania.SelectedItem is Zadanie zaznaczone)
            {
                TxtOpis.Text = zaznaczone.Opis;
                DpTermin.SelectedDate = zaznaczone.Termin;

                UstawKombobox(CboPriorytet, zaznaczone.Priorytet.ToString());
                UstawKombobox(CboStatus, zaznaczone.Status);
            }
        }

        private void UstawKombobox(ComboBox cbo, string wartosc)
        {
            foreach (ComboBoxItem item in cbo.Items)
            {
                if (item.Content.ToString() == wartosc)
                {
                    cbo.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnUsun_Click(object sender, RoutedEventArgs e)
        {
            if (LstZadania.SelectedItem is Zadanie zaznaczone)
            {
                MessageBoxResult wynik = MessageBox.Show(
                    "Czy na pewno chcesz usunąć to zadanie?",
                    "Potwierdzenie usunięcia",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (wynik == MessageBoxResult.Yes)
                {
                    wszystkieZadania.Remove(zaznaczone);
                    TxtOpis.Clear();
                }
            }
            else
            {
                MessageBox.Show("Wybierz zadanie z listy do usunięcia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CboFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (widokZadan != null)
            {
                widokZadan.Refresh();
            }
        }
    }
}