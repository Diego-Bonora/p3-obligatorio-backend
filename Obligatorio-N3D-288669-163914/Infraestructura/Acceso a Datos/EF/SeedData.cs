using Infraestructura.Acceso_a_Datos.EF;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using Microsoft.EntityFrameworkCore;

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
        if (!_context.Equipments.Any())
            CreateEquipments();
        if (!_context.CelestialObjects.Any())
            CreateCelestialObjects();
        if (!_context.Loans.Any())
            CreateLoansAuditsAndBookings();
    }

    private void CreateUsers()
    {
        // Administrador
        _context.Users.Add(new Administrator(
            0,
            new VOName("Carlos"), new VOLastName("García"),
            new VOPhone("099111001"),
            new VOEmail("cgarcia@stellarminds.com"),
            new VOPassword("Admin123!"),
            new VOUsername("cgarcia")));

        // Coordinadores
        _context.Users.Add(new Coordinator(
            0,
            new VOName("Laura"), new VOLastName("Fernández"),
            new VOPhone("099111002"),
            new VOEmail("lfernandez@stellarminds.com"),
            new VOPassword("Coord123!"),
            new VOUsername("lfernandez")));

        _context.Users.Add(new Coordinator(
            0,
            new VOName("Martín"), new VOLastName("López"),
            new VOPhone("099111003"),
            new VOEmail("mlopez@stellarminds.com"),
            new VOPassword("Coord123!"),
            new VOUsername("mlopez")));

        _context.Users.Add(new Coordinator(
            0,
            new VOName("Sofía"), new VOLastName("Rodríguez"),
            new VOPhone("099111004"),
            new VOEmail("srodriguez@stellarminds.com"),
            new VOPassword("Coord123!"),
            new VOUsername("srodriguez")));

        // Socios
        _context.Users.Add(new Member(
            0,
            new VOName("Diego"), new VOLastName("Pérez"),
            new VOPhone("099222001"),
            new VOEmail("dperez@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("dperez")));

        _context.Users.Add(new Member(
            0,
            new VOName("Ana"), new VOLastName("Martínez"),
            new VOPhone("099222002"),
            new VOEmail("amartinez@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("amartinez")));

        _context.Users.Add(new Member(
            0,
            new VOName("Juan"), new VOLastName("Sánchez"),
            new VOPhone("099222003"),
            new VOEmail("jsanchez@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("jsanchez")));

        _context.Users.Add(new Member(
            0,
            new VOName("María"), new VOLastName("González"),
            new VOPhone("099222004"),
            new VOEmail("mgonzalez@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("mgonzalez")));

        _context.Users.Add(new Member(
            0,
            new VOName("Pablo"), new VOLastName("Díaz"),
            new VOPhone("099222005"),
            new VOEmail("pdiaz@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("pdiaz")));

        _context.Users.Add(new Member(
            0,
            new VOName("Valentina"), new VOLastName("Torres"),
            new VOPhone("099222006"),
            new VOEmail("vtorres@gmail.com"),
            new VOPassword("Member123!"),
            new VOUsername("vtorres")));

        _context.SaveChanges();
    }

    private void CreateEquipments()
    {
        // Telescopios
        _context.Equipments.AddRange(
            new Telescope(0,
                new VOBrand("Celestron"), new VOModel("NexStar 8SE"),
                new VOStock(8),
                new VOOpening(203), new VOFocalRatio("f/10"),
                new VOFocalDistance(2032), new VOWeight(5.4)),

            new Telescope(0,
                new VOBrand("Sky-Watcher"), new VOModel("Flextube 300P"),
                new VOStock(4),
                new VOOpening(300), new VOFocalRatio("f/5"),
                new VOFocalDistance(1500), new VOWeight(16)),

            new Telescope(0,
                new VOBrand("Orion"), new VOModel("SpaceProbe 3"),
                new VOStock(6),
                new VOOpening(76), new VOFocalRatio("f/9.2"),
                new VOFocalDistance(700), new VOWeight(1.5)),

            // Monturas
            new Mount(0,
                new VOBrand("Sky-Watcher"), new VOModel("EQ6-R Pro"),
                new VOStock(4),
                new Equatorial(), new VOPayload(20), true),

            new Mount(0,
                new VOBrand("iOptron"), new VOModel("CEM25P"),
                new VOStock(5),
                new Equatorial(), new VOPayload(11), true),

            new Mount(0,
                new VOBrand("Sky-Watcher"), new VOModel("AZ-GTi"),
                new VOStock(5),
                new Alt_azimuth(), new VOPayload(5), true),

            new Mount(0,
                new VOBrand("Celestron"), new VOModel("AVX"),
                new VOStock(5),
                new Equatorial(), new VOPayload(13), true),

            // Cámaras
            new Camera(0,
                new VOBrand("ZWO"), new VOModel("ASI294MC Pro"),
                new VOStock(5),
                new CMOS(), new VOResolution(11.7), new VOPixelSize(4.63)),

            new Camera(0,
                new VOBrand("ZWO"), new VOModel("ASI120MM"),
                new VOStock(5),
                new CMOS(), new VOResolution(1.2), new VOPixelSize(3.75)),

            // Oculares
            new Eyepiece(0,
                new VOBrand("Explore Scientific"), new VOModel("82 Series 24mm"),
                new VOStock(8),
                new VODiameter(24.5), new VOViewingAngle(82)),

            new Eyepiece(0,
                new VOBrand("Baader"), new VOModel("Hyperion 8mm"),
                new VOStock(4),
                new VODiameter(8), new VOViewingAngle(68)));

        _context.SaveChanges();
    }

    private void CreateCelestialObjects()
    {
        _context.CelestialObjects.AddRange(
            // Planetas
            new CelestialObject(0, new VOName("Júpiter"),   new VOType("Planeta"),  new VOApparentMagnitude(-2.20)),
            new CelestialObject(0, new VOName("Saturno"),   new VOType("Planeta"),  new VOApparentMagnitude(0.46)),
            new CelestialObject(0, new VOName("Marte"),     new VOType("Planeta"),  new VOApparentMagnitude(0.71)),
            new CelestialObject(0, new VOName("Venus"),     new VOType("Planeta"),  new VOApparentMagnitude(-3.89)),
            new CelestialObject(0, new VOName("Neptuno"),   new VOType("Planeta"),  new VOApparentMagnitude(7.67)),

            // Galaxias
            new CelestialObject(0, new VOName("Galaxia de Andrómeda"), new VOType("Galaxia"), new VOApparentMagnitude(3.44)),
            new CelestialObject(0, new VOName("Galaxia del Triángulo"), new VOType("Galaxia"), new VOApparentMagnitude(5.72)),
            new CelestialObject(0, new VOName("Galaxia de Bode"),      new VOType("Galaxia"), new VOApparentMagnitude(6.94)),
            new CelestialObject(0, new VOName("Galaxia del Cigarro"),  new VOType("Galaxia"), new VOApparentMagnitude(8.41)),

            // Nebulosas
            new CelestialObject(0, new VOName("Nebulosa de Orión"),     new VOType("Nebulosa"), new VOApparentMagnitude(4.00)),
            new CelestialObject(0, new VOName("Nebulosa del Cangrejo"), new VOType("Nebulosa"), new VOApparentMagnitude(8.40)),
            new CelestialObject(0, new VOName("Nebulosa Hélice"),       new VOType("Nebulosa"), new VOApparentMagnitude(7.30)),
            new CelestialObject(0, new VOName("Nebulosa del Anillo"),   new VOType("Nebulosa"), new VOApparentMagnitude(8.80)),

            // Estrellas
            new CelestialObject(0, new VOName("Sirius"),     new VOType("Estrella"), new VOApparentMagnitude(-1.46)),
            new CelestialObject(0, new VOName("Polaris"),    new VOType("Estrella"), new VOApparentMagnitude(1.98)),
            new CelestialObject(0, new VOName("Vega"),       new VOType("Estrella"), new VOApparentMagnitude(0.03)),
            new CelestialObject(0, new VOName("Betelgeuse"), new VOType("Estrella"), new VOApparentMagnitude(0.42)));

        _context.SaveChanges();
    }

    private void CreateLoansAuditsAndBookings()
    {
        // Usuarios
        var laura     = _context.Users.OfType<Coordinator>().First(u => u.Username.Value == "lfernandez");
        var martin    = _context.Users.OfType<Coordinator>().First(u => u.Username.Value == "mlopez");
        var sofia     = _context.Users.OfType<Coordinator>().First(u => u.Username.Value == "srodriguez");
        var diego     = _context.Users.OfType<Member>().First(u => u.Username.Value == "dperez");
        var ana       = _context.Users.OfType<Member>().First(u => u.Username.Value == "amartinez");
        var juan      = _context.Users.OfType<Member>().First(u => u.Username.Value == "jsanchez");
        var maria     = _context.Users.OfType<Member>().First(u => u.Username.Value == "mgonzalez");
        var pablo     = _context.Users.OfType<Member>().First(u => u.Username.Value == "pdiaz");
        var valentina = _context.Users.OfType<Member>().First(u => u.Username.Value == "vtorres");

        // Equipos
        var nexStar   = _context.Equipments.OfType<Telescope>().First(e => e.Model.Value == "NexStar 8SE");
        var flextube  = _context.Equipments.OfType<Telescope>().First(e => e.Model.Value == "Flextube 300P");
        var spaceProbe = _context.Equipments.OfType<Telescope>().First(e => e.Model.Value == "SpaceProbe 3");

        var eq6r   = _context.Equipments.OfType<Mount>().Include(m => m.FrameType).First(e => e.Model.Value == "EQ6-R Pro");
        var cem25p = _context.Equipments.OfType<Mount>().Include(m => m.FrameType).First(e => e.Model.Value == "CEM25P");
        var azGTi  = _context.Equipments.OfType<Mount>().Include(m => m.FrameType).First(e => e.Model.Value == "AZ-GTi");
        var avx    = _context.Equipments.OfType<Mount>().Include(m => m.FrameType).First(e => e.Model.Value == "AVX");

        var asi294mc = _context.Equipments.OfType<Camera>().First(e => e.Model.Value == "ASI294MC Pro");
        var asi120mm = _context.Equipments.OfType<Camera>().First(e => e.Model.Value == "ASI120MM");

        var series82 = _context.Equipments.OfType<Eyepiece>().First(e => e.Model.Value == "82 Series 24mm");
        var hyperion = _context.Equipments.OfType<Eyepiece>().First(e => e.Model.Value == "Hyperion 8mm");

        // Objetos celestes
        var jupiter   = _context.CelestialObjects.First(c => c.Name.Value == "Júpiter");
        var saturno   = _context.CelestialObjects.First(c => c.Name.Value == "Saturno");
        var marte     = _context.CelestialObjects.First(c => c.Name.Value == "Marte");
        var venus     = _context.CelestialObjects.First(c => c.Name.Value == "Venus");
        var andromeda = _context.CelestialObjects.First(c => c.Name.Value == "Galaxia de Andrómeda");
        var orionNeb  = _context.CelestialObjects.First(c => c.Name.Value == "Nebulosa de Orión");
        var cangrejo  = _context.CelestialObjects.First(c => c.Name.Value == "Nebulosa del Cangrejo");
        var sirius    = _context.CelestialObjects.First(c => c.Name.Value == "Sirius");
        var polaris   = _context.CelestialObjects.First(c => c.Name.Value == "Polaris");
        var vega      = _context.CelestialObjects.First(c => c.Name.Value == "Vega");

        // ===== PRÉSTAMOS =====
        // L1 – Diego | NexStar + EQ6-R + Cámara ASI294MC | ATRASADO (ON_LOAN, fin pasado)
        var loan1 = new Loan(0,
            new VODate(new DateTime(2026, 4, 1)),
            new VODate(new DateTime(2026, 5, 15)),
            diego, nexStar, eq6r, asi294mc, null);

        // L2 – Ana | NexStar + CEM25P + Ocular 82 Series | ATRASADO
        var loan2 = new Loan(0,
            new VODate(new DateTime(2026, 4, 15)),
            new VODate(new DateTime(2026, 5, 31)),
            ana, nexStar, cem25p, null, series82);

        // L3 – Juan | Flextube + EQ6-R + Cámara ASI294MC | Activo
        var loan3 = new Loan(0,
            new VODate(new DateTime(2026, 5, 15)),
            new VODate(new DateTime(2026, 7, 15)),
            juan, flextube, eq6r, asi294mc, null);

        // L4 – María | SpaceProbe + AZ-GTi + Ocular Hyperion | Activo
        var loan4 = new Loan(0,
            new VODate(new DateTime(2026, 5, 20)),
            new VODate(new DateTime(2026, 7, 20)),
            maria, spaceProbe, azGTi, null, hyperion);

        // L5 – Pablo | NexStar + AVX + Ocular 82 Series | Activo
        var loan5 = new Loan(0,
            new VODate(new DateTime(2026, 6, 1)),
            new VODate(new DateTime(2026, 8, 1)),
            pablo, nexStar, avx, null, series82);

        // L6 – Valentina | SpaceProbe + CEM25P + Cámara ASI120MM | Activo
        var loan6 = new Loan(0,
            new VODate(new DateTime(2026, 6, 5)),
            new VODate(new DateTime(2026, 8, 5)),
            valentina, spaceProbe, cem25p, asi120mm, null);

        // L7 – Diego | SpaceProbe + EQ6-R + Ocular 82 Series | Activo
        var loan7 = new Loan(0,
            new VODate(new DateTime(2026, 6, 1)),
            new VODate(new DateTime(2026, 7, 31)),
            diego, spaceProbe, eq6r, null, series82);

        // L8 – Ana | NexStar + AVX + Cámara ASI120MM | Activo
        var loan8 = new Loan(0,
            new VODate(new DateTime(2026, 6, 7)),
            new VODate(new DateTime(2026, 8, 7)),
            ana, nexStar, avx, asi120mm, null);

        // L9 – Juan | SpaceProbe + CEM25P + Ocular Hyperion | DEVUELTO
        var loan9 = new Loan(0,
            new VODate(new DateTime(2026, 3, 1)),
            new VODate(new DateTime(2026, 4, 30)),
            juan, spaceProbe, cem25p, null, hyperion);

        // L10 – María | NexStar + EQ6-R + Ocular Hyperion | DEVUELTO
        var loan10 = new Loan(0,
            new VODate(new DateTime(2026, 3, 15)),
            new VODate(new DateTime(2026, 4, 15)),
            maria, nexStar, eq6r, null, hyperion);

        _context.Loans.AddRange(loan1, loan2, loan3, loan4, loan5, loan6, loan7, loan8, loan9, loan10);
        _context.SaveChanges();

        // Marcar L9 y L10 como devueltos
        loan9.Status = new Returned(0);
        loan10.Status = new Returned(0);
        _context.Loans.UpdateRange(loan9, loan10);

        // Ajustar stock: decrementar solo por préstamos activos (L1–L8)
        // NexStar: L1, L2, L5, L8
        nexStar.DecrementStock(); nexStar.DecrementStock();
        nexStar.DecrementStock(); nexStar.DecrementStock();
        // Flextube: L3
        flextube.DecrementStock();
        // SpaceProbe: L4, L6, L7
        spaceProbe.DecrementStock(); spaceProbe.DecrementStock(); spaceProbe.DecrementStock();
        // EQ6-R: L1, L3, L7
        eq6r.DecrementStock(); eq6r.DecrementStock(); eq6r.DecrementStock();
        // CEM25P: L2, L6
        cem25p.DecrementStock(); cem25p.DecrementStock();
        // AZ-GTi: L4
        azGTi.DecrementStock();
        // AVX: L5, L8
        avx.DecrementStock(); avx.DecrementStock();
        // ASI294MC: L1, L3
        asi294mc.DecrementStock(); asi294mc.DecrementStock();
        // ASI120MM: L6, L8
        asi120mm.DecrementStock(); asi120mm.DecrementStock();
        // 82 Series: L2, L5, L7
        series82.DecrementStock(); series82.DecrementStock(); series82.DecrementStock();
        // Hyperion: L4
        hyperion.DecrementStock();

        _context.Equipments.UpdateRange(nexStar, flextube, spaceProbe, eq6r, cem25p, azGTi, avx, asi294mc, asi120mm, series82, hyperion);

        // ===== AUDITORÍAS =====
        _context.Audits.AddRange(
            new Audit(new VODate(new DateTime(2026, 4,  1)),  "Alta de préstamo",       laura.Id,  loan1.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 4, 15)),  "Alta de préstamo",       laura.Id,  loan2.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 5, 15)),  "Alta de préstamo",       laura.Id,  loan3.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 5, 20)),  "Alta de préstamo",       martin.Id, loan4.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 6,  1)),  "Alta de préstamo",       martin.Id, loan5.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 6,  5)),  "Alta de préstamo",       martin.Id, loan6.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 6,  1)),  "Alta de préstamo",       sofia.Id,  loan7.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 6,  7)),  "Alta de préstamo",       sofia.Id,  loan8.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 3,  1)),  "Alta de préstamo",       sofia.Id,  loan9.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 3, 15)),  "Alta de préstamo",       laura.Id,  loan10.Id, "Loan"),
            new Audit(new VODate(new DateTime(2026, 4, 28)),  "Devolución de préstamo", sofia.Id,  loan9.Id,  "Loan"),
            new Audit(new VODate(new DateTime(2026, 4, 14)),  "Devolución de préstamo", laura.Id,  loan10.Id, "Loan"));

        // ===== OBSERVACIONES =====
        // Solo sobre préstamos ON_LOAN (L1–L8); fechas dentro del rango de cada préstamo
        _context.Bookings.AddRange(
            // L1 – atrasado – astrofotografía (NexStar + EQ6-R + ASI294MC)
            new Booking(0, new VODate(new DateTime(2026, 4,  5)), loan1, jupiter,  "IDEAL",          ""),
            new Booking(0, new VODate(new DateTime(2026, 4, 20)), loan1, saturno,  "ADECUADO",       "La relación focal f/10 limita el campo visual para capturar los anillos de Saturno en su totalidad."),

            // L2 – atrasado – visual (NexStar + CEM25P + 82 Series)
            new Booking(0, new VODate(new DateTime(2026, 4, 20)), loan2, sirius,   "IDEAL",          ""),
            new Booking(0, new VODate(new DateTime(2026, 5, 10)), loan2, polaris,  "IDEAL",          ""),

            // L3 – activo – astrofotografía (Flextube + EQ6-R + ASI294MC)
            new Booking(0, new VODate(new DateTime(2026, 5, 20)), loan3, andromeda,"NO RECOMENDABLE","La focal de 1500mm con apertura de 300mm genera un campo muy reducido para fotografiar la galaxia completa."),
            new Booking(0, new VODate(new DateTime(2026, 6,  1)), loan3, marte,    "IDEAL",          ""),

            // L4 – activo – visual (SpaceProbe + AZ-GTi + Hyperion)
            new Booking(0, new VODate(new DateTime(2026, 6,  1)), loan4, vega,     "IDEAL",          ""),

            // L5 – activo – visual (NexStar + AVX + 82 Series)
            new Booking(0, new VODate(new DateTime(2026, 6,  5)), loan5, jupiter,  "ADECUADO",       "El ocular de 24mm ofrece un campo amplio pero limita el detalle en las bandas ecuatoriales de Júpiter."),

            // L6 – activo – astrofotografía (SpaceProbe + CEM25P + ASI120MM)
            new Booking(0, new VODate(new DateTime(2026, 6,  7)), loan6, cangrejo, "NO RECOMENDABLE","La apertura de 76mm es insuficiente para capturar detalle fotográfico en la Nebulosa del Cangrejo."),

            // L7 – activo – visual (SpaceProbe + EQ6-R + 82 Series)
            new Booking(0, new VODate(new DateTime(2026, 6,  5)), loan7, venus,    "IDEAL",          ""),
            new Booking(0, new VODate(new DateTime(2026, 6,  8)), loan7, marte,    "ADECUADO",       "La apertura de 76mm permite observar Marte pero con detalle superficial limitado."),

            // L8 – activo – astrofotografía (NexStar + AVX + ASI120MM)
            new Booking(0, new VODate(new DateTime(2026, 6,  8)), loan8, orionNeb, "IDEAL",          ""));

        _context.SaveChanges();
    }
}
