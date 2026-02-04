using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ActivateAccount;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Login;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.RefreshToken;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Register;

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
            var response = await _mediator.Send(registerCommand);
            return Ok(response);
        }

            [HttpPost("login", Name = "LoginUser")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            public async Task<ActionResult<LoginCommandResponse>> Login([FromBody] LoginCommand loginCommand)
            {
                var response = await _mediator.Send(loginCommand);
             
                return Ok(response);
            }


        [HttpPost("refresh", Name = "RefreshToken")]
        public async Task<ActionResult<LoginCommandResponse>> Refresh([FromBody]  RefreshTokenCommand refreshTokenCommand)
        {

            var response = await _mediator.Send(refreshTokenCommand);
            return Ok(response);

        }

        [HttpGet("activate/{id}", Name = "ActivateAccount")]
        public async Task<ActionResult<Unit>> Activate(string id)
        {
            var activationCommand = new ActivateAccountCommand() { UserId = id  };
            var response = await _mediator.Send(activationCommand);
            return Ok(response);
        }

    }
}
