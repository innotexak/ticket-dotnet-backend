    using AutoMapper;
    using MediatR;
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
using TeiTicket.TicketManagement.Application.Responses;
using TeiTicket.TicketManagement.Domain.Entities;

    namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ActivateAccount
    {
        public class ActivateAccountCommandHandler : IRequestHandler<ActivateAccountCommand, BaseResponse>
        {
            private readonly IMapper _mapper;
            private readonly IAsyncRepository<User> _userRepository;
            private readonly IAuthenticationRepository _authRepository;
            private readonly ITokenService _tokenService;

            public ActivateAccountCommandHandler(IMapper mapper , IAsyncRepository<User> userRepository, IAuthenticationRepository authRepository, ITokenService tokenService) 
            {
                _mapper = mapper;
                _userRepository = userRepository;
                _authRepository = authRepository;
                _tokenService = tokenService;
            }

            public async Task<BaseResponse> Handle(ActivateAccountCommand request, CancellationToken cancellationToken)
            {

                var response = new BaseResponse();
            var principal = _tokenService.GetClaimsFromToken(request.Token);

            // Get UserId from "sub"
            var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var emailClaim = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

                Guid userId = Guid.Parse(userIdClaim!);

                var auth = await _authRepository.GetByUserIdAsync(userId);


                if (auth.TokenPurpose != TokenPurposeEnum.AccountActivation)
                    throw new SecurityTokenException("Invalid activation token");

                if (auth.VerificationTokenExpiresAt < DateTime.UtcNow)
                    throw new SecurityTokenException("Activation token has expired");

            if (auth.VerificationToken == null)
                throw new SecurityTokenException("Activation token already used");

            if (auth.VerificationToken != request.Token)
                    throw new SecurityTokenException("Invalid token");


            var user = await _userRepository.GetByIdAsync(auth.UserId);

            if (user.IsActivated)
            {
                throw new BadRequestException("Account has already been activated");
            }



            auth.TokenPurpose = null;
            auth.VerificationTokenExpiresAt = null;
            auth.VerificationToken = null;
            await _authRepository.UpdateAsync(auth);

            user.IsActivated = true;
            await _userRepository.UpdateAsync(user);

                response.Success = true;
                response.Message = "Account has been activated";
                return response;
            }
        }
    }
