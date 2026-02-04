using AutoMapper;
using MediatR;
using System.IdentityModel.Tokens.Jwt;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Login;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.RefreshToken
{
    public class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, LoginCommandResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IAsyncRepository<Authentication> _authRepository;
        private readonly ITokenService _jwtTokenGenerator;
        private readonly ITokenEncryptionService _tokenEncryption;

        public RefreshTokenCommandHandler(
            IMapper mapper,
            IAsyncRepository<User> userRepository,
            IAsyncRepository<Authentication> authRepository,
            ITokenService jwtTokenGenerator,
            ITokenEncryptionService tokenEncryption)
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _authRepository = authRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _tokenEncryption = tokenEncryption;
        }

        public async Task<LoginCommandResponse> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            // 1️⃣ Decrypt refresh token
            var decryptedToken = _tokenEncryption.Decrypt(request.RefreshToken);

            // 2️⃣ Validate JWT
            var principal = _jwtTokenGenerator.GetTokenPrincipal(decryptedToken, false);
            if (principal == null)
                throw new UnauthorizedAccessException("Invalid refresh token");

            var userId = Guid.Parse(principal.Claims.First(x => x.Type == JwtRegisteredClaimNames.Sub).Value);

            // 3️⃣ Fetch stored refresh token
            var authList = await _authRepository.ListAllAsync();

            var auth = authList.FirstOrDefault(x => x.UserId == userId);

            if (auth == null)
                throw new UnauthorizedAccessException("Refresh token not found");

            if (auth.RefreshTokenExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token expired");

            // 4️⃣ Rotate refresh token
            await _authRepository.UpdateAsync(auth);

            var user = await _userRepository.GetByIdAsync(userId);

            // 5️⃣ Generate new tokens
            var newAccessToken = _jwtTokenGenerator.GenerateToken(user.Id, user.Email, user.Role);
            var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            var encryptedRefreshToken = _tokenEncryption.Encrypt(newRefreshToken);

            // 6️⃣ Save new refresh token
            var newAuth = new Authentication
            {
                UserId = user.Id,
                RefreshToken = encryptedRefreshToken,
                RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7),
             
            };

            await _authRepository.AddAsync(newAuth);

            // 7️⃣ Return response

            var loginData = new LoginDataResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = encryptedRefreshToken,
            };

            return new LoginCommandResponse
            {
              Message="Token refresh",
              Success=true,
              Data= loginData
          
            };
        }
    }
}
