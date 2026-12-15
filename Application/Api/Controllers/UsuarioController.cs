using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Application.UseCases.Usuario.DTO;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UsuarioController(ICadastrarUsuarioUC cadastrarUsuarioUC) : Controller
{
    [AllowAnonymous]
    [HttpPost]
    [SwaggerOperation(Summary = "Cadastra um novo usuário retornando o seu respectivo Id")]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(GlobalResponse))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarUsuarioInputDTO input)
    {
        int newId = await cadastrarUsuarioUC.Execute(input);
        return Ok(new GlobalResponse(true, "Usuário cadastrado com sucesso.", newId));
    }
}
