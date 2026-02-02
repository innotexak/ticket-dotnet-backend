using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;

namespace TeiTicket.TicketManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("all", Name = "GetAllCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CategoriesListVm>>> GetAllCategories()
        {
            var categories = await _mediator.Send(new GetCategoriesListQuery());
            return Ok(categories);
        }


        [HttpGet( Name = "GetCategoriesWithEvents")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CategoryEventListVm>>> GetCategoriesWithEvents(bool includeHistory)
        {
            GetCategoriesListWithEventQuery getCategoriesListWithEventQuery =
                new GetCategoriesListWithEventQuery(includeHistory) { IncludeHistory = includeHistory };

            var categories = await _mediator.Send(getCategoriesListWithEventQuery);
            return Ok(categories);
        }

        [HttpPost( Name = "AddCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreateCategoryCommandResponse>> Create([FromBody] CreateCategoryCommand createCategory)
        {
            System.Diagnostics.Debug.WriteLine(createCategory);
            var response = await _mediator.Send(createCategory);
            return Ok(response);
        }
    }
}
