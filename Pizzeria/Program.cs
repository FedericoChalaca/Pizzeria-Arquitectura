using System.Linq;
using Pizzeria.Repositorios.EnMemoria;
using Pizzeria.Domain.Pedidos.Factories;
using Pizzeria.Domain.ValueObjects;
using Pizzeria.Domain.Organizacion;
using Pizzeria.Domain.Inventario;
using Pizzeria.Domain.Facturacion;
using Pizzeria.Domain.Clientes;
using Pizzeria.Servicios;
using Pizzeria.Consola;
using Pizzeria.Patrones.Command;
using Pizzeria.Patrones.Observer;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("╔═══════════════════════════════════════╗");
Console.WriteLine("║    SISTEMA PIZZERIA - VERSIÓN 2.0    ║");
Console.WriteLine("╚═══════════════════════════════════════╝\n");

// ── 1. Empresa ────────────────────────────────────────────
var empresa = new Empresa(
    1,
    "Pizzeria SAS",
    new Nit("900123456"),
    new Direccion("Calle 1 #1-1", "Cartagena"),
    new Telefono("3001234567"));
var resolucion = new ResolucionDIAN("18760000001", "FE", 1, 5000000, DateTime.Now.AddYears(2));
empresa.AgregarResolucion(resolucion);

// ── 2. Repositorios y Servicios ───────────────────────────
var pedidoRepo     = new PedidoRepositoryEnMemoria();
var franquiciaRepo = new FranquiciaRepositoryEnMemoria();
var ordenRepo      = new OrdenCompraRepositoryEnMemoria();
var facturaRepo    = new FacturaRepositoryEnMemoria();

var franquiciaService = new FranquiciaService(franquiciaRepo);
var factoriesPedido = new IPedidoFactory[]
{
    new LocalPedidoFactory(),
    new DomicilioPropioFactory(),
    new DomicilioRappiFactory()
};
var pedidoService = new PedidoService(pedidoRepo, factoriesPedido);
var facturaService    = new FacturaService(facturaRepo);
var fidelizacion      = new FidelizacionService();
var inventario        = new InventarioService(ordenRepo);

// ── 3. Franquicia Centro ──────────────────────────────────
var franquiciaCentro = franquiciaService.CrearFranquicia(
    empresa, "Pizzeria Centro", "Cra 5 #10-20", "Bolívar", "Cartagena", "Centro", "3009876543");

// ── 5. Empleados ──────────────────────────────────────────
var gerente  = new Gerente(1, "Carlos Pérez", "10101010", "3001111111", 4000000, franquiciaCentro);
var chef     = new Chef(2, "María López", "20202020", "3002222222", 2500000, franquiciaCentro, "Pizzas artesanales");
var mesero   = new Mesero(3, "Juan García", "30303030", "3003333333", 1800000, franquiciaCentro, "Mañana");
var repartidor = new Repartidor(4, "Luis Torres", "40404040", "3004444444", 1600000, franquiciaCentro, "Moto");

franquiciaService.AsignarEmpleado(franquiciaCentro, gerente);
franquiciaService.AsignarEmpleado(franquiciaCentro, chef);
franquiciaService.AsignarEmpleado(franquiciaCentro, mesero);
franquiciaService.AsignarEmpleado(franquiciaCentro, repartidor);

// ── 5. Mesas ──────────────────────────────────────────────
franquiciaCentro.AgregarMesa(new Mesa(1, 1, 4, franquiciaCentro));
franquiciaCentro.AgregarMesa(new Mesa(2, 2, 6, franquiciaCentro));
franquiciaCentro.AgregarMesa(new Mesa(3, 3, 2, franquiciaCentro));

// ── 6. Catálogo de insumos ────────────────────────────────
// Ingredientes pizza base
var insumoHarina   = new Insumo(1, "Harina",          "kg",     "Harina de trigo");
var insumoQueso    = new Insumo(2, "Queso",            "kg",     "Queso mozzarella");
var insumoTomate   = new Insumo(3, "Salsa de tomate",  "litros", "Salsa italiana");
// Extras pizza
var insumoQuesoExtra  = new Insumo(4, "Queso Extra",   "porción", "Porción extra de queso mozzarella");
var insumoTocineta    = new Insumo(5, "Tocineta",      "porción", "Tocineta ahumada");
var insumoChampinones = new Insumo(6, "Champiñones",   "porción", "Champiñones frescos");
// Bebidas
var insumoGaseosa350  = new Insumo(7,  "Gaseosa 350ml", "und", "Gaseosa en lata 350ml");
var insumoGaseosa600  = new Insumo(8,  "Gaseosa 600ml", "und", "Gaseosa en botella 600ml");
var insumoAgua        = new Insumo(9,  "Agua",           "und", "Agua mineral 500ml");
var insumoCerveza     = new Insumo(10, "Cerveza",        "und", "Cerveza 330ml");
// Entradas
var insumoPalitos   = new Insumo(11, "Palitos de ajo",  "porción", "Palitos de ajo al horno");
var insumoAlitas    = new Insumo(12, "Alitas BBQ",      "porción", "Alitas de pollo BBQ");
var insumoEnsalada  = new Insumo(13, "Ensalada César",  "porción", "Ensalada César clásica");
// Postres
var insumoTiramisu  = new Insumo(14, "Tiramisú", "porción", "Tiramisú italiano");
var insumoBrownie   = new Insumo(15, "Brownie",  "porción", "Brownie de chocolate");
var insumoHelado    = new Insumo(16, "Helado",   "porción", "Helado artesanal");

// ── 7. Stock inicial – Franquicia Centro ──────────────────
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoHarina,      50,  10, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoQueso,       20,   5, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoTomate,      30,   8, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoQuesoExtra,  50,  10, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoTocineta,    50,  10, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoChampinones, 50,  10, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoGaseosa350,  100, 20, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoGaseosa600,  60,  12, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoAgua,        80,  20, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoCerveza,     48,  12, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoPalitos,     30,   5, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoAlitas,      20,   3, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoEnsalada,    20,   3, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoTiramisu,    15,   3, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoBrownie,     20,   5, franquiciaCentro));
franquiciaCentro.AgregarStockInsumo(new StockInsumo(insumoHelado,      25,   5, franquiciaCentro));

// ── 8. Distribuidor y precios mayoristas ─────────────────
var distribuidorLocal = new Distribuidor(1, "Distribuidora Local", "3100000000", "ventas@distrilocal.com");
var fechaVig = DateTime.Now.AddMonths(6);
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoHarina,      distribuidorLocal,  1500,  10, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoQueso,       distribuidorLocal, 12000,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoTomate,      distribuidorLocal,  8000,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoQuesoExtra,  distribuidorLocal,  1500,  10, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoTocineta,    distribuidorLocal,  2000,  10, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoChampinones, distribuidorLocal,  1200,  10, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoGaseosa350,  distribuidorLocal,  1500,  24, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoGaseosa600,  distribuidorLocal,  2500,  24, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoAgua,        distribuidorLocal,   800,  24, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoCerveza,     distribuidorLocal,  3000,  24, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoPalitos,     distribuidorLocal,  3000,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoAlitas,      distribuidorLocal,  7000,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoEnsalada,    distribuidorLocal,  4000,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoTiramisu,    distribuidorLocal,  4500,   5, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoBrownie,     distribuidorLocal,  3000,  10, fechaVig));
distribuidorLocal.AgregarPrecio(new PrecioMayorista(insumoHelado,      distribuidorLocal,  2000,  10, fechaVig));

// ── 8. Convenio Rappi ─────────────────────────────────────
var convenioRappi = new ConvenioRappi(1, franquiciaCentro, 0.25, DateTime.Now);
franquiciaCentro.EstablecerConvenioRappi(convenioRappi);

// ── Franquicia Norte ──────────────────────────────────────
var franquiciaNorte = franquiciaService.CrearFranquicia(
    empresa, "Pizzeria Norte", "Calle 80 #45-10", "Bolívar", "Cartagena", "Norte", "3008765432");
var gerenteNorte = new Gerente(5, "Ana Martínez", "50505050", "3005555555", 4000000, franquiciaNorte);
franquiciaService.AsignarEmpleado(franquiciaNorte, gerenteNorte);
var chefNorte   = new Chef(6, "Pedro Ruiz",    "60606060", "3006666666", 2500000, franquiciaNorte, "Pizzas tradicionales");
var meseroNorte = new Mesero(7, "Sofía Vargas", "70707070", "3007777777", 1800000, franquiciaNorte, "Tarde");
franquiciaService.AsignarEmpleado(franquiciaNorte, chefNorte);
franquiciaService.AsignarEmpleado(franquiciaNorte, meseroNorte);
franquiciaNorte.AgregarMesa(new Mesa(4, 1, 4, franquiciaNorte));
franquiciaNorte.AgregarMesa(new Mesa(5, 2, 6, franquiciaNorte));
// Stock inicial Norte
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoHarina,      30,  10, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoQueso,       12,   5, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoTomate,      20,   8, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoQuesoExtra,  30,  10, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoTocineta,    30,  10, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoChampinones, 30,  10, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoGaseosa350,  60,  20, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoGaseosa600,  36,  12, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoAgua,        48,  20, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoCerveza,     24,  12, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoPalitos,     20,   5, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoAlitas,      12,   3, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoEnsalada,    12,   3, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoTiramisu,    10,   3, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoBrownie,     12,   5, franquiciaNorte));
franquiciaNorte.AgregarStockInsumo(new StockInsumo(insumoHelado,      15,   5, franquiciaNorte));

// ── 9. Observer: notificador de stock bajo ────────────────
inventario.SuscribirObservador(new NotificadorStockBajo());

// ── 10. Cocina ────────────────────────────────────────────
var cocina = new Cocina(franquiciaCentro);

// ── 11. Menú principal ────────────────────────────────────
bool salir = false;
while (!salir)
{
    Console.WriteLine("\n╔═══════════════════════════════════════╗");
    Console.WriteLine("║           MENÚ PRINCIPAL             ║");
    Console.WriteLine("╚═══════════════════════════════════════╝");
    Console.WriteLine("1. Consola Administrador");
    Console.WriteLine("2. Consola Franquicia");
    Console.WriteLine("0. Salir");
    Console.Write("> ");

    switch (Console.ReadLine())
    {
        case "1":
            new ConsolaAdministrador(empresa, franquiciaService, inventario, pedidoService, facturaService).MostrarMenuAdmin();
            break;
        case "2":
        {
            var franquicia = SeleccionarFranquicia(empresa);
            if (franquicia != null)
            {
                var cocinaFranquicia = new Cocina(franquicia);
                new ConsolaFranquicia(empresa, franquicia, pedidoService,
                                       facturaService, fidelizacion, inventario, cocinaFranquicia, distribuidorLocal)
                    .MostrarMenuFranquicia();
            }
            break;
        }
        case "0": salir = true; break;
        default: Console.WriteLine("Opción inválida"); break;
    }
}

Console.WriteLine("\nHasta luego!");

Franquicia? SeleccionarFranquicia(Empresa empresa)
{
    var franquicias = empresa.GetFranquicias();
    if (franquicias.Count == 0)
    {
        Console.WriteLine("No hay franquicias registradas.");
        return null;
    }

    Console.WriteLine("\n=== Seleccione franquicia ===");
    foreach (var f in franquicias)
        Console.WriteLine($"  {f.Id}. {f.Nombre} | {f.Departamento} / {f.Ciudad} ({f.ZonaCiudad})");

    Console.Write("ID de franquicia: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
        return null;
    }

    var franquicia = franquicias.FirstOrDefault(f => f.Id == id);
    if (franquicia == null)
        Console.WriteLine("Franquicia no encontrada.");
    return franquicia;
}
