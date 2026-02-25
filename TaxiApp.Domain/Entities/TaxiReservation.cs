using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class TaxiReservation:BaseEntity
    {
        public string Adress { get; set; }
        public string UserPhoneNumber { get; set; }
        public Guid CategoryId { get; set; }
        public TaxiCategory Category { get; set; }
        public int DestinationWithKm { get; set; }
        public decimal AdvicePrice { get; set; }
        public Guid? DriverId { get; set; }
        public Driver? Driver { get; set; }
        
        public Guid LocationId { get; set; }
        public Location Location { get; set; }
        public List<TripEstimating> TripEstimatings { get; set; }
    }
}
