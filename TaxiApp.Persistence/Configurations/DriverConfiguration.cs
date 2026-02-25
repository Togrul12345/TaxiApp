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
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            builder.HasKey(d => d.Id);
            builder.HasOne(d => d.Taxi).WithOne(t => t.Driver).HasForeignKey<Taxi>(t => t.DriverId);
            builder.Property(d => d.DriverImg).IsRequired(false);
            builder.Property(d => d.DriverNumber).IsRequired();
            builder.HasOne(d => d.Location);
        }
    }
}
