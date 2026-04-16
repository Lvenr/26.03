using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26._03
{
    using System;

    class ReverseTask
    {
        public static void Execute()
        {
            Console.Write("введите целое число: ");
            string input = Console.ReadLine();

            
            if (int.TryParse(input, out int number) && number > 0)
            {
                string res = ReverseWithSystemMethods(input);
                Console.WriteLine($"\nрезультат: {res}");
            }
            else
            {

                Console.WriteLine("\nчисло должно быть положительным");

            }
        }

        static string ReverseWithSystemMethods(string originalText)
        {
            //строка -> массив
            char[] charArray = originalText.ToCharArray();
            Array.Reverse(charArray);

            return new string(charArray);
        }
    }
}
