using System;
using System.Windows;
using System.Windows.Controls;

namespace CafeSweetHome
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            dpDatum.SelectedDate = DateTime.Today;   // aktuelles Datum vorbelegen
        }

        // ===================== Aufgabe 4 – Methoden =====================

        // 4.1 Getränkepreis ermitteln
        private double GetraenkePreis()
        {
            double preis = 0;

            switch (cbGetraenk.SelectedIndex)
            {
                case 0: preis = 2.50; break;   // Kaffee
                case 1: preis = 3.50; break;   // Cappuccino
                case 2: preis = 4.00; break;   // Latte Macchiato
            }

            return preis;
        }

        // 4.2 Zusatzkosten berechnen
        private double ZusatzKosten()
        {
            double zusatz = 0;

            // Aufpreis für die Größe ermitteln
            if (rbGross.IsChecked == true)
            {
                zusatz += 1.00;
            }

            // Preise der zusätzlichen Produkte addieren
            if (chkMuffin.IsChecked == true)
            {
                zusatz += 2.50;
            }
            if (chkCookie.IsChecked == true)
            {
                zusatz += 1.50;
            }

            // Zusatzkosten zurückgeben
            return zusatz;
        }

        // 4.3 Gesamtpreis berechnen
        private double GesamtPreis(double preis, double zusatz)
        {
            // Gesamtpreis berechnen und zurückgeben
            return preis + zusatz;
        }

        // ===================== Aufgabe 5 – Ereignisse =====================

        // 5.1 Berechnen
        private void btnBerechnen_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Bitte geben Sie einen Kundennamen ein.", "Hinweis",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                tbName.Focus();
                return;
            }

            // Die drei Methoden aufrufen
            double preis = GetraenkePreis();
            double zusatz = ZusatzKosten();
            double gesamt = GesamtPreis(preis, zusatz);

            // Daten für die Ausgabe sammeln
            DateTime datum = dpDatum.SelectedDate ?? DateTime.Today;
            string getraenk = ((ComboBoxItem)cbGetraenk.SelectedItem).Tag.ToString();
            string groesse = rbGross.IsChecked == true ? "Groß" : "Normal";

            string produkte = "";
            if (chkMuffin.IsChecked == true) produkte += "Muffin\n";
            if (chkCookie.IsChecked == true) produkte += "Cookie\n";
            if (produkte == "") produkte = "keine\n";

            // Bestellübersicht ausgeben
            tbAusgabe.Text =
                "Kunde: " + tbName.Text + "\n" +
                "Datum: " + datum.ToString("dd.MM.yyyy") + "\n\n" +
                "Getränk: " + getraenk + "\n" +
                "Größe: " + groesse + "\n\n" +
                "Zusätzliche Produkte:\n" + produkte + "\n" +
                "Gesamtpreis: " + gesamt.ToString("F2") + " €";
        }

        // 5.2 Zurücksetzen
        private void btnZuruecksetzen_Click(object sender, RoutedEventArgs e)
        {
            tbName.Clear();
            tbAusgabe.Clear();
            dpDatum.SelectedDate = DateTime.Today;
            cbGetraenk.SelectedIndex = 0;      // Kaffee
            rbNormal.IsChecked = true;         // Normal
            chkMuffin.IsChecked = false;
            chkCookie.IsChecked = false;
            tbName.Focus();
        }

        // 5.3 Beenden
        private void btnBeenden_Click(object sender, RoutedEventArgs e)
        {
            this.Close();   // alternativ: Application.Current.Shutdown();
        }
    }
}
