using System;

namespace Lab5_Patterns
{
    // прокси
    public interface IAccount
    {
        void OpenCabinet();
    }

    public class AccountProxy : IAccount
    {
        private class RealAccount : IAccount
        {
            public void OpenCabinet()
            {
                Console.WriteLine("личный кабинет открыт. показываем данные пользователя.");
            }
        }

        private readonly RealAccount _realAccount;
        private readonly bool _isAdmin;

        public AccountProxy(bool isAdmin)
        {
            _realAccount = new RealAccount();
            _isAdmin = isAdmin;
        }

        public void OpenCabinet()
        {
            if (_isAdmin)
                _realAccount.OpenCabinet();
            else
                Console.WriteLine("доступ запрещен. Вы не администратор.");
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
    public interface IDevice
    {
        int Volume { get; }
        void TurnOn();
        void SetVolume(int level);
    }

    public class TV : IDevice
    {
        public int Volume { get; private set; }

        public void TurnOn()
        {
            Console.WriteLine("телевизор включен.");
        }

        public void SetVolume(int level)
        {
            Volume = Math.Clamp(level, 0, 100);
            Console.WriteLine("громкость телевизора: " + Volume);
        }
    }

    public class Radio : IDevice
    {
        public int Volume { get; private set; }

        public void TurnOn()
        {
            Console.WriteLine("радио включено.");
        }

        public void SetVolume(int level)
        {
            Volume = Math.Clamp(level, 0, 100);
            Console.WriteLine("громкость радио: " + Volume);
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
            _device.SetVolume(_device.Volume + 10);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 5\n");

            Console.WriteLine("прокси");
            IAccount guest = new AccountProxy(false);
            IAccount admin = new AccountProxy(true);
            guest.OpenCabinet();
            admin.OpenCabinet();
            Console.WriteLine();

            Console.WriteLine("адаптер");
            OldUsbFlash flash = new OldUsbFlash();
            IUsbC adapter = new UsbAdapter(flash);
            adapter.ConnectUsbC();
            Console.WriteLine();

            Console.WriteLine("мост");
            foreach (IDevice device in new IDevice[] { new TV(), new Radio() })
            {
                var basic = new BasicRemote(device);
                var advanced = new AdvancedRemote(device);
                basic.PowerOn();
                advanced.PowerOn();
                advanced.VolumeUp();
                advanced.VolumeUp();
            }

            Console.WriteLine();
        }
    }
}