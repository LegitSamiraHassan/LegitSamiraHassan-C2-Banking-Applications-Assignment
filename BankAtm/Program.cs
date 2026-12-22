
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
        while (userOperationChoice != "4")

        {
            string menu = "1. Check Balance 2. Withdraw Cash 3. Deposit Cash 4. Exit";

            Console.WriteLine($"{menu}, please choose the number of the operation:");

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



                        Console.Write("Enter amount to withdraw: ");

                        string withdrawlAmount = Console.ReadLine();

                        bool checkWithdrawalAmount = int.TryParse(withdrawlAmount, out int withdrawResult);

                        if (checkWithdrawalAmount)

                        {

                            System.Console.WriteLine("withdrawal amount");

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

    }









    return;

}


