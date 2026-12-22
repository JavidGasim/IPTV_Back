using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using IPTV_Entities.Entities;


namespace IPTV_DataAccess.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Blocklist> Blocklists { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Channels> Channels { get; set; }
        public DbSet<Cities> Cities { get; set; }
        public DbSet<Countries> Countries { get; set; }
        public DbSet<Feeds> Feeds { get; set; }
        public DbSet<Guides> Guides { get; set; }
        public DbSet<GuideSource> GuideSources { get; set; }
        public DbSet<Languages> Languages { get; set; }
        public DbSet<Logos> Logos { get; set; }
        public DbSet<Regions> Regions { get; set; }
        public DbSet<Streams> Streams { get; set; }
        public DbSet<Subdivisions> Subdivisions { get; set; }
        public DbSet<Timezones> Timezones { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<AdminRegistrationRequest> AdminRegistrationRequests { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AdminUser>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<AdminRegistrationRequest>()
                .HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[Status] = 'Pending'");
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.Property(x => x.IpAddress).HasMaxLength(45);
                entity.Property(x => x.Country).HasMaxLength(100);
                entity.Property(x => x.City).HasMaxLength(100);
                entity.Property(x => x.Platform).HasMaxLength(30).IsRequired();
                entity.Property(x => x.UserAgent).HasMaxLength(500);
                entity.Property(x => x.Action).HasMaxLength(50).IsRequired();
                entity.Property(x => x.SearchQuery).HasMaxLength(500);

                entity.HasIndex(x => x.CreatedAtUtc);
            });
        }
    }
}
