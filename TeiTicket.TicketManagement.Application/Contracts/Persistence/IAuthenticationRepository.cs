using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Application.Contracts.Persistence
{
    public interface IAuthenticationRepository: IAsyncRepository<Authentication>
    {
        Task<Authentication?> GetByUserIdAsync(Guid userId);
    }
}
