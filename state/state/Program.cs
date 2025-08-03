using System;

namespace StatePatternLab
{
    public interface ISmartphoneState   // Интерфейс состояния
    {
        void UseGPS();
        void UseFlashlight();
        void PlayMusic();
    }

    // ========== Контекст (сам смартфон) ==========

    public class Smartphone
    {
        private ISmartphoneState _currentState;

        public Smartphone(ISmartphoneState initialState)
        {
            SetState(initialState);
        }

        public void SetState(ISmartphoneState newState)
        {
            _currentState = newState;
            Console.WriteLine($"\n[Смартфон] Состояние изменено: {newState.GetType().Name}");
        }

        public void UseGPS() => _currentState.UseGPS();
        public void UseFlashlight() => _currentState.UseFlashlight();
        public void PlayMusic() => _currentState.PlayMusic();
    }

    // ========== Конкретные состояния ==========

    public class NormalState : ISmartphoneState
    {
        public void UseGPS() => Console.WriteLine("[Normal] GPS включён.");
        public void UseFlashlight() => Console.WriteLine("[Normal] Фонарик работает.");
        public void PlayMusic() => Console.WriteLine("[Normal] Музыка воспроизводится.");
    }

    public class PowerSavingState : ISmartphoneState
    {
        public void UseGPS() => Console.WriteLine("[Eco] GPS отключён для экономии.");
        public void UseFlashlight() => Console.WriteLine("[Eco] Фонарик работает с ограничением.");
        public void PlayMusic() => Console.WriteLine("[Eco] Музыка на минимальной громкости.");
    }

    public class CriticalState : ISmartphoneState
    {
        public void UseGPS() => Console.WriteLine("[Critical] GPS недоступен.");
        public void UseFlashlight() => Console.WriteLine("[Critical] Фонарик отключён.");
        public void PlayMusic() => Console.WriteLine("[Critical] Музыка отключена.");
    }

    class Program
    {
        static void Main(string[] args)
        {
            Smartphone smartphone = new Smartphone(new NormalState());

            smartphone.UseGPS();
            smartphone.UseFlashlight();
            smartphone.PlayMusic();

            smartphone.SetState(new PowerSavingState());

            smartphone.UseGPS();
            smartphone.UseFlashlight();
            smartphone.PlayMusic();

            smartphone.SetState(new CriticalState());

            smartphone.UseGPS();
            smartphone.UseFlashlight();
            smartphone.PlayMusic();

            Console.ReadKey();
        }
    }
}
