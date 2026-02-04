using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Login;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.RefreshToken
{
    public class RefreshTokenCommand: IRequest<LoginCommandResponse>
    {
        public string RefreshToken { get; set; }  
    }
}
