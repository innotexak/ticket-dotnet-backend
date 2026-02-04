using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.DeleteOrder
{
    public class DeleteOrderCommand : IRequest<BaseResponse>
    {
        public Guid OrderId { get; set; }
    }
}
