using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        StartProgram(); 

        while (true)
        {
            Console.Write("> ");
            string input1 = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input1))
            {
                Console.WriteLine("Помилка: введіть число!");
                continue; 
            }

            if (!int.TryParse(input1.Trim(), out int choice))
            {
                Console.WriteLine("Помилка: введіть число!");
                continue; 
            }

            switch (choice)
            {
                case 1:
                    Calculator();
                    StartProgram(); 
                    break;
                case 2:
                    CoderInfo();
                    StartProgram();
                    break;
                case 3:
                    Formula();
                    StartProgram();
                    break;
                case 4:
                    ExitProgram();
                    break;
                default:
                    Console.WriteLine("Невідома команда! Спробуйте ще раз.");
                    break;
            }
        }
    }

    static void StartProgram()
    {
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Введіть число вибраної функції");
        Console.WriteLine("1 - калькулятор середнього арифметичного");
        Console.WriteLine("2 - інформація про кодера");
        Console.WriteLine("3 - виведення формули знаходження середнього арифметичного");
        Console.WriteLine("4 - закрити програму");
        Console.WriteLine("--------------------------------------");
    }

    static void Calculator()
    {
        List<double> numbers = new List<double>();
        string input;

        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Введiть числа (для завершення введiть просто Enter):");

        while (true)
        {
            Console.Write("Число: ");
            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input)) 
                break;

            if (double.TryParse(input, out double number))
            {
                numbers.Add(number);
            }
            else
            {
                Console.WriteLine("Помилка, спробуйте знову");
            }
        }

        if (numbers.Count > 0)
        {
            double average = numbers.Average();
            Console.WriteLine($"\nСереднє арифметичне: {average}");
            Console.WriteLine("--------------------------------------");
        }
        else
        {
            Console.WriteLine("Немає чисел");
            Console.WriteLine("--------------------------------------");
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.ReadKey();
    }

    static void Formula()
    {
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Формула середнього арифметичного: (x1 + x2 + ... + xn) / n");
        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.WriteLine("--------------------------------------");
        Console.ReadKey();
    }

    static void CoderInfo()
    {
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("Кодер: Сидоренко Анатолій");
        Console.WriteLine("Група: ПД - 25");
        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.WriteLine("--------------------------------------");
        Console.ReadKey();
    }

    static void ExitProgram()
    {
        Environment.Exit(0);
    }
}
