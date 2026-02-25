using Microsoft.Maui.Controls;
using System.Linq;
using Module6Assignment.Models;
using Contact = Module6Assignment.Models.Contact;

namespace Module6Assignment.Views
{
    public partial class ContactsPage : ContentPage
    {
        public ContactsPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.ContactsViewModel();
        }

        private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Contact selectedContact)
            {
                ((CollectionView)sender).SelectedItem = null;

                await Navigation.PushAsync(new ContactDetailsPage(selectedContact));
            }
        }
    }
}