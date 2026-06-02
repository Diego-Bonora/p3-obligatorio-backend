using Infraestructura.Acceso_a_Datos;
using Infraestructura.Acceso_a_Datos.EF;
using Libreria.Infraestuctura.AccesoDatos.EF;
using LogicaAplicacion.CasosUso.Audits;
using LogicaAplicacion.CasosUso.Equipment;
using LogicaAplicacion.CasosUso.Loan;
using LogicaAplicacion.CasosUso.User;
using LogicaAplicacion.Dtos.Audits;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
// Servicios                                                                                                                                                                                                                     
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Contenedor de inyeccion de dependencias
//Inyeccion a los repositorios
builder.Services.AddScoped<IRepositorioUser, RepositorioUser>();
builder.Services.AddScoped<IRepositorioEquipment, RepositorioEquipment>();
builder.Services.AddScoped<IRepositorioLoan, RepositorioLoan>();
builder.Services.AddScoped<IRepositorioAudit, RepositorioAudit>();
//Inyeccion a los Casos de uso
builder.Services.AddScoped<ICULogin<LoginDto>, Login>();
builder.Services.AddScoped<ICUAdd<AddUserDto>, AddUser>();
builder.Services.AddScoped<ICUGetAll<ListMemberDto>, GetAllMembers>();
builder.Services.AddScoped<ICUGetAll<ListCoordinatorDto>, GetAllCoordinators>();
builder.Services.AddScoped<ICUGetAllById<ListLoanDto>, GetLoansByCoordinator>(); 
builder.Services.AddScoped<ICUAdd<AddEquipmentDto>, AddEquipment>();
builder.Services.AddScoped<ICUWithLog<AddLoanDto>, AddLoan>();
builder.Services.AddScoped<ICUGetAll<ListLoanDto>, GetAllLoans>();
builder.Services.AddScoped<ICUGetAll<ListAuditDto>, GetAllAudits>();
builder.Services.AddScoped<ICUWithLog<int>, ReturnLoan>();
builder.Services.AddScoped<ICUGetAllById<ListAuditDto>, GetAuditsByLoan>();
builder.Services.AddScoped<ICUGetAll<ListEquipmentDto>, GetAllEquipment>();
builder.Services.AddScoped<ICUGetById<EditEquipmentDto>, GetEquipmentById>();
builder.Services.AddScoped<ICUGetById<ListLoanDto>, GetLoanById>(); 
builder.Services.AddScoped<ICUUpdate<EditEquipmentDto>, EditEquipment>();
builder.Services.AddScoped<ICUDelete, DeleteEquipment>();

builder.Services.AddScoped<SeedData>();

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContexBD")));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<SeedData>();
    seeder.Run();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}