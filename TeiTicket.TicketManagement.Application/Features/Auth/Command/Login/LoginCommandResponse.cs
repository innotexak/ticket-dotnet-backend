using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Login
{
    public class LoginCommandResponse: BaseResponse
    {
        public LoginDataResponse? Data { get; set; }

    };

    public class LoginDataResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

}


