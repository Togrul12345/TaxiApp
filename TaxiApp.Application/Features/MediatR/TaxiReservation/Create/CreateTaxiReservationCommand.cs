using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;
using TaxiApp.Domain.Results;

namespace TaxiApp.Application.Features.MediatR.TaxiReservation.Create
{
    public record CreateTaxiReservationCommand(string Adress,string UserPhoneNumber,Guid CategoryId,int DestinationWithKm) : IRequest<IResult<DomainSuccess<CreateTaxiReservationResponse>, DomainError>>;
    
}
