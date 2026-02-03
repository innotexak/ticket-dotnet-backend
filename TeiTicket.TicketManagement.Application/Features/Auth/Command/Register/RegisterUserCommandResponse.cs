namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Register
{
    public class RegisterUserCommandResponse
    {
        public string Message { get; set; }
        public bool Success { get; set; } 
        public string Stage { get; set; }
    }
}