using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26._03
{
    public class GeometryTask
    {
        // Главный метод, который вызывается из Main.cs
        public static void Execute()
        {
            int sideA = readInt("Введите сторону прямоугольника A: ");
            int sideB = readInt("Введите сторону прямоугольника B: ");
            int sideC = readInt("Введите сторону квадрата C: ");

            // Проверка на положительные значения
            if (!arePositive(sideA, sideB, sideC))
            {
                Console.WriteLine("Ошибка: все значения должны быть больше нуля.");
                return;
            }

            // Проверка, влезет ли хоть один квадрат
            if (!canFit(sideA, sideB, sideC))
            {
                Console.WriteLine("В прямоугольнике нельзя разместить ни одного квадрата со стороной C.");
                return;
            }

            // Расчет и вывод
            calculate(sideA, sideB, sideC);
        }

        static int readInt(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "0";
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            return -1;
        }

        static bool arePositive(int a, int b, int c)
        {
            return a > 0 && b > 0 && c > 0;
        }

        static bool canFit(int a, int

 b, int c)
        {
            return c <= a && c <= b;
        }

        static void calculate(int a, int b, int c)
        {
            int countAA = a / c;
            int countAB = b / c;
            int ttlSqrCount = countAA * countAB;

            long recAr = (long)a * b;
            long usedAr = (long)ttlSqrCount * c * c;
            long remaAr = recAr - usedAr;

            // Использование $ перед строкой позволяет вставлять переменные в { }
            Console.WriteLine($"\nКоличество размещенных квадратов: {ttlSqrCount}");
            Console.WriteLine($"Площадь незанятой части: {remaAr}");
        }
    }
}