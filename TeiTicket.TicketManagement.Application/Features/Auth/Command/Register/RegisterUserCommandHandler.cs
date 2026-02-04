using AutoMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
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
        private readonly IConfiguration _configuration;
        private readonly ITokenEncryptionService _tokenEncryptionService;

        public RegisterUserCommandHandler(IMapper mapper,IUserRepository userRepository, IEmaileService emailService , IConfiguration configuration, ITokenEncryptionService tokenEncryptionService)   
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _emailService = emailService;
            _configuration = configuration;
            _tokenEncryptionService = tokenEncryptionService;
        }

        public async Task<RegisterUserCommandResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {

            var response = new RegisterUserCommandResponse();

            // 0. Validate request object
            var validator = new RegisterUserCommandValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if(!validationResult.IsValid)
            {
                response.Success = false;
                response.ValidationErrors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();
            }

            // 1️ Check if user already exists
            var existingUser = await _userRepository.GetUserByEmail(u => u.Email == request.Email);
            if (existingUser != null)
            {

                response.Success = false;
                response.Message = "User with this email already exists.";
                return response;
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
            
            // Encrypted UserId : To Enforce security
            var encryptedUserId = _tokenEncryptionService.Encrypt(user.Id.ToString());

            var email = new Email()
            {
                To = request.Email,
                Body = $"Kindly use the below link to activate your account.",
                Subject = "Account Activation",
                Link= $"{_configuration["AppSettings:CLIENT_DOMAIN"]}/auth/{encryptedUserId}"
            };

            try
            {
                await _emailService.SendEmail(email);
            }
            catch (Exception ex)
            {
       
           
                var detailedMessage = ex.ToString();
                throw new Exception($"SMTP Failed : {detailedMessage}");

            }
            // 6️ Return response
            response.Success = true;
            response.Message = "User registered successfully. Please check your email to activate your account.";
            response.Stage = "Activation";
            return response;
            
        }
    }
}
