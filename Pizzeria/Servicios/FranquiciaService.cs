namespace Pizzeria.Servicios;

using System.Linq;
using Pizzeria.Domain.Organizacion;
using Pizzeria.Domain.Facturacion;
using Pizzeria.Domain.Pedidos;
using Pizzeria.Repositorios.Interfaces;

public class FranquiciaService
{
    private readonly IFranquiciaRepository _repo;
    private int _siguienteId = 1;

    public FranquiciaService(IFranquiciaRepository repo)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public Franquicia CrearFranquicia(Empresa empresa, string nombre, string direccion,
                                      string departamento, string ciudad, string zonaCiudad,
                                      string telefono)
    {
        if (empresa == null) throw new ArgumentNullException(nameof(empresa));
        var franquicia = new Franquicia(_siguienteId++, nombre, direccion, departamento, ciudad, zonaCiudad, telefono, empresa);
        empresa.AgregarFranquicia(franquicia);
        _repo.Agregar(franquicia);
        return franquicia;
    }

    public void AsignarEmpleado(Franquicia f, Empleado e)
    {
        if (f == null) throw new ArgumentNullException(nameof(f));
        if (e == null) throw new ArgumentNullException(nameof(e));
        f.AgregarEmpleado(e);
    }

    public ReporteFranquicia GetReporte(Franquicia f, string periodo, IEnumerable<IPedido> pedidos)
    {
        var ordenes = pedidos
            .OfType<Pedido>()
            .Where(p => p.Franquicia.Id == f.Id && p.Pagado && p.Fecha.ToString("yyyy-MM") == periodo)
            .ToList();

        return new ReporteFranquicia(
            f,
            periodo,
            ordenes.Sum(p => p.CalcularTotalCliente()),
            ordenes.Count);
    }

    public ReporteConsolidado GetReporteConsolidado(Empresa empresa, string periodo, IEnumerable<IPedido> pedidos)
    {
        var reportes = empresa.GetFranquicias()
            .Select(f => GetReporte(f, periodo, pedidos))
            .ToList();
        return new ReporteConsolidado(empresa, periodo, reportes);
    }
}
