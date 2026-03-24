using System;

namespace Practice4_Task3
{
    class Program
    {
        static double F(double x)
        {
            checked
            {
                if (x == 0)
                    throw new DivideByZeroException("Деление на ноль (x = 0)");

                double result = 7 * Math.Pow(Math.Sin(x), 2)
                                - (1 / Math.Pow(x, 2)) * Math.Cos(x);

                return result;
            }
        }

        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите a: ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите b: ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите шаг h: ");
                double h = Convert.ToDouble(Console.ReadLine());

                if (h <= 0)
                    throw new ArgumentException("Шаг должен быть больше 0");

                if (a > b)
                    throw new ArgumentException("a должно быть меньше b");

                Console.WriteLine("\n-------------------------------------------");
                Console.WriteLine("|     x      |        F(x)               |");
                Console.WriteLine("-------------------------------------------");

                for (double x = a; x <= b; x += h)
                {
                    try
                    {
                        double y = F(x);
                        Console.WriteLine($"| {x,10:F4} | {y,20:F10} |");
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine($"| {x,10:F4} | Ошибка: {ex.Message} |");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine($"| {x,10:F4} | Переполнение |");
                    }
                }

                Console.WriteLine("-------------------------------------------");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода данных.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Переполнение типа данных.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Общая ошибка: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}