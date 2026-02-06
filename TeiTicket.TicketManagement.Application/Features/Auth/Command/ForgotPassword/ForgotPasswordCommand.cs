using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ForgotPassword
{
    public class ForgotPasswordCommand: IRequest<BaseResponse>
    {
        public string Email { get; set; }
    }
}
