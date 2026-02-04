using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Common.Models;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Persistence.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(TeiTicketDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Order>> GetPageOrdersForMonth(DateTime date, int page, int size)
        {
            return await _dbContext.Orders.Where(x=>x.OrderPlaced.Month == date.Month && x.OrderPlaced.Year == date.Year)
                .Skip((page -1 ) * size).Take(size).AsNoTracking().ToListAsync();
        }

        public async Task<PagedResult<Order>> GetPagedAsync(
         string? q,
         int limit,
         int offset)
        {
            IQueryable<Order> query = _dbContext.Set<Order>();

            // ⚠️ Optional search (only works if entity has a searchable field)
            if (!string.IsNullOrWhiteSpace(q))
            {
                // Change "OrderTotal" ONLY if needed
                query = query.Where(e =>
      EF.Functions.Like(
          EF.Property<decimal>(e, "OrderTotal").ToString(), // convert to string
          $"%{q}%"));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip(offset)
                .Take(limit)
                .ToListAsync();

            return new PagedResult<Order>
            {
                Items = items,
                TotalCount = totalCount,
                Limit = limit,
                Offset = offset
            };
        }

        public async Task<int> GetTotalCountOfOrdersForMonth(DateTime date)
        {
            return await _dbContext.Orders.CountAsync(x => x.OrderPlaced.Month == date.Month && x.OrderPlaced.Year == date.Year);
        }
    }
}
