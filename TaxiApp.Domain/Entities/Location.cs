using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Domain.Entities
{
    public class Location:BaseEntity
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
      
     
    }
}
