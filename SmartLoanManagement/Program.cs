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

string separator = new string('=', 94);
string line = new string('-', 94);

Console.WriteLine();
Console.WriteLine(separator);
Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(separator);
Console.WriteLine($"{"Customer Reference",-36}: {customerReference}");
Console.WriteLine($"{"Application Date",-36}: {applicationDate:dd/MM/yyyy}");
Console.WriteLine(line);
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"{"Full Name",-36}: {fullName}");
Console.WriteLine($"{"National ID",-36}: {maskedId}");
Console.WriteLine($"{"Email",-36}: {email}");
Console.WriteLine($"{"Email Provider",-36}: {emailProvider}");
Console.WriteLine($"{"Date of Birth",-36}: {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"{"Age",-36}: {ageYears} years");
Console.WriteLine($"{"Employment Start Date",-36}: {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"{"Employment Duration",-36}: {employmentMonths} months");

// ================= Story 2.3: Financing plans =================
decimal monthlyRate = annualRate / 100m / 12m;

// Flat interest plan
decimal flatTotalInterest = Math.Round(requestedAmount * annualRate / 100m * durationMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = requestedAmount + flatTotalInterest;
decimal flatInstallment = Math.Round(flatTotalRepayment / durationMonths, 2, MidpointRounding.AwayFromZero);

// Reducing balance plan: installment
decimal reducingInstallment;
if (monthlyRate == 0)
{
    reducingInstallment = Math.Round(requestedAmount / durationMonths, 2, MidpointRounding.AwayFromZero);
}
else
{
    decimal growthFactor = 1m;
    for (int month = 1; month <= durationMonths; month++)
    {
        growthFactor *= 1 + monthlyRate;
    }

    reducingInstallment = Math.Round(requestedAmount * monthlyRate * growthFactor / (growthFactor - 1), 2, MidpointRounding.AwayFromZero);
}

// Reducing balance plan: walk through the schedule to get the total interest
decimal openingBalance = requestedAmount;
decimal reducingTotalInterest = 0m;
decimal finalPayment = 0m;

for (int month = 1; month <= durationMonths; month++)
{
    decimal monthInterest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal payment = reducingInstallment;

    if (month == durationMonths)
    {
        payment = openingBalance + monthInterest;
        finalPayment = payment;
    }

    decimal principalPart = payment - monthInterest;
    reducingTotalInterest += monthInterest;
    openingBalance -= principalPart;
}

decimal reducingTotalRepayment = requestedAmount + reducingTotalInterest;

decimal installmentDifference = Math.Abs(flatInstallment - reducingInstallment);
decimal interestDifference = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerCostPlan;
if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}

// ================= Story 2.2: Financial assessment =================
decimal disposableIncome = monthlyIncome - livingExpenses - existingDebt;
decimal currentDebtRatio = existingDebt / monthlyIncome * 100m;
decimal totalDebtAfter = existingDebt + reducingInstallment;
decimal updatedDebtRatio = totalDebtAfter / monthlyIncome * 100m;
decimal remainingIncome = monthlyIncome - livingExpenses - totalDebtAfter;

// ================= Output =================
Console.WriteLine();
Console.WriteLine(line);
Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"{"Financing Amount",-36}: {requestedAmount:N2} EGP");
Console.WriteLine($"{"Financing Duration",-36}: {durationMonths} months");
Console.WriteLine($"{"Annual Interest Rate",-36}: {annualRate:N2}%");

Console.WriteLine();
Console.WriteLine(line);
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"{"Monthly Net Income",-36}: {monthlyIncome:N2} EGP");
Console.WriteLine($"{"Monthly Living Expenses",-36}: {livingExpenses:N2} EGP");
Console.WriteLine($"{"Existing Monthly Debt Payments",-36}: {existingDebt:N2} EGP");
Console.WriteLine($"{"Disposable Income Before Financing",-36}: {disposableIncome:N2} EGP");
Console.WriteLine($"{"Current Debt-to-Income Ratio",-36}: {currentDebtRatio:N2}%");
Console.WriteLine($"{"Total Monthly Debt After Financing",-36}: {totalDebtAfter:N2} EGP");
Console.WriteLine($"{"Updated Debt-to-Income Ratio",-36}: {updatedDebtRatio:N2}%");
Console.WriteLine($"{"Remaining Monthly Income",-36}: {remainingIncome:N2} EGP");

Console.WriteLine();
Console.WriteLine(line);
Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine($"{"EGP",-24}{"Flat Interest",18}{"Reducing Balance",20}{"Difference",16}");
Console.WriteLine($"{"Monthly Installment",-24}{flatInstallment,18:N2}{reducingInstallment,20:N2}{installmentDifference,16:N2}");
Console.WriteLine($"{"Total Interest",-24}{flatTotalInterest,18:N2}{reducingTotalInterest,20:N2}{interestDifference,16:N2}");
Console.WriteLine($"{"Total Repayment",-24}{flatTotalRepayment,18:N2}{reducingTotalRepayment,20:N2}{repaymentDifference,16:N2}");
Console.WriteLine();
Console.WriteLine($"{"Lower Total Cost",-36}: {lowerCostPlan}");

// ================= Story 2.4: Eligibility and risk =================
const int minAge = 21;
const int maxAge = 60;
const decimal minIncome = 5000m;
const int minEmploymentMonths = 6;
const int minDuration = 6;
const int maxDuration = 60;
const decimal maxAmount = 500000m;
const decimal maxDebtRatio = 40m;
const decimal minRemainingIncome = 2000m;

int rejectionCount = 0;
string rejectionReasons = "";

if (ageYears < minAge || ageYears > maxAge)
{
    rejectionCount++;
    rejectionReasons += "  - Customer age must be between 21 and 60 years.\n";
}

if (monthlyIncome < minIncome)
{
    rejectionCount++;
    rejectionReasons += "  - Monthly net income must be at least 5,000.00 EGP.\n";
}

if (employmentMonths < minEmploymentMonths)
{
    rejectionCount++;
    rejectionReasons += "  - Employment duration must be at least 6 completed months.\n";
}

if (durationMonths < minDuration || durationMonths > maxDuration)
{
    rejectionCount++;
    rejectionReasons += "  - Financing duration must be between 6 and 60 months.\n";
}

if (requestedAmount > maxAmount)
{
    rejectionCount++;
    rejectionReasons += "  - Requested financing amount must not exceed 500,000.00 EGP.\n";
}

if (updatedDebtRatio > maxDebtRatio)
{
    rejectionCount++;
    rejectionReasons += "  - Updated debt-to-income ratio must not exceed 40.00%.\n";
}

if (remainingIncome < minRemainingIncome)
{
    rejectionCount++;
    rejectionReasons += "  - Remaining monthly income must be at least 2,000.00 EGP.\n";
}

bool isApproved = rejectionCount == 0;

string riskLevel;
if (updatedDebtRatio <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDebtRatio <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDebtRatio <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

Console.WriteLine();
Console.WriteLine(line);
Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"{"Risk Classification",-36}: {riskLevel}");

if (isApproved)
{
    Console.WriteLine($"{"Application Decision",-36}: APPROVED");
}
else
{
    Console.WriteLine($"{"Application Decision",-36}: REJECTED");
    Console.WriteLine("Rejection Reasons:");
    Console.Write(rejectionReasons);
}


// ================= Story 2.5: Repayment schedule =================
if (isApproved)
{
    Console.WriteLine($"{"First Payment Date",-36}: {applicationDate.AddMonths(1):dd/MM/yyyy}");
    Console.WriteLine($"{"Final Payment Date",-36}: {applicationDate.AddMonths(durationMonths):dd/MM/yyyy}");

    Console.WriteLine();
    Console.WriteLine(line);
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine($"{"No.",-5}{"Due Date",-12}{"Opening Balance",18}{"Payment",14}{"Interest",12}{"Principal",14}{"Closing Balance",18}");

    decimal scheduleBalance = requestedAmount;

    for (int month = 1; month <= durationMonths; month++)
    {
        DateTime dueDate = applicationDate.AddMonths(month);
        decimal interest = Math.Round(scheduleBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment = reducingInstallment;

        if (month == durationMonths)
        {
            payment = scheduleBalance + interest;
        }

        decimal principal = payment - interest;
        decimal closingBalance = scheduleBalance - principal;

        Console.WriteLine($"{month,-5}{dueDate,-12:dd/MM/yyyy}{scheduleBalance,18:N2}{payment,14:N2}{interest,12:N2}{principal,14:N2}{closingBalance,18:N2}");

        scheduleBalance = closingBalance;
    }
}

Console.WriteLine(separator);

