using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent
{
    public class CategoryEventDto
    {
        public Guid EventId { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public DateTime Date { get; set; }
        public string Artist { get; set; }
        public Guid CategoryId { get; set; }
    }
}
