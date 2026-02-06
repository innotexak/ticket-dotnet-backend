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

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ChangePassword
{
    public class ChangePasswordCommandHandler: IRequestHandler<ChangePasswordCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IEmaileService _emailService;
        private readonly IConfiguration _configuration;

        public ChangePasswordCommandHandler(
            IMapper mapper, 
            IAsyncRepository<User> userRepository, 
            ICurrentUserService currentUserService, 
            IEmaileService emaileService,
            IConfiguration configuration
            )
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _emailService = emaileService;
            _configuration= configuration; 
        }
        public async Task<BaseResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();

            //0 Extract login user id
            var userId = _currentUserService.UserId.Value;
            if (string.IsNullOrEmpty(userId.ToString())) throw new UnauthorizedAccessException();
               
            // 1 Validate user input
            var validator = new ChangePasswordCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.ValidationErrors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return response;
            }

            // 2 Retrieved current log in user
            var user = await _userRepository.GetByIdAsync(userId);


            // 3 Verify password
            var isValid = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash);
            if (!isValid)
            {

                response.Success = false;
                response.Message = "Invalid credentials";
                return response;
            }

            // 4 Hash password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);


            // 5 Save updated password 
            _mapper.Map<ChangePasswordCommand>(request);
            await _userRepository.UpdateAsync(user);


            // 6 Send mail to the user for password  change
            var email = new Email()
            {
                To = user.Email,
                Body = $"<b>Tei Ticket Security Alert</b><br> Your account password was just changed. If this wasn't you, please visit the platform immediately.",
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
            response.Message = "Password changed successfully.";
            return response;
        }
    }
}
