using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;

namespace TaxiApp.Persistence.Configurations
{
    public class PlanningTripConfiguration : IEntityTypeConfiguration<PlanningTrip>
    {
        public void Configure(EntityTypeBuilder<PlanningTrip> builder)
        {
            builder.HasKey(pt => pt.Id);
            builder.Property(pt => pt.Adress).IsRequired();
            builder.Property(pt => pt.UserPhoneNumber).IsRequired();
            builder.Property(pt => pt.AdvicePrice).HasColumnType("decimal(18,2)").IsRequired();
           builder.Property(pt => pt.DestinationWithKm).IsRequired();
            builder.HasOne(pt => pt.Category).WithMany(a => a.PlanningTrips).HasForeignKey(pt => pt.CategoryId);
            builder.HasOne(pt => pt.Driver).WithMany(a => a.PlanningTrips).HasForeignKey(pt => pt.DriverId);
            builder
        .HasOne(p => p.Location)
        .WithMany() // Location-da PlanningTrips collection varsa onu da yaza bilərsən
        .HasForeignKey(p => p.LocationId)
        .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
