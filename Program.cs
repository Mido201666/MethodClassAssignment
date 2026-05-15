// Class that contains the math method
class MathOperations
{
    // Void method: squares the first number, displays the second
    public void ProcessNumbers(int firstNumber, int secondNumber)
    {
        // Perform math operation on the first integer (squaring it)
        int squared = firstNumber * firstNumber;

        // Display the result of the math operation
        Console.WriteLine($"{firstNumber} squared = {squared}");

        // Display the second integer to the screen
        Console.WriteLine($"Second number: {secondNumber}");
    }
}

// Main program class
class Program
{
    static void Main(string[] args)
    {
        // Step 2: Instantiate the MathOperations class
        MathOperations math = new MathOperations();

        // Step 3: Call the method passing two numbers positionally
        math.ProcessNumbers(4, 7);

        // Step 4: Call the method specifying parameters by name
        math.ProcessNumbers(firstNumber: 6, secondNumber: 10);
    }
}