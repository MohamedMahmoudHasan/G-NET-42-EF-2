using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Models
{
    internal class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }


        [ForeignKey(nameof(Organizer))]
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

        public int? WorkshopId { get; set; }
        public Event? Workshop { get; set; }

        public ICollection<Registration> Registration { get; set; }
    }
}
