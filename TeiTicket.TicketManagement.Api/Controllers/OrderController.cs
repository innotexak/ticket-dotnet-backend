using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Common.Models;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.DeleteOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.UpdateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Queries;
using TeiTicket.TicketManagement.Application.Responses;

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
        public async Task<ActionResult<PagedResult<OrderListVm>>> GetAllorders(
            [FromQuery] string? q,
            [FromQuery] int limit = 10,
            [FromQuery] int offset = 0
            )
        {

            var pageParameters = new OrderListQuery() { Limit=limit, Offset=offset, Q=q};
            return await _mediator.Send(pageParameters);
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPost(Name = "CreateOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<BaseResponse>> Create([FromBody] CreateOrderCommand createOrderCommand)
        {
            return await _mediator.Send(createOrderCommand);
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPut("{id}",  Name ="UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<BaseResponse> >Update([FromBody] UpdateOrderCommand updateOrderCommand)
        {
           return await _mediator.Send(updateOrderCommand);
    
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpDelete("{id}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<BaseResponse>> Delete (Guid id)
        {
            var deleteParam = new DeleteOrderCommand() { OrderId = id };
            return await _mediator.Send(deleteParam);
;
        }
    }
}
