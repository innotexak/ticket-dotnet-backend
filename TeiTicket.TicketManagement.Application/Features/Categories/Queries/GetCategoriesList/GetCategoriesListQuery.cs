using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Common.Models;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList
{
    public class GetCategoriesListQuery: IRequest<PagedResult<CategoriesListVm>>
    {
        public string? Q { get; set; }
        public int Offset { get; set; } = 0;
        public int Limit { get; set; } = 10;

    }
}
