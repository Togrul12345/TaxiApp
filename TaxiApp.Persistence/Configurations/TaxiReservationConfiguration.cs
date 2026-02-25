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
    public class TaxiReservationConfiguration : IEntityTypeConfiguration<TaxiReservation>
    {
        public void Configure(EntityTypeBuilder<TaxiReservation> builder)
        {
            builder.Property(tr => tr.AdvicePrice).HasColumnType("decimal(18,2)");
            builder.HasKey(tr => tr.Id);
            builder.Property(a => a.CategoryId).IsRequired();
            builder.Property(a => a.AdvicePrice).IsRequired();
            builder.Property(a => a.DestinationWithKm).IsRequired();
            builder.Property(a => a.UserPhoneNumber).IsRequired();
        }
    }
}
