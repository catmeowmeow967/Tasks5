using System;

namespace TasksApp5
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public string Deposit(double amount)
        {
            balance += amount;
            return $"Внесено {amount}. Текущий баланс: {balance}";
        }

        public string Withdraw(double amount)
        {
            if (amount > balance)
            {
                return "Недостаточно средств";
            }

            balance -= amount;
            return $"Снято {amount}. Текущий баланс: {balance}";
        }
    }
}