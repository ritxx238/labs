using System;

namespace Lab5_Patterns
{
    // прокси
    // защищенный доступ к кабинету
    public interface IAccount
    {
        void OpenCabinet();
    }

    public class RealAccount : IAccount
    {
        public void OpenCabinet()
        {
            Console.WriteLine("личный кабинет открыт. показываем данные пользователя.");
        }
    }

    public class AccountProxy : IAccount
    {
        private RealAccount _realAccount;
        private bool _isAdmin;

        public AccountProxy(bool isAdmin)
        {
            _realAccount = new RealAccount();
            _isAdmin = isAdmin;
        }

        public void OpenCabinet()
        {
            if (_isAdmin)
            {
                _realAccount.OpenCabinet();
            }
            else
            {
                Console.WriteLine("доступ запрещен. Вы не администратор.");
            }
        }
    }

    // адаптер

    public class OldUsbFlash
    {
        public void ConnectUsbA()
        {
            Console.WriteLine("флешка подключена через старый разъем USB-A.");
        }
    }

    public interface IUsbC
    {
        void ConnectUsbC();
    }

    public class UsbAdapter : IUsbC
    {
        private OldUsbFlash _oldFlash;

        public UsbAdapter(OldUsbFlash oldFlash)
        {
            _oldFlash = oldFlash;
        }

        public void ConnectUsbC()
        {
            _oldFlash.ConnectUsbA();
        }
    }

    // мост
    // устройства и пульты управления
    public interface IDevice
    {
        void TurnOn();
        void SetVolume(int level);
    }

    public class TV : IDevice
    {
        public void TurnOn()
        {
            Console.WriteLine("телевизор включен.");
        }

        public void SetVolume(int level)
        {
            Console.WriteLine("громкость телевизора: " + level);
        }
    }

    public class Radio : IDevice
    {
        public void TurnOn()
        {
            Console.WriteLine("радио включено.");
        }

        public void SetVolume(int level)
        {
            Console.WriteLine("громкость радио: " + level);
        }
    }

    public abstract class RemoteControl
    {
        protected IDevice _device;

        public RemoteControl(IDevice device)
        {
            _device = device;
        }

        public abstract void PowerOn();
    }

    public class BasicRemote : RemoteControl
    {
        public BasicRemote(IDevice device) : base(device) { }

        public override void PowerOn()
        {
            Console.Write("базовый пульт: ");
            _device.TurnOn();
        }
    }

    public class AdvancedRemote : RemoteControl
    {
        public AdvancedRemote(IDevice device) : base(device) { }

        public override void PowerOn()
        {
            Console.Write("продвинутый пульт: ");
            _device.TurnOn();
        }

        public void VolumeUp()
        {
            _device.SetVolume(10);
        }
    }

    // точка входа
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 5\n");

            // 1 прокси
            Console.WriteLine("прокси");
            IAccount guest = new AccountProxy(false);
            IAccount admin = new AccountProxy(true);

            guest.OpenCabinet();
            admin.OpenCabinet();
            Console.WriteLine();

            // 2 адаптер
            Console.WriteLine("адаптер");
            OldUsbFlash flash = new OldUsbFlash();
            IUsbC adapter = new UsbAdapter(flash);
            adapter.ConnectUsbC();
            Console.WriteLine();

            // 3 мост
            Console.WriteLine("мост");
            IDevice tv = new TV();
            IDevice radio = new Radio();

            RemoteControl basicTv = new BasicRemote(tv);
            RemoteControl advancedRadio = new AdvancedRemote(radio);

            basicTv.PowerOn();
            advancedRadio.PowerOn();

            // проверка
            ((AdvancedRemote)advancedRadio).VolumeUp();

            Console.WriteLine();
        }
    }
}