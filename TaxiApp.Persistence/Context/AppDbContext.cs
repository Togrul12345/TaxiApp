using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;

namespace TaxiApp.Persistence.Context
{
    public class AppDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-MFDQNKF\\SQLEXPRESS;Database=TaxiAppDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        public DbSet<TaxiReservation> TaxiReservations { get; set; }
        public DbSet<TaxiCategory> TaxiCategories { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<PlanningTrip> PlanningTrips { get; set; }
        public DbSet<Taxi> Taxis { get; set; }
        public DbSet<TripEstimating> TripEstimatings { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersistenceAssembly).Assembly);
            base.OnModelCreating(modelBuilder);


          
       
        }
        
    }
}
