using MassTransit;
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
    public class TaxiCategoryConfiguration : IEntityTypeConfiguration<TaxiCategory>
    {
        public void Configure(EntityTypeBuilder<TaxiCategory> builder)
        {
            builder.HasData(
               new TaxiCategory { Id = NewId.NextSequentialGuid(), Name = "Economy" },
               new TaxiCategory { Id = NewId.NextSequentialGuid(), Name = "Standard" },
               new TaxiCategory { Id = NewId.NextSequentialGuid(), Name = "Luxury" }
            );

            builder.HasKey(tc => tc.Id);
            builder.Property(tc => tc.Name).IsRequired();
        }
    }
}
