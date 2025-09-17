using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming_arithmetic_expressions
{
    class example2
    {
        static void Main(string[] args)
        {
            Console.Write("Введите значение x: ");
            if (double.TryParse(Console.ReadLine(), out double x))
            {
                if (x > 0)
                {
                    double f = Math.Sqrt(x) + Math.Log(x);
                    double y = Math.Cos(2 * x);

                    Console.WriteLine($"f(x) = √x + ln(x) = {f}");
                    Console.WriteLine($"y = cos(2x) = {y}");
                }
                else
                {
                    Console.WriteLine("Ошибка: x должно быть больше 0");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: введите число");
            }
        }
    }
}

