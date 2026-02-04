using AutoMapper;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;


namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IMapper _mapper;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUser;

        public CreateOrderCommandHandler(IMapper mapper, IOrderRepository orderRepository, ICurrentUserService currentUser)
        {
            _mapper = mapper;
            _orderRepository = orderRepository;
            _currentUser = currentUser;

        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {

            if (_currentUser.UserId == null)
                throw new UnauthorizedAccessException("User not authenticated");

            var userId = _currentUser.UserId.Value;
            request.UserId = userId;

            var validator = new CreateOrderCommandValidator(_orderRepository);
            var validationResult = validator.ValidateAsync(request);
            //if (validationResult.Errors.Count > 0)
            //    throw new ValidationException(validationResult);

            var orderPayload = new Order
            {
                OrderPaid = request.OrderPaid,
                OrderTotal = request.OrderTotal,
                CreatedBy = "System",
                UserId = Guid.NewGuid(),
                CreatedDate = DateTime.Now
            };
            var @order = _mapper.Map<Order>(orderPayload);
            @order = await _orderRepository.AddAsync(orderPayload);
            return @order.Id;
        }
    }
}
