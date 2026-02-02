using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands;
using TeiTicket.TicketManagement.Application.Features.Orders.Queries;

namespace TeiTicket.TicketManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {   
            _mediator = mediator;
        }

        [HttpGet("all", Name ="GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<OrderListVm>>> GetAllorders()
        {
            var orders = await _mediator.Send(new OrderListQuery() );
            return Ok(orders);
        }

        [HttpPost(Name ="CreateOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateOrderCommand createOrderCommand)
        {
            var id = await _mediator.Send(createOrderCommand);
            return Ok(id);
        }
    }
}
