System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

// ----- Input (12 values, in this order) -----
Console.Write("Application date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

Console.Write("Full name: ");
string fullName = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine()!.Trim().ToLower());

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!.Trim();

Console.Write("Email: ");
string email = Console.ReadLine()!.Trim().ToLower();

Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
decimal monthlyIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly living expenses: ");
decimal livingExpenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Existing monthly debt payments: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!);

Console.Write("Requested amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!);

Console.Write("Duration in months: ");
int durationMonths = int.Parse(Console.ReadLine()!);

Console.Write("Annual interest rate (18 means 18%): ");
decimal annualRate = decimal.Parse(Console.ReadLine()!);

// ----- Validation (first problem wins) -----
bool isIdValid = nationalId.Length == 14;
for (int i = 0; i < nationalId.Length && isIdValid; i++)
{
    if (nationalId[i] < '0' || nationalId[i] > '9')
    {
        isIdValid = false;
    }
}

string errorMessage = "";

if (!isIdValid)
{
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else if (dateOfBirth > applicationDate)
{
    errorMessage = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate > applicationDate)
{
    errorMessage = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate < dateOfBirth)
{
    errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyIncome <= 0)
{
    errorMessage = "Error: Monthly net income must be greater than zero.";
}
else if (livingExpenses < 0)
{
    errorMessage = "Error: Monthly living expenses cannot be negative.";
}
else if (existingDebt < 0)
{
    errorMessage = "Error: Existing monthly debt payments cannot be negative.";
}
else if (requestedAmount <= 0)
{
    errorMessage = "Error: Requested financing amount must be greater than zero.";
}
else if (durationMonths <= 0)
{
    errorMessage = "Error: Financing duration must be greater than zero.";
}
else if (annualRate < 0)
{
    errorMessage = "Error: Annual interest rate cannot be negative.";
}

if (errorMessage != "")
{
    Console.WriteLine(errorMessage);
    return;
}

// ----- Customer information -----
string lastFourDigits = nationalId.Substring(10);
string maskedId = new string('*', 10) + lastFourDigits;
string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + lastFourDigits;
string emailProvider = email.Substring(email.IndexOf('@') + 1);

int ageYears = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    ageYears--;
}

int employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12
                       + applicationDate.Month - employmentStartDate.Month;
if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

Console.WriteLine();
Console.WriteLine($"Customer Reference    : {customerReference}");
Console.WriteLine($"Application Date      : {applicationDate:dd/MM/yyyy}");
Console.WriteLine($"Full Name             : {fullName}");
Console.WriteLine($"National ID           : {maskedId}");
Console.WriteLine($"Email                 : {email}");
Console.WriteLine($"Email Provider        : {emailProvider}");
Console.WriteLine($"Date of Birth         : {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age                   : {ageYears} years");
Console.WriteLine($"Employment Start Date : {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration   : {employmentMonths} months");