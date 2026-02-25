using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaxiApp.Application.Features.MediatR.TaxiReservation.Create;

namespace TaxiApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxiReservationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TaxiReservationsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("CreateTaxiReservation")]
        public async Task<IActionResult> CreateTaxiReservation(CreateTaxiReservationCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result.Success);
            }
            return BadRequest(result.Error);
        }
    }
}
