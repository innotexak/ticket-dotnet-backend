using FluentValidation;

namespace TeiTicket.TicketManagement.Application.Features.Auth.Command.Register
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {   
            RuleFor(c => c.Email)
               .NotEmpty().WithMessage("Email is required.")
               .EmailAddress().WithMessage("Invalid Email Address");

            RuleFor(c => c.Password)
              .NotEmpty().WithMessage("Password is required.")
              .MinimumLength(6).WithMessage("Password must be up to 6 characters");

            RuleFor(c => c.UserName)
            .NotEmpty().WithMessage("Username is required.");
        }
    }
}