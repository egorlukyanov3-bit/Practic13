using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПР13
{
    internal class Program
    {
        static int GetPowerOfFive(long n)
        {
            if (n == 1)
            {
                return 0;
            }

            if (n % 5 != 0)
            {
                return -1;
            }

            int subResult = GetPowerOfFive(n / 5);

            if (subResult == -1)
            {
                return -1;
            }
            return subResult + 1;
        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка выполнения программы. {ex.Message}");
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.Title = "Практическая работа №13";
            Console.Write("Здравствуйте.");

            try
            {
                Console.Write("Введите натуральное число N: ");
                string input = Console.ReadLine();

                if (!long.TryParse(input, out long n))
                {
                    throw new ArgumentException("Число N должно быть натуральным (больше или равно 1).");
                }
                int result = GetPowerOfFive(n);

                if (result != -1)
                {
                    Console.WriteLine($"Число {n} является {result}-й степенью числа 5.");
                }
                else
                {
                    Console.WriteLine($"Результат: {result} (число {n} не является степенью числа 5.)");
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
            Console.ReadKey();
        }
    }
}