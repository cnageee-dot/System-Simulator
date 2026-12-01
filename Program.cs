using System;
namespace New
{
    class Program
    {
        static void Main()
        {
            for (int i = 0; i <= 100; i += 10)
            {
                if (i >= 0 && i <= 20)
                {
                    Console.WriteLine($"{i}% - Initializing system");
                }
                else if (i >= 30 && i <= 50)
                {
                    System.Console.WriteLine($"{i}% - Loading kernel");
                }
                else if (i >= 60 && i <= 80)
                {
                    System.Console.WriteLine($"{i}% - Starting services");
                }
                else if (i == 90)
                {
                    System.Console.WriteLine($"{i}% - Finalizing startup");
                }
                else if (i == 100)
                {
                    System.Console.WriteLine($"{i}% - System ready");
                }

            }
            Console.WriteLine("Startup completed successfully.");


            string correctPin = "1234";
            string enteredPin;
            int attempts = 3;
            bool isAuthenticated = false;

            while (attempts > 0)
            {
                Console.WriteLine("Введите PIN-код");
                enteredPin = Console.ReadLine() ?? "";
                if (enteredPin == correctPin)
                {
                    isAuthenticated = true;
                    break;
                }
                else if (enteredPin != correctPin)
                {
                    attempts -= 1;
                    System.Console.WriteLine($"Неправильный пароль. Количество попыток осталось: {attempts}");


                }
            }
            if (isAuthenticated)
            {
                System.Console.WriteLine("Добро пожаловать.");
                int choice;
                do
                {
                    System.Console.WriteLine("========== SYSTEM MENU ==========");
                    System.Console.WriteLine("1. System information\n 2. Security status\n 3. Network status\n 4. Shutdown\n Select option: ");
                    choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            System.Console.WriteLine("System is operational");
                            break;

                        case 2:
                            System.Console.WriteLine("No threats detected");
                            break;

                        case 3:
                            System.Console.WriteLine("Network connected");
                            break;

                        case 4:
                            System.Console.WriteLine("Shutdown");
                            break;

                        default:
                            System.Console.WriteLine("Invalid option");
                            break;

                    }

                }
                while (choice != 4);
                Console.WriteLine("System shutdown completed.");
            }
            else if (!isAuthenticated)
            {
                System.Console.WriteLine("Вы вводили неправильный PIN-код 3 раза. Доступ заблокирован.");


            }


        }
    }
}