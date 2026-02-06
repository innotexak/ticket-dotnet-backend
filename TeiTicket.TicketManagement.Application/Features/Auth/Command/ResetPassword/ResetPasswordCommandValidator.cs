using FluentValidation;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.ResetPassword
{
    internal class ResetPasswordCommandValidator: AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("{PropertyName} is required.");
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .MinimumLength(6).WithMessage("{PropertyName} must be at least 6 characters long.");
        }
    }
}