using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Logout;
using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Login;
using HospitalPracticeAccounts.Aplication.UseCases.Accounts.RefreshToken;
using HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register;
using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HospitalPracticeAccounts.Domain.Common;

namespace HospitalPracticeAccounts.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IMediator mediator) : ControllerBase
    {
        //Autenticación
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var responseLogin = await mediator.Send(command);
            return Ok(responseLogin);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(RefreshTokenResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            var responseRefreshToken = await mediator.Send(command);
            return Ok(responseRefreshToken);
        }

        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout()
        {
            var accountUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            await mediator.Send(new LogoutCommand(accountUserId));

            return Ok();
        }

        //Registro y verificación
        [HttpPost("register-user")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterCommand command)
        {
            var commandWithRole = command with { Role = AccountRoles.Patient };
            var accountDto = await mediator.Send(commandWithRole);

            var locationUrl = $"/api/users/{accountDto.Id}";

            return Created(locationUrl, accountDto);
        }

        [Authorize]
        [HttpPost("register-doctor")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterDoctor([FromBody] RegisterCommand command)
        {
            var commandWithRole = command with { Role = AccountRoles.Doctor };
            var accountDto = await mediator.Send(commandWithRole);

            var locationUrl = $"/api/users/{accountDto.Id}";

            return Created(locationUrl, accountDto);
        }

        //Recuperación de cuenta
        //Perfil y gestión
    }
}