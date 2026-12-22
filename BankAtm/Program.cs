
int correctPassword = 1234;
int inputTries = 3;
int attemptsLeft = 3;
while (inputTries > 0)
{
    Console.WriteLine("Please enter your password: ");
    string userPasswordInput = Console.ReadLine();
    bool userInput = int.TryParse(userPasswordInput, out int result);
    bool isValid = true;
    if (userInput)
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
    else if (!userInput)
    {
        isValid = false;
        attemptsLeft--;
    }


    if (!isValid && attemptsLeft != 0)
    {
        Console.WriteLine($"Invalid/Wrong password, remaining attempts: {attemptsLeft}");
        inputTries--;

    }
    else if (!isValid && attemptsLeft == 0)
    {
        System.Console.WriteLine("Too many attempts, access blocked!");
        break;
    }
    else if (isValid)
    {
        System.Console.WriteLine("Menu");
        return;
    }


}