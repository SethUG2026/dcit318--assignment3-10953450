using System;
using System.Collections.Generic;
using Question1_FinanceApp.Models;
using Question1_FinanceApp.Accounts;
using Question1_FinanceApp.Processors;

namespace Question1_FinanceApp
{
    public class FinanceApp
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public void Run()
        {
            var account = new SavingsAccount("ACC123", 1000m);

            var t1 = new Transaction(1, DateTime.Now, 100m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 200m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 50m, "Entertainment");

            new MobileMoneyProcessor().Process(t1);
            account.ApplyTransaction(t1);
            _transactions.Add(t1);

            new BankTransferProcessor().Process(t2);
            account.ApplyTransaction(t2);
            _transactions.Add(t2);

            new CryptoWalletProcessor().Process(t3);
            account.ApplyTransaction(t3);
            _transactions.Add(t3);
        }

        public static void Main()
        {
            new FinanceApp().Run();
        }
    }
}
