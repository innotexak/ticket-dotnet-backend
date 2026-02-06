using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ChangePassword
{
    public class ChangePasswordCommand : IRequest<BaseResponse>
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
