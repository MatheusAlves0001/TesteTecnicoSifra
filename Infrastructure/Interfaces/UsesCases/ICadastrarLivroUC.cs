using BibliotecaApi.Application.UseCases.Livro.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface ICadastrarLivroUC
    {
        Task<int> Execute(CadastrarLivroInputDTO input);
    }
}
