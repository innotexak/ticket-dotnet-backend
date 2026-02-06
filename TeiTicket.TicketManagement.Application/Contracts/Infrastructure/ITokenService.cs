using System;
using System.Security.Claims;
using TeiTicket.TicketManagement.Domain.Entities;


namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface ITokenService
    {
        string GenerateToken(Guid userId, string email, RoleEnum role);
        string GenerateVerificationToken(Guid userId, string email);
        string GenerateRefreshToken();
        DateTime GetAccessTokenExpiry();
        ClaimsPrincipal GetClaimsFromToken(string Token);
        ClaimsPrincipal GetTokenPrincipal(string token, bool ignoreExpiry);
    }
}
