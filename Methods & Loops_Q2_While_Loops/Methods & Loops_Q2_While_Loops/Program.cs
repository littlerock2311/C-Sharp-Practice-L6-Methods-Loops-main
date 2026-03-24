////////////////While Loop////////////////

//Part 1
//Create a program that uses a while loop to print out the numbers 1 to 10 to the console.
//Hint: You can use a while loop to print out the numbers 1 to 10 to the console.
int i1 = 1;
while (i1 <= 10)
{
    Console.Write(i1 + " ");
    i1++;
}




//Part 2
//Create a program that uses a while loop to print out the numbers 10 to 1 to the console.
//Hint: You can use a while loop to print out the numbers 10 to 1 to the console.
Console.WriteLine();
int i2 = 1;
while (i2 <= 10)
{
    Console.Write((11- i2) + " "); 
    i2++;
}



//Part 3
//Create a program that uses a while loop to print out the even numbers from 1 to 10 to the console.
//Hint: You can use a while loop to print out the even numbers from 1 to 10 to the console.
Console.WriteLine();
int i3 = 1;
while (i3 <= 10)
{
    if (i3 % 2 == 0)
    {
        Console.Write(i3 + " ");
        i3++;
    }
    i3++;
}




//Part 4
//Create a program that uses a while loop to print out the odd numbers from 1 to 10 to the console.
//Hint: You can use a while loop to print out the odd numbers from 1 to 10 to the console.
Console.WriteLine();
int i4 = 1;
while (i4 <= 10)
{
    if (i4 % 2 != 0)
    {
        Console.Write(i4 + " ");
        i4++;
    }
    i4++;
}



//Part 5
//Write a C# Sharp program that takes a number as input and print its multiplication table.
//Hint: You can use a while loop to print out the multiplication table of a number.
//Test Data:
//Enter the number: 5
//Expected Output:
//5 * 0 = 0
//5 * 1 = 5
//5 * 2 = 10
//5 * 3 = 15
//....
//5 * 10 = 50
Console.WriteLine("Enter a number to print its mutiplication table: ");
int mulNum = Convert.ToInt32(Console.ReadLine());
int i5 = 0;
while (i5 <= 10)
{
    Console.WriteLine(mulNum + " * " + i5 + " = " + (5 * i5));
    i5++;
}




//Part 6
//Write a C# Sharp program that takes a number as input and print its factorial.
//Hint: You can use a while loop to calculate the factorial of a number.
//Test Data:
//Enter the number: 5
//Expected Output:
//The factorial of 5 is: 120
Console.WriteLine("Enter a number to calculate its factorial: ");
int factNum = Convert.ToInt32(Console.ReadLine());
int i6 = 1;
double factResult = 1;
while (i6 <= factNum)
{
    factResult = factResult * factNum;
    i6++;
}
Console.WriteLine("The factorial of the number is: " + factResult);





//Part 7
//Write a C# Sharp program that takes a number as input and print the series 1+2+3+ ... +n = sum
//Hint: You can use a while loop to calculate the sum of a series.
//Test Data:
//Enter the number: 5
//Expected Output:
//1 + 2 + 3 + 4 + 5 = 15
Console.WriteLine("Enter a number to print the series: ");
int seriesNum = Convert.ToInt32(Console.ReadLine());
int i7 = 1;
int seriesResult = 0;
Console.WriteLine();
while (i7 <= seriesNum)
{
    seriesResult += i7;
    if (i7 < seriesNum)
    {
        Console.Write(i7 + " + ");
    }
    else
    {
        Console.Write(i7);
    }
    i7++;
}
Console.WriteLine(" = " +  seriesResult);








//Part 8
//Write a program in C# Sharp to display the multiplication table horizontally from 1 to n.
//Hint: You can use conseol.write to print out the multiplication table horizontally.
//Test Data:
//Input upto the table number starting from 1 : 8
//Expected Output:
//Multiplication table from 1 to 8
//1x1 = 1, 2x1 = 2, 3x1 = 3, 4x1 = 4, 5x1 = 5, 6x1 = 6, 7x1 = 7, 8x1 = 8
//...
//1x10 = 10, 2x10 = 20, 3x10 = 30, 4x10 = 40, 5x10 = 50, 6x10 = 60, 7x10 = 70, 8x10 = 80
Console.WriteLine("Enter number n to print multiplication table from 1 to n: ");
int mulTableNum = Convert.ToInt32(Console.ReadLine());
int i8 = 1;
while (i8 <= 10) // rows (1 to 10)
{
    int temp8 = 1; // reset for each row
    while (temp8 <= mulTableNum) // columns (1 to n)
    {
        Console.Write(i8 + " x " + temp8 + " = " + (i8 * temp8));
        if (temp8 <  mulTableNum)
        {
            Console.Write(", ");
        }
        temp8++;
    }
    Console.WriteLine(); // move to next row
    i8++;
}




//Part 9
//Write a program in C# Sharp to display a pattern like a right angle triangle with a number.
//Hint: You can use a while loop to print out the pattern.
//Test Data:
//Input number of rows : 3
//Expected Output:
//1
//12
//123
Console.WriteLine("Enter number of rows for the triangle: ");
int rows = Convert.ToInt32(Console.ReadLine());
int i9 = 1;
while (i9 <= rows)
{
    int temp9 = 1;
    if (temp9 <= i9)
    {
        Console.Write(temp9);
        temp9++;
    }
    Console.WriteLine();
    i9++;
}







//Part 10
//Write a program in C# Sharp to display the pattern like right angle triangle using an asterisk.
//Hint: You can use a while loop to print out the pattern.
//Test Data:
//Input number of rows : 3
//Expected Output:
//*
//**
//***
Console.WriteLine("Enter number of rows for the triangle using asterisk: ");
int rows1 = Convert.ToInt32(Console.ReadLine());
int i10 = 1;
while (i10 <= rows1)
{
    int temp10 = 1;
    if (temp10 <= 10)
    {
        Console.Write("*");
        temp10++;
    }
    Console.WriteLine();
    i10++;
}





//Part 11
//Write a program in C# Sharp to make such a pattern like a pyramid with numbers increasing by 1.
//Hint: You can use a while loop to print out the pattern.
//Test Data:
//Input number of rows : 5
//Expected Output:
//    1
//   2 3
//  4 5 6
// 7 8 9 10
//11 12 13 14 15
Console.WriteLine("Enter a number of rows of the pyramid: ");
int pyramidRows = Convert.ToInt32(Console.ReadLine());
int i11 = 1;
int number1 = 1;
while (i11 <= pyramidRows)
{
    int space = rows - i11;

    //print spaces
    while (space > 0)
    {
        Console.WriteLine(" ");
        space--;
    }

    int j = 1; // print number
    while (j <= i11)
    {
        Console.Write(number1 + " ");
        number1++;
        j++;
    }
    Console.WriteLine();
    i11++;

}


////////////////Do While Loop////////////////


//while loop: Condition is checked before the loop body runs.

//do-while loop: Loop body runs at least once before checking the condition.

//Example(Uncomment each loop type to see the difference) 


//While Loop//

//int x = 1;
//while (x < 1)
//{
//    Console.WriteLine(x);
//    x++;
//}



//Do While Loop//

//int x = 1;
//do
//{
//    Console.WriteLine(x);
//    x++;
//} while (x < 1);



