using System;

namespace Lab4_Patterns
{
    // стратегия
    public interface IPaymentStrategy
    {
        void Pay(int amount);
    }

    public class CardPayment : IPaymentStrategy
    {
        public void Pay(int amount) => Console.WriteLine("оплата картой на сумму: " + amount);
    }

    public class CryptoPayment : IPaymentStrategy
    {
        public void Pay(int amount) => Console.WriteLine("оплата криптовалютой на сумму: " + amount);
    }

    public class CashPayment : IPaymentStrategy
    {
        public void Pay(int amount) => Console.WriteLine("оплата наличными при получении: " + amount);
    }

    public class Order
    {
        private IPaymentStrategy? _paymentStrategy;

        public void SetPaymentMethod(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy;
        }

        public void Checkout(int amount)
        {
            if (_paymentStrategy != null)
                _paymentStrategy.Pay(amount);
            else
                Console.WriteLine("способ оплаты не выбран!");
        }
    }

    public abstract class SupportHandler
    {
        protected SupportHandler? NextHandler;

        public void SetNext(SupportHandler next)
        {
            NextHandler = next;
        }

        public abstract void HandleRequest(string issue);
    }

    public class BotHandler : SupportHandler
    {
        public override void HandleRequest(string issue)
        {
            if (issue == "пароль")
                Console.WriteLine("Бот: Я могу помочь сбросить пароль.");
            else if (NextHandler != null)
                NextHandler.HandleRequest(issue);
        }
    }

    public class OperatorHandler : SupportHandler
    {
        public override void HandleRequest(string issue)
        {
            if (issue == "оплата")
                Console.WriteLine("Оператор: Разбираюсь с проблемой оплаты.");
            else if (NextHandler != null)
                NextHandler.HandleRequest(issue);
        }
    }

    public class EngineerHandler : SupportHandler
    {
        public override void HandleRequest(string issue)
        {
            Console.WriteLine("Инженер: Решаю сложную техническую проблему: " + issue);
        }
    }

    public interface ITaskIterator
    {
        bool HasNext();
        string Next();
    }

    public class TaskList
    {
        private string[] _tasks;

        public TaskList(string[] tasks)
        {
            _tasks = tasks;
        }

        public ITaskIterator CreateIterator()
        {
            return new TaskIterator(_tasks);
        }
    }

    public class TaskIterator : ITaskIterator
    {
        private string[] _tasks;
        private int _position = 0;

        public TaskIterator(string[] tasks)
        {
            _tasks = tasks;
        }

        public bool HasNext()
        {
            return _position < _tasks.Length;
        }

        public string Next()
        {
            if (HasNext())
                return _tasks[_position++];
            throw new InvalidOperationException("Больше задач нет");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 4\n");

            Console.WriteLine("стратегия");
            Order myOrder = new Order();
            myOrder.SetPaymentMethod(new CardPayment());
            myOrder.Checkout(1500);
            myOrder.SetPaymentMethod(new CryptoPayment());
            myOrder.Checkout(2000);
            myOrder.SetPaymentMethod(new CashPayment());
            myOrder.Checkout(800);
            Console.WriteLine();

            Console.WriteLine("цепочка обязанностей");
            SupportHandler bot = new BotHandler();
            SupportHandler op = new OperatorHandler();
            SupportHandler eng = new EngineerHandler();
            bot.SetNext(op);
            op.SetNext(eng);
            bot.HandleRequest("пароль");
            bot.HandleRequest("оплата");
            bot.HandleRequest("ошибка в коде");
            Console.WriteLine();

            Console.WriteLine("итератор");
            string[] myTasks = { "Сделать лабу", "Покушать", "Поспать" };
            TaskList list = new TaskList(myTasks);
            ITaskIterator iterator = list.CreateIterator();
            while (iterator.HasNext())
                Console.WriteLine("Задача: " + iterator.Next());
            Console.WriteLine();
        }
    }
}