while (true)
{
    Console.WriteLine("Enter first number (or 'exit' to quit): ");
    string input = Console.ReadLine();
    if (input.ToLower() == "exit") break;

    int num1 = Convert.ToInt32(input);
    Console.WriteLine("Enter second number: ");

    string input2 = Console.ReadLine();
 
    int num2 = Convert.ToInt32(input2);

    Console.WriteLine("Enter operation (+, -, *, /): ");
        string op = Console.ReadLine();

    if (op == "+")
    {
        int addnum = 0;
        addnum = num1 + num2;
        Console.WriteLine("Result: " + addnum);
    }
    else if (op == "-")
    {
        int subnum = 0;
        subnum = num1 - num2;
        Console.WriteLine("Result: " + subnum);
    }
    else if (op == "*")
    {
        int mulnum = 0;
        mulnum = num1 * num2;
        Console.WriteLine("Result: " + mulnum);
    }
    else if (op == "/")
    {
        int divnum = 0;
        divnum = num1 / num2;
        Console.WriteLine("Result: " + divnum);
    }
    else
            {
        Console.WriteLine("ERROR!!!");
    }
}
