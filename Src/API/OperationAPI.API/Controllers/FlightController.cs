using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using OperationAPI.Application.Features.TowerData.Command.ConfirmedOfficer;
using OperationAPI.Application.Features.TowerData.Command.CreateDepartureInitial;
using OperationAPI.Application.Features.TowerData.Command.CreateDepartureService;
using OperationAPI.Application.Features.TowerData.Command.CreateLandingService;
using OperationAPI.Application.Features.TowerData.Command.CreateTowerData;
using OperationAPI.Application.Features.TowerData.Command.DeleteTowerData;
using OperationAPI.Application.Features.TowerData.Command.UpdateTakeOffFlight;
using OperationAPI.Application.Features.TowerData.Quieres.GetFilghtLocalNotComplate;
using OperationAPI.Application.Features.TowerData.Quieres.GetFlightByStatus;
using OperationAPI.Application.Features.TowerData.Quieres.GetOfficerDataById;
using OperationAPI.Application.Features.TowerData.Quieres.GetOfficerDataDetailById;
using OperationAPI.Application.Features.TowerData.Quieres.GetTodayFlight;
using OperationAPI.Application.Features.TowerData.Quieres.GetTowerDataById;
using OperationAPI.Domain;

namespace OperationAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightController : ControllerBase
    {
        private readonly IMediator mediator;

        public FlightController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("TodayFlight")]
        public async Task<IActionResult> TodayFlight([FromQuery] int? airLineId = null)
        {
            var data = await mediator.Send(new GetTodayFlightRequest(airLineId));
            return Ok(data);
        }


        [HttpGet("FlightsDepature/{AirLineId}")]
        public async Task<IActionResult> FlightsDepature(int AirLineId)
        {
            List<int> statuses = new List<int> { 1, 2};
            var data = await mediator.Send(new GetFlightByStatusRequest(AirLineId, statuses));

            return Ok(data);
        }
        [HttpGet("FlightsLanding/{AirLineId}")]
        public async Task<IActionResult> FlightsLanding(int AirLineId)
        {
            List<int> statuses = new List<int> { 3, 4 };
            var data = await mediator.Send(new GetFlightByStatusRequest(AirLineId, statuses));

            return Ok(data);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await mediator.Send(new GetTowerDataByIdRequest(id));

            return Ok(data);
        }

        [HttpPost("StartUP")]
        public async Task<IActionResult> Post([FromBody] InitialDataDomain model)
        {
            var data = await mediator.Send(new CreateStartUpCommand(model));

            return Ok(data);
        }

        //[HttpPut("StartUP")]
        //public async Task<IActionResult> Put([FromBody] TowerDataDomain model)
        //{
        //    var data = await mediator.Send(new UpdateStartUpCommand(model));

        //    return Ok(data);
        //}


        [HttpPut("DepartureFlight")]
        public async Task<IActionResult> InitialDeparture([FromBody] DepartureInitialDomain model)
        {
            var data = await mediator.Send(new UpdateDepartureFlightCommand(model));
            return Ok(data);
        }


        [HttpPut("LandingFlight")]
        public async Task<IActionResult> InitialLanding([FromBody] LandingInitialDomain model)
        {
            var data = await mediator.Send(new UpdateLandingFlightCommand(model));
            return Ok(data);
        }

        [HttpPost("DepartureService")]
        public async Task<IActionResult> DepartureService([FromBody] DepartureServiceDomain model)
        {
            var data = await mediator.Send(new CreateDepartureServiceCommand(model));
            return Ok(data);
        }


        [HttpPost("LandingService")]
        public async Task<IActionResult> LandingService([FromBody] LandingServiceDomain model)
        {
            var data = await mediator.Send(new CreateLandingServiceCommand(model));
            return Ok(data);
        }



        [HttpGet("GetOfficerDataById/{TowerDataId}")]
        public async Task<IActionResult> GetOfficerDataById(int TowerDataId)
        {
            var data = await mediator.Send(new GetOfficerDataByIdRequest(TowerDataId));

            return Ok(data);
        }



        [HttpGet("FilghtLocalNotComplate")]
        public async Task<IActionResult> FilghtLocalNotComplate([FromQuery] int? airLineId = null)
        {
            var data = await mediator.Send(new GetFilghtLocalNotComplateRequest(airLineId));
            return Ok(data);
        }


        [HttpPost("ConfirmedOfficer/{TowerdataId}")]
        public async Task<IActionResult> ConfirmedOfficer(int TowerdataId)
        {
            var data = await mediator.Send(new ConfirmedOfficerCommand(TowerdataId));

            return Ok(data);
        }

        [HttpGet("GetOfficerDataDetailById/{TowerDataId}")]
        public async Task<IActionResult> GetOfficerDataDetailById(int TowerDataId)
        {
            var data = await mediator.Send(new GetOfficerDataDetailByIdRequest(TowerDataId));

            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await mediator.Send(new DeleteTowerDataCommand(id));

            return Ok(data);
        }
    }
}
