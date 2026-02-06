using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.DeleteEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;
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
           return await _mediator.Send(new GetEventsListQuery());
  
        }
        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("{id}", Name = "GetEventById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<EventDetailVm>> GetEventsByCategoryId(Guid categoryId)
        {
           return await _mediator.Send(new GetEventDetailQuery() { Id = categoryId });

        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPost(Name = "AddEvent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<BaseResponse>> Create([FromBody] CreateEventCommand createEventCommand)
        {
            return await _mediator.Send(createEventCommand);

        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPut(Name = "UpdateEvent")]
        public async Task<ActionResult<BaseResponse>> Update([FromBody] UpdateEventCommand updateEventCommand)
        {
            return await _mediator.Send(updateEventCommand);
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpDelete("{id}", Name = "DeleteEvent")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<BaseResponse>> Delete(Guid id)
        {
            var deleteEventCommand = new DeleteEventCommand() { EventId = id };
            return await _mediator.Send(deleteEventCommand);
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("export", Name = "ExportEvents")]
        public async Task<IActionResult> ExportEvents()
        {
            var fileToExport = await _mediator.Send(new GetEventsExportQuery());
            return File(fileToExport.Data, fileToExport.ContentType, fileToExport.EventExportFileName);
        }
    }
}
