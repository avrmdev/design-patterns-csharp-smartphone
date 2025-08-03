using System;

namespace SmartphoneDecorator
{
    // Интерфейс смартфона
    public interface ISmartphone
    {
        string GetDescription();
        double GetPrice();
    }

    // Базовая модель смартфона
    public class BasicSmartphone : ISmartphone
    {
        public string GetDescription()
        {
            return "Базовый смартфон";
        }

        public double GetPrice()
        {
            return 10000.0;
        }
    }

    // Абстрактный декоратор
    public abstract class SmartphoneDecorator : ISmartphone
    {
        protected ISmartphone _smartphone;

        public SmartphoneDecorator(ISmartphone smartphone)
        {
            _smartphone = smartphone;
        }

        public virtual string GetDescription()
        {
            return _smartphone.GetDescription();
        }

        public virtual double GetPrice()
        {
            return _smartphone.GetPrice();
        }
    }

    // Декоратор: Камера
    public class CameraDecorator : SmartphoneDecorator
    {
        public CameraDecorator(ISmartphone smartphone) : base(smartphone) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", с камерой 108MP";
        }

        public override double GetPrice()
        {
            return base.GetPrice() + 5000.0;
        }
    }

    // Декоратор: Навигатор
    public class NavigationDecorator : SmartphoneDecorator
    {
        public NavigationDecorator(ISmartphone smartphone) : base(smartphone) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", с GPS-навигатором";
        }

        public override double GetPrice()
        {
            return base.GetPrice() + 3000.0;
        }
    }

    // Декоратор: NFC
    public class NFCDecorator : SmartphoneDecorator
    {
        public NFCDecorator(ISmartphone smartphone) : base(smartphone) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", с NFC";
        }

        public override double GetPrice()
        {
            return base.GetPrice() + 2000.0;
        }
    }

    // Точка входа
    class Program
    {
        static void Main()
        {
            ISmartphone smartphone = new BasicSmartphone();
            Console.WriteLine("Начальная модель:");
            Console.WriteLine($"{smartphone.GetDescription()} — {smartphone.GetPrice()}руб.\n");

            // Добавляем декораторы
            smartphone = new CameraDecorator(smartphone);
            smartphone = new NavigationDecorator(smartphone);
            smartphone = new NFCDecorator(smartphone);

            Console.WriteLine("Улучшенная модель:");
            Console.WriteLine($"{smartphone.GetDescription()} — {smartphone.GetPrice()}руб.");

            Console.ReadLine();
        }
    }
}
