using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Common.Models;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Queries
{
    public class OrderListQuery: IRequest<PagedResult<OrderListVm>>
    {
        public string? Q { get; set; }
        public int Limit { get; set; } = 10;
        public int Offset { get; set; } = 0;
    }
}
