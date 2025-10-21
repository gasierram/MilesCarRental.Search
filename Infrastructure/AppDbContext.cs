using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.OwnsOne(e => e.AvaliabilityPeriod);
                entity.OwnsOne(e => e.PickupLocation);
                entity.OwnsOne(e => e.DropOffLocation);
            });

            modelBuilder.Entity<InventoryItem>()
                .HasOne(e => e.Market)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Market>(entity =>
            {
                entity.OwnsMany(e => e.Locations);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.OwnsOne(e => e.Location);
            });
        }


    }
}
