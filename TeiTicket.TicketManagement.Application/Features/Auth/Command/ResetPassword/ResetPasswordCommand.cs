using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ResetPassword
{
    public class ResetPasswordCommand : IRequest<BaseResponse>
    {
        public string NewPassword { get; set; }
        public string Token { get; set; }
    }
}
