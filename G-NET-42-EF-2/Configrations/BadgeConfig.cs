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
    internal class BadgeConfig : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badge").HasKey(e => e.BadgeId);
            builder.Property(e => e.BadgeId).HasDefaultValueSql("NEWSEQUENTIALID()");
        }
    }
}
