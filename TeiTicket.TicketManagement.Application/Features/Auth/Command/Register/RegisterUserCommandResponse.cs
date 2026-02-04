using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Register
{
    public class RegisterUserCommandResponse: BaseResponse
    {

        public RegisterUserCommandResponse():base()
        {
            
        }
        public string Stage { get; set; }
    }
}