// завдання 1

using System;

namespace HomeworkApp
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введіть число від 1 до 100: ");

            
            int number = int.Parse(Console.ReadLine());

            if (number < 1 || number > 100)
            {
                Console.WriteLine("Помилка: число має бути в діапазоні від 1 до 100.");
            }
            else
            {         
                if (number % 3 == 0 && number % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (number % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (number % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}

// завдання 2
using System;

namespace HomeworkApp
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введіть значення (наприклад, 90): ");
            double value = double.Parse(Console.ReadLine());

            Console.Write("Введіть відсоток (наприклад, 10): ");
            double percent = double.Parse(Console.ReadLine());

            double result = (value * percent) / 100;

            Console.WriteLine($"Результат: {result}");
        }
    }
}

// завдання 3
using System;

namespace HomeworkApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введіть чотири цифри по черзі:");

            Console.Write("Перша цифра: ");
            int d1 = int.Parse(Console.ReadLine());

            Console.Write("Друга цифра: ");
            int d2 = int.Parse(Console.ReadLine());

            Console.Write("Третя цифра: ");
            int d3 = int.Parse(Console.ReadLine());

            Console.Write("Четверта цифра: ");
            int d4 = int.Parse(Console.ReadLine());

            int finalNumber = (d1 * 1000) + (d2 * 100) + (d3 * 10) + d4;

            Console.WriteLine($"Сформоване число: {finalNumber}");
        }
    }
}