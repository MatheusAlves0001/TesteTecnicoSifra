using BibliotecaApi.Application.UseCases.Livro.DTO;

namespace BibliotecaApi.Infrastructure.Interfaces.UsesCases
{
    public interface IBuscarTodosLivrosUC
    {
        Task<List<LivrosDTO>> Execute();
    }
}
