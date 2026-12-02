using System;
using System.Collections.Generic;
using System.Text;

namespace ex;

internal class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set { if (Balance >= 0) Balance = value; } }

    void Deposit(int Amount) => Balance += Amount;
    void Withdraw(int Amount) => Balance -= Amount;
}
