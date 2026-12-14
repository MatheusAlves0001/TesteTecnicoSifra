using Microsoft.AspNetCore.Mvc;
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
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(ApiResponse<int>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarEmprestimoInputDTO input)
    {
        int idEmprestimo = await cadastrarEmprestimoUC.Execute(input);
        return Ok(ApiResponse<int>.Ok(idEmprestimo));
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Registra a devolução de um empréstimo de livro")]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(ApiResponse<string>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Devolver([FromBody] DevolverEmprestimoInputDTO input)
    {
        string resultado = await devolverEmprestimoUC.Execute(input);
        return Ok(ApiResponse<string>.Ok(resultado));
    }
}
