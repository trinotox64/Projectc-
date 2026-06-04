using System;

namespace SimpleApp
{
    public class Program
    {
        static void Main(string[] args)   // сигнатура исправлена на string[]
        {
            // конвертируем строковые аргументы в числа
            int[] numbers = new int[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                if (!int.TryParse(args[i], out numbers[i]))
                {
                    Console.WriteLine($"Ошибка: '{args[i]}' не число.");
                    return;
                }
            }

            // используем метод из отдельного класса
            var result = ArrayAnalyzer.Analyze(numbers);

            Console.WriteLine($"Sum:{result.negSum}, Count:{result.posCount}");
        }
    }
}