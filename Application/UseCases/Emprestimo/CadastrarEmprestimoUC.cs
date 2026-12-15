using System.Net;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Exceptions;
using BibliotecaApi.Application.UseCases.Emprestimo.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Emprestimo;

public class CadastrarEmprestimoUC(IEmprestimoRepository emprestimoRepository,
                                   ILivroRepository livroRepository) : ICadastroEmprestimoUC
{
    public async Task<int> Execute(CadastrarEmprestimoInputDTO input)
    {
        var emprestimo = new EmprestimoEntity();

        if(await emprestimoRepository.UsuarioPossuiPendencias(input.IdUsuario))
            throw new GlobalException(HttpStatusCode.BadRequest, "Usuário com empréstimo em atraso não pode realizar novo empréstimo.");

        if (!await livroRepository.LivroDisponivel(input.IdLivro))
            throw new GlobalException(HttpStatusCode.BadRequest, "Este livro já está emprestado e ainda não foi devolvido.");

        emprestimo.Cadastrar(input.IdUsuario, input.IdLivro, input.DataPrevistaDevolucao);

        int idEmprestimo = await emprestimoRepository.Cadastrar(emprestimo);

        // Marca o livro como indisponível
        await livroRepository.MarcarComoIndisponivel(input.IdLivro);

        return idEmprestimo;
    }
}