using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class Driver:BaseEntity
    {
        public string DriverImg { get; set; }
        public string DriverNumber { get; set; }
       
        public Guid LocationId { get; set; }
        public Location Location { get; set; }
        public Taxi Taxi { get; set; }
        public List<PlanningTrip> PlanningTrips { get; set; }
    }
}
