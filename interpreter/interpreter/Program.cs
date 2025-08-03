using System;
using System.Collections.Generic;

namespace InterpreterPatternLab
{
    // ========== Контекст (окружение) смартфона ==========

    public class SmartphoneContext
    {
        public void GPS_On() => Console.WriteLine("GPS включён.");
        public void GPS_Off() => Console.WriteLine("GPS выключен.");
        public void WiFi_On() => Console.WriteLine("Wi-Fi включён.");
        public void WiFi_Off() => Console.WriteLine("Wi-Fi выключен.");
        public void Flash_On() => Console.WriteLine("Фонарик включён.");
        public void Flash_Off() => Console.WriteLine("Фонарик выключен.");
        public void ShowOnScreen(string text) => Console.WriteLine($"На экране: {text}");
    }

    // ========== Абстрактное выражение ==========

    public interface ISmartphoneCommand
    {
        void Interpret(SmartphoneContext context);
    }

    // ========== Конкретные выражения ==========

    public class GPSCommand : ISmartphoneCommand
    {
        private bool isOn;

        public GPSCommand(bool isOn) => this.isOn = isOn;

        public void Interpret(SmartphoneContext context)
        {
            if (isOn) context.GPS_On();
            else context.GPS_Off();
        }
    }

    public class WiFiCommand : ISmartphoneCommand
    {
        private bool isOn;

        public WiFiCommand(bool isOn) => this.isOn = isOn;

        public void Interpret(SmartphoneContext context)
        {
            if (isOn) context.WiFi_On();
            else context.WiFi_Off();
        }
    }

    public class FlashCommand : ISmartphoneCommand
    {
        private bool isOn;

        public FlashCommand(bool isOn) => this.isOn = isOn;

        public void Interpret(SmartphoneContext context)
        {
            if (isOn) context.Flash_On();
            else context.Flash_Off();
        }
    }

    public class ShowCommand : ISmartphoneCommand
    {
        private string message;

        public ShowCommand(string message) => this.message = message;

        public void Interpret(SmartphoneContext context)
        {
            context.ShowOnScreen(message);
        }
    }

    // ========== Интерпретатор-компилятор команд из строки ==========

    public class CommandParser
    {
        public static List<ISmartphoneCommand> Parse(string input)
        {
            var commands = new List<ISmartphoneCommand>();
            var lines = input.Split(';');

            foreach (var raw in lines)
            {
                var trimmed = raw.Trim();

                if (trimmed.StartsWith("GPS "))
                    commands.Add(new GPSCommand(trimmed.EndsWith("ON")));
                else if (trimmed.StartsWith("WIFI "))
                    commands.Add(new WiFiCommand(trimmed.EndsWith("ON")));
                else if (trimmed.StartsWith("FLASH "))
                    commands.Add(new FlashCommand(trimmed.EndsWith("ON")));
                else if (trimmed.StartsWith("SCREEN SHOW:"))
                    commands.Add(new ShowCommand(trimmed.Substring("SCREEN SHOW:".Length).Trim()));
            }

            return commands;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SmartphoneContext context = new SmartphoneContext();

            string input = "WIFI ON; GPS ON; FLASH ON; SCREEN SHOW: Hello world!; GPS OFF; FLASH OFF";

            Console.WriteLine(">>> Интерпретируем команды:");
            var commands = CommandParser.Parse(input);

            foreach (var cmd in commands)
            {
                cmd.Interpret(context);
            }

            Console.ReadKey();
        }
    }
}
