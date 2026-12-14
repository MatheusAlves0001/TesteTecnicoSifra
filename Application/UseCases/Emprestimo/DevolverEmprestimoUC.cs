using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;
using BibliotecaApi.Application.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.Application.UseCases.Emprestimo;

public class DevolverEmprestimoUC(IEmprestimoRepository emprestimoRepository, 
                                  ILivroRepository livroRepository) : IDevolverEmprestimoUC
{
    public async Task<string> Execute(DevolverEmprestimoInputDTO input)
    {
        try
        {
            var emprestimo = await emprestimoRepository.ObterPorIdAsync(input.IdEmprestimo);

            if (emprestimo == null)
                throw new Exception("Empréstimo não encontrado.");

            if (emprestimo.DataDevolucao != null)
                throw new Exception("Este empréstimo já foi devolvido.");

            emprestimo.RegistrarDevolucao();

            await emprestimoRepository.Atualizar(emprestimo);

            int idEmprestimo = await emprestimoRepository.Cadastrar(emprestimo);

            await livroRepository.MarcarComoDisponivel(emprestimo.IdLivro);

            return $"Empréstimo devolvido com sucesso. Multa: R${emprestimo.Multa:F2}, Total a pagar: R${emprestimo.Total:F2}";
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao devolver o  empréstimo: " + ex.Message);
        }
    }
}
