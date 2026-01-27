using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent
{
    
    public class GetCategoriesListWithEventQueryHandler: IRequestHandler<GetCategoriesListWithEventQuery, List<CategoryEventListVm>>    
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoriesListWithEventQueryHandler(AutoMapper.IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }
        public async Task<List<CategoryEventListVm>> Handle(GetCategoriesListWithEventQuery request, CancellationToken cancellationToken)
        {
            var allCategories = (await _categoryRepository.GetCategoriesWithEvent(request.IncludeHistory));
            return _mapper.Map<List<CategoryEventListVm>>(allCategories);
        }
    }
}
