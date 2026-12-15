using System.Data;
using Microsoft.Data.Sqlite;
using BibliotecaApi.Application.UseCases.Livro;
using BibliotecaApi.Infrastructure.Repositorios;
using BibliotecaApi.Application.UseCases.Usuario;
using BibliotecaApi.Application.UseCases.Emprestimo;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;

namespace MinimalApplication.Infrastructure.IOC;

public static class DependencyInjection
{
    public static void AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAutenticarUC, AutenticarUC>();
        services.AddScoped<ICadastrarLivroUC, CadastrarLivroUC>();
        services.AddScoped<ICadastrarUsuarioUC, CadastrarUsuarioUC>();
        services.AddScoped<ICadastroEmprestimoUC, CadastrarEmprestimoUC>();
        services.AddScoped<IDevolverEmprestimoUC, DevolverEmprestimoUC>();
        services.AddScoped<IBuscarTodosLivrosUC, BuscarTodosLivrosUC>();
    }
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ILivroRepository, LivroRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();
    }

    public static void AddDataBase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDbConnection>(sp =>
            new SqliteConnection(configuration.GetConnectionString("Database")));
    }
}
