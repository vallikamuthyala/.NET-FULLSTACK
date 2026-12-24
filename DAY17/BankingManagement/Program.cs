using System;
using System.Collections.Generic;

class BankAccount
{
    // Instance fields: each object has its own copy.
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive = true;
    private string pin = "";

    // Static fields: shared by every BankAccount object.
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    // Constants and readonly field.
    public const decimal MINIMUM_BALANCE = 500m;
    public const decimal MAXIMUM_WITHDRAWAL = 25000m;
    public readonly DateTime accountCreatedDate;

    private readonly List<string> transactions = new List<string>();

    public BankAccount()
    {
        accountCreatedDate = DateTime.Now;
    }

    public void CreateAccount()
    {
        Console.WriteLine("\n--- Create Bank Account ---");

        while (true)
        {
            accountNumber = Program.ReadLong("Enter a unique account number: ");
            if (ValidateAccountNumber(accountNumber) &&
                Program.FindAccount(accountNumber) == null)
                break;

            Console.WriteLine("Invalid or already-used account number. Try again.");
        }

        Console.Write("Enter account holder name: ");
        accountHolderName = Console.ReadLine() ?? "";

        age = Program.ReadInt("Enter age: ");

        while (true)
        {
            Console.Write("Enter gender initial (M/F/O): ");
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (input.Length == 1 && "MFO".Contains(input))
            {
                gender = input[0];
                break;
            }
            Console.WriteLine("Please enter M, F, or O.");
        }

        Console.WriteLine("Choose account type: 1. Savings  2. Current  3. Salary");
        int typeChoice = Program.ReadInt("Enter choice: ");
        switch (typeChoice)
        {
            case 1:
                accountType = "Savings";
                break;
            case 2:
                accountType = "Current";
                break;
            case 3:
                accountType = "Salary";
                break;
            default:
                Console.WriteLine("Invalid choice. Savings account selected by default.");
                accountType = "Savings";
                break;
        }

        while (true)
        {
            Console.Write("Set a 4-digit sample PIN: ");
            pin = Console.ReadLine() ?? "";
            if (pin.Length == 4 && int.TryParse(pin, out _))
                break;
            Console.WriteLine("PIN must contain exactly 4 digits.");
        }

        balance = 0m;
        isActive = true;
        totalAccounts++;
        Console.WriteLine("Account created successfully. Account number: " + accountNumber);
        Console.WriteLine("Deposit money to maintain the minimum balance of Rs. 500.");
    }

    public bool VerifyPin()
    {
        int attempts = 0;
        while (attempts < 3)
        {
            Console.Write("Enter account PIN: ");
            string enteredPin = Console.ReadLine() ?? "";
            if (enteredPin == pin)
            {
                Console.WriteLine("Authentication successful.");
                break; // Stop PIN verification after success.
            }

            attempts++;
            Console.WriteLine("Incorrect PIN. Attempts remaining: " + (3 - attempts));
        }

        if (attempts == 3)
        {
            Console.WriteLine("Account Temporarily Locked.");
            isActive = false;
            return false;
        }
        return true;
    }

    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Warning: This account is inactive.");
            return;
        }

        if (amount > 0)
        {
            decimal previousBalance = balance;
            UpdateBalance(ref balance, amount);
            AddTransaction("Deposit", amount, previousBalance);
            totalTransactions++;
            Console.WriteLine($"Deposited Rs. {amount:F2}. Updated balance: Rs. {balance:F2}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Warning: This account is inactive.");
            return;
        }

        // Nested if-else validation as required.
        if (amount > 0)
        {
            if (amount <= MAXIMUM_WITHDRAWAL)
            {
                if (balance >= amount)
                {
                    if (balance - amount >= MINIMUM_BALANCE)
                    {
                        decimal previousBalance = balance;
                        balance -= amount;
                        AddTransaction("Withdrawal", amount, previousBalance);
                        totalTransactions++;
                        Console.WriteLine($"Withdrawal successful. Remaining balance: Rs. {balance:F2}");
                    }
                    else
                    {
                        Console.WriteLine("The remaining balance must be at least Rs. 500.");
                    }
                }
                else
                {
                    Console.WriteLine("Insufficient balance.");
                }
            }
            else
            {
                Console.WriteLine("Maximum withdrawal per transaction is Rs. 25,000.");
            }
        }
        else
        {
            Console.WriteLine("Withdrawal amount must be greater than zero.");
        }
    }

    public decimal CheckBalance()
    {
        return balance;
    }

    public void DisplayAccountDetails()
    {
        if (!isActive)
            Console.WriteLine("Warning: This account is inactive or temporarily locked.");

        Console.WriteLine("\n========== BANK ACCOUNT DETAILS ==========");
        Console.WriteLine("Bank Name          : " + bankName);
        Console.WriteLine("Account Number     : " + accountNumber);
        Console.WriteLine("Account Holder     : " + accountHolderName);
        Console.WriteLine("Age / Gender       : " + age + " / " + gender);
        Console.WriteLine("Account Type       : " + accountType);
        Console.WriteLine($"Balance            : Rs. {balance:F2}");
        Console.WriteLine("Account Status     : " + (isActive ? "Active" : "Inactive / Locked"));
        Console.WriteLine("Customer Category  : " + GetCustomerCategory());
        Console.WriteLine("Created Date       : " + accountCreatedDate);
        Console.WriteLine("===========================================");
    }

    public void AddTransaction(string type, decimal amount, decimal previousBalance)
    {
        string record =
            $"ID: {totalTransactions + 1} | Type: {type} | Amount: Rs. {amount:F2} | " +
            $"Date: {DateTime.Now} | Previous: Rs. {previousBalance:F2} | Remaining: Rs. {balance:F2}";
        transactions.Add(record);
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");
        if (transactions.Count == 0)
        {
            Console.WriteLine("No successful transactions found.");
            return;
        }

        foreach (string transaction in transactions)
        {
            Console.WriteLine(transaction);
        }
    }

    public void CalculateInterest()
    {
        decimal rate = accountType switch
        {
            "Savings" => 4.0m,
            "Current" => 0m,
            "Salary" => 3.5m,
            _ => 0m
        };

        decimal interest = Program.CalculateAnnualInterest(balance, rate);
        Console.WriteLine($"Annual interest rate: {rate}%");
        Console.WriteLine($"Annual interest on current balance: Rs. {interest:F2}");
        Console.WriteLine($"Original balance remains unchanged: Rs. {balance:F2}");

        decimal projectedBalance = balance;
        Console.WriteLine("\nProjected balance for next 5 years (compound interest):");
        for (int year = 1; year <= 5; year++)
        {
            projectedBalance += projectedBalance * rate / 100m;
            Console.WriteLine($"Year {year}: Rs. {projectedBalance:F2}");
        }

        Console.Write("\nDo you also want to calculate sample loan details? (Y/N): ");
        if ((Console.ReadLine() ?? "").Trim().ToUpper() == "Y")
        {
            decimal principal = Program.ReadDecimal("Enter loan amount: ");
            decimal loanRate = Program.ReadDecimal("Enter annual interest rate (%): ");
            int years = Program.ReadInt("Enter duration in years: ");

            Program.CalculateLoanDetails(principal, loanRate, years,
                out decimal totalInterest, out decimal totalRepayment, out decimal monthlyInstallment);

            Console.WriteLine($"Total interest: Rs. {totalInterest:F2}");
            Console.WriteLine($"Total repayment: Rs. {totalRepayment:F2}");
            Console.WriteLine($"Monthly installment: Rs. {monthlyInstallment:F2}");
        }
    }

    public string GetCustomerCategory()
    {
        if (balance >= 100000m)
            return "Platinum";
        else if (balance >= 50000m)
            return "Gold";
        else if (balance >= 10000m)
            return "Silver";
        else
            return "Regular";
    }

    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active.");
            return;
        }

        if (receiver == this)
        {
            Console.WriteLine("You cannot transfer money to the same account.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be greater than zero.");
            return;
        }

        if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance or minimum balance rule violated.");
            return;
        }

        decimal senderPrevious = balance;
        decimal receiverPrevious = receiver.balance;

        balance -= amount;
        receiver.balance += amount;

        AddTransaction("Transfer Sent to " + receiver.accountNumber, amount, senderPrevious);
        receiver.AddTransaction("Transfer Received from " + accountNumber, amount, receiverPrevious);
        totalTransactions++;

        Console.WriteLine("Transfer completed successfully.");
        Console.WriteLine($"Your remaining balance: Rs. {balance:F2}");
    }

    public static void DisplayBankName()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("       " + bankName.ToUpper());
        Console.WriteLine("       BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");
    }

    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n========== BANK STATISTICS ==========");
        Console.WriteLine("Bank Name          : " + bankName);
        Console.WriteLine("Total Accounts     : " + totalAccounts);
        Console.WriteLine("Total Transactions : " + totalTransactions);
        Console.WriteLine("=====================================");
    }

    public static void DisplayMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("       BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");
        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Exit");
        Console.WriteLine("====================================");
    }

    public static bool ValidateAccountNumber(long number)
    {
        return number > 0;
    }

    public static void UpdateBalance(ref decimal currentBalance, decimal amount)
    {
        currentBalance += amount;
    }
}

class Program
{
    private static readonly List<BankAccount> accounts = new List<BankAccount>();

    static void Main()
    {
        Console.Clear();
        BankAccount.DisplayBankName();

        Console.WriteLine("\nThis is a practice application. Use sample details and a sample PIN only.");
        Console.WriteLine("Create two accounts first so that fund transfer can be tested.");
        BankAccount firstAccount = new BankAccount();
        firstAccount.CreateAccount();
        accounts.Add(firstAccount);

        BankAccount secondAccount = new BankAccount();
        secondAccount.CreateAccount();
        accounts.Add(secondAccount);

        DemonstrateConsoleRead();

        int choice;
        do
        {
            BankAccount.DisplayMenu();
            choice = ReadInt("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    BankAccount newAccount = new BankAccount();
                    newAccount.CreateAccount();
                    accounts.Add(newAccount);
                    break;

                case 2:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        ProcessMultipleDeposits(account);
                    break;
                }

                case 3:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        account.Withdraw(ReadDecimal("Enter withdrawal amount: "));
                    break;
                }

                case 4:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        Console.WriteLine($"Available balance: Rs. {account.CheckBalance():F2}");
                    break;
                }

                case 5:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        account.DisplayAccountDetails();
                    break;
                }

                case 6:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        account.DisplayTransactions();
                    break;
                }

                case 7:
                {
                    BankAccount? account = GetAuthenticatedAccount();
                    if (account != null)
                        account.CalculateInterest();
                    break;
                }

                case 8:
                {
                    BankAccount? sender = GetAuthenticatedAccount();
                    if (sender != null)
                    {
                        long receiverNumber = ReadLong("Enter receiver account number: ");
                        BankAccount? receiver = FindAccount(receiverNumber);
                        if (receiver == null)
                            Console.WriteLine("Receiver account not found.");
                        else
                            sender.TransferAmount(receiver, ReadDecimal("Enter transfer amount: "));
                    }
                    break;
                }

                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                case 10:
                    Console.WriteLine("Thank you for using ABC Bank. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid menu option. Please choose 1 to 10.");
                    break;
            }

            if (choice == 10)
                break; // Exit the banking menu.

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
            Console.WriteLine();

        } while (choice != 10); // do-while displays menu at least once.

        Console.WriteLine("Press any key to close the application.");
        Console.ReadKey();
    }

    public static BankAccount? FindAccount(long number)
    {
        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
                return account;
        }
        return null;
    }

    private static BankAccount? GetAuthenticatedAccount()
    {
        long number = ReadLong("Enter account number: ");
        BankAccount? account = FindAccount(number);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return null;
        }

        if (!account.isActive)
        {
            Console.WriteLine("This account is inactive or temporarily locked.");
            return null;
        }

        return account.VerifyPin() ? account : null;
    }

    private static void ProcessMultipleDeposits(BankAccount account)
    {
        int count = ReadInt("How many deposit amounts do you want to enter? ");
        for (int i = 1; i <= count; i++)
        {
            Console.Write($"Enter deposit amount {i}: ");
            string input = Console.ReadLine() ?? "";

            // continue skips invalid amounts and proceeds to the next amount.
            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount. Skipping this entry.");
                continue;
            }

            account.Deposit(amount);
        }
    }

    public static decimal CalculateAnnualInterest(decimal balance, decimal rate)
    {
        // balance and rate are passed by value; original balance is not modified.
        decimal interest = balance * rate / 100m;
        return interest;
    }

    public static void CalculateLoanDetails(decimal principal, decimal rate, int years,
        out decimal totalInterest, out decimal totalRepayment, out decimal monthlyInstallment)
    {
        if (principal <= 0 || rate < 0 || years <= 0)
        {
            totalInterest = 0;
            totalRepayment = 0;
            monthlyInstallment = 0;
            Console.WriteLine("Invalid loan details.");
            return;
        }

        totalInterest = principal * rate * years / 100m;
        totalRepayment = principal + totalInterest;
        monthlyInstallment = totalRepayment / (years * 12);
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;
            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    public static long ReadLong(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (long.TryParse(Console.ReadLine(), out long value))
                return value;
            Console.WriteLine("Please enter a valid account number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value))
                return value;
            Console.WriteLine("Please enter a valid amount.");
        }
    }

    private static void DemonstrateConsoleRead()
    {
        Console.Write("\nConsole.Read() demonstration - enter one character: ");
        int characterValue = Console.Read();
        Console.WriteLine($"\nInteger/Unicode value of the entered character: {characterValue}");

        // Consume the remaining characters on that input line.
        Console.ReadLine();
    }
}

