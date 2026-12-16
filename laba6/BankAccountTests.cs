using NUnit.Framework;
using Moq;
using System;

namespace Lab6_Tests
{
    [TestFixture]
    public class BankAccountTests
    {
        private Mock<INotificationService> _mockNotificationService = null!;

        [SetUp]
        public void Setup()
        {
            // подготовка мока перед каждым тестом
            _mockNotificationService = new Mock<INotificationService>();
        }

        [Test]
        public void Constructor_CorrectBalance_ShouldCreateAccount()
        {
            // arrange & act
            var account = new BankAccount("123", 100);

            // assert
            Assert.That(account.GetBalance(), Is.EqualTo(100));
        }

        [Test]
        public void Constructor_WithoutBalance_ShouldStartAtZero()
        {
            var account = new BankAccount("123");

            Assert.That(account.AccountNumber, Is.EqualTo("123"));
            Assert.That(account.GetBalance(), Is.Zero);
        }

        [Test]
        public void Constructor_NegativeBalance_ShouldThrowException()
        {
            // arrange, act & assert
            Assert.Throws<ArgumentException>(() => new BankAccount("123", -50));
        }

        [Test]
        public void Deposit_CorrectAmount_ShouldIncreaseBalance()
        {
            // arrange
            var account = new BankAccount("123", 100);

            // act
            account.Deposit(50);

            // assert
            Assert.That(account.GetBalance(), Is.EqualTo(150));
        }

        [Test]
        public void Deposit_InvalidAmount_ShouldThrowException()
        {
            // arrange
            var account = new BankAccount("123", 100);

            // act & assert
            Assert.Throws<ArgumentException>(() => account.Deposit(0));
            Assert.Throws<ArgumentException>(() => account.Deposit(-10));
            Assert.That(account.GetBalance(), Is.EqualTo(100));
        }

        [Test]
        public void Withdraw_CorrectAmount_ShouldDecreaseBalanceAndNotify()
        {
            // arrange
            var account = new BankAccount("123", 100, _mockNotificationService.Object);

            // act
            account.Withdraw(30);

            // assert
            Assert.That(account.GetBalance(), Is.EqualTo(70));
            _mockNotificationService.Verify(s => s.SendNotification("снято 30. остаток: 70"), Times.Once);
            _mockNotificationService.VerifyNoOtherCalls();
        }

        [Test]
        public void Withdraw_FullBalance_ShouldLeaveZero()
        {
            var account = new BankAccount("123", 50);

            account.Withdraw(50);

            Assert.That(account.GetBalance(), Is.Zero);
        }

        [Test]
        public void Withdraw_InsufficientFunds_ShouldThrowException()
        {
            // arrange
            var account = new BankAccount("123", 50, _mockNotificationService.Object);

            // act & assert
            var ex = Assert.Throws<InvalidOperationException>(() => account.Withdraw(100));
            Assert.That(ex?.Message, Is.EqualTo("Insufficient funds"));
            Assert.That(account.GetBalance(), Is.EqualTo(50));
            _mockNotificationService.Verify(s => s.SendNotification(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void Withdraw_InvalidAmount_ShouldThrowException()
        {
            // arrange
            var account = new BankAccount("123", 50, _mockNotificationService.Object);

            // act & assert
            Assert.Throws<ArgumentException>(() => account.Withdraw(0));
            Assert.Throws<ArgumentException>(() => account.Withdraw(-5));
            Assert.That(account.GetBalance(), Is.EqualTo(50));
            _mockNotificationService.Verify(s => s.SendNotification(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GetBalance_ShouldReturnCurrentBalance()
        {
            // arrange
            var account = new BankAccount("123", 200);
            account.Deposit(50);
            account.Withdraw(100);

            // act
            var balance = account.GetBalance();

            // assert
            Assert.That(balance, Is.EqualTo(150));
        }
    }
}
