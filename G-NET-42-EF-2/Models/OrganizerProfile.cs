using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Models
{
    internal class OrganizerProfile
    {
        public int OrganizerId { get; set; }
        public string Bio { get; set; }
        public string WebsiteURL { get; set; }
        public string Logo { get; set; }

        public Organizer Organizer { get; set; }

    }
}
