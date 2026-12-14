using BibliotecaApi.Domain.Entities;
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
        emprestimo.Cadastrar(input.IdUsuario, input.IdLivro, input.DataPrevistaDevolucao);

        int idEmprestimo = await emprestimoRepository.Cadastrar(emprestimo);

        // Marca o livro como indisponível
        await livroRepository.MarcarComoIndisponivel(input.IdLivro);

        return idEmprestimo;
    }
}