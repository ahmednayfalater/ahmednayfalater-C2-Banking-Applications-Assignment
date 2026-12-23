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
        Console.WriteLine("Withdraw is not ready yet.");
    }
    else if (choice == "3")
    {
        Console.WriteLine("Deposit is not ready yet.");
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

Console.WriteLine("Goodbye.");