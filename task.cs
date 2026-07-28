using System; 

class Program 
{
    static void Main() 
    { 
        double num1 = 0; 
        double num2 = 0; 
        double result = 0; 

        Console.WriteLine("Calculator Program"); 
              
        Console.Write("Enter number 1: "); 
        num1 = Convert.ToDouble(Console.ReadLine()); 

        Console.Write("Enter number 2: "); 
        num2 = Convert.ToDouble(Console.ReadLine()); 

        Console.WriteLine("+ : Add"); 
        Console.WriteLine("- : Subtract"); 
        Console.WriteLine("* : Multiply"); 
        Console.WriteLine("/ : Divide"); 
        Console.Write("Enter an option: "); 
        
        string op = Console.ReadLine(); 
      
        switch (op)
        {
            case "+":
                result = num1 + num2;
                Console.WriteLine($"Result: {num1} + {num2} = {result}");
                break;
            case "-":
                result = num1 - num2;
                Console.WriteLine($"Result: {num1} - {num2} = {result}");
                break;
            case "*":
                result = num1 * num2;
                Console.WriteLine($"Result: {num1} * {num2} = {result}");
                break;
            case "/":
            
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Console.WriteLine($"Result: {num1} / {num2} = {result}");
                }
                else
                {
                    Console.WriteLine("Error: Cannot divide by zero!");
                }
                break;
            default:
                Console.WriteLine("Invalid option selected.");
                break;
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey(); 
    }
}