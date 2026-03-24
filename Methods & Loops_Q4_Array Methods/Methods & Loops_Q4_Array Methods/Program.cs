using System.Linq;
// ---------------------------------------------------------------------
// Question: Finding the First Element Meeting a Condition in an Array
// Write a C# program to find and display the first element greater than 50 in an integer array.
// Hint: Use the Array.Find() method with a condition-checking function (Predicate) to find the first element greater than 50 in the array.
// Define a condition-checking function that returns true if the element is greater than 50.
int[] numbers1 = { 10, 29, 35, 60, 80 };
static bool IsGreaterThan50(int number)
{
    return number > 50;
}
int result1 = Array.Find(numbers1, IsGreaterThan50);
if (result1 != 0)
{
    Console.WriteLine("First element greater than 50: " + result1);
}
else
{
    Console.WriteLine("No element greater than 50 found.");
}
// ---------------------------------------------------------------------
// Question: Find the First Element Greater Than 10
// Write a C# program that finds the first element greater than 10 in an integer array and displays it.
// Hint: Define an array of integers. Use Array.Find() method with a condition-checking function to find the first element greater than 10.
// Define a condition-checking function that returns true if the element is greater than 10.
int[] numbers2 = { 0, 2, 1, 23, 67, 90 };
int result2 = numbers2.FirstOrDefault(numbers2 => numbers2 > 10);
if (numbers2.Any(numbers2 => numbers2 > 10))
{
    Console.WriteLine("First element greater than 10: " + result2);
}

else
{
    Console.WriteLine("No match found.");
}

//---------------------------------------------------------------------
// Question: Find the First Negative Number
// Write a C# program to find the first negative number in an array of integers and display it.
// Hint: Define an array of integers. Use Array.Find() method with a condition-checking function to find the first negative number.
// Define a condition-checking function that returns true if the element is negative.
int[] numbers3 = { 0, 2, 1, 23, -67, 90 };
int result3 = numbers3.FirstOrDefault(numbers3 => (numbers3) < 0);
if (numbers3.Any(numbers3 => numbers3 < 0))
{
    Console.WriteLine("First negative element: " + result3);
}

else
{
    Console.WriteLine("No match found.");
}