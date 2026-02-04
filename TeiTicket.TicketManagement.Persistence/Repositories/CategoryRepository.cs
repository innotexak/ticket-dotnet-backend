using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Common.Models;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Persistence.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {

        public CategoryRepository(TeiTicketDbContext dbContext) : base(dbContext)
        {
            
        }
        public async Task<List<Category>> GetCategoriesWithEvent(bool includePassedEvent)
        {
            var allCategories = await _dbContext.Categories.Include(x=>x.Events).ToListAsync();
            if (!includePassedEvent)
            {
                allCategories.ForEach(p=>p.Events.ToList().RemoveAll(c=>c.Date < DateTime.Today));
            }

            return allCategories;
        }

     
        public async Task<PagedResult<Category>> GetPagedAsync(
            string? q,
            int limit,
            int offset)
        {
            IQueryable<Category> query = _dbContext.Categories;

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(c => c.Name.Contains(q));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(c => c.Name)  
                .Skip(offset)
                .Take(limit)
                .ToListAsync();

            return new PagedResult<Category>
            {
                Items = items,
                TotalCount = totalCount,
                Limit = limit,
                Offset = offset
            };
        }
    }
}
