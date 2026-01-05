using System.Windows;
using System.Windows.Controls;

namespace Eventplanner
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Event toevoegen
        private void Window_loaded (object sender, RoutedEventArgs e)
        {
            if (cbType.SelectedItem == null || tbNaam.Text == "" || tbAantal.Text == "")
            {
                MessageBox.Show("Vul alle velden in.");
                return;
            }

            string type = ((ComboBoxItem)cbType.SelectedItem).Content.ToString();
            string naam = tbNaam.Text;
            string aantal = tbAantal.Text;

            string item = $"{type} - {naam}: {aantal}";

            lbEvents.Items.Add(item);
        }

        // Geselecteerd item verwijderen
        private void btnVerwijder_Click(object sender, RoutedEventArgs e)
        {
            if (lbEvents.SelectedItem != null)
                lbEvents.Items.Remove(lbEvents.SelectedItem);
        }

        // Menu: Afsluiten
        private void MenuAfsluiten_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Menu: Verwijder alle events
        private void MenuVerwijderAlle_Click(object sender, RoutedEventArgs e)
        {
            lbEvents.Items.Clear();
        }

        // Menu: Maak standaard event
        private void MenuStandaardEvent_Click(object sender, RoutedEventArgs e)
        {
            lbEvents.Items.Add("orkest - jaarlijks optreden: 100");
        }

        private void btnVoegToe_Click(object sender, RoutedEventArgs e)
        {
            // Example implementation: add event name to the listbox
            if (!string.IsNullOrWhiteSpace(tbNaam.Text))
            {
                lbEvents.Items.Add(tbNaam.Text);
            }
        }
    }
}
