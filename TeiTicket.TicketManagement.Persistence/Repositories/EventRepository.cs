using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Persistence.Repositories
{
    public class EventRepository : BaseRepository<Event>, IEventRepository
    {
        public EventRepository(TeiTicketDbContext dbContext):base(dbContext)
        {
            
        }
        Task<bool> IEventRepository.IsEventNameAndDateUnique(string name, DateTime eventDate)
        {
            var matches = _dbContext.Events.Any(e=>e.Name.Equals(name) && e.Date.Equals(eventDate.Date));
            return Task.FromResult(matches);
        }
    }
}
