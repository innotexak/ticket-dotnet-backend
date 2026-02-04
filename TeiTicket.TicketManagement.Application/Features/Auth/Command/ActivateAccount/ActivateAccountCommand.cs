using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ActivateAccount
{
    public class ActivateAccountCommand: IRequest<Unit>
    {
        public string UserId { get; set; }
    }
}
