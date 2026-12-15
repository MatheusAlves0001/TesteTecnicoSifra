using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Infrastructure.Interfaces.Repositorios
{
    public interface ILivroRepository
    {
        Task<int> Cadastrar(LivroEntity livro);
        Task MarcarComoIndisponivel(int idLivro);
        Task MarcarComoDisponivel(int idLivro);
        Task<bool> LivroDisponivel(int idLivro);
        Task<IEnumerable<LivroEntity>> BuscarTodos();
    }
}
