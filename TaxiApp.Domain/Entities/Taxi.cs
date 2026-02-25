using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class Taxi:BaseEntity
    {
        public string CarName { get; set; }
        public string CarNumber { get; set; }
        public Guid DriverId { get; set; }
        public Driver Driver { get; set; }
    }
}
