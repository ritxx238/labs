using System;

namespace Lab6_Tests
{
    // интерфейс для сервиса уведомлений (чтобы потом замокать его)
    public interface INotificationService
    {
        void SendNotification(string message);
    }

    public class BankAccount
    {
        private readonly INotificationService _notificationService;

        public string AccountNumber { get; private set; }
        public float Balance { get; private set; }

        public BankAccount(string accountNumber, float balance = 0, INotificationService notificationService = null)
        {
            if (balance < 0)
                throw new ArgumentException("начальный баланс не может быть отрицательным.");

            AccountNumber = accountNumber;
            Balance = balance;
            _notificationService = notificationService;
        }

        public void Deposit(float amount)
        {
            if (amount <= 0)
                throw new ArgumentException("сумма пополнения должна быть больше нуля.");

            Balance += amount;
        }

        public void Withdraw(float amount)
        {
            if (amount <= 0)
                throw new ArgumentException("сумма снятия должна быть больше нуля.");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds");

            Balance -= amount;

            // используем зависимость (чтобы потом проверить мок)
            _notificationService?.SendNotification($"снято {amount}. остаток: {Balance}");
        }

        public float GetBalance()
        {
            return Balance;
        }
    }
}