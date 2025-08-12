// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

public interface ITransactionProcessor
{
  void Process(Transaction transaction);
}

public class BankTransferProcessor : ITransactionProcessor
{
  public void Process(Transaction transaction)
  {
    Console.WriteLine($"[Bank Transfer] Processing {transaction.Amount:C} for {transaction.Category}.");
  }
}

public class MobileMoneyProcessor : ITransactionProcessor
{
  public void Process(Transaction transaction)
  {
    Console.WriteLine($"[Mobile Money] Processing {transaction.Amount:C} for {transaction.Category}.");
  }
}


public class CryptoWalletProcessor : ITransactionProcessor
{
  public void Process(Transaction transaction)
  {
    Console.WriteLine($"[CryptoWallet] Processing {transaction.Amount:C} for {transaction.Category}.");
  }
}


public class Account
{
  public string? AccountNumber { get; private set; }

  public decimal Balance { get; protected set; }

  public Account(string accountNumber, decimal initialBalance)
  {
    AccountNumber = accountNumber;
    Balance = initialBalance;

  }

  public virtual void ApplyTransaction(Transaction transaction)
  {
    Balance -= transaction.Amount;
    Console.WriteLine($"Trnsaction applied. New Balance : {Balance:C}");
  }
}

public sealed class SavingsAccount : Account
{

  public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance)
  {
    
  }
  public override void ApplyTransaction(Transaction transaction)
  {
    if (transaction.Amount > Balance)
    {
      Console.WriteLine("Insufficient funds");
    }
    else
    {
      Balance -= transaction.Amount;
      Console.WriteLine($"Transaction of {transaction.Amount:C} applied. New balance: {Balance:C}");
    }
  }
}


public class FinanceApp
{
  private List<Transaction> _transactions = new List<Transaction>();

  public void Run()
  {
    // Create a savingsAccount
    SavingsAccount mySavingsAccount = new SavingsAccount("11037486", 169.85m);


    // Create 3 Trnasactions
    Transaction tr1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
    Transaction tr2 = new Transaction(2, DateTime.Now, 160m, "Utilities");
    Transaction tr3 = new Transaction(1, DateTime.Now, 150m, "Entertainment");

    // iii. Use processors to process each transaction
    ITransactionProcessor mobileMoneyProcessor = new MobileMoneyProcessor();
    ITransactionProcessor bankTransferProcessor = new BankTransferProcessor();
    ITransactionProcessor cryptoWalletProcessor = new CryptoWalletProcessor();


    mobileMoneyProcessor.Process(tr1);
    bankTransferProcessor.Process(tr2);
    cryptoWalletProcessor.Process(tr3);

    // iv. Apply each transaction to the SavingsAccount
    mySavingsAccount.ApplyTransaction(tr1);
    mySavingsAccount.ApplyTransaction(tr2);
    mySavingsAccount.ApplyTransaction(tr3);


    // v.Add all transactions to _transactions
    _transactions.Add(tr1);
    _transactions.Add(tr2);
    _transactions.Add(tr3);

    Console.WriteLine("\nAll Transactions Recorded:");
    foreach (var t in _transactions)
    {
      Console.WriteLine($"{t.Id} | {t.Date} | {t.Amount:C} | {t.Category}");
    }
  }
}

public class Program
{
  public static void Main(string[] args)
  {
    FinanceApp app = new FinanceApp();
    app.Run();
  }
}