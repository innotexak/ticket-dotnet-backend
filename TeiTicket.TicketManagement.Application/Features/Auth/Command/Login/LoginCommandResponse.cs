namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Login
{
    public class LoginCommandResponse
    {
        public LoginDataResponse? Data { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    };
    public class LoginDataResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

}


