System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

const string correctPin = "1234";
int attemptsLeft = 3;
bool isAuthenticated = false;

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter PIN: ");
    string? enteredPin = Console.ReadLine();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked. Too many wrong attempts.");
    return;
}

decimal balance = 15000m;
decimal openingBalance = balance;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;
decimal dailyLimit = 10000m;
decimal depositLimit = 20000m;
const decimal minWithdrawal = 100m;
const decimal maxWithdrawal = 5000m;
int notes200 = 20;
int notes100 = 30;
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance   2. Withdraw Cash   3. Deposit Cash   4. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.WriteLine($"Your balance is: {balance:N2} EGP");
    }
    else if (choice == "2")
    {
        decimal dailyRemaining = dailyLimit - totalWithdrawn;

        Console.Write("Amount to withdraw: ");
        string? amountText = Console.ReadLine();

        if (!decimal.TryParse(amountText, out decimal amount))
        {
            Console.WriteLine("Rejected: please enter a valid number.");
        }
        else if (amount < minWithdrawal)
        {
            Console.WriteLine($"Rejected: the minimum withdrawal is {minWithdrawal:N2} EGP.");
        }
        else if (amount > maxWithdrawal)
        {
            Console.WriteLine($"Rejected: the maximum per withdrawal is {maxWithdrawal:N2} EGP.");
        }
        else if (amount % 100 != 0)
        {
            Console.WriteLine("Rejected: the amount must be a multiple of 100.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Rejected: not enough balance.");
        }
        else if (amount > dailyRemaining)
        {
            Console.WriteLine($"Rejected: daily limit exceeded. Remaining today: {dailyRemaining:N2} EGP.");
        }
        else
        {
            int notes200ToGive = (int)(amount / 200);
            if (notes200ToGive > notes200)
            {
                notes200ToGive = notes200;
            }

            decimal remaining = amount - notes200ToGive * 200;
            int notes100ToGive = (int)(remaining / 100);

            if (notes100ToGive > notes100)
            {
                Console.WriteLine("Rejected: the ATM cannot give this exact amount with the banknotes it has.");
            }
            else
            {
                balance -= amount;
                totalWithdrawn += amount;
                notes200 -= notes200ToGive;
                notes100 -= notes100ToGive;

                Console.WriteLine("Take:");
                if (notes200ToGive > 0)
                {
                    Console.WriteLine($"  {notes200ToGive} x 200");
                }
                if (notes100ToGive > 0)
                {
                    Console.WriteLine($"  {notes100ToGive} x 100");
                }
            }
        }
    }
    else if (choice == "3")
    {
        Console.Write("How many banknotes do you have? ");
        string? countText = Console.ReadLine();

        if (!int.TryParse(countText, out int noteCount) || noteCount <= 0)
        {
            Console.WriteLine("Invalid number of banknotes.");
        }
        else
        {
            decimal depositTotal = 0m;
            int accepted200 = 0;
            int accepted100 = 0;
            bool limitReached = false;

            for (int i = 1; i <= noteCount && !limitReached; i++)
            {
                Console.Write($"Banknote {i} of {noteCount}: ");
                string? noteText = Console.ReadLine();

                if (!int.TryParse(noteText, out int note) || (note != 100 && note != 200))
                {
                    Console.WriteLine("Rejected: only 100 and 200 EGP banknotes are accepted.");
                }
                else if (depositTotal + note > depositLimit)
                {
                    Console.WriteLine($"Deposit limit of {depositLimit:N2} EGP reached. No more banknotes accepted.");
                    limitReached = true;
                }
                else
                {
                    depositTotal += note;
                    if (note == 200)
                    {
                        accepted200++;
                    }
                    else
                    {
                        accepted100++;
                    }
                }
            }

            if (depositTotal == 0)
            {
                Console.WriteLine("No deposit was made.");
            }
            else
            {
                balance += depositTotal;
                totalDeposited += depositTotal;
                notes200 += accepted200;
                notes100 += accepted100;
                Console.WriteLine($"Deposited: {depositTotal:N2} EGP");
            }
        }
    }
    else if (choice == "4")
    {
        isRunning = false;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please enter 1, 2, 3 or 4.");
    }
}

Console.WriteLine();
Console.WriteLine("===== SESSION SUMMARY =====");
Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
Console.WriteLine($"Final balance   : {balance:N2} EGP");

if (balance > openingBalance)
{
    Console.WriteLine("Balance status  : Increased");
}
else if (balance < openingBalance)
{
    Console.WriteLine("Balance status  : Decreased");
}
else
{
    Console.WriteLine("Balance status  : Unchanged");
}