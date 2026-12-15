using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Application.UseCases.Emprestimo.DTO;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;
using BibliotecaApi.Infrastructure.Exceptions;
using System.Net;

namespace BibliotecaApi.Application.UseCases.Emprestimo;

public class DevolverEmprestimoUC(IEmprestimoRepository emprestimoRepository,
                                  ILivroRepository livroRepository) : IDevolverEmprestimoUC
{
    public async Task<string> Execute(DevolverEmprestimoInputDTO input)
    {
        var emprestimo = await emprestimoRepository.ObterPorIdAsync(input.IdEmprestimo);

        if (emprestimo == null)
            throw new GlobalException(HttpStatusCode.BadRequest, "Empréstimo não encontrado.");

        if (emprestimo.DataDevolucao != null)
            throw new GlobalException(HttpStatusCode.BadRequest, "Este empréstimo já foi devolvido.");

        emprestimo.RegistrarDevolucao();

        await emprestimoRepository.Atualizar(emprestimo);

        int idEmprestimo = await emprestimoRepository.Cadastrar(emprestimo);

        await livroRepository.MarcarComoDisponivel(emprestimo.IdLivro);

        return $"Empréstimo devolvido com sucesso. Multa: R${emprestimo.Multa:F2}, Total a pagar: R${emprestimo.Total:F2}";
    }
}
