using BibliotecaApi.Application.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface IDevolverEmprestimoUC
    {
        Task<string> Execute(DevolverEmprestimoInputDTO input);
    }
}
