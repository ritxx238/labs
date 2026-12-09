using System;

namespace Lab3_Patterns
{
    // Продукты
    public interface IButton
    {
        void Paint();
    }

    public interface ICheckbox
    {
        void Paint();
    }

    // Конкретные продукты Windows
    public class WindowsButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Windows button.");
        }
    }

    public class WindowsCheckbox : ICheckbox
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Windows checkbox.");
        }
    }

    // Конкретные продукты Mac
    public class MacButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Mac button.");
        }
    }

    public class MacCheckbox : ICheckbox
    {
        public void Paint()
        {
            Console.WriteLine("You have created a Mac checkbox.");
        }
    }

    // Абстрактная фабрика
    public interface IGUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }

    // Конкретные фабрики
    public class WindowsFactory : IGUIFactory
    {
        public IButton CreateButton() => new WindowsButton();
        public ICheckbox CreateCheckbox() => new WindowsCheckbox();
    }

    public class MacFactory : IGUIFactory
    {
        public IButton CreateButton() => new MacButton();
        public ICheckbox CreateCheckbox() => new MacCheckbox();
    }

    // Клиент
    public class Application
    {
        private IButton button;
        private ICheckbox checkbox;

        public Application(IGUIFactory factory)
        {
            button = factory.CreateButton();
            checkbox = factory.CreateCheckbox();
        }

        public void Paint()
        {
            button.Paint();
            checkbox.Paint();
        }
    }

    internal class AbstractFactoryDemo
    {
        public static void Run()
        {
            Console.WriteLine("Abstract Factory");

            Application app1 = new Application(new WindowsFactory());
            app1.Paint();

            Application app2 = new Application(new MacFactory());
            app2.Paint();

            Console.WriteLine();
        }
    }
}