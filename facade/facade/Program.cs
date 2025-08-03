using System;

namespace FacadePatternLab
{
    // ======== Подсистемы смартфона ========

    public class WiFi
    {
        public void Connect() => Console.WriteLine("Wi-Fi подключен.");
    }

    public class Bluetooth
    {
        public void Enable() => Console.WriteLine("Bluetooth включен.");
    }

    public class GPS
    {
        public void Activate() => Console.WriteLine("GPS активирован.");
    }

    public class Flashlight
    {
        public void TurnOn() => Console.WriteLine("Фонарик включён.");
    }

    public class Screen
    {
        public void TurnOn() => Console.WriteLine("Экран включён.");
        public void Show(string content) => Console.WriteLine($"На экране: {content}");
    }

    // ======== ФАСАД: Упрощённый интерфейс ========

    public class SmartphoneFacade
    {
        private WiFi wifi;
        private Bluetooth bluetooth;
        private GPS gps;
        private Flashlight flashlight;
        private Screen screen;

        public SmartphoneFacade()
        {
            wifi = new WiFi();
            bluetooth = new Bluetooth();
            gps = new GPS();
            flashlight = new Flashlight();
            screen = new Screen();
        }

        public void StartNavigation()
        {
            screen.TurnOn();
            wifi.Connect();
            gps.Activate();
            screen.Show("Открытие приложения навигации...");
        }

        public void EnableNightMode()
        {
            screen.TurnOn();
            flashlight.TurnOn();
            bluetooth.Enable();
            screen.Show("Режим 'Ночь' активирован.");
        }

        public void StartMusicSession()
        {
            bluetooth.Enable();
            wifi.Connect();
            screen.TurnOn();
            screen.Show("Музыка запущена через Spotify.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SmartphoneFacade smartphone = new SmartphoneFacade();

            Console.WriteLine("=== Навигация ===");
            smartphone.StartNavigation();

            Console.WriteLine("\n=== Ночной режим ===");
            smartphone.EnableNightMode();

            Console.WriteLine("\n=== Музыкальная сессия ===");
            smartphone.StartMusicSession();

            Console.ReadKey();
        }
    }
}
