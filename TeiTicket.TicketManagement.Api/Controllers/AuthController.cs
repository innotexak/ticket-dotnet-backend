using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ActivateAccount;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ChangePassword;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ForgotPassword;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Login;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.RefreshToken;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Register;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ResetPassword;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.UpdateAccount;
using TeiTicket.TicketManagement.Application.Features.Auth.Queries.GetUserProfile;
using TeiTicket.TicketManagement.Application.Responses;

namespace TeiTicket.TicketManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register", Name = "RegisterUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<RegisterUserCommandResponse>> RegisterUser([FromBody] RegisterUserCommand registerCommand)
        {
            return await _mediator.Send(registerCommand);
        }

        [HttpPost("login", Name = "LoginUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<LoginCommandResponse>> Login([FromBody] LoginCommand loginCommand)
        {
            return await _mediator.Send(loginCommand);
        }


        [HttpPost("refresh", Name = "RefreshToken")]
        public async Task<ActionResult<LoginCommandResponse>> Refresh([FromBody] RefreshTokenCommand refreshTokenCommand)
        {
           return await _mediator.Send(refreshTokenCommand);
 
        }

        [HttpGet("activate/{id}", Name = "ActivateAccount")]
        public async Task<ActionResult<BaseResponse>> Activate(string id)
        {
            var activationCommand = new ActivateAccountCommand() { Token = id };
           return await _mediator.Send(activationCommand);
         
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("profile", Name = "GetUserProfile")]
        public async Task<ActionResult<UserProfileVm>> GetUserProfile()
        {
            return await _mediator.Send(new GetUserProfileQuery());
         
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPut("profile/update", Name = "UpdateUserAccount")]
        public async Task<ActionResult<BaseResponse>> Update([FromBody] UpdateAccountCommand updateAccountCommand)
        {
        return await _mediator.Send(updateAccountCommand);

        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPatch("change/password", Name = "ChangeUserPassword")]
        public async Task<BaseResponse> ChangePassword([FromBody] ChangePasswordCommand changePasswordCommand)
        {
           return await _mediator.Send(changePasswordCommand);
        }

       [HttpPost("forgot/password", Name = "SendForgotMailForPassword")]
        public async Task<BaseResponse> SendForgotMail([FromBody] ForgotPasswordCommand forgotPasswordCommand)
        {
            return await _mediator.Send(forgotPasswordCommand);
        }


        [HttpPost("reset/password", Name = "ResetPassword")]
        public async Task<BaseResponse> ResetPassword([FromBody] ResetPasswordCommand resetPasswordCommand)
        {
            return await _mediator.Send(resetPasswordCommand);
        }


    }
}
