namespace Pizzeria.Domain.Productos.Decorators;

using Pizzeria.Domain.Productos;
using Pizzeria.Domain.Inventario;

public class Tocineta : PizzaDecorator
{
    private readonly double _precioTocineta;

    public Tocineta(Pizza pizza, double precioTocineta = 4500, Insumo? insumo = null) : base(pizza)
    {
        _precioTocineta = precioTocineta;
        Nombre = pizza.Nombre + " + Tocineta";
        if (insumo != null)
            pizza.AgregarIngrediente(new Ingrediente("Tocineta", precioTocineta, true, insumo));
    }

    public override double CalcularPrecio() => base.CalcularPrecio() + _precioTocineta;
}
