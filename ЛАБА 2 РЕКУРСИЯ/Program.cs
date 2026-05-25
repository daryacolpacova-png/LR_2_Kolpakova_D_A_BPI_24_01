using System;

namespace LR_2_Kolpakova_D_A_BPI_24_01
{
    class Program
    {
        // ВАРИАНТ 12: Вычисление корня k-й степени из числа x

        static double RootRecursive(double x, long k, double epsilon, double currentY, bool isNegative, int depth)
        {
     
            double logYPow = Math.Log(currentY) * (k - 1);
            double y_pow = Math.Exp(logYPow);

            // Защита от переполнения
            if (double.IsInfinity(y_pow) || double.IsNaN(y_pow))
            {
                return isNegative ? -currentY : currentY;
            }

            // Формула
            double nextY = currentY + ((x / y_pow) - currentY) / k;

            // Защита от некорректных значений
            if (double.IsNaN(nextY) || double.IsInfinity(nextY))
            {
                return isNegative ? -currentY : currentY;
            }

            // Базовый случай - достигнута точность
            if (Math.Abs(nextY - currentY) < epsilon)
            {
                return isNegative ? -nextY : nextY;
            }

            // РЕКУРСИВНЫЙ ВЫЗОВ 
            return RootRecursive(x, k, epsilon, nextY, isNegative, depth + 1);
        }

        static double RootRecursive(double x, long k, double epsilon)
        {
            if (Math.Abs(x) < epsilon) return 0.0;

            // Для x = 1 корень всегда 1
            if (Math.Abs(x - 1.0) < epsilon) return 1.0;

            bool isNegative = (x < 0 && k % 2 == 1);
            double absX = isNegative ? -x : x;

            //начальное приближение
            double initialY;
            if (absX > 1)
                initialY = Math.Exp(Math.Log(absX) / k); 
            else
                initialY = 1.0;

            return RootRecursive(absX, k, epsilon, initialY, isNegative, 0);
        }

        static void Main(string[] args)
        {
            double x;
            long k;
            bool correctInput = false;

            

            // ВВОДИМ Х
            do
            {
                Console.Write("Введите число x: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out x))
                {
                    correctInput = true;
                }
                else
                {
                    Console.WriteLine("ОШИБКА: введите корректное число.\n");
                }
            }
            while (!correctInput);

            correctInput = false;

            // ВВОДИМ К
            do
            {
                Console.Write("Введите степень корня k (k > 0, целое число): ");
                string input = Console.ReadLine();

                if (long.TryParse(input, out k))
                {
                    if (k > 0)
                    {
                        if (x < 0 && k % 2 == 0)
                        {
                            Console.WriteLine("ОШИБКА: невозможно извлечь корень чётной степени из отрицательного числа.\n");
                        }
                        else
                        {
                            correctInput = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine("ОШИБКА: степень корня должна быть > 0.\n");
                    }
                }
                else
                {
                    Console.WriteLine("ОШИБКА: введите целое число.\n");
                }
            }
            while (!correctInput);

            Console.WriteLine($"\nВычисляем корень {k}-й степени из числа {x}");
            Console.WriteLine($"Точность: e = 0.0001\n");

            try
            {
                // ВЫЗОВ РЕКУРСИВНОЙ ФУНКЦИИ
                double result = RootRecursive(x, k, 0.0001);

                Console.WriteLine($"Результат: {k}√{x} = {result:F10}");

                // Проверка
                try
                {
                    double check = Math.Pow(result, k);
                    if (!double.IsInfinity(check) && !double.IsNaN(check))
                    {
                        Console.WriteLine($"Проверяем: {result}^{k} = {check:F10}");
                    }
                    else
                    {
                        Console.WriteLine($"Проверяем: результат слишком велик для точного вычисления");
                    }
                }
                catch
                {
                    Console.WriteLine($"Проверяем: невозможно вычислить");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}