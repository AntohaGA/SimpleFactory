using System;

namespace SimpleFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PizzaStore pizzaStore = new PizzaStore(new SimplePizzaFactory());

            pizzaStore.OrderPizza("pepperoni");

        }
    }

    public abstract class Pizza
    {
        public abstract void Prepare();
        public abstract void Bake();
        public abstract void Cut();
        public abstract void Box();
    }

    public class SimplePizzaFactory
    {
        public Pizza CreatePizza(string namePizza)
        {
            Pizza pizza;

            switch (namePizza)
            {
                case "cheese":
                    pizza = new CheesePizza();
                    break;

                case "pepperoni":
                    pizza = new PepperoniPizza();
                    break;

                default:
                    Console.WriteLine("Нет такой пиццы");
                    pizza = null;
                    break;
            }

            return pizza;
        }
    }

    internal class PepperoniPizza : Pizza
    {
        public override void Bake()
        {
            throw new NotImplementedException();
        }

        public override void Box()
        {
            throw new NotImplementedException();
        }

        public override void Cut()
        {
            throw new NotImplementedException();
        }

        public override void Prepare()
        {
            throw new NotImplementedException();
        }
    }

    public class CheesePizza : Pizza
    {
        public CheesePizza()
        {
        }

        public override void Bake()
        {
            throw new NotImplementedException();
        }

        public override void Box()
        {
            throw new NotImplementedException();
        }

        public override void Cut()
        {
            throw new NotImplementedException();
        }

        public override void Prepare()
        {
            throw new NotImplementedException();
        }
    }

    public class PizzaStore
    {
        private SimplePizzaFactory _simplePizzaFactory;

        public PizzaStore(SimplePizzaFactory simplePizzaFactory)
        {
            _simplePizzaFactory = simplePizzaFactory;
        }

        public Pizza OrderPizza(string namePizza)
        {
            Pizza pizza = _simplePizzaFactory.CreatePizza(namePizza);
            pizza.Prepare();
            pizza.Cut();
            pizza.Box();

            return pizza;
        }
    }
}
