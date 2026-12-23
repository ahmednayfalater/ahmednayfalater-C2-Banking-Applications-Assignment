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

Console.WriteLine("Welcome");