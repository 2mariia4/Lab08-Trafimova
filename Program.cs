using System;

class Program
{
    static void Main()
    {
        // // Задание 1
        // PrintLine();
        // Console.WriteLine("Отчёт");
        // PrintLine();
        // PrintHeader("Заголовок 1");
        // PrintHeader("Заголовок 2");

        // // Задание 2
        // // 2.1
        // Console.WriteLine(Max(10, 5));
        // Console.WriteLine(Max(-3, 7));
        // // 2.2
        // Console.WriteLine(IsEven(4));
        // Console.WriteLine(IsEven(7));
        // Console.WriteLine(IsEven(0));

        // // Задание 3
        // int[] marks = { 120, 45, 300, 80, 15, 210 };
        // Console.WriteLine($"Среднее: {Average(marks)}"); 
        // Console.WriteLine($"Больше 100: {CountGreater(marks, 100)}"); 

        // // Задание 4
        // Console.WriteLine($"0 °C = {ToFahrenheit(0)} °F");
        // Console.WriteLine($"100 °C = {ToFahrenheit(100)} °F");
        // Console.WriteLine($"37 °C = {ToFahrenheit(37)} °F");

        // // Задание 5
        // Console.WriteLine($"Factorial(5) = {Factorial(5)}");
        // Console.Write("Простые числа до 50: ");
        // for (int i = 2; i <= 50; i++)
        // {
        //     if (IsPrime(i)) Console.Write(i + " ");
        // }
        // Console.WriteLine();

        // // Задание 6
        // int num1 = ReadPositive("Введите первое положительное число: ");
        // int num2 = ReadPositive("Введите второе положительное число: ");
        // Console.WriteLine($"Сумма: {num1 + num2}");

        // Итоговая задача
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n1 - сумма двух чисел");
            Console.WriteLine("2 - большее из двух чисел");
            Console.WriteLine("3 - факториал");
            Console.WriteLine("0 - выход");
            Console.Write("Выберите пункт: ");
            
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    int a = ReadPositive("Введите первое число: ");
                    int b = ReadPositive("Введите второе число: ");
                    Console.WriteLine($"Сумма: {Sum(a, b)}");
                    break;
                case "2":
                    int x = ReadPositive("Введите первое число: ");
                    int y = ReadPositive("Введите второе число: ");
                    Console.WriteLine($"Большее: {Max(x, y)}");
                    break;
                case "3":
                    int n = ReadPositive("Введите число для факториала: ");
                    Console.WriteLine($"Факториал {n} = {Factorial(n)}");
                    break;
                case "0":
                    isRunning = false;
                    Console.WriteLine("Выход из программы...");
                    break;
                default:
                    Console.WriteLine("Нет такого пункта");
                    break;
            }
        }
    }

    // ВСЕ МЕТОДЫ

    // Задание 1
    static void PrintLine()
    {
        Console.WriteLine("^_^");
    }

    static void PrintHeader(string title)
    {
        Console.WriteLine(title);
        PrintLine();
    }

    // Задание 2
    // 2.1
    static int Max(int a, int b)
    {
        if (a > b) return a;
        return b;
    }
    // 2.2
    static bool IsEven(int n)
    {
        return n % 2 == 0;
    }

    // Задание 3
    static double Average(int[] arr)
    {
        if (arr.Length == 0) return 0;
        int sum = 0;
        foreach (int x in arr) sum += x;
        return (double)sum / arr.Length;
    }

    static int CountGreater(int[] arr, int limit)
    {
        int a = 0;
        foreach (int x in arr)
        {
            if (x > limit) a++;
        }
        return a;
    }

    // Задание 4
    static double ToFahrenheit(double celsius)
    {
        return celsius * 9 / 5 + 32;
    }

    // Задание 5
    static long Factorial(int n)
    {
        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }

    static bool IsPrime(int n)
    {
        if (n <= 1) return false;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }

    // Задание 6
    static int ReadPositive(string message)
    {
        int number;
        do
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out number))
            {
                number = -1;
            }
        } 
        while (number <= 0);
        
        return number;
    }

    // Итоговое задание
    static int Sum(int a, int b)
    {
        return a + b;
    }
}