using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NamespacesHomework.SimpleCalculator
{
    public static class SimpleCalculatorOperations
    {
        public static void Add(int number1, int number2) 
        {
            Console.WriteLine("The result is: " + (number1 + number2));
        }

        public static void Subtract(int number1, int number2)
        {
            Console.WriteLine("The result is: " + (number1 - number2));
        }

        public static void Multipliy(int number1, int number2)
        {
            Console.WriteLine("The result is: " + (number1 * number2));
        }

        public static void Divide(int number1, int number2)
        {
            Console.WriteLine("The result is: " + (number1 / number2));
        }

        public static void Percentage(int number1, int number2)
        {
            Console.WriteLine("The result is: " + ((number1 * number2) / 100) + "%");
        }
    }
}
