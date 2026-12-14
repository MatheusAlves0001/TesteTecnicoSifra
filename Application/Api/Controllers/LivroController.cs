using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Application.UseCases.Livro.DTO;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class LivroController(ICadastrarLivroUC cadastrarLivroUC) : Controller
{
    [HttpPost]
    [SwaggerOperation(Summary = "Adiciona uma nova categoria retornando o seu respectivo Id")]
    [SwaggerResponse(StatusCodes.Status201Created, Type = typeof(ApiResponse<int>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Cadastrar(CadastrarLivroInputDTO input)
    {
            int newId = await cadastrarLivroUC.Execute(input);
            return Ok(ApiResponse<int>.Ok(newId));
    }
}
