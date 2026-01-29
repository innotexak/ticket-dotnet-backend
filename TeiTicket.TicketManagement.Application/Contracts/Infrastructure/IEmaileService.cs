using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Models.Mail;

namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface IEmaileService
    {
        Task<bool> SendEmail(Email emai);
    }
}
