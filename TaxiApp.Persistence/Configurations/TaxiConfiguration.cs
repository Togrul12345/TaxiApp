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
    public class TaxiConfiguration : IEntityTypeConfiguration<Taxi>
    {
        public void Configure(EntityTypeBuilder<Taxi> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.CarNumber).IsRequired();
            builder.Property(t => t.CarName).IsRequired();
            
            builder.HasOne(t => t.Driver).WithOne(a => a.Taxi);
        }
    }
}
