using AutoMapper;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public CreateOrderCommandValidator(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;

            // OrderTotal
            RuleFor(x => x.OrderTotal)
                .GreaterThan(0)
                .WithMessage("Order total must be greater than zero.");

            // OrderPlaced
            RuleFor(x => x.OrderPlaced)
             .NotEmpty()
             .Must(x => x <= DateTime.UtcNow)
             .WithMessage("OrderPlaced cannot be in the future.");

        
        }

    }
}
