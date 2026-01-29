using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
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
    }
}
