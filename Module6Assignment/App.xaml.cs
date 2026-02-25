using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace Module6Assignment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.ContactsPage());
        }
    }
}