using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommand : IRequest<BaseResponse>
    {

        public int OrderTotal { get; set; }
        public DateTime OrderPlaced { get; set; }
        public bool OrderPaid { get; set; }
        public override string ToString()
        {
            return $"Order => " +
                   $"OrderTotal: {OrderTotal}, " +
                   $"OrderPlaced: {OrderPlaced:yyyy-MM-dd HH:mm:ss}, " +
                   $"OrderPaid: {OrderPaid}";
        }

    }
}
