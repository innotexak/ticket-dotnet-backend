using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.UpdateAccount
{
    public class UpdateAccountCommand : IRequest<BaseResponse>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
    }
}
