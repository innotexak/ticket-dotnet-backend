using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.CreateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.DeleteCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.UpdateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Responses;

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
        public async Task<ActionResult<List<CategoriesListVm>>> GetAllCategories(
            [FromQuery] string? q,
            [FromQuery] int limit = 10,
            [FromQuery] int offset = 0
            )
        {

            var queryParams = new GetCategoriesListQuery() { Q = q, Limit = limit, Offset = offset };
            var categories = await _mediator.Send(queryParams);
            return Ok(categories);
        }


        [HttpGet(Name = "GetCategoriesWithEvents")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CategoryEventListVm>>> GetCategoriesWithEvents(bool includeHistory)
        {
            GetCategoriesListWithEventQuery getCategoriesListWithEventQuery =
                new GetCategoriesListWithEventQuery(includeHistory) { IncludeHistory = includeHistory };

            var categories = await _mediator.Send(getCategoriesListWithEventQuery);
            return Ok(categories);
        }

        [HttpPost(Name = "AddCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<CreateCategoryCommandResponse>> Create([FromBody] CreateCategoryCommand createCategory)
        {
        
            var response = await _mediator.Send(createCategory);
            return Ok(response);
        }


        [HttpPut("{id}", Name="UpdateCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<BaseResponse>> Update([FromBody] UpdateCategoryCommand updateCategoryCommand)
        {
           
           var response= await _mediator.Send(updateCategoryCommand);
            return Ok(response);
        }


        [HttpDelete("{id}", Name = "DeleteCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<BaseResponse> Delete(Guid id)
        {
            var categoryId = new  DeleteCategoryCommand()  { CategoryId= id};
            var result = await _mediator.Send(categoryId);
            return result;
        }

    }
}
