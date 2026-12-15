using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Application.UseCases.Usuario.DTO;

namespace BibliotecaApi.Application.Api.Controllers
{
    [ApiController]
    [Route("api/autenticar")]
    public class AuthController : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("autenticar")]
        [SwaggerResponse(StatusCodes.Status200OK, "Retorna o token de acesso do usuário.", type: typeof(GlobalResponse))]
        [SwaggerResponse(StatusCodes.Status401Unauthorized, "Usuário ou senha inválidos.", type: typeof(GlobalResponse))]
        [SwaggerOperation(Description = "Gera token JWT para ser utilizado nas requisições.", Summary = "Autenticação de usuários.")]
        public async Task<IActionResult> Autenticar([FromBody] AutenticarDTO input,
                                                    [FromServices] IAutenticarUC autenticarUC)
        {
            return Ok(new GlobalResponse(true,null, await autenticarUC.Execute(input)));
        }
    }
}
