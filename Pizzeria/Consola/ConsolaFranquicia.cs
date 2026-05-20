namespace Pizzeria.Consola;

using Pizzeria.Domain.Organizacion;
using Pizzeria.Domain.Inventario;
using Pizzeria.Domain.Clientes;
using Pizzeria.Domain.Productos;
using Pizzeria.Domain.Productos.Decorators;
using Pizzeria.Domain.Pagos;
using Pizzeria.Domain.Productos.Builders;
using Pizzeria.Domain.ValueObjects;
using Pizzeria.Domain.Pedidos;
using Pizzeria.Domain.Facturacion;
using Pizzeria.Servicios;
using Pizzeria.Patrones.Command;
using Pizzeria.Patrones.States;

public class ConsolaFranquicia
{
    private readonly Empresa _empresa;
    private readonly Franquicia _franquicia;
    private readonly PedidoService _pedidoService;
    private readonly FacturaService _facturaService;
    private readonly FidelizacionService _fidelizacionService;
    private readonly InventarioService _inventarioService;
    private readonly Cocina _cocina;
    private readonly Distribuidor _distribuidor;

    private readonly List<Cliente> _clientes = new();

    public ConsolaFranquicia(Empresa empresa, Franquicia franquicia, PedidoService pedidoService,
                              FacturaService facturaService, FidelizacionService fidelizacionService,
                              InventarioService inventarioService, Cocina cocina, Distribuidor distribuidor)
    {
        _empresa = empresa;
        _franquicia = franquicia;
        _pedidoService = pedidoService;
        _facturaService = facturaService;
        _fidelizacionService = fidelizacionService;
        _inventarioService = inventarioService;
        _cocina = cocina;
        _distribuidor = distribuidor ?? throw new ArgumentNullException(nameof(distribuidor));
    }

    public void MostrarMenuFranquicia()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n╔═══════════════════════════════════╗");
            Console.WriteLine($"║  FRANQUICIA: {_franquicia.Nombre,-21}║");
            Console.WriteLine($"║  {_franquicia.Departamento} / {_franquicia.Ciudad} ({_franquicia.ZonaCiudad}), {_franquicia.Telefono,-5} ║");
            Console.WriteLine("╚═══════════════════════════════════╝");
            Console.WriteLine("1. Crear pedido");
            Console.WriteLine("2. Crear mesa");
            Console.WriteLine("3. Añadir empleado");
            Console.WriteLine("4. Agregar a mesa abierta");
            Console.WriteLine("5. Cerrar mesa y pagar");
            Console.WriteLine("6. Cobrar pedidos a domicilio");
            Console.WriteLine("7. Ver mesas");
            Console.WriteLine("8. Ver pedidos");
            Console.WriteLine("9. Ver cocina");
            Console.WriteLine("10. Ver empleados");
            Console.WriteLine("11. Ver inventario");
            Console.WriteLine("12. Pedir insumos");
            Console.WriteLine("0. Volver");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1": CrearPedido(); break;
                case "2": CrearMesa(); break;
                case "3": AgregarEmpleado(); break;
                case "4": AgregarAMesaAbierta(); break;
                case "5": CerrarMesa(); break;
                case "6": CobrarDomicilios(); break;
                case "7": VerMesas(); break;
                case "8": VerPedidos(); break;
                case "9": VerCocina(); break;
                case "10": VerEmpleados(); break;
                case "11": VerInventario(); break;
                case "12": PedirInsumos(); break;
                case "0": salir = true; break;
                default: Console.WriteLine("Opción inválida"); break;
            }
        }
    }

    private void CrearPedido()
    {
        var cliente = SeleccionarORegistrarCliente();
        if (cliente == null) return;

        Console.WriteLine("\nTipo de pedido:");
        Console.WriteLine("  1) Local (mesa)");
        Console.WriteLine("  2) Domicilio propio");
        Console.WriteLine("  3) Rappi");
        Console.Write("> ");
        var tipo = Console.ReadLine() switch
        {
            "2" => "domicilio",
            "3" => "rappi",
            _   => "local"
        };

        IMedioPago pago = tipo == "rappi" ? SeleccionarMedioPagoConRappi() : SeleccionarMedioPago();
        IPedido pedido;

        try
        {
            pedido = _pedidoService.CrearPedido(cliente, _franquicia, tipo, pago);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ No se pudo crear el pedido: {ex.Message}");
            return;
        }

        if (tipo == "local")
        {
            var mesa = SeleccionarMesa();
            if (mesa == null) return;

            if (pedido is Local localPedido)
            {
                localPedido.AsignarMesa(mesa);
                mesa.Ocupar();
            }
            Console.WriteLine($"\n✓ Pedido local creado con número #{pedido.Id} para Mesa {mesa.Numero}.");
        }
        else if (tipo == "domicilio")
        {
            if (pedido is DomicilioPropio domicilioPropio)
            {
                Console.Write("Dirección de entrega: ");
                var direccion = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(direccion))
                    domicilioPropio.EstablecerDireccion(direccion);
            }
            Console.WriteLine($"\n✓ Pedido a domicilio propio creado con número #{pedido.Id}.");
        }
        else if (tipo == "rappi")
        {
            if (pedido is DomicilioRappi domicilioRappi)
            {
                Console.Write("Dirección de entrega: ");
                var direccion = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(direccion))
                    domicilioRappi.EstablecerDireccion(direccion);
            }
            Console.WriteLine($"\n✓ Pedido Rappi creado con número #{pedido.Id}.");
        }

        LoopAgregarProductos(pedido);

        if (!pedido.GetItems().Any())
        {
            Console.WriteLine("\n✗ El pedido no tiene productos. Puedes agregar productos luego.");
            return;
        }

        Console.WriteLine($"\n✓ Pedido #{pedido.Id} actualizado. Total actual: ${pedido.CalcularTotalCliente():N0}");
    }

    private void CrearMesa()
    {
        Console.WriteLine("\n=== CREAR MESA ===");
        Console.Write("Número de mesa: ");
        if (!int.TryParse(Console.ReadLine(), out int numero) || numero <= 0)
        {
            Console.WriteLine("  Número inválido.");
            return;
        }

        if (_franquicia.GetMesas().Any(m => m.Numero == numero))
        {
            Console.WriteLine("  Ya existe una mesa con ese número.");
            return;
        }

        Console.Write("Capacidad: ");
        if (!int.TryParse(Console.ReadLine(), out int capacidad) || capacidad <= 0)
        {
            Console.WriteLine("  Capacidad inválida.");
            return;
        }

        int id = ObtenerSiguienteMesaId();
        var mesa = new Mesa(id, numero, capacidad, _franquicia);
        _franquicia.AgregarMesa(mesa);
        Console.WriteLine($"\n✓ Mesa {mesa.Numero} creada con capacidad {mesa.Capacidad}.");
    }

    private void AgregarEmpleado()
    {
        Console.WriteLine("\n=== AGREGAR EMPLEADO ===");
        Console.WriteLine("1. Gerente");
        Console.WriteLine("2. Chef");
        Console.WriteLine("3. Mesero");
        Console.WriteLine("4. Repartidor");
        Console.Write("Rol: ");
        var opcion = Console.ReadLine();

        Console.Write("Nombre: ");
        var nombre = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(nombre)) { Console.WriteLine("  Nombre obligatorio."); return; }

        Console.Write("Cédula: ");
        var cedula = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(cedula)) { Console.WriteLine("  Cédula obligatoria."); return; }

        Console.Write("Teléfono: ");
        var telefono = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(telefono)) { Console.WriteLine("  Teléfono obligatorio."); return; }

        Console.Write("Salario: ");
        if (!double.TryParse(Console.ReadLine(), out double salario) || salario <= 0)
        {
            Console.WriteLine("  Salario inválido.");
            return;
        }

        int id = ObtenerSiguienteEmpleadoId();
        Empleado empleado;

        switch (opcion)
        {
            case "1":
                empleado = new Gerente(id, nombre, cedula, telefono, salario, _franquicia);
                break;
            case "2":
                Console.Write("Especialidad: ");
                var especialidad = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(especialidad)) { Console.WriteLine("  Especialidad obligatoria."); return; }
                empleado = new Chef(id, nombre, cedula, telefono, salario, _franquicia, especialidad);
                break;
            case "3":
                Console.Write("Turno: ");
                var turno = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(turno)) { Console.WriteLine("  Turno obligatorio."); return; }
                empleado = new Mesero(id, nombre, cedula, telefono, salario, _franquicia, turno);
                break;
            case "4":
                Console.Write("Vehículo: ");
                var vehiculo = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(vehiculo)) { Console.WriteLine("  Vehículo obligatorio."); return; }
                empleado = new Repartidor(id, nombre, cedula, telefono, salario, _franquicia, vehiculo);
                break;
            default:
                Console.WriteLine("  Rol inválido.");
                return;
        }

        _franquicia.AgregarEmpleado(empleado);
        Console.WriteLine($"\n✓ {empleado.GetRol()} {empleado.Nombre} agregado a la franquicia.");
    }

    private int ObtenerSiguienteMesaId()
    {
        return _franquicia.GetMesas().Any() ? _franquicia.GetMesas().Max(m => m.Id) + 1 : 1;
    }

    private int ObtenerSiguienteEmpleadoId()
    {
        return _franquicia.GetEmpleados().Any() ? _franquicia.GetEmpleados().Max(e => e.Id) + 1 : 1;
    }

    // ── 2. Agregar a mesa abierta ─────────────────────────────

    private void AgregarAMesaAbierta()
    {
        var locales = _pedidoService.ObtenerPedidosActivos(_franquicia)
            .OfType<Local>()
            .Where(p => p.Mesa != null)
            .ToList();

        if (locales.Count == 0)
        {
            Console.WriteLine("\n  No hay mesas abiertas en esta franquicia.");
            return;
        }

        Console.WriteLine("\n=== MESAS ABIERTAS ===");
        foreach (var pedido in locales)
            Console.WriteLine($"  Pedido #{pedido.Id} — Mesa {pedido.Mesa.Numero} — Cliente {pedido.Cliente.Nombre} — ${pedido.CalcularTotalCliente():N0}");

        Console.Write("\n¿Pedido #? ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("  Pedido inválido.");
            return;
        }

        var orden = locales.FirstOrDefault(p => p.Id == id);
        if (orden == null)
        {
            Console.WriteLine("  Pedido no encontrado.");
            return;
        }

        LoopAgregarProductos(orden);
        Console.WriteLine($"\n  Subtotal mesa {orden.Mesa.Numero}: ${orden.CalcularTotalCliente():N0}");
    }

    // ── 3. Cerrar mesa y pagar ────────────────────────────────

    private void CerrarMesa()
    {
        var locales = _pedidoService.ObtenerPedidosActivos(_franquicia)
            .OfType<Local>()
            .Where(p => p.Mesa != null)
            .ToList();

        if (locales.Count == 0)
        {
            Console.WriteLine("\n  No hay mesas abiertas para cobrar.");
            return;
        }

        Console.WriteLine("\n=== CERRAR MESA ===");
        foreach (var pedido in locales)
            Console.WriteLine($"  Pedido #{pedido.Id} — Mesa {pedido.Mesa.Numero} — {pedido.Cliente.Nombre} — ${pedido.CalcularTotalCliente():N0}");

        Console.Write("\n¿Pedido # a cerrar? ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("  Pedido inválido.");
            return;
        }

        var pedidoSeleccionado = locales.FirstOrDefault(p => p.Id == id);
        if (pedidoSeleccionado == null)
        {
            Console.WriteLine("  Pedido no encontrado.");
            return;
        }

        var cliente = pedidoSeleccionado.Cliente;
        var mesa = pedidoSeleccionado.Mesa;

        if (!pedidoSeleccionado.GetItems().Any())
        {
            Console.WriteLine("\n  Mesa sin productos. Liberando sin cargo.");
            mesa.Liberar();
            return;
        }

        Console.WriteLine("\n─── Productos ────────────────────────────");
        foreach (var item in pedidoSeleccionado.GetItems())
            Console.WriteLine($"  {item.Cantidad}x {item.Producto.Nombre,-30} ${item.Subtotal:N0}");

        double subtotal = pedidoSeleccionado.CalcularTotalCliente();
        Console.WriteLine($"  {"Subtotal",-34} ${subtotal:N0}");

        double totalConDescuento = _fidelizacionService.AplicarDescuentoCumpleanos(cliente, subtotal);
        double descuentoCumple = subtotal - totalConDescuento;
        if (descuentoCumple > 0)
            Console.WriteLine($"  {"Descuento cumpleaños (10%)",-34} -${descuentoCumple:N0}");

        double totalFinal = totalConDescuento;
        double descuentoPuntos = 0;
        if (cliente.PuntosAcumulados > 0)
        {
            Console.Write($"\n¿Canjear puntos? Tienes {cliente.PuntosAcumulados} pts = ${cliente.PuntosAcumulados * 100:N0} de descuento [s/n]: ");
            if (Console.ReadLine()?.Trim().ToLower() == "s")
            {
                Console.Write("¿Cuántos puntos? ");
                if (int.TryParse(Console.ReadLine(), out int pts) && pts > 0)
                {
                    double antesDeCanjes = totalFinal;
                    totalFinal = _fidelizacionService.CanjearPuntos(cliente, pts, totalFinal);
                    descuentoPuntos = antesDeCanjes - totalFinal;
                }
            }
        }

        Console.WriteLine($"\n  {"TOTAL A PAGAR",-34} ${totalFinal:N0}");
        var pago = SeleccionarMedioPago();
        pago.ProcesarPago(totalFinal);
        _fidelizacionService.AcumularPuntos(cliente, totalFinal);
        _pedidoService.ConfirmarPedido(pedidoSeleccionado.Id);

        var resolucion = _empresa.GetResolucionVigente();
        if (resolucion != null)
        {
            try
            {
                var factura = _facturaService.GenerarFactura(
                    pedidoSeleccionado, resolucion, _empresa.Nit.Valor, cliente, "000000000", totalFinal);
                ImprimirFactura(factura, descuentoCumple, descuentoPuntos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Factura] No se pudo generar: {ex.Message}");
            }
        }

        mesa.Liberar();
        Console.WriteLine($"\n✓ Mesa {mesa.Numero} liberada.");
    }

    // ── 3. Cobrar pedidos a domicilio ─────────────────────────

    private void CobrarDomicilios()
    {
        var domicilios = _pedidoService.ObtenerPedidosActivos(_franquicia)
            .OfType<Pedido>()
            .Where(p => p is DomicilioPropio || p is DomicilioRappi)
            .ToList();

        if (domicilios.Count == 0)
        {
            Console.WriteLine("\n  No hay pedidos a domicilio activos para cobrar.");
            return;
        }

        Console.WriteLine("\n=== PEDIDOS A DOMICILIO PENDIENTES ===");
        foreach (var pedido in domicilios)
            Console.WriteLine($"  Pedido #{pedido.Id} — {pedido.Cliente.Nombre} — {pedido.GetType().Name} — ${pedido.CalcularTotalCliente():N0}");

        Console.Write("\n¿Pedido # a cobrar? ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("  Pedido inválido.");
            return;
        }

        var pedidoSeleccionado = domicilios.FirstOrDefault(p => p.Id == id);
        if (pedidoSeleccionado == null)
        {
            Console.WriteLine("  Pedido no encontrado.");
            return;
        }

        Console.WriteLine("\n─── Productos ────────────────────────────");
        foreach (var item in pedidoSeleccionado.GetItems())
            Console.WriteLine($"  {item.Cantidad}x {item.Producto.Nombre,-30} ${item.Subtotal:N0}");

        double subtotal = pedidoSeleccionado.CalcularTotalCliente();
        Console.WriteLine($"  {"Subtotal",-34} ${subtotal:N0}");

        double totalConDescuento = _fidelizacionService.AplicarDescuentoCumpleanos(pedidoSeleccionado.Cliente, subtotal);
        double descuentoCumple = subtotal - totalConDescuento;
        if (descuentoCumple > 0)
            Console.WriteLine($"  {"Descuento cumpleaños (10%)",-34} -${descuentoCumple:N0}");

        double totalFinal = totalConDescuento;
        double descuentoPuntos = 0;
        if (pedidoSeleccionado.Cliente.PuntosAcumulados > 0)
        {
            Console.Write($"\n¿Canjear puntos? Tienes {pedidoSeleccionado.Cliente.PuntosAcumulados} pts = ${pedidoSeleccionado.Cliente.PuntosAcumulados * 100:N0} de descuento [s/n]: ");
            if (Console.ReadLine()?.Trim().ToLower() == "s")
            {
                Console.Write("¿Cuántos puntos? ");
                if (int.TryParse(Console.ReadLine(), out int pts) && pts > 0)
                {
                    double antesDeCanjes = totalFinal;
                    totalFinal = _fidelizacionService.CanjearPuntos(pedidoSeleccionado.Cliente, pts, totalFinal);
                    descuentoPuntos = antesDeCanjes - totalFinal;
                }
            }
        }

        Console.WriteLine($"\n  {"TOTAL A PAGAR",-34} ${totalFinal:N0}");
        var pago = pedidoSeleccionado is DomicilioRappi
            ? SeleccionarMedioPagoConRappi()
            : SeleccionarMedioPago();
        pago.ProcesarPago(totalFinal);
        _fidelizacionService.AcumularPuntos(pedidoSeleccionado.Cliente, totalFinal);
        _pedidoService.ConfirmarPedido(pedidoSeleccionado.Id);

        var resolucion = _empresa.GetResolucionVigente();
        if (resolucion != null)
        {
            try
            {
                var factura = _facturaService.GenerarFactura(
                    pedidoSeleccionado, resolucion, _empresa.Nit.Valor, pedidoSeleccionado.Cliente, "000000000", totalFinal);
                ImprimirFactura(factura, descuentoCumple, descuentoPuntos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Factura] No se pudo generar: {ex.Message}");
            }
        }

        Console.WriteLine($"\n✓ Pedido #{pedidoSeleccionado.Id} cobrado.");
    }

    private void ImprimirFactura(Factura factura, double descuentoCumple, double descuentoPuntos)
    {
        Console.WriteLine("\n╔══════════════════════════════════════════╗");
        Console.WriteLine("║       FACTURA ELECTRÓNICA DIAN           ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.WriteLine($"  Número  : {factura.Prefijo}{factura.NumeroFactura}");
        Console.WriteLine($"  CUFE    : {factura.Cufe}");
        Console.WriteLine($"  Fecha   : {factura.Fecha:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"  NIT     : {factura.NitEmpresa}");
        Console.WriteLine($"  Cliente : {factura.NombreCliente}");
        Console.WriteLine("──────────────────────────────────────────");
        foreach (var item in factura.Pedido.GetItems())
            Console.WriteLine($"  {item.Cantidad}x {item.Producto.Nombre,-32} ${item.Subtotal:N0}");
        Console.WriteLine("──────────────────────────────────────────");
        // Subtotal bruto = suma de ítems antes de descuentos
        double subtotalBruto = factura.Pedido.CalcularTotalCliente();
        Console.WriteLine($"  {"Subtotal",-36} ${subtotalBruto:N0}");
        if (descuentoCumple > 0)
            Console.WriteLine($"  {"Desc. cumpleaños (10%)",-36} -${descuentoCumple:N0}");
        if (descuentoPuntos > 0)
            Console.WriteLine($"  {"Desc. puntos canjeados",-36} -${descuentoPuntos:N0}");
        Console.WriteLine($"  {"TOTAL COBRADO",-36} ${factura.TotalCliente:N0}");
        Console.WriteLine("──────────────────────────────────────────");
        Console.WriteLine("  Desglose DIAN (precios con IVA incluido):");
        Console.WriteLine($"  {"  Base gravable",-36} ${factura.TotalNetoPizzeria:N0}");
        Console.WriteLine($"  {"  IVA incluido (19%)",-36} ${factura.Iva:N0}");
        Console.WriteLine("══════════════════════════════════════════");
    }

    // ── Helpers ───────────────────────────────────────────────

    private Cliente? SeleccionarORegistrarCliente()
    {
        Console.WriteLine("\nCliente:");
        Console.WriteLine("  1) Nuevo cliente");
        if (_clientes.Count > 0)
            Console.WriteLine("  2) Buscar cliente registrado");
        Console.Write("> ");

        if (Console.ReadLine() == "2" && _clientes.Count > 0)
        {
            Console.Write("Nombre o teléfono: ");
            var busqueda = Console.ReadLine()?.ToLower() ?? "";
            var encontrado = _clientes.FirstOrDefault(c =>
                c.Nombre.ToLower().Contains(busqueda) ||
                c.Telefono.Valor.Contains(busqueda));

            if (encontrado != null)
            {
                Console.WriteLine($"  ✓ {encontrado.Nombre} — {encontrado.PuntosAcumulados} puntos");
                return encontrado;
            }
            Console.WriteLine("  No encontrado. Registrando nuevo cliente.");
        }

        return RegistrarCliente();
    }

    private Cliente? RegistrarCliente()
    {
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(nombre)) { Console.WriteLine("✗ Nombre obligatorio."); return null; }

        Console.Write("Teléfono: ");
        Telefono telefonoVO;
        try { telefonoVO = new Telefono(Console.ReadLine() ?? ""); }
        catch (ArgumentException ex) { Console.WriteLine($"✗ Teléfono inválido: {ex.Message}"); return null; }

        Console.Write("Email (Enter para omitir): ");
        var email = Console.ReadLine() ?? "";

        Console.Write("Fecha de nacimiento dd/MM/yyyy (Enter para omitir): ");
        var fechaStr = Console.ReadLine() ?? "";
        DateTime fechaNac = new DateTime(1990, 1, 1);
        if (!string.IsNullOrWhiteSpace(fechaStr) &&
            !DateTime.TryParseExact(fechaStr, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out fechaNac))
        {
            Console.WriteLine("  Fecha inválida, se omitirá descuento cumpleaños.");
            fechaNac = new DateTime(1990, 1, 1);
        }

        var cliente = new Cliente(new Random().Next(1000, 9999), nombre, telefonoVO, email, fechaNac);
        _clientes.Add(cliente);
        Console.WriteLine($"  ✓ Cliente {cliente.Nombre} registrado.");
        return cliente;
    }

    private Mesa? SeleccionarMesa()
    {
        var disponibles = _franquicia.GetMesasDisponibles();
        if (disponibles.Count == 0) { Console.WriteLine("\n✗ No hay mesas disponibles."); return null; }

        Console.WriteLine("\nMesas disponibles:");
        foreach (var m in disponibles)
            Console.WriteLine($"  Mesa {m.Numero} — capacidad {m.Capacidad}");
        Console.Write("¿Número de mesa? ");

        if (!int.TryParse(Console.ReadLine(), out int num))
        { Console.WriteLine("Número inválido."); return null; }

        var mesa = disponibles.FirstOrDefault(m => m.Numero == num);
        if (mesa == null) { Console.WriteLine("Mesa no disponible."); return null; }
        return mesa;
    }

    private IMedioPago SeleccionarMedioPago()
    {
        Console.WriteLine("\nMedio de pago:");
        Console.WriteLine("  1) Efectivo");
        Console.WriteLine("  2) Tarjeta");
        Console.WriteLine("  3) Transferencia");
        Console.Write("> ");
        return Console.ReadLine() switch
        {
            "2" => new Tarjeta(),
            "3" => new Transferencia(),
            _   => new Efectivo()
        };
    }

    private IMedioPago SeleccionarMedioPagoConRappi()
    {
        Console.WriteLine("\nMedio de pago:");
        Console.WriteLine("  1) RappiPago");
        Console.WriteLine("  2) Efectivo");
        Console.WriteLine("  3) Tarjeta");
        Console.WriteLine("  4) Transferencia");
        Console.Write("> ");
        return Console.ReadLine() switch
        {
            "1" => new RappiPago(),
            "3" => new Tarjeta(),
            "4" => new Transferencia(),
            _   => new Efectivo()
        };
    }

    private void LoopAgregarProductos(IPedido pedido)
    {
        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine("\n¿Qué deseas agregar?");
            Console.WriteLine("  1) Pizza");
            Console.WriteLine("  2) Bebida");
            Console.WriteLine("  3) Entrada");
            Console.WriteLine("  4) Postre");
            Console.WriteLine("  0) Terminar");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1": AgregarPizza(pedido); break;
                case "2": AgregarBebida(pedido); break;
                case "3": AgregarEntrada(pedido); break;
                case "4": AgregarPostre(pedido); break;
                case "0": continuar = false; break;
                default: Console.WriteLine("Opción inválida"); break;
            }
        }
    }

    private Insumo? BuscarInsumoPorId(int id) =>
        _franquicia.GetStockInsumos().FirstOrDefault(s => s.Insumo.Id == id)?.Insumo;

    private bool VerificarYAdvertirStock(Insumo? insumo, string nombre)
    {
        if (insumo == null) return true;
        var stock = _franquicia.BuscarStock(insumo);
        if (stock == null || stock.CantidadActual < 1)
        {
            Console.WriteLine($"  ✗ Sin stock de {nombre}.");
            return false;
        }
        return true;
    }

    private List<Ingrediente> ObtenerIngredientesBasePizza()
    {
        var ingredientes = new List<Ingrediente>();
        var harina = BuscarInsumoPorId(1);
        var queso  = BuscarInsumoPorId(2);
        var tomate = BuscarInsumoPorId(3);
        if (harina != null) ingredientes.Add(new Ingrediente("Harina", 0, false, harina));
        if (queso  != null) ingredientes.Add(new Ingrediente("Queso", 0, false, queso));
        if (tomate != null) ingredientes.Add(new Ingrediente("Salsa de tomate", 0, false, tomate));
        return ingredientes;
    }

    private void AgregarPizza(IPedido pedido)
    {
        Console.WriteLine("\n  Tipo:");
        Console.WriteLine("    1) Normal");
        Console.WriteLine("    2) Estofada (+15%)");
        Console.Write("  > ");
        var tipoPizza = Console.ReadLine();

        Console.WriteLine("\n  Tamaño:");
        Console.WriteLine("    1) Personal  - $15.000");
        Console.WriteLine("    2) Mediana   - $25.000");
        Console.WriteLine("    3) Grande    - $35.000");
        Console.WriteLine("    4) Familiar  - $45.000");
        Console.Write("  > ");
        var tamano = Console.ReadLine() switch
        {
            "1" => "personal", "2" => "mediana", "3" => "grande", "4" => "familiar", _ => "mediana"
        };

        var chef = _franquicia.GetEmpleadosPorRol<Chef>().FirstOrDefault();
        if (chef == null) { Console.WriteLine("  ✗ No hay chef disponible"); return; }

        IPizzaBuilder builder = tipoPizza == "2" ? new PizzaEstofadaBuilder() : new PizzaNormalBuilder();
        var basePizza = new DirectorPizza(builder, chef).ConstruirEstandar(tamano);
        basePizza.SetIngredientes(ObtenerIngredientesBasePizza());
        Pizza pizza = basePizza;

        Console.WriteLine("\n  ¿Extra?");
        Console.WriteLine("    1) Queso Extra  (+$3.000)");
        Console.WriteLine("    2) Tocineta     (+$4.500)");
        Console.WriteLine("    3) Champiñones  (+$3.500)");
        Console.WriteLine("    0) Sin extras");
        Console.Write("  > ");
        switch (Console.ReadLine())
        {
            case "1": pizza = new QuesoExtra(pizza, insumo: BuscarInsumoPorId(4)); break;
            case "2": pizza = new Tocineta(pizza, insumo: BuscarInsumoPorId(5)); break;
            case "3": pizza = new Champinones(pizza, insumo: BuscarInsumoPorId(6)); break;
        }

        pizza.CambiarEstado(new PizzaRecibida());
        if (!_cocina.VerificarInsumos(pizza))
        {
            Console.WriteLine("  ✗ No hay insumos suficientes para preparar esta pizza.");
            return;
        }

        _cocina.PrepararPizza(pizza);
        _inventarioService.DescontarIngredientesPizza(pizza, _franquicia);
        pedido.AgregarItem(pizza, 1);
        Console.WriteLine($"  ✓ {pizza.Nombre} ({tamano}) — ${pizza.CalcularPrecio():N0}");
    }

    private void AgregarBebida(IPedido pedido)
    {
        Console.WriteLine("\n  Bebidas:");
        Console.WriteLine("    1) Gaseosa 350ml  - $4.000");
        Console.WriteLine("    2) Gaseosa 600ml  - $6.000");
        Console.WriteLine("    3) Agua           - $3.000");
        Console.WriteLine("    4) Cerveza        - $7.000");
        Console.Write("  > ");
        var opcion = Console.ReadLine();
        var (id, nombre, precio, vol, alcohol) = opcion switch
        {
            "2" => (8,  "Gaseosa 600ml", 6000.0, 600.0, false),
            "3" => (9,  "Agua",          3000.0, 500.0, false),
            "4" => (10, "Cerveza",       7000.0, 330.0, true),
            _   => (7,  "Gaseosa 350ml", 4000.0, 350.0, false)
        };
        var insumo = BuscarInsumoPorId(id);
        if (!VerificarYAdvertirStock(insumo, nombre)) return;
        var b = new Bebida(id, nombre, precio, vol, alcohol, insumo);
        pedido.AgregarItem(b, 1);
        if (insumo != null) _inventarioService.DescontarUnidad(insumo, _franquicia);
        Console.WriteLine($"  ✓ {b.Nombre} — ${b.CalcularPrecio():N0}");
    }

    private void AgregarEntrada(IPedido pedido)
    {
        Console.WriteLine("\n  Entradas:");
        Console.WriteLine("    1) Palitos de ajo  - $8.000");
        Console.WriteLine("    2) Alitas BBQ      - $18.000");
        Console.WriteLine("    3) Ensalada César  - $12.000");
        Console.Write("  > ");
        var opcion = Console.ReadLine();
        var (id, nombre, precio) = opcion switch
        {
            "2" => (12, "Alitas BBQ",     18000.0),
            "3" => (13, "Ensalada César", 12000.0),
            _   => (11, "Palitos de ajo",  8000.0)
        };
        var insumo = BuscarInsumoPorId(id);
        if (!VerificarYAdvertirStock(insumo, nombre)) return;
        var e = new Entrada(id, nombre, precio, insumo: insumo);
        pedido.AgregarItem(e, 1);
        if (insumo != null) _inventarioService.DescontarUnidad(insumo, _franquicia);
        Console.WriteLine($"  ✓ {e.Nombre} — ${e.CalcularPrecio():N0}");
    }

    private void AgregarPostre(IPedido pedido)
    {
        Console.WriteLine("\n  Postres:");
        Console.WriteLine("    1) Tiramisú  - $12.000");
        Console.WriteLine("    2) Brownie   - $9.000");
        Console.WriteLine("    3) Helado    - $7.000");
        Console.Write("  > ");
        var opcion = Console.ReadLine();
        var (id, nombre, precio, tipo) = opcion switch
        {
            "2" => (15, "Brownie",  9000.0, "Americano"),
            "3" => (16, "Helado",   7000.0, "Clásico"),
            _   => (14, "Tiramisú", 12000.0, "Italiano")
        };
        var insumo = BuscarInsumoPorId(id);
        if (!VerificarYAdvertirStock(insumo, nombre)) return;
        var p = new Postre(id, nombre, precio, tipo, 1, insumo);
        pedido.AgregarItem(p, 1);
        if (insumo != null) _inventarioService.DescontarUnidad(insumo, _franquicia);
        Console.WriteLine($"  ✓ {p.Nombre} — ${p.CalcularPrecio():N0}");
    }

    private void VerPedidos()
    {
        Console.WriteLine("\n=== PEDIDOS DE LA FRANQUICIA ===");
        var pedidos = _pedidoService.GetPedidos()
            .OfType<Pedido>()
            .Where(p => p.Franquicia.Id == _franquicia.Id)
            .ToList();
        if (pedidos.Count == 0) { Console.WriteLine("  No hay pedidos"); return; }
        foreach (var p in pedidos)
            Console.WriteLine($"  Pedido #{p.Id} — {p.GetType().Name} — Cliente {p.Cliente.Nombre} — ${p.CalcularTotalCliente():N0} — Estado: {p.Estado}");
    }

    private void VerMesas()
    {
        Console.WriteLine("\n=== MESAS ===");
        var ordenesLocales = _pedidoService.ObtenerPedidosActivos(_franquicia)
            .OfType<Local>()
            .Where(p => p.Mesa != null)
            .ToDictionary(p => p.Mesa.Numero);

        foreach (var m in _franquicia.GetMesas())
        {
            var info = ordenesLocales.TryGetValue(m.Numero, out var pedido)
                ? $" — Ocupada por {pedido.Cliente.Nombre} (${pedido.CalcularTotalCliente():N0})"
                : "";
            Console.WriteLine($"  Mesa {m.Numero} (cap. {m.Capacidad}): {m.GetEstado()}{info}");
        }
        if (_franquicia.GetMesas().Count == 0)
            Console.WriteLine("  No hay mesas registradas");
    }

    private void VerCocina()
    {
        Console.WriteLine("\n=== COCINA ===");
        Console.WriteLine($"  Franquicia: {_cocina.Franquicia.Nombre}");
        Console.WriteLine($"  Comandos en historial: {_cocina.GetHistorial().Count}");
        Console.WriteLine("  1. Deshacer último comando");
        Console.WriteLine("  0. Volver");
        Console.Write("> ");
        if (Console.ReadLine() == "1")
            _cocina.DeshacerUltimo();
    }

    private void VerInventario()
    {
        Console.WriteLine("\n=== INVENTARIO FRANQUICIA ===");
        var stock = _franquicia.GetStockInsumos();
        if (!stock.Any())
        {
            Console.WriteLine("  No hay insumos registrados.");
            return;
        }
        foreach (var item in stock)
        {
            var alerta = item.EsBajoStock() ? "⚠" : "";
            Console.WriteLine($"  - {item.Insumo.Nombre}: {item.CantidadActual} {item.Insumo.UnidadMedida} (mínimo {item.CantidadMinima}) {alerta}");
        }
    }

    private void PedirInsumos()
    {
        var stock = _franquicia.GetStockInsumos();
        if (!stock.Any())
        {
            Console.WriteLine("\n  No hay insumos registrados para esta franquicia.");
            return;
        }

        Console.WriteLine("\n=== PEDIR INSUMOS ===");
        for (int i = 0; i < stock.Count; i++)
        {
            var s = stock[i];
            var precio = _distribuidor.GetPrecioVigente(s.Insumo);
            var precioTexto = precio != null ? $"${precio.GetPrecio():N0} / {s.Insumo.UnidadMedida} (mín. {precio.CantidadMinimaPedido})" : "precio no disponible";
            Console.WriteLine($"  {i + 1}) {s.Insumo.Nombre} — {precioTexto}");
        }
        Console.Write("Seleccione insumo: ");
        if (!int.TryParse(Console.ReadLine(), out int opcion) || opcion < 1 || opcion > stock.Count)
        {
            Console.WriteLine("  Opción inválida.");
            return;
        }

        var stockSeleccionado = stock[opcion - 1];
        Console.Write("Cantidad a pedir: ");
        if (!double.TryParse(Console.ReadLine(), out double cantidad) || cantidad <= 0)
        {
            Console.WriteLine("  Cantidad inválida.");
            return;
        }

        var precioMayorista = _distribuidor.GetPrecioVigente(stockSeleccionado.Insumo);
        double precioUnitario;
        if (precioMayorista == null)
        {
            Console.Write("Precio unitario no disponible. Ingrese precio: ");
            if (!double.TryParse(Console.ReadLine(), out precioUnitario) || precioUnitario <= 0)
            {
                Console.WriteLine("  Precio inválido.");
                return;
            }
        }
        else
        {
            precioUnitario = precioMayorista.GetPrecio();
            if (cantidad < precioMayorista.CantidadMinimaPedido)
            {
                Console.WriteLine($"  La cantidad mínima de pedido para este insumo es {precioMayorista.CantidadMinimaPedido}.");
                return;
            }
        }

        var item = new ItemOrden(stockSeleccionado.Insumo, cantidad, precioUnitario);
        var orden = _inventarioService.CrearOrdenCompra(_franquicia, _distribuidor, new List<ItemOrden> { item });
        stockSeleccionado.Reabastecer(cantidad);

        Console.WriteLine($"\n✓ Orden de compra creada (#{orden.Id}) para {stockSeleccionado.Insumo.Nombre}.");
        Console.WriteLine($"  Cantidad: {cantidad} {stockSeleccionado.Insumo.UnidadMedida} — Total: ${item.Subtotal:N0}");
    }

    private void VerEmpleados()
    {
        Console.WriteLine("\n=== EMPLEADOS ===");
        foreach (var e in _franquicia.GetEmpleados())
            Console.WriteLine($"  {e}");
        if (_franquicia.GetEmpleados().Count == 0)
            Console.WriteLine("  No hay empleados registrados");
    }
}
