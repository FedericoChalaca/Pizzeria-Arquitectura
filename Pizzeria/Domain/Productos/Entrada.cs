namespace Pizzeria.Domain.Productos;

using Pizzeria.Domain.Inventario;

public class Entrada : Producto
{
    public Entrada(int id, string nombre, double precioBase, string descripcion = "", Insumo? insumo = null)
    {
        Id = id;
        Nombre = nombre;
        PrecioBase = precioBase;
        Descripcion = descripcion;
        InsumoVinculado = insumo;
    }

    public override double CalcularPrecio() => PrecioBase;
}
