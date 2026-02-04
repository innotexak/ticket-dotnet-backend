using AutoMapper;
using MediatR;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Exceptions;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent
{
    public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IEventRepository _eventRepository;
        private readonly IEmaileService _emailService;

        public CreateEventCommandHandler(IMapper mapper, IEventRepository eventRepository, IEmaileService emailService)
        {
            _mapper = mapper;
            _eventRepository = eventRepository;
            _emailService = emailService;
        }

        public async Task<BaseResponse> Handle(CreateEventCommand request, CancellationToken cancellationToken)
        {
                var validator = new CreateEventCommandValidator(_eventRepository);
                var validationResult = await validator.ValidateAsync(request);
            if (validationResult.Errors.Count > 0)
                throw new ValidationException(validationResult);

                var @event = _mapper.Map<Event>(request);
                @event = await _eventRepository.AddAsync(@event);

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
            return new BaseResponse { Message = "Event added successfully", Success = true };
        }
    }
}
