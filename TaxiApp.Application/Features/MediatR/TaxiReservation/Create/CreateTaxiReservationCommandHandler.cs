using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiApp.Domain.Entities;
using TaxiApp.Domain.Interfaces.Repositories;
using TaxiApp.Domain.Results;

namespace TaxiApp.Application.Features.MediatR.TaxiReservation.Create
{
    public class CreateTaxiReservationCommandHandler(IRepository<TaxiApp.Domain.Entities.TaxiReservation> repository) : IRequestHandler<CreateTaxiReservationCommand, IResult<DomainSuccess<CreateTaxiReservationResponse>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<CreateTaxiReservationResponse>, DomainError>> Handle(CreateTaxiReservationCommand request, CancellationToken cancellationToken)
        {
           await repository.Create(new Domain.Entities.TaxiReservation
            {
                Adress = request.Adress,
                UserPhoneNumber = request.UserPhoneNumber,
                CategoryId = request.CategoryId,
                DestinationWithKm = request.DestinationWithKm,
                AdvicePrice = request.DestinationWithKm * 2 //  km başına 2 dollar qiymet yazdim
           });
            return Result.Success(DomainSuccess<CreateTaxiReservationResponse>.Created(new CreateTaxiReservationResponse
            {
                Adress = request.Adress,
                UserPhoneNumber = request.UserPhoneNumber,
                CategoryId = request.CategoryId,
                DestinationWithKm = request.DestinationWithKm,
                AdvicePrice = request.DestinationWithKm * 2
            }));
        }
    }
}
