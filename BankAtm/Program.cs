
using System.Collections;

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

        int balance = 15_000;
        string userOperationChoice = "";
        bool isValidOperationChoice;
        // daily limit & notes amount for withdrawal
        int dailyLimit = 10_000;
        int notes200s = 20;
        int notes100s = 30;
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



                                if (checkWithdrawalAmount)
                                {
                                    if (!isInBalanceLimit)
                                    {
                                        System.Console.WriteLine("Not enough balance amount: " + balance + " EGP");
                                        withdrawalPossibility = false;

                                    }
                                    else if (!rangeOfWithdraw)
                                    {
                                        System.Console.WriteLine("Enter amount in range 5000 EGP to 100 EGP");
                                        withdrawalPossibility = false;
                                    }
                                    else if (!isInDailyLimit)
                                    {
                                        System.Console.WriteLine("The amount exceeds your daily limit, please enter an amount less than or equal to: " + dailyLimit + " EGP");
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

                                        System.Console.WriteLine($"Withdrawal done successfully your notes are: {numberOf200Taken}\n of 200 EGP notes and {numberOf100Taken} of 100 EGP notes, your balance is {balance} EGP \n your daily withdrawal limit is updated to: {dailyLimit} EGP");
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

                            System.Console.WriteLine("deposit mount");

                        }

                        break;

                    case "4":

                        return;





                }

            }

        }









        return;

    }
}


