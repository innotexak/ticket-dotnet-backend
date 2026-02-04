using AutoMapper;
using MediatR;
using System.Linq;
using TeiTicket.TicketManagement.Application.Common.Models;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Orders.Queries
{
    public class OrderListQueryHandler
        : IRequestHandler<OrderListQuery, PagedResult<OrderListVm>>
    {
        private readonly IMapper _mapper;
        private readonly IOrderRepository _orderRepository;

        public OrderListQueryHandler(
            IMapper mapper,
            IOrderRepository orderRepository)
        {
            _mapper = mapper;
            _orderRepository = orderRepository;
        }

        public async Task<PagedResult<OrderListVm>> Handle(
            OrderListQuery request,
            CancellationToken cancellationToken)
        {
            // 🔹 Get paged data from repository
            var pagedOrders = await _orderRepository.GetPagedAsync(
                request.Q,
                request.Limit,
                request.Offset
            );

            // 🔹 Map entities to VMs
            var mappedOrders = _mapper.Map<List<OrderListVm>>(pagedOrders.Items);

            // 🔹 Return paged result
            return new PagedResult<OrderListVm>
            {
                Items = mappedOrders,
                TotalCount = pagedOrders.TotalCount,
                Limit = request.Limit,
                Offset = request.Offset
            };
        }
    }
}
