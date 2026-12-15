using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.Application.UseCases.Livro.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class LivroController(ICadastrarLivroUC cadastrarLivroUC, IBuscarTodosLivrosUC buscarTodosLivrosUC) : Controller
{
    [HttpPost]
    [SwaggerOperation(Summary = "Adiciona uma nova categoria retornando o seu respectivo Id")]
    [SwaggerResponse(StatusCodes.Status201Created, Type = typeof(GlobalResponse))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = "user")]
    public async Task<IActionResult> Cadastrar(CadastrarLivroInputDTO input)
    {
            int newId = await cadastrarLivroUC.Execute(input);
            return Ok(new GlobalResponse(true, "Livro cadastrado com sucesso.", newId));
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Retorna todos os livros cadastrados")]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(GlobalResponse))]
    [SwaggerResponse(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarTodos()
    {
        var livros = await buscarTodosLivrosUC.Execute();
        return Ok(new GlobalResponse(true, "Livros encontrados com sucesso.", livros));
    }

}
