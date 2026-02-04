using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Common.Models;

namespace TeiTicket.TicketManagement.Application.Contracts.Persistence
{
    public interface ICategoryRepository:IAsyncRepository<Category>
    {
        Task<List<Category>> GetCategoriesWithEvent(bool includePassedEvent);
        Task<PagedResult<Category>> GetPagedAsync(
         string? q,
         int limit,
         int offset
     );


    }




}
