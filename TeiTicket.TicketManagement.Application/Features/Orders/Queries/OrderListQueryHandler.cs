using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Queries
{

    public class OrderListQueryHandler : IRequestHandler<OrderListQuery, List<OrderListVm>>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<Order> _orderRepository;

        public OrderListQueryHandler(IMapper mapper, IAsyncRepository<Order> orderRepository )
        {
            _mapper = mapper;
            _orderRepository = orderRepository;
            
        }
        public async Task<List<OrderListVm>> Handle(OrderListQuery request, CancellationToken cancellationToken)
        {
            var orders = (await _orderRepository.ListAllAsync()).OrderBy(o => o.OrderPlaced);
            return _mapper.Map<List<OrderListVm>>(orders);
        }
    }
}
