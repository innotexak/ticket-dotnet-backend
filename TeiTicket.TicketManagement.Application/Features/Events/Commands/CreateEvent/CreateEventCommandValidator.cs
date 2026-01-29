using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent
{
    public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
    {
        public IEventRepository _eveRepository;
        public CreateEventCommandValidator(IEventRepository eveRepository)
        {
             _eveRepository= eveRepository;
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(50).WithMessage("{PropertyName} must not exceed 50 characters.");

            RuleFor(p => p.Date)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .GreaterThan(DateTime.Now);

            RuleFor(p => p)
                .MustAsync(EventNameAndDateUnique)
                .WithMessage("An event with the same name and datae alreay exists");

            RuleFor(p => p.Price)
                .NotEmpty().WithMessage("{PropertyName} is required")
                .GreaterThan(0);
           
        }

        private async Task<bool> EventNameAndDateUnique(CreateEventCommand e, CancellationToken cancellationToken)
        {
            return !(await _eveRepository.IsEventNameAndDateUnique(e.Name, e.Date));
        }
    }
}
