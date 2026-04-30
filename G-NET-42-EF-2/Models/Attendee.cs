using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Models
{
    internal class Attendee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        [InverseProperty(nameof(Badge.Attende))]
        public Badge Badg { get; set; }

        public ICollection<Registration> Registration { get; set; }


    }
}
