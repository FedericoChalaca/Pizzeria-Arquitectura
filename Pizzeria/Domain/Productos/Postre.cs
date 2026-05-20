namespace Pizzeria.Domain.Productos;

using Pizzeria.Domain.Inventario;

public class Postre : Producto
{
    public string TipoPostre { get; private set; }
    public int Porciones { get; private set; }

    public Postre(int id, string nombre, double precioBase, string tipoPostre, int porciones, Insumo? insumo = null)
    {
        Id = id;
        Nombre = nombre;
        PrecioBase = precioBase;
        TipoPostre = tipoPostre;
        Porciones = porciones;
        InsumoVinculado = insumo;
    }

    public override double CalcularPrecio() => PrecioBase;
}
