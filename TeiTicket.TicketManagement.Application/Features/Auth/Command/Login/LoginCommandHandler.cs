using AutoMapper;
using Azure.Core;
using MediatR;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginCommandResponse>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IAuthenticationRepository _authRepository;
        private readonly ITokenService _tokenService;
        private readonly ITokenEncryptionService _encryptionService;

        public LoginCommandHandler(
            IMapper mapper, 
            IUserRepository userRepository, 
            IAuthenticationRepository authRepository, 
            ITokenService tokenService, 
            ITokenEncryptionService encryptionService
            )
        {
          _mapper = mapper;
            _userRepository = userRepository;
            _authRepository = authRepository;
            _tokenService = tokenService;
            _encryptionService = encryptionService;
        }
        public async Task<LoginCommandResponse> Handle(
       LoginCommand request,
       CancellationToken cancellationToken)
        {

            var response = new LoginCommandResponse();

            //0 Validate user input 
            var validator = new LoginCommandValidator();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.ValidationErrors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return response;
            }
            // 1️ Check if user exists
            var user = await _userRepository.GetUserByEmail(u => u.Email == request.Email);

            if (user == null)
            {
                response.Success = false;
                response.Message = "Invalid credentials";

                return response;
            }

            // 2️ Verify password
            var isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isValid)
            {

                response.Success = false;
                response.Message = "Invalid credentials";
                return response;
            }

            // 3️ Check if account is activated
            if (!user.IsActivated)
            {

                response.Success = false;
                response.Message = "Account not activated. Please check your email to activate your account.";
                return response;
            }

            // 4️ Generate tokens
            var accessToken = _tokenService.GenerateToken(
                user.Id,
                user.Email,
                user.Role
            );

            var refreshToken = _tokenService.GenerateRefreshToken();
            var accessTokenExpiry = _tokenService.GetAccessTokenExpiry();

            // 5️ Save authentication record
            var auth = await _authRepository.GetByUserIdAsync(user.Id);

            auth.AccessToken = _encryptionService.Encrypt(accessToken);
            auth.RefreshToken = BCrypt.Net.BCrypt.HashPassword(refreshToken);
            auth.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            auth.TokenPurpose = null;
            auth.RefreshTokenExpiresAt = null;
            auth.CreatedBy = "system";
            auth.LastModifiedBy = null;
            auth.LastModifiedDate= DateTime.UtcNow;


  
            await _authRepository.UpdateAsync(auth);

            // 6️ Prepare response data
            var loginData = new LoginDataResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = accessTokenExpiry,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role
            };

            _mapper.Map<LoginCommandResponse>(response);
            response.Data = loginData;
            response.Success = true;
            response.Message = "Login Successful";
            return response;
        }


    }
}
