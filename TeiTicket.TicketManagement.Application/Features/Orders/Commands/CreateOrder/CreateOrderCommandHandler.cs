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
using TeiTicket.TicketManagement.Application.Responses;


namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, BaseResponse>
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

        public async Task<BaseResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {

            if (_currentUser.UserId == null)
                throw new UnauthorizedAccessException("User not authenticated");

            var userId = _currentUser.UserId.Value;
         

            var validator = new CreateOrderCommandValidator(_orderRepository);
            await validator.ValidateAsync(request);


            var orderPayload = new Order
            {
                UserId = userId,
                OrderPaid = request.OrderPaid,
                OrderTotal = request.OrderTotal,
                CreatedBy = "System",
                CreatedDate = DateTime.Now
            };
            var @order = _mapper.Map<Order>(orderPayload);
            @order = await _orderRepository.AddAsync(orderPayload);

            return new BaseResponse { Success = true, Message="Order created successfully." }; 
        }
    }
}
