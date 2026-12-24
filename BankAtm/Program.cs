
using System.Collections;
using System.Globalization;

// ================= Customer Authentication ==================

int correctPassword = 1234;
int inputTries = 3;
int attemptsLeft = 3;

while (inputTries > 0)
{
    Console.WriteLine("Enter PIN: ");
    string userPasswordInput = Console.ReadLine();
    bool checkPinInput = int.TryParse(userPasswordInput, out int result);
    bool isValid = true;
    if (checkPinInput)
    {
        if (result == correctPassword)
        {
            isValid = true;
        }
        else if (result != correctPassword)
        {
            isValid = false;
            attemptsLeft--;
        }
    }
    else if (!checkPinInput)
    {
        isValid = false;
        attemptsLeft--;
    }


    if (!isValid && attemptsLeft != 0)
    {
        Console.WriteLine($"Invalid/Wrong PIN, Attempts left: {attemptsLeft}");
        inputTries--;

    }
    else if (!isValid && attemptsLeft == 0)
    {
        System.Console.WriteLine("Too many attempts, access blocked!");
        break;
    }
    else if (isValid)
    {


        //  ==============  ATM Services ===============
        decimal openingBalance = 15_000m;
        decimal balance = 15_000m;
        string userOperationChoice = "";
        bool isValidOperationChoice;
        // daily limit & notes amount for withdrawal
        decimal dailyLimit = 10_000m;
        int notes200s = 20;
        int notes100s = 30;
        decimal totalWithdrawn = 0m;
        // deposit vars
        decimal totalDeposited = 0m;
        string balanceState = "";

        //  if (balance < openingBalance)
        // {
        //     balanceState = "Decreased";
        // } else if ( balance > openingBalance)
        // {
        //     balanceState = "Increased";
        // } else if (balance == openingBalance)
        // {
        //     balanceState = "No changes committed";
        // }


        while (userOperationChoice != "4")

        {
            string menu = "1. Check Balance 2. Withdraw Cash 3. Deposit Cash 4. Exit";

            Console.WriteLine($"{menu}");

            userOperationChoice = Console.ReadLine().Trim();

            if (userOperationChoice is not ("1" or "2" or "3" or "4"))
            {
                isValidOperationChoice = false;
            }
            else
            {
                isValidOperationChoice = true;
            }

            if (!isValidOperationChoice)
            {

                System.Console.WriteLine("Please enter a valid choice");
            }
            else if (isValidOperationChoice)
            {
                switch (userOperationChoice)

                {

                    case "1":

                        Console.WriteLine($"Your balance is {balance:N2} EGP");

                        break;

                    case "2":

                        // ========== WITHDRAWAL ============

                        if (notes100s == 0 && notes200s == 0)
                        {
                            System.Console.WriteLine("The ATM machine is out of cash for now, try again later.");
                        }
                        else
                        {

                            while (notes200s > 0 || notes100s > 0)
                            {

                                Console.Write("Enter amount to withdraw: ");
                                string withdrawlAmountInput = Console.ReadLine();

                                bool checkWithdrawalAmount = int.TryParse(withdrawlAmountInput, out int withdrawResult);
                                bool withdrawalPossibility = true;
                                bool isMultipleof100 = withdrawResult % 100 == 0;
                                bool rangeOfWithdraw = withdrawResult <= 5000 && withdrawResult >= 100;
                                bool isInBalanceLimit = withdrawResult <= balance;
                                int numberOf200Taken = withdrawResult / 200;
                                int remaining100s = withdrawResult % 200;
                                int numberOf100Taken = remaining100s / 100;
                                bool isInDailyLimit = withdrawResult <= dailyLimit;
                                totalWithdrawn = numberOf100Taken * 100 + numberOf200Taken * 200;



                                if (checkWithdrawalAmount)
                                {
                                    if (!isInBalanceLimit)
                                    {
                                        System.Console.WriteLine($"Not enough balance amount: {balance:N2} EGP");
                                        withdrawalPossibility = false;

                                    }
                                    else if (!rangeOfWithdraw)
                                    {
                                        System.Console.WriteLine("Enter amount in range 5000 EGP to 100 EGP");
                                        withdrawalPossibility = false;
                                    }
                                    else if (!isInDailyLimit)
                                    {
                                        System.Console.WriteLine($"The amount exceeds your daily limit, please enter an amount less than or equal to: {dailyLimit:N2} EGP");
                                        withdrawalPossibility = false;
                                    }
                                    else if (!isMultipleof100)
                                    {
                                        System.Console.WriteLine("Please enter a multiple of 100:");
                                        withdrawalPossibility = false;

                                    }



                                    if (numberOf200Taken > notes200s)
                                    {
                                        numberOf200Taken = notes200s;
                                        // the rest amount left to withdraw in 100s
                                        int withdrawAmountLeft = withdrawResult - (numberOf200Taken * 200);
                                        numberOf100Taken = withdrawAmountLeft / 100;
                                    }
                                    if (numberOf100Taken > notes100s)
                                    {
                                        System.Console.WriteLine("ATM is out of cash, please try again later");
                                        withdrawalPossibility = false;

                                    }



                                    if (withdrawalPossibility)
                                    {
                                        notes200s -= numberOf200Taken;
                                        notes100s -= numberOf100Taken;
                                        dailyLimit -= withdrawResult;
                                        balance -= withdrawResult;

                                        System.Console.WriteLine($"Withdrawal done successfully your notes are: {numberOf200Taken}\n of 200 EGP notes and {numberOf100Taken} of 100 EGP notes, your balance is {balance:N2} EGP \n your daily withdrawal limit is updated to: {dailyLimit:N2} EGP");
                                        break;

                                    }


                                }
                                else
                                {
                                    System.Console.WriteLine("Please enter a valid number");
                                }

                            }
                        }

                        break;

                    case "3":

                        Console.WriteLine("Enter amount to deposit: ");
                        string depositAmount = Console.ReadLine();

                        bool checkDepositAmount = int.TryParse(depositAmount, out int depositResult);

                        if (checkDepositAmount)

                        {
                            // ============= DEPOSIT ==============
                            // limit per one deposit
                            decimal depositLimit = 20_000;
                            bool acceptBanknote;


                            if (depositResult == 200 || depositResult == 100)
                            {
                                acceptBanknote = true;

                                if (totalDeposited < depositLimit)
                                {
                                    balance += depositResult;


                                    if (acceptBanknote)
                                    {
                                        if (depositResult == 200)
                                        {
                                            notes200s++;
                                        }
                                        else if (depositResult == 100)
                                        {
                                            notes100s++;
                                        }
                                        totalDeposited += depositResult;
                                        System.Console.WriteLine($"Total deposited {totalDeposited:N2} EGP, your balance {balance:N2}");
                                    }
                                    else if (!acceptBanknote)
                                    {
                                        System.Console.WriteLine("Deposit rejected, No deposit was made");

                                    }

                                }
                                else if (totalDeposited == depositLimit)
                                {
                                    acceptBanknote = false;
                                    System.Console.WriteLine("You have reached the limit of deposit today");
                                }
                            }
                            else
                            {
                                acceptBanknote = false;
                                System.Console.WriteLine("Deposit rejected, No deposit was made");

                            }
                        }
                        else
                        {
                            System.Console.WriteLine("Enter a banknote of 200 EGP or 100 EGP only");
                        }
                        break;

                    case "4":
                        if (balance < openingBalance)
                        {
                            balanceState = "Decreased";
                        }
                        else if (balance > openingBalance)
                        {
                            balanceState = "Increased";
                        }
                        else
                        {
                            balanceState = "No changes committed";
                        }
                        //  ============== session summary =============
                        System.Console.WriteLine("========= SESSION SUMMARY========");
                        System.Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
                        System.Console.WriteLine($"Total Withdrawn : {totalWithdrawn}  EGP");
                        System.Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
                        System.Console.WriteLine($"Final balance   : {balance:N2} EGP");
                        System.Console.WriteLine($"Balance state   : {balanceState}.");
                        return;





                }

            }

        }

        return;

    }
}


