using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Application.UseCases.Livro.DTO;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace BibliotecaApi.Application.UseCases.Livro;

public class CadastrarLivroUC(ILivroRepository livroRepository) : ICadastrarLivroUC
{
    public async Task<int> Execute(CadastrarLivroInputDTO input)
    {
        var livro = new LivroEntity();
        livro.Cadastrar(input.Titulo, input.Autor, input.ISBN);

        int idNovoLivro = await livroRepository.Cadastrar(livro);
        return idNovoLivro;

    }
}
