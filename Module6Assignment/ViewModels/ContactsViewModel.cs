using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Module6Assignment.Models;

namespace Module6Assignment.ViewModels
{
    public class ContactsViewModel
    {
        public ObservableCollection<IGrouping<string, Models.Contact>> GroupedContacts { get; set; }

        public ContactsViewModel()
        {
            LoadContacts();
        }

        private void LoadContacts()
        {
            var contacts = new List<Models.Contact>
        {
            new Models.Contact { Name = "Alice Smith", Email = "alice@email.com", PhoneNumber = "555-0101",
                         Description = "Project Manager", ImagePath = "pic2.png" },

            new Models.Contact { Name = "Becky Burns", Email = "becky@email.com", PhoneNumber = "655-0102",
                         Description = "Friend", ImagePath = "pic4.png" },

            new Models.Contact { Name = "Charles Compton", Email = "charles@email.com", PhoneNumber = "755-0103",
                         Description = "Friend", ImagePath = "pic1.png" },

            new Models.Contact { Name = "Dana Doolittle", Email = "dana@email.com", PhoneNumber = "855-0104",
                         Description = "Friend", ImagePath = "pic4.png" },

            new Models.Contact { Name = "Egbert Eules", Email = "eggy@email.com", PhoneNumber = "955-0105",
                         Description = "Friend", ImagePath = "pic1.png" },

            new Models.Contact { Name = "Frank Ferdinand", Email = "frank@email.com", PhoneNumber = "155-0106",
                         Description = "Friend", ImagePath = "pic3.png" },

            new Models.Contact { Name = "Gertrude German", Email = "gertrude@email.com", PhoneNumber = "255-0107",
                         Description = "Friend", ImagePath = "pic4.png" },

            new Models.Contact { Name = "Heather Holmes", Email = "heather@email.com", PhoneNumber = "355-0108",
                         Description = "Cousin", ImagePath = "pic2.png" },

            new Models.Contact { Name = "Isaac Ida", Email = "isaac@email.com", PhoneNumber = "455-0109",
                         Description = "Friend", ImagePath = "pic1.png" },

            new Models.Contact { Name = "Jessica Jones", Email = "jessica@email.com", PhoneNumber = "555-0101",
                         Description = "Coworker", ImagePath = "pic2.png" },

            new Models.Contact { Name = "Ken Kooladge", Email = "ken@email.com", PhoneNumber = "555-0101",
                         Description = "Coworker", ImagePath = "pic3.png" },

            new Models.Contact { Name = "Lisa Lenard", Email = "lisa@email.com", PhoneNumber = "655-0101",
                         Description = "Coworker", ImagePath = "pic4.png" },

            new Models.Contact { Name = "Mike Mathers", Email = "mike@email.com", PhoneNumber = "665-0101",
                         Description = "Friend", ImagePath = "pic1.png" },

            new Models.Contact { Name = "Natalie North", Email = "natalie@email.com", PhoneNumber = "755-0101",
                         Description = "Friend", ImagePath = "pic2.png" },

            new Models.Contact { Name = "Oscar Ospen", Email = "oscar@email.com", PhoneNumber = "855-0101",
                         Description = "Friend", ImagePath = "pic3.png" },

            new Models.Contact { Name = "Penny Partridge", Email = "penny@email.com", PhoneNumber = "955-0101",
                         Description = "Plumber", ImagePath = "pic4.png" },
        };

            var grouped = contacts
                .OrderBy(c => c.Name)
                .GroupBy(c => c.FirstLetter)
                .OrderBy(g => g.Key);

            GroupedContacts = new ObservableCollection<IGrouping<string, Models.Contact>>(grouped);
        }
    }
}
