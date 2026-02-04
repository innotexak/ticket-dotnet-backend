

using AutoMapper;
using MediatR;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Exceptions;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Events.Commands.DeleteEvent
{
    public class DeleteEventCommandHandler: IRequestHandler<DeleteEventCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<Event> _eventRepository;

        public DeleteEventCommandHandler(IMapper mapper, IAsyncRepository<Event> eventRepository)
        {
            _mapper = mapper;
            _eventRepository = eventRepository; 
        }

        public async Task<BaseResponse> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();
            var eventToDelete = await _eventRepository.GetByIdAsync(request.EventId);
            await _eventRepository.DeleteAsync(eventToDelete);
            response.Success = true;
            response.Message = "Event deleted successfully";
            return response;
        }
    }
}
