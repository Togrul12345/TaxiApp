using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;

namespace TaxiApp.Persistence.Configurations
{
    public class TripEstimatingConfiguration : IEntityTypeConfiguration<TripEstimating>
    {
        public void Configure(EntityTypeBuilder<TripEstimating> builder)
        {
            builder.Property(te => te.Rate).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(te => te.TaxiReservationId).IsRequired(false);
            builder.HasOne(te => te.TaxiReservation).WithMany(tr => tr.TripEstimatings).HasForeignKey(a => a.TaxiReservationId);
            builder.HasOne(a=>a.PlanningTrip).WithMany(pt => pt.TripEstimatings).HasForeignKey(a => a.PlanningTripId).IsRequired(false);
        }
    }
}
