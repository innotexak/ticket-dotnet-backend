using AutoMapper;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Profiles;
using TeiTicket.TicketManagement.Application.UnitTests.Mocks;
using Xunit;

namespace TeiTicket.TicketManagement.Application.UnitTests.Categories.Queries
{
    public class GetCategoriesListWithEventQueryHandlerTest
    {
        private readonly Mock<IAsyncRepository<Category>> _mockCategoryRepository;
        private readonly Mock<ICategoryRepository> _mockCategoryWithRepository;
        private readonly IMapper _mapper;


        public GetCategoriesListWithEventQueryHandlerTest()
        {
            _mockCategoryRepository = RepositoryMocks.GetCategoryRepository();
            _mockCategoryWithRepository = RepositoryMocks.GetCategoryRepositoryWithEvent();
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public async Task GetCategoryListWithEvent()
        {
            var handler = new GetCategoriesListWithEventQueryHandler(_mapper, _mockCategoryWithRepository.Object);
            var result = await handler.Handle(new GetCategoriesListWithEventQuery(false), CancellationToken.None);
            result.ShouldBeOfType<List<CategoryEventListVm>>();

            result.Count.ShouldBe(4);
        }
    }
}
