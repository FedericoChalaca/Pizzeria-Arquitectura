namespace Pizzeria.Domain.Productos.Decorators;

using Pizzeria.Domain.Productos;

public abstract class PizzaDecorator : Pizza
{
    protected Pizza PizzaDecorada { get; private set; }

    protected PizzaDecorator(Pizza pizza)
    {
        PizzaDecorada = pizza;
        Tamano = pizza.Tamano;
        Nombre = pizza.Nombre;
    }

    public override IReadOnlyList<Ingrediente> GetIngredientes() => PizzaDecorada.GetIngredientes();
    public override void AgregarIngrediente(Ingrediente i) => PizzaDecorada.AgregarIngrediente(i);
    public override double CalcularPrecio() => PizzaDecorada.CalcularPrecio();
}
