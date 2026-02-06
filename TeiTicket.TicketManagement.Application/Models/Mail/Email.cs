using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Models.Mail
{
    public class Email
    {
        public string To { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }

        public string? Link { get; set; }
        public string? BtnText { get; set; }
    }
}
