using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent
{
    public class GetCategoriesListWithEventQuery: IRequest<List<CategoryEventListVm>>
    {
        public GetCategoriesListWithEventQuery(bool includeHistory)
        {
            IncludeHistory = includeHistory;
        }

        public bool IncludeHistory { get; set; }
        }
}
