using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface ICurrentUserService
    {
        ClaimsPrincipal User { get; }
        Guid? UserId { get; }
        string? Email { get; }
        string? Role { get; }
    }
}
