using AutoMapper;
using BCrypt.Net;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Domain.Enums;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserCommandResponse>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IEmaileService _emailService;

        public RegisterUserCommandHandler(IMapper mapper,IUserRepository userRepository, IEmaileService emailService )   
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async Task<RegisterUserCommandResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // 1️ Check if user already exists
            var existingUser = await _userRepository.GetUserByEmail(u => u.Email == request.Email);
            if (existingUser != null)
            {
                return new RegisterUserCommandResponse
                {
                    Success = false,
                    Message = "User with this email already exists."
                };
            }

            // 2️ Map request to User entity
            var user = _mapper.Map<User>(request);

            // 3️ Hash the password
            var salt = BCrypt.Net.BCrypt.GenerateSalt();
            user.PasswordSalt = salt;
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 4️ Set default properties
            user.Id = Guid.NewGuid();
            user.IsActivated = false; 
            user.Role =RoleEnum.User; 
            user.CreatedDate = DateTime.UtcNow;

            // 5️ Save to database
            await _userRepository.AddAsync(user);


            var email = new Email()
            {
                To = "akuhinnocent2016@gmail.com",
                Body = $"A new event was created: {request}",
                Subject = "A new event added"
            };

            try
            {
                await _emailService.SendEmail(email);
            }
            catch (Exception ex)
            {

            }
            // 6️ Return response
            return new RegisterUserCommandResponse
            {
                Success = true,
                Message = "User registered successfully. Please check your email to activate your account.",
                Stage   = "Activation"
            };
        }
    }
}
