using Infraestructura.Acceso_a_Datos.EF.config;
using LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Acceso_a_Datos.EF;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<SensorType> SensorTypes { get; set; }
    public DbSet<FrameType> FrameTypes { get; set; }
    public DbSet<CelestialObject> CelestialObjects { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Audit> Audits { get; set; }
    public DbSet<Status> Statuses { get; set; }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     base.OnConfiguring(optionsBuilder);
    //     optionsBuilder.UseSqlServer(
    //         @"Server=Obligatorio-N3D-288669-163914.mssql.somee.com;Database=Obligatorio-N3D-288669-163914;User Id=DiegoBonora_SQLLogin_1;Password=8rsy7us9so;TrustServerCertificate=True;");
    // }
    
    


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
        modelBuilder.ApplyConfiguration(new TelescopeConfiguration());
        modelBuilder.ApplyConfiguration(new CameraConfiguration());
        modelBuilder.ApplyConfiguration(new MountConfiguration());
        modelBuilder.ApplyConfiguration(new EyepieceConfiguration());
        modelBuilder.ApplyConfiguration(new SensorTypeConfiguration());
        modelBuilder.ApplyConfiguration(new FrameTypeConfiguration());
        modelBuilder.ApplyConfiguration(new CelestialObjectConfiguration());
        modelBuilder.ApplyConfiguration(new StatusConfiguration());
        modelBuilder.ApplyConfiguration(new LoanConfiguration());
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
        modelBuilder.ApplyConfiguration(new AuditConfiguration());
    }
}