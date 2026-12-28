using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ClassAssignment
{

    // Static class declaration — cannot be instantiated, only contains static members
    public static class MathHelper
    {
        // Static method to multiply a number by 2
        public static int MultiplyByTwo(int number)
        {
            return number * 2; // Returns the number multiplied by two
        }
    }

    // Regular class that contains methods for number operations
    public class NumberProcessor
    {
        // Void method that divides the passed integer by 2 and outputs the result
        public void DivideByTwo(int number)
        {
            int result = number / 2; // Perform integer division
            Console.WriteLine($"Result (DivideByTwo): {result}"); // Display result to console
        }

        // Method with output parameters — returns both quotient and remainder
        public void DivideWithRemainder(int number, int divisor, out int quotient, out int remainder)
        {
            quotient = number / divisor; // Calculate quotient
            remainder = number % divisor; // Calculate remainder
        }

        // Overloaded method — same name, different parameter list
        // This version divides by 2 without needing a divisor parameter
        public void DivideWithRemainder(int number, out int quotient, out int remainder)
        {
            quotient = number / 2; // Calculate quotient
            remainder = number % 2; // Calculate remainder
        }
    }

}


