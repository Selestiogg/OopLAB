using System;
using OopLAB.Labs.Lab4.Task_2_4_1;
using OopLAB.Labs.Lab4.Task_2_4_2;

namespace OopLAB.Labs.Lab4
{
    public class Lab4Demo
    {
        public static void Run()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           ЛАБОРАТОРНАЯ РАБОТА 4: ИНКАПСУЛЯЦИЯ         ║");
            Console.WriteLine("║                    Вариант 2                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            while (true)
            {
                Console.WriteLine("\n=== ВЫБЕРИТЕ ЗАДАНИЕ ===");
                Console.WriteLine("1. Задание 2.4.1 - Абстрактные классы");
                Console.WriteLine("2. Задание 2.4.2 - Интерфейсы");
                Console.WriteLine("3. Запустить все задания");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Demo_2_4_1.Run();
                        break;
                    case "2":
                        Console.Clear();
                        Demo_2_4_2.Run();
                        break;
                    case "3":
                        Console.Clear();
                        Demo_2_4_1.Run();
                        Console.WriteLine("\n\n");
                        Demo_2_4_2.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
