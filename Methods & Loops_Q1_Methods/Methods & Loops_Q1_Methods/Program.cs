//---------------------------------------------------------------------
// Part 1: Displaying a Welcome Message
// Create a user-defined function to display a welcome message.
// Hint: Define a function named DisplayWelcomeMessage() that prints the welcome message to the console.
using System.Xml.Serialization;

void DisplayWelcomeMessage()
{
    Console.WriteLine("Welcome!");
}
DisplayWelcomeMessage();

//---------------------------------------------------------------------
// Part 2: Personalized Welcome Message
// Create a user-defined function with parameters to personalize a welcome message.
// Hint: Define a function named PersonalizedWelcomeMessage() that takes a name as a parameter and prints a personalized welcome message to the console.
Console.WriteLine("Enter name: ");
string name = Console.ReadLine();
void PersonalizedWelcomeMessage(string name)
{
    Console.WriteLine($"Welcome, {name}! ");
}
PersonalizedWelcomeMessage(name);
//---------------------------------------------------------------------
// Part 3: Calculating the Sum of Two Numbers
// Create a user-defined function to calculate the sum of two numbers.
// Hint: Define a function named CalculateSum() that takes two parameters, adds them, and returns the result.
Console.WriteLine("Enter 2 numbers to calculate the sum: ");
int num1 = Convert.ToInt32(Console.ReadLine());
int num2 = Convert.ToInt32(Console.ReadLine());
int  CalculateSum(int num1, int num2)
{
    int sum = num1 + num2;
    return sum;
}
int sum1 = CalculateSum(num1, num2);
Console.WriteLine($"The sum of 2 numbers is: {sum1}");
//---------------------------------------------------------------------
// Part 4: Counting Spaces in a String
// Create a user-defined function to count the number of spaces in a string.
// Hint: Define a function named CountSpaces() that takes a string as a parameter, counts the number of spaces, and returns the count.
Console.WriteLine("Enter a string to counting the spaces: ");
string spaceString = Console.ReadLine();
int CountSpaces(string spaceString)
{
    int spaceCount = 0;
    for (int i = 0; i <  spaceString.Length; i++)
    {
        if (spaceString[i] == ' ')
        {
            spaceCount++;
        }
    }
    return spaceCount;
}
int spaceCount = CountSpaces(spaceString);
Console.WriteLine($"The number of spaces in the string is {spaceCount}");

//---------------------------------------------------------------------
// Part 5: Calculating the Sum of Elements in an Array
// Create a user-defined function to calculate the sum of elements in an array.
// Hint: Define a function named CalculateArraySum() that takes an array as a parameter, calculates the sum of its elements, and returns the sum.
int[] sumArray = { 6, 7, 7, 6, 4, 3 };
int CalculateArraySum(int[] sumArray)
{
    int sum = 0;
    for (int i = 0; i < sumArray.Length; i++)
    {
        sum += sumArray[i];
    }
    return sum;
}
int sum2 = CalculateArraySum(sumArray);
Console.WriteLine($"The sum of the elements int the array is: {sum2}");

//---------------------------------------------------------------------
// Part 6: Swapping Two Integer Numbers
// Create a user-defined function to swap two integer numbers.
// Hint: Define a function named SwapNumbers() that takes two integer parameters, swaps their values, and prints the updated values to the console.
Console.WriteLine("Enter 2 numbers to swap the value: ");
int numSwap1 = Convert.ToInt32(Console.ReadLine());
int numSwap2 = Convert.ToInt32(Console.ReadLine());
static (int numSwapped1, int numSwapped2) SwapNumbers(int numSwap1, int numSwap2)
{
    int temp = numSwap1;
    numSwap1 = numSwap2;
    numSwap2 = temp;
    return (numSwap1, numSwap2);
}
SwapNumbers(numSwap1, numSwap2);
Console.WriteLine($"After being swapped, the first number is {numSwap1}, the second number is {numSwap2}");
//---------------------------------------------------------------------
// Part 7: Calculating Exponentiation
// Create a user-defined function to calculate the result of raising an integer number to another.
// Hint: Define a function named CalculateExponent() that takes two integer parameters (base and exponent), calculates the result, and prints it to the console.
Console.WriteLine("Enter the base and the exponent: ");
int base1 = Convert.ToInt32(Console.ReadLine());
int exponent1 = Convert.ToInt32(Console.ReadLine());
void CalculateExponent(int base1, int exponent)
{
    double exResult = Math.Pow(base1, exponent);
    Console.WriteLine($"The exponential result is {exResult}");
}
CalculateExponent(base1, exponent1);
//---------------------------------------------------------------------
// Part 8: Displaying the Fibonacci Sequence
// Create a user-defined function to display the Fibonacci sequence up to a specified number of terms.
// Hint: Define a function named DisplayFibonacciSequence() that takes an integer parameter (number of terms), calculates and prints the Fibonacci sequence to the console.
Console.WriteLine("Enter the number of terms of the Fibonacci sequence: ");
int termsNum = Convert.ToInt32(Console.ReadLine());
void DisplayFibonacciSequence(int termsNum)
{
    Console.WriteLine();
    int fiboNum1 = 0;
    int fiboNum2 = 1;
    for (int i = 0; i < termsNum; i++)
    {
        Console.Write(fiboNum1 + " ");
        int nextNum = fiboNum1 + fiboNum2;
        fiboNum1 = fiboNum2;
        fiboNum2 = nextNum;
    }
}
DisplayFibonacciSequence(termsNum);
//---------------------------------------------------------------------
// Part 9: Checking Prime Numbers
// Create a user-defined function to check whether a number is prime or not.
// Hint: Define a function named CheckPrimeNumber() that takes an integer parameter, checks if it's prime, and prints the result to the console.
Console.WriteLine("Enter a number to checl if it is prime or not: ");
int primeCheck = Convert.ToInt32(Console.ReadLine());
void CheckPrimeNumber(int primeCheck)
{
    bool isPrime = true;
    for (int i = 1; i <= primeCheck / 2; i++)
    {
        if (primeCheck % i == 0)
        {
            isPrime = false;
            break;
        }
    }
    if (isPrime)
    {
        Console.WriteLine("The number is prime.");
    }
    else
    {
        Console.WriteLine("The number is not prime.");
    }
}
CheckPrimeNumber(primeCheck);
//---------------------------------------------------------------------
// Part 10: Calculating the Sum of Individual Digits
// Create a user-defined function to calculate the sum of individual digits of a given number.
// Hint: Define a function named CalculateDigitSum() that takes an integer parameter, calculates the sum of its digits, and prints the result to the console.
Console.WriteLine("Enter a number to calculate the sum of individual digits: ");
double digitsNum = Convert.ToDouble(Console.ReadLine());
void CalculateDigitSum(double digitsSum)
{
    string numInString = Convert.ToString(digitsSum);
    int sum = 0;
    for (int i = 0; i < numInString.Length; i++)
    {
        sum += numInString[i];
    }
    Console.WriteLine($"The sum of the individual digits of the number is: {sum}");
}
CalculateDigitSum(digitsNum);
//---------------------------------------------------------------------
// Part 11: Testing Named Parameters in C#
// Write a C# program that defines a method called "DisplayInfo" that takes two parameters: "name" and "age".
// Use named parameters to call the "DisplayInfo" method with the parameter values "name"="John" and "age"=30.
// Hint: Define the method "DisplayInfo" with parameters "name" and "age", then call it using named parameters.
Console.WriteLine("Enter the name and the age for display: ");
string nameDisplay = Console.ReadLine();
int ageDisplay = Convert.ToInt32(Console.ReadLine());
void DisplayInfo(string name,  int age)
{
    Console.WriteLine($"{name} is {age} years old.");
}
DisplayInfo(name : nameDisplay, age: ageDisplay);
//---------------------------------------------------------------------
// Part 12: Testing Out Parameters in C#
// Write a C# program that defines a method called "GetSquareRoot" that calculates the square root of a number.
// Use an out parameter to return the square root of a given number.
// Hint: Define the method "GetSquareRoot" with an out parameter to store the result.
Console.WriteLine("Enter a number to calculate its square root: ");
double sqNum = Convert.ToDouble(Console.ReadLine());
double result;
static void GetSquareRoot(double sqNum, out double squareRoot)
{
    squareRoot = Math.Sqrt(sqNum);
}
GetSquareRoot(sqNum, out result);
Console.WriteLine($"The square root of the number is {result}");

//---------------------------------------------------------------------
// Part 13: Testing Default or Optional Parameters in C#
// Write a C# program that defines a method called "GreetUser" with two parameters: "name" and "greetingMessage".
// Set the default value of "greetingMessage" to "Hello".
// Call the "GreetUser" method with only the "name" parameter provided.
// Hint: Define the method "GreetUser" with a default value for one of its parameters.
Console.WriteLine("Enter a name to make a greeting: ");
string greetName = Console.ReadLine();
string greetMessage = Console.ReadLine();
void GreetUser (string name, string message = "Hello")
{
    Console.WriteLine(message + ", " + name);
}
GreetUser(greetName, greetMessage);
