using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Responses;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.UpdateAccount
{
    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly ICurrentUserService _currentUserService;

        public UpdateAccountCommandHandler(IMapper mapper, IAsyncRepository<User> userRepository, ICurrentUserService currentUserService)
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
        }
        public async Task<BaseResponse> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();
            var userId = _currentUserService.UserId;
            if (userId == null)
            {
                throw new UnauthorizedAccessException("You must login to update profile");
            }
            var user = await _userRepository.GetByIdAsync(userId.Value);
           
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.UserName = request.Username;

            _mapper.Map(request, user, typeof(UpdateAccountCommand), typeof(User));
            await _userRepository.UpdateAsync(user);
             response.Message = "Account updated successfully";
            response.Success = true;

            return response;
        }
    }
}
