using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Application.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class EmprestimoController(ICadastroEmprestimoUC cadastrarEmprestimoUC, IDevolverEmprestimoUC devolverEmprestimoUC) : Controller
{
    [HttpPost]
    [SwaggerOperation(Summary = "Registra um novo empréstimo de livro")]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(GlobalResponse))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [Authorize(Policy = "user")]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarEmprestimoInputDTO input)
    {
        int idEmprestimo = await cadastrarEmprestimoUC.Execute(input);
        return Ok(new GlobalResponse(true, "Empréstimo cadastrado com sucesso.", idEmprestimo));
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Registra a devolução de um empréstimo de livro")]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(GlobalResponse))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [Authorize(Policy = "user")]
    public async Task<IActionResult> Devolver([FromBody] DevolverEmprestimoInputDTO input)
    {
        string resultado = await devolverEmprestimoUC.Execute(input);
        return Ok(new GlobalResponse(true, "Livro devolvido com sucesso.", resultado));
    }
}
