using System;

namespace Lab3_Patterns
{
    // Продукт
    public class Pizza
    {
        public string Dough { get; set; }
        public string Sauce { get; set; }
        public string Topping { get; set; }

        public override string ToString()
        {
            return $"Pizza{{dough='{Dough}', sauce='{Sauce}', topping='{Topping}'}}";
        }
    }

    // Интерфейс строителя
    public interface IPizzaBuilder
    {
        void BuildDough();
        void BuildSauce();
        void BuildTopping();
        Pizza GetResult();
    }

    // Конкретный строитель
    public class HawaiianPizzaBuilder : IPizzaBuilder
    {
        private Pizza pizza = new Pizza();

        public void BuildDough() => pizza.Dough = "cross";
        public void BuildSauce() => pizza.Sauce = "mild";
        public void BuildTopping() => pizza.Topping = "ham+pineapple";

        public Pizza GetResult() => pizza;
    }

    // Директор
    public class PizzaDirector
    {
        private IPizzaBuilder builder;

        public PizzaDirector(IPizzaBuilder builder)
        {
            this.builder = builder;
        }

        public void ConstructPizza()
        {
            builder.BuildDough();
            builder.BuildSauce();
            builder.BuildTopping();
        }
    }

    internal class BuilderDemo
    {
        public static void Run()
        {
            Console.WriteLine("Builder");

            IPizzaBuilder builder = new HawaiianPizzaBuilder();
            PizzaDirector director = new PizzaDirector(builder);

            director.ConstructPizza();
            Pizza pizza = builder.GetResult();

            Console.WriteLine(pizza);
            Console.WriteLine();
        }
    }
}