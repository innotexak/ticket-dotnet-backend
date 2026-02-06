using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Common;

namespace TeiTicket.TicketManagement.Domain.Entities
{
    public class Authentication: AuditableEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? AccessToken { get; set; } 
        public string? RefreshToken {get; set; }
       public DateTime? RefreshTokenExpiresAt { get; set; }
        public string? VerificationToken { get; set; }
        public DateTime? VerificationTokenExpiresAt { get; set; }
        public TokenPurposeEnum? TokenPurpose { get; set; }
    }
}
