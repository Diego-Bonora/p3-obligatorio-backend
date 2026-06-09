using Infraestructura.Acceso_a_Datos;
using Infraestructura.Acceso_a_Datos.EF;
using Libreria.Infraestuctura.AccesoDatos.EF;
using LogicaAplicacion.CasosUso.Audits;
using LogicaAplicacion.CasosUso.Booking;
using LogicaAplicacion.CasosUso.CelestialObject;
using LogicaAplicacion.CasosUso.Equipment;
using LogicaAplicacion.CasosUso.Loan;
using LogicaAplicacion.CasosUso.User;   
using LogicaAplicacion.Dtos.Audits;
using LogicaAplicacion.Dtos.Booking;
using LogicaAplicacion.Dtos.CelestialObject;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;
using WebApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://localhost:5173",
                "http://localhost:4200",
                "http://localhost:7000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

// Repositorios
builder.Services.AddScoped<IRepositorioUser, RepositorioUser>();
builder.Services.AddScoped<IRepositorioEquipment, RepositorioEquipment>();
builder.Services.AddScoped<IRepositorioLoan, RepositorioLoan>();
builder.Services.AddScoped<IRepositorioAudit, RepositorioAudit>();
builder.Services.AddScoped<IRepositorioCelestialObject, RepositorioCelestialObject>();
builder.Services.AddScoped<IRepositorioBooking, RepositorioBooking>();

// Casos de uso
builder.Services.AddScoped<ICULogin<LoginDto, LoginResponseDto>, Login>();
builder.Services.AddScoped<ICUAdd<AddUserDto>, AddUser>();
builder.Services.AddScoped<ICUGetAll<ListMemberDto>, GetAllMembers>();
builder.Services.AddScoped<ICUGetAll<ListCoordinatorDto>, GetAllCoordinators>();
builder.Services.AddScoped<ICUGetAllById<ListLoanDto>, GetLoansByCoordinator>();
builder.Services.AddScoped<ICUGetAllById<ListMemberByTelescopeDto>, GetMembersByTelescope>();
builder.Services.AddScoped<ICUAdd<AddEquipmentDto>, AddEquipment>();
builder.Services.AddScoped<ICUWithLog<AddLoanDto>, AddLoan>();
builder.Services.AddScoped<ICUGetAll<ListLoanDto>, GetAllLoans>();
builder.Services.AddScoped<ICUGetAll<ListAuditDto>, GetAllAudits>();
builder.Services.AddScoped<ICUWithLog<int>, ReturnLoan>();
builder.Services.AddScoped<ICUGetAllById<ListAuditDto>, GetAuditsByLoan>();
builder.Services.AddScoped<ICUGetAll<ListEquipmentDto>, GetAllEquipment>();
builder.Services.AddScoped<ICUGetAll<ListCelestialObjectRankingDto>, GetCelestialObjectRanking>(); 
builder.Services.AddScoped<ICUGetById<EditEquipmentDto>, GetEquipmentById>();
builder.Services.AddScoped<ICUGetById<ListLoanDto>, GetLoanById>(); 
builder.Services.AddScoped<ICUUpdate<EditEquipmentDto>, EditEquipment>();
builder.Services.AddScoped<ICUDelete, DeleteEquipment>();
builder.Services.AddScoped<ICUGetAllByFilter<LoanByDateFilterDto, ListLoanByMemberDto>, GetLoansByMemberAndDate>();


// RF07 - Booking
builder.Services.AddScoped<ICUAdd<AddBookingDto>, AddBooking>();
builder.Services.AddScoped<ICUEvaluate<EvaluateBookingDto, AIEvaluationResultDto>, EvaluateBooking>();
builder.Services.AddScoped<ICUGetAllById<ListActiveLoanDto>, GetActiveLoansByMember>();
builder.Services.AddScoped<ICUGetAll<ListCelestialObjectDto>, GetAllCelestialObjects>();
builder.Services.AddScoped<IEquipmentEvaluationService, GroqEvaluationService>();

builder.Services.AddScoped<SeedData>();

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContexBD")));

// JWT
var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtSettings>(jwtSection);
var jwtSettings = jwtSection.Get<JwtSettings>()!;
builder.Services.AddSingleton(jwtSettings);
builder.Services.AddScoped<IJwtGenerator<LoginResponseDto>, JwtGenerator>();

var key = Encoding.UTF8.GetBytes(jwtSettings.Key);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<SeedData>();
    seeder.Run();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();