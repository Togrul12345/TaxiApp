using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class TripEstimating:BaseEntity
    {
        public decimal Rate { get; set; }
        public Guid? TaxiReservationId { get; set; }
        public TaxiReservation? TaxiReservation { get; set; }
        public Guid? PlanningTripId { get; set; }
        public PlanningTrip? PlanningTrip { get; set; }
    }
}
