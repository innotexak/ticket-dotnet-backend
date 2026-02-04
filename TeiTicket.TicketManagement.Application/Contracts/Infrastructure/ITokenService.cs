using System;
using System.Security.Claims;
using TeiTicket.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Domain.Enums;

namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface ITokenService
    {
        string GenerateToken(Guid userId, string email, RoleEnum role);
        string GenerateRefreshToken();
        DateTime GetAccessTokenExpiry();
        ClaimsPrincipal GetTokenPrincipal(string token, bool ignoreExpiry);
    }
}
