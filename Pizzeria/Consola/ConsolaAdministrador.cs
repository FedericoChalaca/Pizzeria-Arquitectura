namespace Pizzeria.Consola;

using System.Linq;
using Pizzeria.Domain.Organizacion;
using Pizzeria.Domain.Inventario;
using Pizzeria.Servicios;

public class ConsolaAdministrador
{
    private readonly Empresa _empresa;
    private readonly FranquiciaService _franquiciaService;
    private readonly InventarioService _inventarioService;
    private readonly PedidoService _pedidoService;
    private readonly FacturaService _facturaService;

    public ConsolaAdministrador(Empresa empresa, FranquiciaService franquiciaService,
                                InventarioService inventarioService, PedidoService pedidoService,
                                FacturaService facturaService)
    {
        _empresa = empresa ?? throw new ArgumentNullException(nameof(empresa));
        _franquiciaService = franquiciaService;
        _inventarioService = inventarioService;
        _pedidoService = pedidoService ?? throw new ArgumentNullException(nameof(pedidoService));
        _facturaService = facturaService ?? throw new ArgumentNullException(nameof(facturaService));
    }

    public void MostrarMenuAdmin()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n╔═══════════════════════════════════╗");
            Console.WriteLine($"║      MENÚ ADMINISTRADOR           ║");
            Console.WriteLine($"║  Empresa: {_empresa.Nombre,-24}║");
            Console.WriteLine("╚═══════════════════════════════════╝");
            Console.WriteLine("1. Ver reporte de franquicia");
            Console.WriteLine("2. Ver reporte consolidado empresa");
            Console.WriteLine("3. Ver alertas de stock bajo");
            Console.WriteLine("4. Ver franquicias de la empresa");
            Console.WriteLine("5. Crear nueva franquicia");
            Console.WriteLine("6. Reporte DIAN (facturas electrónicas)");
            Console.WriteLine("0. Volver");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1": VerReporteFranquicia(); break;
                case "2": VerReporteConsolidado(); break;
                case "3": VerAlertasStock(); break;
                case "4": VerFranquicias(); break;
                case "5": CrearFranquicia(); break;
                case "6": VerReporteDIAN(); break;
                case "0": salir = true; break;
                default: Console.WriteLine("Opción inválida"); break;
            }
        }
    }

    private void VerReporteFranquicia()
    {
        var franquicia = SeleccionarFranquicia();
        if (franquicia == null) return;

        var reporte = _franquiciaService.GetReporte(
            franquicia,
            DateTime.Now.ToString("yyyy-MM"),
            _pedidoService.GetPedidos());
        Console.WriteLine(reporte.GenerarResumen());
    }

    private void VerReporteConsolidado()
    {
        var consolidado = _franquiciaService.GetReporteConsolidado(
            _empresa,
            DateTime.Now.ToString("yyyy-MM"),
            _pedidoService.GetPedidos());
        Console.WriteLine(consolidado.GenerarResumen());
    }

    private void VerAlertasStock()
    {
        var franquicia = SeleccionarFranquicia();
        if (franquicia == null) return;

        var alertas = _inventarioService.GenerarAlertasStock(franquicia);
        if (alertas.Count == 0)
        {
            Console.WriteLine("\n✓ No hay alertas de stock bajo");
            return;
        }
        Console.WriteLine($"\n⚠ {alertas.Count} insumo(s) con stock bajo:");
        foreach (var s in alertas)
            Console.WriteLine($"  - {s.Insumo.Nombre}: {s.CantidadActual} {s.Insumo.UnidadMedida} (mínimo: {s.CantidadMinima})");
    }

    private void VerFranquicias()
    {
        Console.WriteLine("\n=== Franquicias de la empresa ===");
        foreach (var f in _empresa.GetFranquicias())
            Console.WriteLine($"  - {f.Nombre} | {f.Departamento} / {f.Ciudad} ({f.ZonaCiudad}) | Empleados: {f.GetEmpleados().Count} | Mesas: {f.GetMesas().Count}");
    }

    private void VerReporteDIAN()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════╗");
        Console.WriteLine("║      REPORTE DIAN - FACTURACIÓN ELECTRÓNICA ║");
        Console.WriteLine("╚════════════════════════════════════════════╝");

        var resolucion = _empresa.GetResolucionVigente();
        if (resolucion == null)
        {
            Console.WriteLine("  No hay resolución DIAN registrada para esta empresa.");
            return;
        }

        Console.WriteLine($"\n  Resolución N°  : {resolucion.Numero}");
        Console.WriteLine($"  Prefijo        : {resolucion.Prefijo}");
        Console.WriteLine($"  Rango          : {resolucion.RangoInicio} - {resolucion.RangoFin}");
        Console.WriteLine($"  Vigencia       : {resolucion.FechaVigencia:yyyy-MM-dd}");
        Console.WriteLine($"  Estado         : {(resolucion.EstaVigente() ? "VIGENTE" : "VENCIDA / AGOTADA")}");
        Console.WriteLine($"  Consecutivo actual: {resolucion.ConsecutivoActual}");
        Console.WriteLine($"  Facturas emitidas : {resolucion.ConsecutivoActual - resolucion.RangoInicio + 1}");
        Console.WriteLine($"  Disponibles    : {resolucion.RangoFin - resolucion.ConsecutivoActual}");

        var facturas = _facturaService.GetFacturas();
        if (facturas.Count == 0)
        {
            Console.WriteLine("\n  No hay facturas electrónicas emitidas.");
            return;
        }

        double totalVentasBruto = facturas.Sum(f => f.TotalCliente);
        double totalIva         = facturas.Sum(f => f.Iva);
        double totalNetoPizzeria = facturas.Sum(f => f.TotalNetoPizzeria);

        Console.WriteLine($"\n  {"N° Factura",-12} {"Fecha",-18} {"Cliente",-22} {"Total Bruto",12} {"IVA",10} {"Neto Pizzería",14} CUFE");
        Console.WriteLine(new string('─', 120));
        foreach (var f in facturas)
            Console.WriteLine($"  {f.Prefijo + f.NumeroFactura,-12} {f.Fecha:yyyy-MM-dd HH:mm,-18} {f.NombreCliente,-22} ${f.TotalCliente,11:N0} ${f.Iva,9:N0} ${f.TotalNetoPizzeria,13:N0} {f.Cufe}");

        Console.WriteLine(new string('─', 120));
        Console.WriteLine($"\n  Total facturas  : {facturas.Count}");
        Console.WriteLine($"  Total bruto     : ${totalVentasBruto:N0}");
        Console.WriteLine($"  Total IVA (19%) : ${totalIva:N0}");
        Console.WriteLine($"  Total neto      : ${totalNetoPizzeria:N0}");
    }

    private Franquicia? SeleccionarFranquicia()
    {
        var franquicias = _empresa.GetFranquicias();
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

    private void CrearFranquicia()
    {
        var empresa = _empresa;
        Console.WriteLine("\n=== CREAR NUEVA FRANQUICIA ===");
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(nombre)) { Console.WriteLine("Nombre obligatorio."); return; }

        Console.Write("Dirección: ");
        var direccion = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(direccion)) { Console.WriteLine("Dirección obligatoria."); return; }

        Console.Write("Departamento: ");
        var departamento = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(departamento)) { Console.WriteLine("Departamento obligatorio."); return; }

        Console.Write("Ciudad: ");
        var ciudad = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(ciudad)) { Console.WriteLine("Ciudad obligatoria."); return; }

        Console.Write("Zona de la ciudad: ");
        var zona = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(zona)) { Console.WriteLine("Zona obligatoria."); return; }

        Console.Write("Teléfono: ");
        var telefono = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(telefono)) { Console.WriteLine("Teléfono obligatorio."); return; }

        try
        {
            var franquicia = _franquiciaService.CrearFranquicia(empresa, nombre, direccion, departamento, ciudad, zona, telefono);
            Console.WriteLine($"✓ Franquicia {franquicia.Nombre} creada en {franquicia.Departamento}, {franquicia.Ciudad} ({franquicia.ZonaCiudad}).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al crear franquicia: {ex.Message}");
        }
    }
}
