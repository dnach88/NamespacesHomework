using NamespacesHomework.HomeworkUtilities;
using NamespacesHomework.SimpleCalculator;


namespace NamespacesHomework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Calling the method for printing a message, that is passed by the User using the console input
            Console.WriteLine("Type your message here: ");
            Printer.PrintMessage("And here is your message printed by the Printer class: \n" + Console.ReadLine());



            // Declaration of variables of different types 
            int number1 = 5;
            var number2 = 10;
            const int number3 = 20;
            string name = "Petar";
            decimal savings = 50.3M;
            bool isSelected = false;




            // Arithmetic and Logical operators excersise
            Console.WriteLine("\n========== Arithmetic and Logical Operations =========================\n");

            Console.WriteLine($"The sum of {number1} and {number2} is: {number1 + number2}");
            Console.WriteLine($"The following decimal number: {savings} divided by by {number1} is equal to: {savings / number1}");
            Console.WriteLine($"Is {number1} smaller than {number2} ?: {number1 < number2}");
            Console.WriteLine($"Is {number2} equal to {savings} ?: {number1 == number2}");




            // Simple Calculator operations
            Console.WriteLine("\n========== Simple Calculator =========================\n");

            Console.WriteLine("Select one of the following operations");
            Console.WriteLine("1 - Addition");
            Console.WriteLine("2 - Subtraction");
            Console.WriteLine("3 - Multiplication");
            Console.WriteLine("4 - Division");
            Console.WriteLine("5 - Percentage calculation");

            var selectedOperation = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Type the first number: ");
            var inputNum1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Type the second number: ");
            var inputNum2 = Convert.ToInt32(Console.ReadLine());

            if (selectedOperation == 1)
            {
                SimpleCalculatorOperations.Add(inputNum1, inputNum2);
            }
            else if (selectedOperation == 2)
            {
                SimpleCalculatorOperations.Subtract(inputNum1, inputNum2);

            }
            else if (selectedOperation == 3)
            {
                SimpleCalculatorOperations.Multipliy(inputNum1, inputNum2);

            }
            else if (selectedOperation == 4)
            {
                SimpleCalculatorOperations.Divide(inputNum1, inputNum2);

            }
            else if (selectedOperation == 5)
            {
                SimpleCalculatorOperations.Percentage(inputNum1, inputNum2);
            }
            else
                Console.WriteLine("Wrong operation, please select a number between 1 and 5");
        }
    }
}
