using AutoMapper;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.CreateCategory;

namespace TeiTicket.TicketManagement.Application.Features.Categories.Commands
{
    public class CreateCategoryCommandHandler:IRequestHandler<CreateCategoryCommand, CreateCategoryCommandResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;

        public CreateCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        public async Task<CreateCategoryCommandResponse> Handle(
      CreateCategoryCommand request,
      CancellationToken cancellationToken)
        {
            var response = new CreateCategoryCommandResponse();
            var validator = new CreateCategoryCommandValidator();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.ValidationErrors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return response;
            }

            var category = new Category
            {
                Name = request.Name,
                CategoryId = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                LastModifiedDate = DateTime.UtcNow
            };

            category = await _categoryRepository.AddAsync(category);

            response.Success = true;
            response.Category = _mapper.Map<CreateCategoryDto>(category);

            return response;
        }

    }
}
