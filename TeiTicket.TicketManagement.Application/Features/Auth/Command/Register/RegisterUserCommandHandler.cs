using AutoMapper;
using Azure.Core;
using MediatR;
using Microsoft.Extensions.Configuration;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Domain.Entities;


namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserCommandResponse>
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IEmaileService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IAsyncRepository<Authentication> _authRepository;
        private readonly ITokenService _tokenService;

        public RegisterUserCommandHandler(
            IMapper mapper,
            IUserRepository userRepository, 
            IEmaileService emailService , 
            IConfiguration configuration, 
            IAsyncRepository<Authentication> authRepository,
            ITokenService tokenService
            )   
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _emailService = emailService;
            _configuration = configuration;
            _authRepository = authRepository;
            _tokenService = tokenService;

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

            // Generate activation token
            var activationToken = _tokenService.GenerateVerificationToken(user.Id, user.Email);
            var expiryMinutes = int.Parse(_configuration["AppSettings:VerificationTokenExpiryMinutes"]);

            var email = new Email
            {
                To = request.Email,
                Subject = "Account Activation",
                BtnText = "Activate Account",
                Link = $"{_configuration["AppSettings:ClientDomain"]}/auth/{activationToken}",
                Body = $@"
                    <p>Hello {user.FirstName ?? user.UserName ?? user.Email ?? "there"},</p>

                    <p>We received a request to activate your <b>Tei Ticket</b> account.</p>

                    <p>Please click the button below to activate your account. This link is valid for {expiryMinutes} minutes.</p>

                    <p>If you did not request this account activation, please ignore this email — your account remains secure.</p>

                    <p>Regards,<br/>
                    <b>Tei Ticket Team</b></p>
                "
            };

            try
            {
                await _emailService.SendEmail(email);
                // 5️ Save authentication record
                var auth = new Authentication
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    AccessToken=string.Empty,
                    RefreshToken=string.Empty,
                    VerificationToken= activationToken,
                    TokenPurpose = TokenPurposeEnum.AccountActivation,
                    VerificationTokenExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes),
                    CreatedDate = DateTime.UtcNow
                };
                await _authRepository.AddAsync(auth);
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
