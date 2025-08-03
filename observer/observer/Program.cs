namespace ObserverPatternLab
{
    public interface IObserver      // Интерфейс наблюдателя 
    {
        void Update(int batteryLevel);
    }

    public interface ISubject       // Интерфейс субъекта (наблюдаемый)
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    // ========== Смартфон — источник событий ==========

    public class Smartphone : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private int _batteryLevel;

        public int BatteryLevel
        {
            get => _batteryLevel;
            set
            {
                _batteryLevel = value;
                Console.WriteLine($"\n[Смартфон] Заряд изменён: {_batteryLevel}%");
                Notify();
            }
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
                observer.Update(_batteryLevel);
        }
    }

    // ========== Компоненты смартфона (наблюдатели) ==========

    public class Flashlight : IObserver
    {
        public void Update(int batteryLevel)
        {
            if (batteryLevel < 15)
                Console.WriteLine("[Фонарик] Заряд низкий — отключаюсь.");
            else
                Console.WriteLine("[Фонарик] Работаю нормально.");
        }
    }

    public class GPSModule : IObserver
    {
        public void Update(int batteryLevel)
        {
            if (batteryLevel < 20)
                Console.WriteLine("[GPS] Заряд низкий — отключаюсь.");
            else
                Console.WriteLine("[GPS] Работаю нормально.");
        }
    }

    public class Screen : IObserver
    {
        public void Update(int batteryLevel)
        {
            if (batteryLevel < 10)
                Console.WriteLine("[Экран] Включён эконом режим.");
            else
                Console.WriteLine("[Экран] Яркость нормальная.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Smartphone smartphone = new Smartphone();

            Flashlight flashlight = new Flashlight();
            GPSModule gps = new GPSModule();
            Screen screen = new Screen();

            smartphone.Attach(flashlight);
            smartphone.Attach(gps);
            smartphone.Attach(screen);

            // Изменения заряда:
            smartphone.BatteryLevel = 100;
            smartphone.BatteryLevel = 50;
            smartphone.BatteryLevel = 19;
            smartphone.BatteryLevel = 9;

            Console.ReadKey();
        }
    }
}
