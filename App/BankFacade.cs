namespace App
{
    public class BankFacade
    {
        private readonly AccountManager _accountManager = new();
        private readonly TransactionProcessor _transactionProcessor = new();
        private readonly NotificationService2 _notificationService2 = new();

        // public AccountComponent CreateSavingsAccount(string customerId, decimal initialDeposit)
        // {
        //     // var account = _accountManager.CreateSavingsAccount(customerId, initialDeposit);
        //
        //     // _notificationService2.SendNotification(
        //     //     customerId,
        //     //     $"Savings account created: {account.AccountNumber}"
        //     // );
        //
        //     return account;
        // }

        public bool ProcessDeposit(string accountNumber, decimal amount)
        {
            var success = _transactionProcessor.ProcessDeposit(accountNumber, amount);
            if (success)
            {
                _notificationService2.SendNotification(
                    GetCustomerId(accountNumber),
                    $"Deposit of {amount:C} processed to account {accountNumber}"
                );
            }

            return success;
        }

        public bool ProcessWithdrawal(string accountNumber, decimal amount)
        {
            var success = _transactionProcessor.ProcessWithdrawal(accountNumber, amount);
            if (success)
            {
                _notificationService2.SendNotification(
                    GetCustomerId(accountNumber),
                    $"Withdrawal of {amount:C} processed from account {accountNumber}"
                );
            }

            return success;
        }

        public bool ProcessTransfer(string fromAccount, string toAccount, decimal amount)
        {
            var success = _transactionProcessor.ProcessTransfer(fromAccount, toAccount, amount);
            if (success)
            {
                _notificationService2.SendNotification(
                    GetCustomerId(fromAccount),
                    $"Transfer of {amount:C} from {fromAccount} to {toAccount}"
                );
                _notificationService2.SendNotification(
                    GetCustomerId(toAccount),
                    $"Received {amount:C} from {fromAccount}"
                );
            }

            return success;
        }

        private string GetCustomerId(string accountNumber)
        {
            // In real implementation, this would query a database
            return $"Customer Id-{accountNumber.Substring(0, 5)}";
        }
    }

    internal class AccountManager
    {
        // public AccountComponent CreateSavingsAccount(string customerId, decimal initialDeposit)
        // {
        //     // var accountNumber = $"SAV-{Guid.NewGuid().ToString()[..8]}";
        //
        //     return new SavingsAccount(Guid.NewGuid(), initialDeposit,"");
        // }
    }

    internal class TransactionProcessor
    {
        public bool ProcessDeposit(string accountNumber, decimal amount)
        {
            // Actual implementation would update database

            Console.WriteLine($"Processing deposit: {amount:C} to {accountNumber}");

            return true;
        }

        public bool ProcessWithdrawal(string accountNumber, decimal amount)
        {
            // Actual implementation would update database

            Console.WriteLine($"Processing withdrawal: {amount:C} from {accountNumber}");

            return true;
        }

        public bool ProcessTransfer(string fromAccount, string toAccount, decimal amount)
        {
            // Actual implementation would update database

            Console.WriteLine($"Processing transfer: {amount:C} from {fromAccount} to {toAccount}");

            return true;
        }
    }

    internal class NotificationService2
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Notification to {recipient}: {message}");
        }
    }
}