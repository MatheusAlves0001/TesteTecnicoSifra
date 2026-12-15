using BibliotecaApi.Infrastructure.Exceptions;
using BibliotecaApi.Infrastructure.Security;
using BibliotecaApi.Infrastructure.Swagger;
using MinimalApplication.Infrastructure.IOC;
// Ensure the SQLitePCLRaw.bundle_green package is installed in your project.

var builder = WebApplication.CreateBuilder(args);
// Initialize SQLitePCL Batteries using the correct bundle.

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwagger();
builder.Services.AddUseCases();
builder.Services.AddRepositories();
builder.Services.AddSecurityConfiguration();
builder.Services.AddDataBase(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.UseMiddleware<GlobalExceptionHandler>();

app.Run();
