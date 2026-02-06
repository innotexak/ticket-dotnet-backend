using AutoMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Application.Responses;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IEmaileService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly ITokenEncryptionService _encryptionService;
        private readonly ITokenService _tokenService;

        public ForgotPasswordCommandHandler(
            IMapper mapper, 
            IUserRepository userRepository, 
            IEmaileService emaileService, 
            IConfiguration configuration,
            ITokenEncryptionService encryptionService,
            IAuthenticationRepository authenticationRepository,
            ITokenService tokenService
        
            )
        {
            _mapper = mapper;
            _userRepository= userRepository;
            _emailService = emaileService;
            _configuration = configuration;
            _encryptionService = encryptionService;
            _tokenService = tokenService;
            _configuration = configuration;
            _authenticationRepository = authenticationRepository;
        }
        public async Task<BaseResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();

            // 1 Check if the user exist
            var isExist = await _userRepository.GetUserByEmail(u=>u.Email == request.Email);
            if (isExist== null)
            {
                return new BaseResponse();
            }

            // 2 Send mail to the user

            // Generate activation token
            var forgotPasswordToken = _tokenService.GenerateVerificationToken(isExist.Id, isExist.Email);
            var auth = await _authenticationRepository.GetByUserIdAsync(isExist.Id);
            var expiryMinutes = int.Parse(_configuration["AppSettings:VerificationTokenExpiryMinutes"]);

            auth.VerificationToken = forgotPasswordToken;
            auth.TokenPurpose = TokenPurposeEnum.ForgotPassword;
            auth.VerificationTokenExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
      
            await _authenticationRepository.UpdateAsync(auth);
            var email = new Email()
            {
                To = isExist.Email,
                Subject = "Reset Your Tei Ticket Account Password",
                Body = $@"
                        <p>Hello {isExist.FirstName ?? isExist.UserName ?? isExist.Email ?? "there"},</p>

                        <p>We received a request to reset the password for your <b>Tei Ticket</b> account.</p>

                        <p>Please click the button below to reset your password. This link is valid for one {expiryMinutes} minutes.</p>

                        <p>If you did not request this password reset, please ignore this email — your account remains secure.</p>

                        <p>Regards,<br/>
                        <b>Tei Ticket Team</b></p>
                    ",
                BtnText = "Reset Password",
                Link = $"{_configuration["AppSettings:ClientDomain"]}/auth/password/{forgotPasswordToken}"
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
            return response;

        }
    }
}
