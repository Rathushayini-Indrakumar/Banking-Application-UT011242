using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_Application
{
    internal class BankAccount
    {
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }

        private decimal _balance;
        private readonly List<string> _transactions = new List<string>();

        public BankAccount(string holder, string accNo, decimal openingBalance)
        {
            AccountHolder = holder;
            AccountNumber = accNo;
            _balance = openingBalance > 0 ? openingBalance : 0;

            _transactions.Add($"Account created with opening balance: {_balance:F2}");
        }

        public void ShowAccountDetails()
        {
            Console.WriteLine("===== ACCOUNT DETAILS =====");
            Console.WriteLine($"Account Holder Name: {AccountHolder}");
            Console.WriteLine($"Account Number     : {AccountNumber}");
            Console.WriteLine($"Current Balance    : {_balance:F2}");
        }

        public void CheckBalance()
        {
            Console.WriteLine("===== BALANCE CHECK =====");
            Console.WriteLine($"Your Current Balance: {_balance:F2}");
        }

        public void Deposit()
        {
            Console.WriteLine("===== DEPOSIT MONEY =====");
            Console.Write("Enter a deposit amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
            {
                if (depositAmount > 0)
                {
                    _balance += depositAmount;
                    Console.WriteLine($"\nDeposit successful! New balance: {_balance:F2}");

                    _transactions.Add($"Deposited: {depositAmount:F2} | New Balance: {_balance:F2}");
                }
                else
                {
                    Console.WriteLine("\nAmount must be greater than zero.");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Please enter a valid number.");
            }
        }

        public void Withdraw()
        {
            Console.WriteLine("===== WITHDRAW MONEY =====");
            Console.Write("Enter a withdrawal amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal withdrawal))
            {
                if (withdrawal > 0)
                {
                    if (withdrawal <= _balance)
                    {
                        _balance -= withdrawal;
                        Console.WriteLine($"\nWithdrawal successful! New balance: {_balance:F2}");

                        _transactions.Add($"Withdrawn: {withdrawal:F2} | New Balance: {_balance:F2}");
                    }
                    else
                    {
                        Console.WriteLine("\nInsufficient Balance...");
                    }
                }
                else
                {
                    Console.WriteLine("\nAmount must be greater than zero.");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Please enter a valid number.");
            }
        }

        public void ShowTransactions()
        {
            Console.WriteLine("===== TRANSACTION HISTORY =====");

            if (_transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
            }
            else
            {
                foreach (string t in _transactions)
                {
                    Console.WriteLine(t);
                }
            }
        }
    }
}

