using System;
using ClassAssignment;

class Program
{
    static void Main()
    {
        // Instantiate NumberProcessor class
        NumberProcessor processor = new NumberProcessor();

        // Prompt user for input
        Console.Write("Enter an integer: ");
        string? input = Console.ReadLine(); // Read input as string

        // Validate input
        if (!int.TryParse(input, out int userNumber))
        {
            Console.WriteLine("Invalid input. Please enter a valid integer. ");
            return; // Exit program if input is valid
        }

        // Call void method to divide by two and display result
        processor.DivideByTwo(userNumber);

        // Demonstrate method with output parameters
        processor.DivideWithRemainder(userNumber, 3, out int quotient, out int remainder);
        Console.WriteLine($"Dividing {userNumber} by 3: Quotient = {quotient}, Remainder = {remainder}");

        // Demonstrate overloaded method
        processor.DivideWithRemainder(userNumber, out int quotient2, out int remainder2);
        Console.WriteLine($"Dividing {userNumber} by 2 (overloaded method): Quotient = {quotient2}, Remainder = {remainder2}");


        // Demonstrate static class usage
        int doubled = MathHelper.MultiplyByTwo(userNumber);
        Console.WriteLine($"Static class MultiplyByTwo result: {doubled}");
        
    }
}


