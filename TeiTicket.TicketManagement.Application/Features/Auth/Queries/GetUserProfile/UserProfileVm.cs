namespace TeiTicket.TicketManagement.Application.Features.Auth.Queries.GetUserProfile
{
    public class UserProfileVm
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public bool IsActivated { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}