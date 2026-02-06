using AutoMapper;
using BCrypt.Net;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Exceptions;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Application.Responses;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IEmaileService _emailService;
        private readonly ITokenEncryptionService _tokenEncryptionService;
        private readonly IConfiguration _configuration;
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly ITokenService _tokenService;

        public ResetPasswordCommandHandler(
            IMapper mapper, 
            IAsyncRepository<User> userRepository, 
            IEmaileService emailService,
            ITokenEncryptionService tokenEncryptionService,
            IConfiguration configuration,
            IAuthenticationRepository authenticationRepository,
            ITokenService tokenService
            )
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _emailService = emailService;
            _tokenEncryptionService = tokenEncryptionService;
            _configuration = configuration;
            _authenticationRepository = authenticationRepository;
            _tokenService = tokenService;
        }
        public async Task<BaseResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();
            var validator = new ResetPasswordCommandValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (validationResult.Errors.Count > 0)
            {
                response.Success = false;
                response.ValidationErrors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return response;
            }

            var principal = _tokenService.GetClaimsFromToken(request.Token);

            // Get UserId from "sub"
            var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var emailClaim = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

            Guid userId = Guid.Parse(userIdClaim!);

            var auth = await _authenticationRepository.GetByUserIdAsync(userId);
            if (auth == null)
                throw new SecurityTokenException("Invalid password reset token");

            if (auth.TokenPurpose != TokenPurposeEnum.ForgotPassword)
                throw new SecurityTokenException("Invalid password reset token");

            if (auth.VerificationTokenExpiresAt < DateTime.UtcNow)
                throw new SecurityTokenException("Password reset token has expired");

            if (auth.VerificationToken == null)
                throw new SecurityTokenException("Password reset token already used");

            if (auth.VerificationToken != request.Token)
                throw new SecurityTokenException("Invalid token");

            var user = await _userRepository.GetByIdAsync(auth.UserId);
            if (user == null)
                throw new BadRequestException("User not found");

            auth.TokenPurpose = null;
            auth.VerificationTokenExpiresAt = null;
            auth.VerificationToken = null;
            await _authenticationRepository.UpdateAsync(auth);

            var passwordHased  = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.PasswordHash = passwordHased;

            await _userRepository.UpdateAsync(user);

            var email = new Email()
            {
                To = user.Email,
                Body = $@"
                        <p>Hello {user.FirstName ?? user.UserName ?? "there"},</p>
                        <p>We detected that your password was just changed for your <b>Tei Ticket</b> account.</p>
                        <p>If this was not you, please reset your password immediately using the platform.</p>
                        <p>Regards,<br/><b>Tei Ticket Team</b></p>",
                Subject = "Security Alert",
                BtnText = "Reset Account",
                Link = $"{_configuration["AppSettings:ClientDomain"]}/auth/forgotpassword"

            };

            try
            {
                await _emailService.SendEmail(email);
            }
            catch (Exception ex)
            {
                var detailedMessage = ex.ToString();
                System.Diagnostics.Debug.WriteLine($"Error sending email: {detailedMessage}");

            }
            response.Success = true;
            response.Message = "Password reset successfully.";

            return response;
        }
    }
}
