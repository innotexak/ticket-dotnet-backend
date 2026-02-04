using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommand: IRequest<BaseResponse>
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }

        public int OrderTotal { get; set; }
        public DateTime OrderPlaced { get; set; }
        public bool OrderPaid { get; set; }
    }
}
