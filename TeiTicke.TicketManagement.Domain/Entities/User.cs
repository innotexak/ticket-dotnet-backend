using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Common;
using TeiTicket.TicketManagement.Domain.Enums;

namespace TeiTicket.TicketManagement.Domain.Entities
{
    public class User : AuditableEntity
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }

        public bool IsActivated { get; set; } = false;
        public RoleEnum Role { get; set; } = RoleEnum.User;
    }
}
