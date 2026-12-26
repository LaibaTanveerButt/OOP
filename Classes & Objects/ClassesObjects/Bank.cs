using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.ClassesObjects
{
    internal class Bank
    {
        private int AccountNumber;
        private string Name;
        private int balance;

        public Bank(int AccountNumber, string Name, int balance)
        {
            this.AccountNumber = AccountNumber;
            this.Name = Name;
            this.balance = balance;
        }

        public void Deposit(int amount)
        {
            balance = balance + amount;
            Console.WriteLine($"Amount {amount} deposited in account {AccountNumber} , balance is {balance}");
        }

        public void Withdraw(int amount)
        {
            balance = balance - amount;
            Console.WriteLine($"Amount {amount} deposited in account {AccountNumber} , balance is {balance}");
        }
    }
}
