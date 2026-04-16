using _26._03;
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите задачу (1-4):");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": GeometryTask.Execute(); break;
            case "2": DepositTask.Execute(); break;
            case "3": PyramidTask.Execute(); break;
            case "4": ReverseTask.Execute(); break;
            default: Console.WriteLine("Неверный выбор"); break;
        }
    }
}

