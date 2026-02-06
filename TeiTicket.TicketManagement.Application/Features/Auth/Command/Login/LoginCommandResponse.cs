using TeiTicket.TicketManagement.Application.Responses;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Login
{
    public class LoginCommandResponse: BaseResponse
    {
        public LoginDataResponse? Data { get; set; }

    };

    public class LoginDataResponse
    {
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public RoleEnum? Role { get; set; }
        public string? UserName { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

}


