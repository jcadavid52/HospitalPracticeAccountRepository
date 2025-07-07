using HospitalPracticeAccounts.Aplication.Account.Command;
using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalPracticeAccounts.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //Autenticación
        [HttpPost("Login")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] AccountLoginCommand command)
        {
            var responseLogin = await _mediator.Send(command);
            return Ok(responseLogin);
        }

        //Registro y verificación
        [HttpPost("Register")]
        [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] AccountRegisterCommand command)
        {
            var accountDto = await _mediator.Send(command);

            var locationUrl = $"/api/users/{accountDto.Id}";

            return Created(locationUrl, accountDto);
        }

        //Recuperación de cuenta
        //Perfil y gestión
    }
}