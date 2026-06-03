using System;

namespace SimpleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Вывод текста на экран
            Console.WriteLine("Привет! Как тебя зовут?");
            
            // Чтение ввода пользователя
            string name = Console.ReadLine();
            
            // Вывод имени в консоль
            Console.WriteLine($"Рад познакомиться, {name}!");

            // Базовая математика
            int a = 5;
            int b = 10;
            int sum = a + b;

            Console.WriteLine($"Сумма чисел {a} и {b} равна: {sum}");
            
            // Задержка экрана (чтобы консоль не закрывалась сразу)
            Console.ReadLine();
        }
    }
}