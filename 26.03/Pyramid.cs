using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26._03
{
    public class PyramidTask
    {
        public static void Execute()
        {
            
                Console.Write("Введите число A: ");
                int numberA = int.Parse(Console.ReadLine());

                Console.Write("Введите число B (B > A): ");
                int numberB = int.Parse(Console.ReadLine());

                if (numberA < numberB)
                {
                    //ядро программы
                    corePyramid(numberA, numberB);
                }
                else
                {
                    Console.WriteLine("А больше B, а должно быть меньше");
                }
        }

            static void corePyramid(int start, int end)
            {
                for (int current = start; current <= end; current++)
                {
                    for (int count = 0; count < current; count++)
                    {

                        Console.Write(current + " ");

                    }

                    Console.WriteLine();
                }
            }
        }
    }
