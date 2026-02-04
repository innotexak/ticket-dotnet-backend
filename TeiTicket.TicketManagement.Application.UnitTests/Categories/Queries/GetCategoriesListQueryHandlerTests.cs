using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Profiles;
using TeiTicket.TicketManagement.Application.UnitTests.Mocks;
using Xunit;

namespace TeiTicket.TicketManagement.Application.UnitTests.Categories.Queries
{
    public class GetCategoriesListQueryHandlerTests
    {
        private readonly Mock<IAsyncRepository<Category>> _mockCategoryRepository;
        private readonly IMapper _mapper;

        public GetCategoriesListQueryHandlerTests()
        {
            _mockCategoryRepository = RepositoryMocks.GetCategoryRepository();
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            _mapper = configuration.CreateMapper();
        }

        //[Fact]
        //public async Task GetCategoriesListTest()
        //{
        //    var handler = new GetCategoriesListQueryHandler(_mapper, _mockCategoryRepository.Object);
        //    var result = await handler.Handle(new GetCategoriesListQuery(), CancellationToken.None);
        //    result.ShouldBeOfType<List<CategoriesListVm>>();

        //    result.Count.ShouldBe(5);
        //}

      
    } 
}
