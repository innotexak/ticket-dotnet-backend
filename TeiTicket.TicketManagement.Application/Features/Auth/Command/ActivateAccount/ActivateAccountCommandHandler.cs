using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Exceptions;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ActivateAccount
{
    public class ActivateAccountCommandHandler : IRequestHandler<ActivateAccountCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly ITokenEncryptionService _encryptionService;

        public ActivateAccountCommandHandler(IMapper mapper , IAsyncRepository<User> userRepository, ITokenEncryptionService encryptionService) 
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _encryptionService = encryptionService;
        }

        public async Task<Unit> Handle(ActivateAccountCommand request, CancellationToken cancellationToken)
        {

            // Decryption of UserId
            var decryptedUserId = _encryptionService.Decrypt(request.UserId);

            var user = await _userRepository.GetByIdAsync(new Guid(decryptedUserId));

            
            if (user == null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            if (user.IsActivated)
            {
                throw new BadRequestException("Account has already been activated");
            }

         
            user.IsActivated = true;

            await _userRepository.UpdateAsync(user);

            return Unit.Value;
        }
    }
}
