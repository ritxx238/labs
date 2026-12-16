using System;

namespace Lab3_Patterns
{
    public class Singleton
    {
        private static readonly Singleton instance = new Singleton();

        private Singleton()
        {
        }

        public static Singleton GetInstance()
        {
            return instance;
        }

        public void ShowMessage()
        {
            Console.WriteLine("Я единственный экземпляр Singleton.");
        }
    }

    internal class SingletonDemo
    {
        public static void Run()
        {
            Console.WriteLine("Singleton");
            Singleton s1 = Singleton.GetInstance();
            Singleton s2 = Singleton.GetInstance();

            s1.ShowMessage();
            Console.WriteLine($"Один и тот же объект? {ReferenceEquals(s1, s2)}");
            Console.WriteLine();
        }
    }
}
