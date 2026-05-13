using Infraestructura.Acceso_a_Datos.EF;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;

namespace Libreria.Infraestuctura.AccesoDatos.EF;

public class SeedData
{
    private readonly Context _context;

    public SeedData(Context context)
    {
        _context = context;
    }

    public void Run()
    {
        if (!_context.Users.Any())
            CreateUsers();
    }

    private void CreateUsers()
    {
        var admin = new Administrator(
            0,
            new VOName("Admin"),
            new VOLastName("Sistema"),
            new VOPhone("099000001"),
            new VOEmail("admin@admin.com"),
            new VOPassword("Admin123!"),
            new VOUsername("admin")
        );

        var coordinator = new Coordinator(
            0,
            new VOName("Coordinador"),
            new VOLastName("Sistema"),
            new VOPhone("099000002"),
            new VOEmail("coordinator@coordinator.com"),
            new VOPassword("Coord123!"),
            new VOUsername("coordinator")
        );

        var member = new Member(
            0,
            new VOName("Miembro"),
            new VOLastName("Sistema"),
            new VOPhone("099000003"),
            new VOEmail("member@member.com"),
            new VOPassword("Member123!"),
            new VOUsername("member")
        );

        _context.Users.Add(admin);
        _context.Users.Add(coordinator);
        _context.Users.Add(member);
        _context.SaveChanges();
    }
}