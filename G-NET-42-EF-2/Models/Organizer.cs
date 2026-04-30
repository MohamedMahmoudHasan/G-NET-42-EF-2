using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Models
{
    internal class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public bool VerifiedStatus { get; set; }

        public OrganizerProfile OrganizerProfile { get; set; }

        public ICollection<Event> events { get; set; }


    }
}
