using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;

namespace TaxiApp.Application.Features.MediatR.TaxiReservation.Create
{
    public class CreateTaxiReservationResponse
    {
        public string Adress { get; set; }
        public string UserPhoneNumber { get; set; }
        public Guid CategoryId { get; set; }
        public int DestinationWithKm { get; set; }
        public decimal AdvicePrice { get; set; }
    }
}
