using System.Net;
using BibliotecaApi.Infrastructure.Exceptions;
using BibliotecaApi.Application.UseCases.Livro.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Livro
{
    public class BuscarTodosLivrosUC(ILivroRepository livroRepository) : IBuscarTodosLivrosUC
    {
        public async Task<List<LivrosDTO>> Execute()
        {
            var livros = await livroRepository.BuscarTodos();
            
            if(!livros.Any())
                throw new GlobalException(HttpStatusCode.NotFound, "Nenhum livro encontrado.");

            return [.. livros.Select(l => new LivrosDTO(l.Id, l.Titulo, l.Autor, l.ISBN))];
        }
    }
}
