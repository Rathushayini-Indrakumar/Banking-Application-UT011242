using System;
using System.Collections.Generic;

namespace Banking_Application
{
    internal class Program
    {
        public static int choice;

        static void Main(string[] args)
        {
            ShowWelcome();

            Console.Write("Enter User Name: ");
            string userName = Console.ReadLine();
            Console.WriteLine($"Hello! {userName}\n");

            string account_holder_name = "Kirath";
            string account_number = "8314879";
            decimal account_balance = 10000;

            BankAccount account = new BankAccount(account_holder_name, account_number, account_balance);

            Console.WriteLine("Press any key to open the Main Menu...");
            Console.ReadKey();
            Console.Clear();

            bool running = true;
            while (running)
            {
                ShowMenu();

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid Input! Please enter a number between 1 and 6.");
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        account.ShowAccountDetails();
                        break;

                    case 2:
                        account.CheckBalance();
                        break;

                    case 3:
                        account.Deposit();
                        break;

                    case 4:
                        account.Withdraw();
                        break;

                    case 5:
                        account.ShowTransactions();
                        break;

                    case 6:
                        Console.WriteLine("Thank you for using KIRA BANK. Goodbye!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please select an option from 1 to 6.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to return to Main Menu...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void ShowWelcome()
        {
            Console.WriteLine("--------------------");
            Console.WriteLine("     KIRA BANK      ");
            Console.WriteLine("--------------------");
            Console.WriteLine("      Welcome!      ");
            Console.WriteLine("--------------------");
        }

        static void ShowMenu()
        {
            Console.WriteLine("-------Menu-------");
            Console.WriteLine(" 01. View Account Details\n 02. Check Balance\n 03. Deposit Amount\n 04. Withdraw Amount\n 05. View Transaction History\n 06. Exit");
            Console.Write("Enter Your Choice: ");
        }
    }
}


