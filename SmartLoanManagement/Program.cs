using System.Globalization;



// ======================================================================================

// customer

DateOnly applicationDate = DateOnly.FromDateTime(DateTime.Now);
string unformatted = applicationDate.ToString("yyyyMMdd");

System.Console.Write("Full Name: ");
string fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Console.ReadLine().Trim().ToLowerInvariant());

System.Console.Write("Birth Date (YYYY/MM/DD) : ");
string inputDateOfBirth = Console.ReadLine();
bool isDateOfBirth = DateOnly.TryParse(inputDateOfBirth, out DateOnly birthDateResult);


System.Console.Write("Email :");
string email = Console.ReadLine().ToLowerInvariant();

System.Console.WriteLine("Email Provider :");
string emailProvider = Console.ReadLine();

System.Console.Write("National ID : ");
string nationalID = Console.ReadLine();
bool isFourteen = nationalID.Length == 14;
string protectedID = nationalID.Substring(nationalID.Length - 4);

int age = applicationDate.Year - birthDateResult.Year;
if (birthDateResult.Month > applicationDate.Month)
{
    age += 1;
}

// System.Console.Write("Application Date (DD/MM/YYYY): ");
// string applicationDateInput = Console.ReadLine();
// bool isApplicationDate = DateOnly.TryParse(applicationDateInput, out DateOnly appDateResult);

System.Console.Write("Employment Start Date (YYYY/MM/DD):");
string inputEmployementStart = Console.ReadLine();
bool isEmploymentStartDate = DateOnly.TryParse(inputEmployementStart, out DateOnly employementStartDateResult);
int employmentDuration = (applicationDate.Year - employementStartDateResult.Year) * 12;



System.Console.Write("Monthly Net Income : ");
string monthlyNetIncomeInput = Console.ReadLine();
bool isMonthlyNetIncome = decimal.TryParse(monthlyNetIncomeInput, out decimal monthlyIncomeResult);



System.Console.Write("Monthly Living Expenses : ");
string livingExpenseInput = Console.ReadLine();
bool isMonthlyLivingExpenses = decimal.TryParse(livingExpenseInput, out decimal monthlyExpensesResult);


System.Console.Write("Existing Monthly Debt Payment : ");
string debtPaymentInput = Console.ReadLine();
bool isMonthlyDebtPayment = decimal.TryParse(debtPaymentInput, out decimal monthlyDebtResult);


// financial request

System.Console.Write("Requested Financial Amount :");
string requestedAmountInput = Console.ReadLine();
bool isRequestedAmount = decimal.TryParse(requestedAmountInput, out decimal requestedAmountResult);
decimal roundRequestedAmount = Math.Round(requestedAmountResult, 2);



System.Console.Write("Financing Duration in Months :");
string durationInput = Console.ReadLine();
bool isDuration = int.TryParse(durationInput, out int durationResult);



System.Console.Write("Annual Interest Rate :");
string annualInterestRateInput = Console.ReadLine();
bool isAnnualInterestRate = decimal.TryParse(annualInterestRateInput, out decimal annulaInterestRateResult);
decimal annualInterest = annulaInterestRateResult / 100m;

decimal monthlyInterestRate = annualInterest / 12;
bool isValidID = !string.IsNullOrWhiteSpace(nationalID);

if (!isFourteen)
{
    System.Console.WriteLine("National identification number must contain exactly 14 digits.");
    return;
}

bool isValidEmail = !string.IsNullOrWhiteSpace(email) && !int.TryParse(email, out int notEmail);
bool isValidName = !string.IsNullOrWhiteSpace(fullName) || !int.TryParse(fullName, out int num);



if (applicationDate < birthDateResult)
{
    System.Console.WriteLine("Date of birth cannot be in the future.");
    return;
}

if (employementStartDateResult > applicationDate)
{
    System.Console.WriteLine("Employment start date cannot be in the future.");
    return;

}
if (employementStartDateResult < birthDateResult)
{
    System.Console.WriteLine("Employment start date cannot be earlier than the date of birth.");
    return;
}

if (monthlyIncomeResult == 0)
{
    System.Console.WriteLine("Monthly net income must be greater than zero.");
    return;
}

if (monthlyExpensesResult < 0)
{
    System.Console.WriteLine("Monthly living expenses cannot be negative.");
    return;
}
if (monthlyDebtResult < 0)
{
    System.Console.WriteLine("Existing monthly debt payments cannot be negative.");
    return;
}

if (roundRequestedAmount <= 0)
{
    System.Console.WriteLine("Requested financing amount must be greater than zero.");
    return;
}
if (durationResult < 0)
{
    System.Console.WriteLine("Financing duration must be greater than zero.");
    return;
}

if (annulaInterestRateResult < 0)
{
    System.Console.WriteLine("Annual interest rate cannot be negative.");
    return;
}

System.Console.WriteLine($"Customer reference : LN-{unformatted}-{protectedID}");
System.Console.WriteLine($"Application Date : {applicationDate}");
System.Console.WriteLine("---------------------------------------------------------------------------");
System.Console.WriteLine($"Full Name : {fullName}");
System.Console.WriteLine($"National ID : ***********{protectedID} ");
System.Console.WriteLine($"Email : {email}");
System.Console.WriteLine($"Email Provider : {emailProvider}");
System.Console.WriteLine($"Date of birth : {birthDateResult}");
System.Console.WriteLine($"Age : {age} years");
System.Console.WriteLine($"Employment start date : {employementStartDateResult}");
System.Console.WriteLine($"Employment duration : {employmentDuration} months");
System.Console.WriteLine("--------------------------------------------------------------------------");
System.Console.WriteLine($"Requested Financing : {requestedAmountResult:N2} EGP");
System.Console.WriteLine($"Financing duration : {durationResult} months");
System.Console.WriteLine($"Annual interest rate :  {annualInterest:N2} %");

// PLAN A - FLAT INTEREST 


decimal totalFlatInterest = requestedAmountResult * annualInterest * durationResult / 12;
decimal monthlyInstallmentFlatInterest = (roundRequestedAmount + totalFlatInterest) / durationResult;
decimal roundFlatInstallment = Math.Round(monthlyInstallmentFlatInterest, 2);
decimal totalRepaymentFlatInterest = roundRequestedAmount + totalFlatInterest;


// PLAN B - REDUCING BALANCE 


decimal totalReducingInterest = 0m;
decimal monthRatePlusOne = 1 + monthlyInterestRate;
decimal monthlyInstallmentReducingInterest = roundRequestedAmount * monthlyInterestRate * (decimal)Math.Pow((double)(1 + monthlyInterestRate), durationResult) /
(((decimal)Math.Pow((double)monthRatePlusOne, durationResult)) - 1);
decimal roundReducingInstallment = Math.Round(monthlyInstallmentReducingInterest, 2);
decimal totalRepaymentReducingInterest = roundRequestedAmount + totalReducingInterest;

if (monthlyInterestRate == 0)
{
    monthlyInstallmentReducingInterest = roundRequestedAmount / durationResult;
}

decimal totalInterestDiff = Math.Abs(totalFlatInterest - totalReducingInterest);
decimal monthlyInstallmentDiff = Math.Abs(roundFlatInstallment - roundReducingInstallment);
decimal totalRepaymentDiff = Math.Abs(totalRepaymentFlatInterest - totalRepaymentReducingInterest);
string lowerCost = totalRepaymentReducingInterest < totalRepaymentFlatInterest ? "Reducing Balance" :
                    totalRepaymentFlatInterest < totalReducingInterest ? "Flat Interest" :
                    "Both Are Equal";



System.Console.WriteLine("=============== FINANCIAL PLAN COMPARISON ================");
System.Console.WriteLine("EGP                      Flat Interest    Reducing Balance     Difference");
System.Console.WriteLine($"Monthly Installment :    {roundFlatInstallment:N2}         {roundReducingInstallment:N2}      {monthlyInstallmentDiff:N2}");
System.Console.WriteLine($"Total Interest :         {totalFlatInterest:N2}          {totalReducingInterest:N2}          {totalInterestDiff:N2}");
System.Console.WriteLine($"Total Repayment :        {totalRepaymentFlatInterest:N2}          {totalRepaymentReducingInterest:N2}          {totalRepaymentDiff:N2}");
System.Console.WriteLine($"Lower Total Cost:          {lowerCost} ");


// Eligibility and Risk
// debt percentage before financing.

decimal currentDebtPercentage = monthlyDebtResult / monthlyIncomeResult * 100;

// total debt after financing 
decimal totalMonthDebt = monthlyDebtResult + monthlyInstallmentReducingInterest;
decimal remainingMonthlyIncome = monthlyIncomeResult - monthlyExpensesResult - totalMonthDebt;
decimal updatedDebtPercentage = totalMonthDebt / monthlyIncomeResult * 100;
decimal disposableIncome = Math.Round(monthlyIncomeResult - monthlyExpensesResult - monthlyDebtResult, 2);

bool isValidAge = true;
bool isValidIncome = true;
bool isValidEmpDuration = true;
bool isValidFinancingDuration = true;
bool isValidFinancingAmount = true;
bool isUpdatedDebtToIncomeRatio = true;
bool isValidRemainingIncome = true;
bool empCalc = employementStartDateResult.Month - applicationDate.Month < 6;
bool ageCalc = applicationDate.Year - birthDateResult.Year < 21 || applicationDate.Year - birthDateResult.Year > 60;
decimal validMonthlyNetIncome = 5000;




if (ageCalc)
{
    isValidAge = false;
    System.Console.WriteLine("Customer age must be between 21 and 60 years.");
}
;

if (monthlyIncomeResult < validMonthlyNetIncome)
{
    isValidIncome = false;
    System.Console.WriteLine("Monthly net income must be at least 5,000.00 EGP.");
}
if (empCalc)
{
    isValidEmpDuration = false;
    System.Console.WriteLine("Employment duration must be at least 6 completed months.");
}
if (durationResult < 6 && durationResult > 60)
{
    isValidFinancingDuration = false;
    System.Console.WriteLine("Financing duration must be between 6 and 60 months.");
}
if (requestedAmountResult > 500000)
{
    isValidFinancingAmount = false;
    System.Console.WriteLine("Requested financing amount must not exceed 500,000.00 EGP.");
}
if (updatedDebtPercentage > 40)
{
    isUpdatedDebtToIncomeRatio = false;
    System.Console.WriteLine("Updated debt-to-income ratio must not exceed 40.00%.");
}

if (remainingMonthlyIncome < 2000)
{
    isValidRemainingIncome = false;
    System.Console.WriteLine("Remaining monthly income must be at least 2,000.00 EGP.");
}

bool isApproved;


if (isValidAge && isValidIncome && isValidEmpDuration && isValidFinancingDuration && isValidFinancingAmount && isUpdatedDebtToIncomeRatio && isValidRemainingIncome)
{
    isApproved = true;
}
else
{
    isApproved = false;
}

string riskLevel = "";
if (updatedDebtPercentage <= 20)
{
    riskLevel = "Low Risk";

}
else if (updatedDebtPercentage > 20 && updatedDebtPercentage <= 30)
{
    riskLevel = "Medium Risk";
}
else if (updatedDebtPercentage > 30 && updatedDebtPercentage <= 40)
{
    riskLevel = "High Risk";
}
else if (updatedDebtPercentage > 40)
{
    isApproved = false;
    riskLevel = "Unacceptable Risk";
}


if (isApproved)
{
    System.Console.WriteLine("Application Decision    : APPROVED");
}
else if (!isApproved)
{
    System.Console.WriteLine("Application Decision : NOT APPROVED");
}

System.Console.WriteLine($"Risk Level : {riskLevel}");

// approved sees a schedule, reducing balance plan 
    decimal currentBalance = requestedAmountResult;

if (isApproved)
{
    
    System.Console.WriteLine("No. Due Date - Opening Balance - Payment -  Interest  - Principal - Closing Balance");

    for (int i = 0; i <= durationResult; i++)
    {
        decimal monthlyReducingInterest = Math.Round(requestedAmountResult * monthlyInterestRate, 2);
        decimal principal = roundReducingInstallment - monthlyReducingInterest;
        decimal monthlyPrincipalRate = principal * monthlyInterestRate;
        totalReducingInterest += monthlyReducingInterest;
        decimal closingBalance = currentBalance - principal;
        System.Console.WriteLine($"{i}  {applicationDate.AddMonths(i)}  {currentBalance}  {roundReducingInstallment}  {monthlyReducingInterest}  {principal} {closingBalance}");
    }
}