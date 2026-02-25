using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class TaxiCategory:BaseEntity
    {
        public string Name { get; set; }
        public List<PlanningTrip> PlanningTrips { get; set; }
    }
}
