using Module6Assignment.Models;

namespace Module6Assignment.Views
{
    public partial class ContactDetailsPage : ContentPage
    {
        public ContactDetailsPage(Models.Contact contact)
        {
            InitializeComponent();
            BindingContext = contact;
        }

        public ContactDetailsPage()
        {
            InitializeComponent();
        }
    }
}