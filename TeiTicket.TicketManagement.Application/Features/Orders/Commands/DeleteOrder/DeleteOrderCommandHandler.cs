using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Commands.DeleteOrder
{
    public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<Order> _orderRepository;

        public DeleteOrderCommandHandler(IMapper mapper, IAsyncRepository<Order> orderRepository) 
        {
            _mapper = mapper;
            _orderRepository = orderRepository;
        }

        public async Task<BaseResponse> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var @orderToDelete = await _orderRepository.GetByIdAsync(request.OrderId);
           await _orderRepository.DeleteAsync(@orderToDelete);
            return new BaseResponse { Message = "Order deleted successfully", Success = true };
        }
    }
}
