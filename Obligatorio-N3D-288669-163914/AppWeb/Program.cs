using Infraestructura.Acceso_a_Datos.EF;
using Libreria.Infraestuctura.AccesoDatos.EF;
using LogicaAplicacion.CasosUso.Equipment;
using LogicaAplicacion.CasosUso.Loan;
using LogicaAplicacion.CasosUso.User;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

namespace AppWeb;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddSession();
        builder.Services.AddHttpClient("WebApi", client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
        });
// Contenedor de inyeccion de dependencias
//Inyeccion a los repositorios
        builder.Services.AddScoped<IRepositorioUser, RepositorioUser>();
        builder.Services.AddScoped<IRepositorioEquipment, RepositorioEquipment>();
        builder.Services.AddScoped<IRepositorioLoan, RepositorioLoan>();
//Inyeccion a los Casos de uso
        builder.Services.AddScoped<ICUAdd<AddUserDto>, AddUser>();
        builder.Services.AddScoped<ICUAdd<AddEquipmentDto>, AddEquipment>();
        builder.Services.AddScoped<ICUAdd<AddLoanDto>, AddLoan>();
        builder.Services.AddScoped<ICUGetAll<ListLoanDto>, GetAllLoans>();
        builder.Services.AddScoped<ICUUpdate<int>, ReturnLoan>();
        builder.Services.AddScoped<ICUGetAll<ListEquipmentDto>, GetAllEquipment>();
        builder.Services.AddScoped<ICUGetAll<ListMemberDto>, GetAllMembers>();
        builder.Services.AddScoped<ICUGetById<EditEquipmentDto>, GetEquipmentById>();
        builder.Services.AddScoped<ICUUpdate<EditEquipmentDto>, EditEquipment>();
        builder.Services.AddScoped<ICUDelete, DeleteEquipment>();

        builder.Services.AddScoped<SeedData>();

        builder.Services.AddDbContext<Context>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ContexBD")));

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<SeedData>();
                seeder.Run();
            }

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseSession();
        app.UseAuthorization();
        app.MapStaticAssets();

        app.MapControllerRoute(
                "default",
                "{controller=Login}/{action=Login}/{id?}")
            .WithStaticAssets();


        app.Run();
    }
}