using System.Collections.ObjectModel;
using System.Windows;
using WpfApp1.Models;
using System.Linq;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Contact> contacts;
        private ObservableCollection<Contact> contactsFiltres;
        private Contact? contactSelectionne;

        public MainWindow()
        {
            InitializeComponent();
            contacts = new ObservableCollection<Contact>(ContactStorage.ChargerContacts());
            contactsFiltres = new ObservableCollection<Contact>(contacts);
            ContactsListView.ItemsSource = contactsFiltres;
        }

        private void AjouterButton_Click(object sender, RoutedEventArgs e)
        {
            var contact = new Contact
            {
                Nom = NomTextBox.Text,
                Prenom = PrenomTextBox.Text,
                Email = EmailTextBox.Text,
                Telephone = TelephoneTextBox.Text
            };

            contacts.Add(contact);
            ContactStorage.SauvegarderContacts(contacts);
            FiltrerContacts(RechercheTextBox.Text);
            ViderChamps();
        }

        private void ModifierButton_Click(object sender, RoutedEventArgs e)
        {
            if (contactSelectionne != null)
            {
                contactSelectionne.Nom = NomTextBox.Text;
                contactSelectionne.Prenom = PrenomTextBox.Text;
                contactSelectionne.Email = EmailTextBox.Text;
                contactSelectionne.Telephone = TelephoneTextBox.Text;

                ContactsListView.Items.Refresh();
                ContactStorage.SauvegarderContacts(contacts);
                FiltrerContacts(RechercheTextBox.Text);
                ViderChamps();
            }
        }

        private void SupprimerButton_Click(object sender, RoutedEventArgs e)
        {
            if (contactSelectionne != null)
            {
                contacts.Remove(contactSelectionne);
                ContactStorage.SauvegarderContacts(contacts);
                FiltrerContacts(RechercheTextBox.Text);
                ViderChamps();
            }
        }

        private void ContactsListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            contactSelectionne = ContactsListView.SelectedItem as Contact;
            if (contactSelectionne != null)
            {
                NomTextBox.Text = contactSelectionne.Nom;
                PrenomTextBox.Text = contactSelectionne.Prenom;
                EmailTextBox.Text = contactSelectionne.Email;
                TelephoneTextBox.Text = contactSelectionne.Telephone;
            }
        }

        private void ViderChamps()
        {
            NomTextBox.Text = string.Empty;
            PrenomTextBox.Text = string.Empty;
            EmailTextBox.Text = string.Empty;
            TelephoneTextBox.Text = string.Empty;
            contactSelectionne = null;
            ContactsListView.SelectedItem = null;
        }

        private void RechercheTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            FiltrerContacts(RechercheTextBox.Text);
        }

        private void FiltrerContacts(string recherche)
        {
            contactsFiltres.Clear();
            var resultats = contacts.Where(c =>
                c.Nom.Contains(recherche, System.StringComparison.OrdinalIgnoreCase) ||
                c.Prenom.Contains(recherche, System.StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(recherche, System.StringComparison.OrdinalIgnoreCase) ||
                c.Telephone.Contains(recherche, System.StringComparison.OrdinalIgnoreCase)
            );
            foreach (var contact in resultats)
            {
                contactsFiltres.Add(contact);
            }
        }

        private void EffacerRechercheButton_Click(object sender, RoutedEventArgs e)
        {
            RechercheTextBox.Text = string.Empty;
        }
    }
}