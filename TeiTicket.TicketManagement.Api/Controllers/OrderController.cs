using MediatR;
using Microsoft.AspNetCore.Mvc;

using TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.DeleteOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.UpdateOrder;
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

        [HttpGet("all", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult<List<OrderListVm>>> GetAllorders()
        {
            var orders = await _mediator.Send(new OrderListQuery());
            return Ok(orders);
        }

        [HttpPost(Name = "CreateOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateOrderCommand createOrderCommand)
        {
            var id = await _mediator.Send(createOrderCommand);
            return Ok(id);
        }

        [HttpPut("{id}",  Name ="UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Update([FromBody] UpdateOrderCommand updateOrderCommand)
        {
           await _mediator.Send(updateOrderCommand);
            return NoContent();
        }


        [HttpDelete("{id}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Delete (Guid id)
        {
            var deleteParam = new DeleteOrderCommand() { OrderId = id };
            await _mediator.Send(deleteParam);
            return NoContent();
        }
    }
}
