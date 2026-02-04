using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.DeleteEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport;
using TeiTicket.TicketManagement.Application.Responses;


namespace TeiTicket.TicketManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EventController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("all", Name = "GetAllEvents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EventListVm>>> GetAllEvents()
        {
            var events = await _mediator.Send(new GetEventsListQuery());
            return Ok(events);
        }

        [HttpGet("{id}", Name = "GetEventById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<EventListVm>> GetEventsByCategoryId(Guid categoryId)
        {
            var events = await _mediator.Send(new GetEventDetailQuery() { Id = categoryId });
            return Ok(events);
        }


        [HttpPost(Name = "AddEvent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<BaseResponse>> Create([FromBody] CreateEventCommand createEventCommand)
        {
            var response = await _mediator.Send(createEventCommand);
            return Ok(response);
        }

        [HttpPut(Name = "UpdateEvent")]
        public async Task<ActionResult> Update([FromBody] UpdateEventCommand updateEventCommand)
        {
            System.Diagnostics.Debug.WriteLine(updateEventCommand);
            await _mediator.Send(updateEventCommand);
            return NoContent();
        }

        [HttpDelete("{id}", Name = "DeleteEvent")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> Delete(Guid id)
        {
            var deleteEventCommand = new DeleteEventCommand() { EventId = id };
            await _mediator.Send(deleteEventCommand);
            return NoContent();
        }

        [HttpGet("export", Name = "ExportEvents")]
        public async Task<IActionResult> ExportEvents()
        {
            var fileToExport = await _mediator.Send(new GetEventsExportQuery());
            return File(fileToExport.Data, fileToExport.ContentType, fileToExport.EventExportFileName);
        }
    }
}
