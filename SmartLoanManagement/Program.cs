using System.Globalization;
using System.Runtime.Intrinsics.Arm;

string customerReference;



// ======================================================================================

// customer
System.Console.Write("Application Date (DD/MM/YYYY): ");
string applicationDateInput = Console.ReadLine();
bool isApplicationDate = DateOnly.TryParse(applicationDateInput, out DateOnly appDateResult);

bool isAppDateValid;
if (!isApplicationDate)
{
    isAppDateValid = false;

}
System.Console.Write("Full Name: ");
string fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLowerInvariant());

bool isValidName = !string.IsNullOrWhiteSpace(fullName) || !int.TryParse(fullName, out int num);


System.Console.Write("Birth Date (DD/MM/YYYY) : ");
string inputDateOfBirth = Console.ReadLine();
bool isDateOfBirth = DateOnly.TryParse(inputDateOfBirth, out DateOnly birthDateResult);

bool isBirthDateValid = isDateOfBirth;


if (appDateResult < birthDateResult)
{
    System.Console.WriteLine("Date of birth cannot be in the future.");
    return;
}


System.Console.Write("Email :");
string email = Console.ReadLine().ToLowerInvariant();

bool isValidEmail = !string.IsNullOrWhiteSpace(email) && !int.TryParse(email, out int notEmail);


System.Console.Write("National ID : ");
string nationalID = Console.ReadLine();
bool isFourteen = nationalID.Length == 14;
bool isValidID = !string.IsNullOrWhiteSpace(nationalID);
if (!isFourteen)
{
    System.Console.WriteLine("National identification number must contain exactly 14 digits.");
    return;
}

string protectedID = nationalID.Substring(nationalID.Length - 4);
System.Console.WriteLine("***********" + protectedID);







// employment and income 

System.Console.Write("Employment Date :");
string inputEmployementStart = Console.ReadLine();
bool isEmploymentStartDate = DateOnly.TryParse(inputEmployementStart, out DateOnly employementStartDateResult);
bool isValidEmpDate = isEmploymentStartDate;

if (employementStartDateResult > appDateResult)
{
    System.Console.WriteLine("Employment start date cannot be in the future.");
    return;

}
if (employementStartDateResult < birthDateResult)
{
    System.Console.WriteLine("Employment start date cannot be earlier than the date of birth.");
    return;
}



System.Console.Write("Monthly Net Income : ");
string monthlyNetIncomeInput = Console.ReadLine();
bool isMonthlyNetIncome = decimal.TryParse(monthlyNetIncomeInput, out decimal monthlyIncomeResult);
bool isIncomeValid = isMonthlyNetIncome;


if (monthlyIncomeResult == 0)
{
    System.Console.WriteLine("Monthly net income must be greater than zero.");
    return;
}

System.Console.Write("Monthly Living Expenses : ");
string livingExpenseInput = Console.ReadLine();
bool isMonthlyLivingExpenses = decimal.TryParse(livingExpenseInput, out decimal monthlyExpensesResult);
bool isExpensesValid = isMonthlyLivingExpenses;

if (monthlyExpensesResult < 0)
{
    System.Console.WriteLine("Monthly living expenses cannot be negative.");
    return;
}

System.Console.Write("Existing Monthly Debt Payment : ");
string debtPaymentInput = Console.ReadLine();
bool isMonthlyDebtPayment = decimal.TryParse(debtPaymentInput, out decimal monthlyDebtResult);
bool IsMonthDebtValid = isMonthlyDebtPayment;

if (monthlyDebtResult < 0)
{
    System.Console.WriteLine("Existing monthly debt payments cannot be negative.");
    return;
}

// financial request

System.Console.Write("Requested Financial Amount :");
string requestedAmountInput = Console.ReadLine();
bool isRequestedAmount = decimal.TryParse(requestedAmountInput, out decimal requestedAmountResult);
decimal roundRequestedAmount = Math.Round(requestedAmountResult, 2);
bool isAmountValid = isRequestedAmount;

if (roundRequestedAmount <= 0)
{
    System.Console.WriteLine("Requested financing amount must be greater than zero.");
    return;
}
;

System.Console.Write("Financing Duration in Months :");
string durationInput = Console.ReadLine();
bool isDuration = int.TryParse(durationInput, out int durationResult);
bool isDurationValid = isDuration;

if (durationResult < 0)
{
    System.Console.WriteLine("Financing duration must be greater than zero.");
    return;
}


System.Console.Write("Annual Interest Rate :");
string annualInterestRateInput = Console.ReadLine();
bool isAnnualInterestRate = decimal.TryParse(annualInterestRateInput, out decimal annulaInterestRateResult);
decimal annualInterest = annulaInterestRateResult / 100m;
bool isInterestValid = isAnnualInterestRate;

if (annulaInterestRateResult < 0)
{
    System.Console.WriteLine("Annual interest rate cannot be negative.");
    return;
}
decimal monthlyInterestRate = annualInterest / 12;

decimal disposableIncome = Math.Round(monthlyIncomeResult - monthlyExpensesResult - monthlyDebtResult, 2);
decimal debtPercentage = monthlyDebtResult / monthlyIncomeResult * 100;
// decimal newInstallment = 0m;
// decimal totalMonthDebt = monthlyDebtResult + newInstallment;
// decimal remainingMonthlyIncome = monthlyIncomeResult - monthlyExpensesResult - totalMonthDebt;

// PLAN A - FLAT INTEREST 

// P = requested loan amount (roundRequestedAmount)
// n = duration in months (durationResult)
// r = monthly interest rate = (annualRatePercent / 100m) / 12m

decimal totalFlatInterest = requestedAmountResult * annualInterest * durationResult / 12;
decimal monthlyInstallmentFlatInterest = (roundRequestedAmount + totalFlatInterest) / durationResult;
decimal roundFlatInstallment = Math.Round(monthlyInstallmentFlatInterest, 2);
decimal totalRepaymentFlatInterest = roundRequestedAmount + totalFlatInterest;


// PLAN B - REDUCING BALANCE 
// payment is the monthly interest 
decimal totalReducingInterest = Convert.ToInt32(roundRequestedAmount * monthlyInterestRate);
decimal monthRatePlusOne = 1 + monthlyInterestRate;
decimal monthlyInstallmentReducingInterest = roundRequestedAmount * monthlyInterestRate * (decimal)Math.Pow((double)(1 + monthlyInterestRate), durationResult) /
(((decimal)Math.Pow((double)monthRatePlusOne, durationResult)) - 1);
decimal roundReducingInstallment = Math.Round(monthlyInstallmentReducingInterest, 2);
decimal totalRepaymentReducingInterest = roundRequestedAmount + totalReducingInterest;

if (monthlyInterestRate == 0)
{
    monthlyInstallmentReducingInterest = roundRequestedAmount / durationResult;
}

decimal totalInterestDiff =  Math.Abs(totalFlatInterest - totalReducingInterest);
decimal monthlyInstallmentDiff = Math.Abs(roundFlatInstallment - roundReducingInstallment);
decimal totalRepaymentDiff = Math.Abs(totalRepaymentFlatInterest - totalRepaymentReducingInterest);
string lowerCost = totalRepaymentReducingInterest < totalRepaymentFlatInterest ? "Reducing Balance" :
                    totalRepaymentFlatInterest < totalReducingInterest ? "Flat Interest" :
                    "Both Are Equal";

System.Console.WriteLine("FINANCIAL PLAN COMPARISON");
System.Console.WriteLine("EGP                      Flat Interest    Reducing Balance     Difference");
System.Console.WriteLine($"Monthly Installment :    {roundFlatInstallment:N2}         {roundReducingInstallment:N2}      {monthlyInstallmentDiff:N2}");
System.Console.WriteLine($"Total Interest :         {totalFlatInterest:N2}          {totalReducingInterest:N2}          {totalInterestDiff:N2}");
System.Console.WriteLine($"Total Repayment :        {totalRepaymentFlatInterest:N2}          {totalRepaymentReducingInterest:N2}          {totalRepaymentDiff:N2}"); 
System.Console.WriteLine($"Lower Total Cost:          {lowerCost} ");
