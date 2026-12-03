using System;
using System.Windows;

namespace CafeSweetHome
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            dpDatum.SelectedDate = DateTime.Today;
        }


        // =====================================================
        //  AUFGABE 4 – METHODEN
        // =====================================================

        // 4.1 Getränkepreis ermitteln
        private double GetraenkePreis()
        {
            switch (cbGetraenk.SelectedIndex)
            {
                case 0:  return 2.50;   // Kaffee
                case 1:  return 3.50;   // Cappuccino
                case 2:  return 4.00;   // Latte Macchiato
                default: return 0;
            }
        }


        // 4.2 Zusatzkosten berechnen
        private double ZusatzKosten()
        {
            double zusatz = 0;

            // Aufpreis für die Größe ermitteln
            if (rbGross.IsChecked == true)   zusatz += 1.00;

            // Preise der zusätzlichen Produkte addieren
            if (chkMuffin.IsChecked == true) zusatz += 2.50;
            if (chkCookie.IsChecked == true) zusatz += 1.50;

            // Zusatzkosten zurückgeben
            return zusatz;
        }


        // 4.3 Gesamtpreis berechnen
        private double GesamtPreis(double preis, double zusatz)
        {
            return preis + zusatz;
        }


        // =====================================================
        //  AUFGABE 5 – EREIGNISSE
        // =====================================================

        // 5.1 Berechnen
        private void btnBerechnen_Click(object sender, RoutedEventArgs e)
        {
            // Kundenname prüfen
            if (tbName.Text == "")
            {
                MessageBox.Show("Bitte einen Kundennamen eingeben!");
                return;
            }

            // Methoden aufrufen
            double preis  = GetraenkePreis();
            double zusatz = ZusatzKosten();
            double gesamt = GesamtPreis(preis, zusatz);

            // Größe ermitteln
            string groesse = "Normal";
            if (rbGross.IsChecked == true) groesse = "Groß";

            // Zusätzliche Produkte ermitteln
            string produkte = "";
            if (chkMuffin.IsChecked == true) produkte += "Muffin\n";
            if (chkCookie.IsChecked == true) produkte += "Cookie\n";

            // Bestellübersicht ausgeben
            tbAusgabe.Text = "Kunde: "   + tbName.Text + "\n"
                           + "Datum: "   + dpDatum.SelectedDate.Value.ToString("dd.MM.yyyy") + "\n\n"
                           + "Getränk: " + cbGetraenk.Text + "\n"
                           + "Größe: "   + groesse + "\n\n"
                           + "Zusätzliche Produkte:\n" + produkte + "\n"
                           + "Gesamtpreis: " + gesamt.ToString("0.00") + " €";
        }


        // 5.2 Zurücksetzen
        private void btnZuruecksetzen_Click(object sender, RoutedEventArgs e)
        {
            tbName.Text    = "";
            tbAusgabe.Text = "";

            dpDatum.SelectedDate     = DateTime.Today;
            cbGetraenk.SelectedIndex = 0;
            rbNormal.IsChecked       = true;
            chkMuffin.IsChecked      = false;
            chkCookie.IsChecked      = false;
        }


        // 5.3 Beenden
        private void btnBeenden_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
