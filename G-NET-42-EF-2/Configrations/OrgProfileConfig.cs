using G_NET_42_EF_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2.Configrations
{
    internal class OrgProfileConfig : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.ToTable("Organizers").HasKey(e => e.OrganizerId);
            builder.HasOne(e => e.Organizer).WithOne(e => e.OrganizerProfile).HasForeignKey<OrganizerProfile>(e => e.OrganizerId);
        }
    }
}
