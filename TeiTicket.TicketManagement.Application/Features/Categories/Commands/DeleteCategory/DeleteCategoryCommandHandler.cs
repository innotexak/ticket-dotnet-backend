using AutoMapper;
using MediatR;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, BaseResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<Category> _categoryRepository;

        public DeleteCategoryCommandHandler(IMapper mapper, IAsyncRepository<Category> categoryRepository)
        {
          _mapper = mapper;
          _categoryRepository = categoryRepository;
        }
        public async Task<BaseResponse> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseResponse();
           var @categoryToUpdate = await _categoryRepository.GetByIdAsync(request.CategoryId);

              await _categoryRepository.DeleteAsync(@categoryToUpdate);

            response.Message = "Category deleted successfully";
            response.Success = true;

            return response;
        }
    }
}
