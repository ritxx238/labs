using System;

namespace Lab3_Patterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 3\n");

            SingletonDemo.Run();
            FactoryMethodDemo.Run();
            AbstractFactoryDemo.Run();
            BuilderDemo.Run();

            Console.WriteLine();
            Console.ReadKey();
        }
    }
}