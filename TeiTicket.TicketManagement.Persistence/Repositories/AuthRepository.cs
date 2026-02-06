using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Persistence.Repositories
{
    public class AuthRepository: BaseRepository<Authentication>, IAuthenticationRepository
    {

        public AuthRepository(TeiTicketDbContext dbContext): base(dbContext)
        {
            
        }

        public async Task<Authentication?> GetByUserIdAsync(Guid userId)
        {
            return await _dbContext.Authentications
                .FirstOrDefaultAsync(a => a.UserId == userId);
        }
    }
}
