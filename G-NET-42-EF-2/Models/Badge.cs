using G_NET_42_EF_2.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Models
{
    internal class Badge
    {
        public Guid BadgeId { get; set; }

        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }

        [ForeignKey(nameof(Attende))]
        public int AttendeeId { get; set; }

        [InverseProperty(nameof(Attendee.Badg))]
        public Attendee Attende { get; set; }
    }
}
