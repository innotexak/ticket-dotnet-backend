using FluentValidation;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ChangePassword
{
    public class ChangePasswordCommandValidator: AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator() {

            RuleFor(c => c.NewPassword)
                   .NotEmpty().WithMessage("{PropertyName} is required.")
                   .MinimumLength(6).WithMessage("{PropertyName} must be at least 6 characters.");

            RuleFor(c => c.CurrentPassword)
                   .NotEmpty().WithMessage("{PropertyName} is required.")
                   .MinimumLength(6).WithMessage("{PropertyName} must be at least 6 characters.");
        }
        
    }
}