using BibliotecaApi.Application.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface ICadastroEmprestimoUC
    {
        Task<int> Execute(CadastrarEmprestimoInputDTO input);
    }
}
