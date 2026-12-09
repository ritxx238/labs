using System;

namespace Lab3_Patterns
{
    public class Singleton
    {
        private static Singleton instance;

        private Singleton()
        {
        }

        public static Singleton GetInstance()
        {
            if (instance == null)
            {
                instance = new Singleton();
            }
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