using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Queries.GetUserProfile
{
    public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileVm>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetUserProfileQueryHandler(IMapper mapper, IAsyncRepository<User> userRepository, ICurrentUserService currentUserService)
        {
            _mapper = mapper;
            _userRepository = userRepository; 
            _currentUserService = currentUserService;
        }
        public async Task<UserProfileVm> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(_currentUserService.UserId.Value);
            if (user == null) throw new UnauthorizedAccessException("User not found");

            var userProfileVm = _mapper.Map<UserProfileVm>(user);
            return userProfileVm;
        }
    }
}
