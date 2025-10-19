using Newtonsoft.Json;
using laba9_DZ_kuzmina;
using MathLibary;
using System.Reflection.Metadata.Ecma335;
namespace laba9_DZ_kuzmina_C
{
    internal class Program
    {
        public delegate void Logger(string message);

        static void Main(string[] args)
        {
            //задание 1
            //MathTools math=new MathTools();
            //math.Add(2, 4);
            //math.Multiply(5, 4);

            //заданиее 3
            //Logger log = LogToConsole;
            //log("привет!");

            //задание 4
            //Thermometer temp = new Thermometer();
            //temp.TemperatureTooHigh += () => Console.WriteLine("Слишком высокая температура");
            //temp.Measure(120);

            //задание 5
            //string? PrintLength(string? input)
            //{
            //    if (input != null)
            //    {
            //        Console.WriteLine(input.Length);
            //        return $"длина стороки: {input.Length}";
            //    }
            //    else
            //    {
            //        return "стора отсутствует";
            //    }

            //}
            //Console.WriteLine(PrintLength("приве"));
            //Console.WriteLine(PrintLength(null));

            //задание 6

            //SmartLight light = new SmartLight();
            //light.OnStateChanged += () =>
            //if (light.IsOn)
            //{
            //    Console.WriteLine("Свет включен");
            //}
            //else
            //    Console.WriteLine("Свет выключен");

            //Console.ReadLine();

        }


        //static void LogToConsole(string message)
        //{
        //    Console.WriteLine($"Сообщение: {message}");
        //}

       
    }
}

