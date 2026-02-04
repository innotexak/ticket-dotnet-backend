using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Models.Mail
{
    public class EmailSettings
    {
        public string Password { get; set; }
        public string FromAddress { get; set; }
        public string FromName { get; set; }

        public string Host { get; set; }
        public int Port { get; set; }
    }
}
