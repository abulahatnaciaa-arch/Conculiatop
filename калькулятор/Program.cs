using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace калькулятор
{
    internal class Program
    {

        static int AddNumbers()
        {
            Console.WriteLine("Введите первое число");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            Console.WriteLine($"Результат сложения {num1} + {num2} = {sum}");
            return sum;
        }

        static int SubNumbers()
        {
            Console.WriteLine("Введите первое число");
            int num12 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int num22 = Convert.ToInt32(Console.ReadLine());
            int sub = num12 - num22;
            Console.WriteLine($"Результат вычитания {num12} - {num22} = {sub}");
            return sub;
        }

        static void MultNumbers()
        {
            Console.WriteLine("введите первое число");
            int num11 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int num21 = Convert.ToInt32(Console.ReadLine());
            int mult = (num11 * num21);
            Console.WriteLine($"результат деления {num11} * {num21} = {mult}");
            
            
        }

        static void DivisionNumbers()
        {
            Console.WriteLine("введите первое число");
            int num1d = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int num2d = Convert.ToInt32(Console.ReadLine());
            int div = (num1d % num2d);
            Console.WriteLine($"результат деления {num1d} : {num2d} = {div}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("сложение двух чисел");
            AddNumbers();
            Console.WriteLine("вычитания двух чисел");
            SubNumbers();

            Console.WriteLine("умножение двух чисел");
            MultNumbers();
            Console.WriteLine("деление двух чисел");
            DivisionNumbers();
        }
    }
}
