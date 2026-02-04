using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Common.Models;

namespace TeiTicket.TicketManagement.Application.Contracts.Persistence
{
    public interface IOrderRepository:IAsyncRepository<Order>
    {
        Task<PagedResult<Order>> GetPagedAsync(
         string? q,
         int limit,
         int offset
     );
    }
}
