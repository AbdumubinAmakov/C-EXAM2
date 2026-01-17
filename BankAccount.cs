namespace C_EXAM2;

public class BankAccount
{
    private int _accountId;
    private decimal _balance;
    private bool _isFrozen;

    
    public string OwnerName { get; set; }

    
    public BankAccount(int accountId, string ownerName, decimal balance)
    {
        _accountId = accountId;
        OwnerName = ownerName;
        _balance = balance;
        _isFrozen = false;
    }
    public void Deposit(decimal amount)
    {
        if (_isFrozen)
        {
            Console.WriteLine("Ҳисоб махкам аст!");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Маблағ нодуруст аст!");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Пул гузошта шуд. Баланс: {_balance}");
    }

    
    public void Withdraw(decimal amount)
    {
        if (_isFrozen)
        {
            Console.WriteLine("Ҳисоб махкам аст!");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Маблағ нодуруст аст!");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Пул кофӣ нест!");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Пул гирифта шуд. Баланс: {_balance}");
    }

    
    public void FreezeAccount()
    {
        _isFrozen = true;
        Console.WriteLine("Ҳисоб махкам шуд.");
    }

    
    public void UnfreezeAccount()
    {
        _isFrozen = false;
        Console.WriteLine("Ҳисоб кушода шуд.");
    }
}
