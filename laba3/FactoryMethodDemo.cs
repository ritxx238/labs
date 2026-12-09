using System;

namespace Lab3_Patterns
{
    // Интерфейс продукта
    public interface ILogger
    {
        void Log(string message);
    }

    // Конкретные продукты
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Logging to file: " + message);
        }
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Logging to console: " + message);
        }
    }

    // Абстрактная фабрика
    public abstract class LoggerFactory
    {
        public abstract ILogger CreateLogger();

        public void LogMessage(string message)
        {
            ILogger logger = CreateLogger();
            logger.Log(message);
        }
    }

    // Конкретные фабрики
    public class FileLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new FileLogger();
        }
    }

    public class ConsoleLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new ConsoleLogger();
        }
    }

    internal class FactoryMethodDemo
    {
        public static void Run()
        {
            Console.WriteLine("Factory Method");

            LoggerFactory factory = new FileLoggerFactory();
            factory.LogMessage("Привет из файла!");

            factory = new ConsoleLoggerFactory();
            factory.LogMessage("Привет из консоли!");

            Console.WriteLine();
        }
    }
}