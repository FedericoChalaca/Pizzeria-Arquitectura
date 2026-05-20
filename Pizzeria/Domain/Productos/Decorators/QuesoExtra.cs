namespace Pizzeria.Domain.Productos.Decorators;

using Pizzeria.Domain.Productos;
using Pizzeria.Domain.Inventario;

public class QuesoExtra : PizzaDecorator
{
    private readonly double _precioQueso;

    public QuesoExtra(Pizza pizza, double precioQueso = 3000, Insumo? insumo = null) : base(pizza)
    {
        _precioQueso = precioQueso;
        Nombre = pizza.Nombre + " + Queso Extra";
        if (insumo != null)
            pizza.AgregarIngrediente(new Ingrediente("Queso Extra", precioQueso, true, insumo));
    }

    public override double CalcularPrecio() => base.CalcularPrecio() + _precioQueso;
}
