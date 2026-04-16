using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26._03
{
    using System;

    class DepositTask
    {
        public static void Execute()
        {

            Console.Write("Введите ежемесячный процент от 0 до 25: ");

            //парсинг
            if (double.TryParse(Console.ReadLine(), out double userPercent))
            {

                if (userPercent > 0 && userPercent < 25)
                {

                    //рассчет
                    CalculateDeposit(userPercent);

                }
                else
                {
                    Console.WriteLine("\nошибка. диапозон числа 0-25");
                }
            }
            else
            {

                Console.WriteLine("\nввод не является числом");

            }
        }

        //---------------------рассчет вклада--------------------------
        static void CalculateDeposit(double percentP)
        {

            double current = 10000.0;
            double target = 11000.0;
            int months = 0;

            while (current <= target)
            {

                current += current * (percentP / 100);
                months++;

            }

            //вывод
            Console.WriteLine($"Количество месяцев K: {months}");
            Console.WriteLine($"Итоговый размер вклада S: {current} руб.");

        }
    }
}
