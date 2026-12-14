using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.OpenApi.Models;
using BibliotecaApi.Infrastructure.Interfaces.UsesCases;
using BibliotecaApi.Infrastructure.Interfaces.Repositories;
using BibliotecaApi.Infrastructure.Interfaces.Repositorios;
using BibliotecaApi.Application.UseCases.Emprestimo;
using BibliotecaApi.Application.UseCases.Livro;
using BibliotecaApi.Application.UseCases.Usuario;

namespace MinimalApplication.Infrastructure.IOC;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    public static void AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ICadastrarLivroUC, CadastrarLivroUC>();
        services.AddScoped<ICadastrarUsuarioUC, CadastrarUsuarioUC>();
        services.AddScoped<ICadastroEmprestimoUC, CadastrarEmprestimoUC>();
        services.AddScoped<IDevolverEmprestimoUC, DevolverEmprestimoUC>();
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
