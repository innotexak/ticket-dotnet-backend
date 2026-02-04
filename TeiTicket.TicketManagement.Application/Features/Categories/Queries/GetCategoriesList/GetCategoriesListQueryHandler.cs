using AutoMapper;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Common.Models;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList
{
    public class GetCategoriesListQueryHandler
        : IRequestHandler<GetCategoriesListQuery, PagedResult<CategoriesListVm>>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoriesListQueryHandler(
            IMapper mapper,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<PagedResult<CategoriesListVm>> Handle(
            GetCategoriesListQuery request,
            CancellationToken cancellationToken)
        {
            var pagedCategories = await _categoryRepository.GetPagedAsync(
                request.Q,
                request.Limit,
                request.Offset
            );

            var orderedCategories = pagedCategories.Items
                .OrderBy(c => c.Name);

            var mappedCategories = _mapper.Map<List<CategoriesListVm>>(orderedCategories);

            return new PagedResult<CategoriesListVm>
            {
                Items = mappedCategories,
                TotalCount = pagedCategories.TotalCount,
                Limit = request.Limit,
                Offset = request.Offset
            };
        }
    }
}
