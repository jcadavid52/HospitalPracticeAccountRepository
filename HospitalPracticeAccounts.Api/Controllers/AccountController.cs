using HospitalPracticeAccounts.Aplication.Accounts.Commands;
using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPracticeAccounts.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IMediator mediator) : ControllerBase
    {
        //Autenticación
        [HttpPost("Login")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] AccountLoginCommand command)
        {
            var responseLogin = await mediator.Send(command);
            return Ok(responseLogin);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            var responseRefreshToken = await mediator.Send(command);
            return Ok(responseRefreshToken);
        }

        //Registro y verificación
        [HttpPost("Register")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] AccountRegisterCommand command)
        {
            var accountDto = await mediator.Send(command);

            var locationUrl = $"/api/users/{accountDto.Id}";

            return Created(locationUrl, accountDto);
        }

        //Recuperación de cuenta
        //Perfil y gestión
    }
}