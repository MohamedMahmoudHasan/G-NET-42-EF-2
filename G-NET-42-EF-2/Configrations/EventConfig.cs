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
    internal class EventConfig : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Event").HasKey(e => e.Id);
            builder.Property(e=>e.Title).IsRequired().HasMaxLength(200);
            builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETDATE()");

        }
    }
}
