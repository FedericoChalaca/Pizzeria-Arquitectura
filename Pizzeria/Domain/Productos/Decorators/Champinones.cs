namespace Pizzeria.Domain.Productos.Decorators;

using Pizzeria.Domain.Productos;
using Pizzeria.Domain.Inventario;

public class Champinones : PizzaDecorator
{
    private readonly double _precioChampinones;

    public Champinones(Pizza pizza, double precioChampinones = 3500, Insumo? insumo = null) : base(pizza)
    {
        _precioChampinones = precioChampinones;
        Nombre = pizza.Nombre + " + Champiñones";
        if (insumo != null)
            pizza.AgregarIngrediente(new Ingrediente("Champiñones", precioChampinones, true, insumo));
    }

    public override double CalcularPrecio() => base.CalcularPrecio() + _precioChampinones;
}
