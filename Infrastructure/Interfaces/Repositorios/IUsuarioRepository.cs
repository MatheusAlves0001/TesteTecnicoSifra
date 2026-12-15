using BibliotecaApi.Domain.Entities;

namespace BibliotecaApi.Infrastructure.Interfaces.Repositorios
{
    public interface IUsuarioRepository
    {
        Task<int> Cadastrar(UsuarioEntity usuario);
        Task<bool> Existe(string cpf);
        Task<bool> BuscarUsuarioCpfSenha(string cpf, string senha);
    }
}
