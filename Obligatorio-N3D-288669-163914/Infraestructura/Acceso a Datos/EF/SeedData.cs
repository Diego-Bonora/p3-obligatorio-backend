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
        if (!_context.Equipments.Any())
            CreateEquipments();
        if (!_context.CelestialObjects.Any())
            CreateCelestialObjects();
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

    private void CreateEquipments()
    {
        // --- Telescopios ---
        // Liviano: compatible con monturas de payload >= 5.4 kg
        var telescopioLiviano = new Telescope(0,
            new VOBrand("Celestron"), new VOModel("NexStar 8SE"),
            new VOStock(10),
            new VOOpening(203), new VOFocalRatio("f/10"),
            new VOFocalDistance(2032), new VOWeight(5.4));

        // Pesado: solo compatible con montura de alto payload
        var telescopioPesado = new Telescope(0,
            new VOBrand("Sky-Watcher"), new VOModel("Flextube 300P"),
            new VOStock(10),
            new VOOpening(300), new VOFocalRatio("f/5"),
            new VOFocalDistance(1500), new VOWeight(16));

        // Sin stock: para probar error de disponibilidad
        var telescopioSinStock = new Telescope(0,
            new VOBrand("Orion"), new VOModel("SpaceProbe 3"),
            new VOStock(10),
            new VOOpening(76), new VOFocalRatio("f/9.2"),
            new VOFocalDistance(700), new VOWeight(1.5));

        // --- Monturas ---
        // Ecuatorial de alto payload: compatible con todos los telescopios y con cámara
        var monturaEcuatorialAlta = new Mount(0,
            new VOBrand("Sky-Watcher"), new VOModel("EQ6-R Pro"),
            new VOStock(2),
            new Equatorial(), new VOPayload(20), true);

        // Ecuatorial de bajo payload: solo compatible con telescopio liviano
        var monturaEcuatorialBaja = new Mount(0,
            new VOBrand("iOptron"), new VOModel("CEM25P"),
            new VOStock(10),
            new Equatorial(), new VOPayload(11), true);

        // AltAzimutal: no permite usar cámara
        var monturaAltAzimutal = new Mount(0,
            new VOBrand("Sky-Watcher"), new VOModel("AZ-GTi"),
            new VOStock(10),
            new Alt_azimuth(), new VOPayload(5), true);

        // Sin stock: para probar error de disponibilidad
        var monturaSinStock = new Mount(0,
            new VOBrand("Celestron"), new VOModel("AVX"),
            new VOStock(10),
            new Equatorial(), new VOPayload(13), true);

        // --- Cámaras ---
        var camaraDisponible = new Camera(0,
            new VOBrand("ZWO"), new VOModel("ASI294MC Pro"),
            new VOStock(20),
            new CMOS(), new VOResolution(11.7), new VOPixelSize(4.63));

        var camaraSinStock = new Camera(0,
            new VOBrand("ZWO"), new VOModel("ASI120MM"),
            new VOStock(10),
            new CMOS(), new VOResolution(1.2), new VOPixelSize(3.75));

        // --- Oculares ---
        var ocularDisponible = new Eyepiece(0,
            new VOBrand("Explore Scientific"), new VOModel("82 Series 24mm"),
            new VOStock(13),
            new VODiameter(24.5), new VOViewingAngle(82));

        var ocularSinStock = new Eyepiece(0,
            new VOBrand("Baader"), new VOModel("Hyperion 8mm"),
            new VOStock(10),
            new VODiameter(8), new VOViewingAngle(68));

        _context.Equipments.AddRange(
            telescopioLiviano, telescopioPesado, telescopioSinStock,
            monturaEcuatorialAlta, monturaEcuatorialBaja, monturaAltAzimutal, monturaSinStock,
            camaraDisponible, camaraSinStock,
            ocularDisponible, ocularSinStock);
        _context.SaveChanges();
    }

    private void CreateCelestialObjects()
    {
        // Planetas
        var jupiter   = new CelestialObject(0, new VOName("Júpiter"),   new VOType("Planeta"),  new VOApparentMagnitude(-2.20));
        var saturno   = new CelestialObject(0, new VOName("Saturno"),   new VOType("Planeta"),  new VOApparentMagnitude(0.46));
        var marte     = new CelestialObject(0, new VOName("Marte"),     new VOType("Planeta"),  new VOApparentMagnitude(0.71));
        var venus     = new CelestialObject(0, new VOName("Venus"),     new VOType("Planeta"),  new VOApparentMagnitude(-3.89));
        var neptuno   = new CelestialObject(0, new VOName("Neptuno"),   new VOType("Planeta"),  new VOApparentMagnitude(7.67));

        // Galaxias
        var andromeda = new CelestialObject(0, new VOName("Galaxia de Andrómeda"), new VOType("Galaxia"), new VOApparentMagnitude(3.44));
        var triangulo = new CelestialObject(0, new VOName("Galaxia del Triángulo"), new VOType("Galaxia"), new VOApparentMagnitude(5.72));
        var bode      = new CelestialObject(0, new VOName("Galaxia de Bode"),      new VOType("Galaxia"), new VOApparentMagnitude(6.94));
        var cigarro   = new CelestialObject(0, new VOName("Galaxia del Cigarro"),  new VOType("Galaxia"), new VOApparentMagnitude(8.41));

        // Nebulosas
        var orion     = new CelestialObject(0, new VOName("Nebulosa de Orión"),  new VOType("Nebulosa"), new VOApparentMagnitude(4.00));
        var cangrejo  = new CelestialObject(0, new VOName("Nebulosa del Cangrejo"), new VOType("Nebulosa"), new VOApparentMagnitude(8.40));
        var helix     = new CelestialObject(0, new VOName("Nebulosa Hélice"),    new VOType("Nebulosa"), new VOApparentMagnitude(7.30));
        var anillo    = new CelestialObject(0, new VOName("Nebulosa del Anillo"), new VOType("Nebulosa"), new VOApparentMagnitude(8.80));

        // Estrellas
        var sirius    = new CelestialObject(0, new VOName("Sirius"),     new VOType("Estrella"), new VOApparentMagnitude(-1.46));
        var polaris   = new CelestialObject(0, new VOName("Polaris"),    new VOType("Estrella"), new VOApparentMagnitude(1.98));
        var vega      = new CelestialObject(0, new VOName("Vega"),       new VOType("Estrella"), new VOApparentMagnitude(0.03));
        var betelgeuse = new CelestialObject(0, new VOName("Betelgeuse"), new VOType("Estrella"), new VOApparentMagnitude(0.42));

        _context.CelestialObjects.AddRange(
            jupiter, saturno, marte, venus, neptuno,
            andromeda, triangulo, bode, cigarro,
            orion, cangrejo, helix, anillo,
            sirius, polaris, vega, betelgeuse);
        _context.SaveChanges();
    }
}