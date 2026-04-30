using G_NET_42_EF_2.Configrations;
using G_NET_42_EF_2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_2
{
    internal class AppDbContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=. ;DataBase=EventHub;Trusted_Connection = true;TrustServerCertificate = true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organizer>(entity =>
            {
                entity.ToTable("Organizers").HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CompanyName).HasMaxLength(200);
            });

            modelBuilder.ApplyConfiguration<Attendee>(new AttendeeConfig());
            modelBuilder.ApplyConfiguration<Badge>(new BadgeConfig());
            modelBuilder.ApplyConfiguration<Event>(new EventConfig());
            modelBuilder.ApplyConfiguration<OrganizerProfile>(new OrgProfileConfig());
        }


    }
}
