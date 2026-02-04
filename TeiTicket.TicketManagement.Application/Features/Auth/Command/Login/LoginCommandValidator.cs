using FluentValidation;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Login
{
    internal class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .MaximumLength(100)
                .WithMessage("{PropertyName} must not exceed 100 characters.");

            RuleFor(c => c.Password)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .MinimumLength(6).WithMessage("{PropertyName} must be at least 6 characters.");
        }
    }
}
