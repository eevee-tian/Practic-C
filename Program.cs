List<string> history = new List<string>();

Calculator calc = new Calculator();
while (true)
{
    Console.Write("Введите h(показать историю),exit(уйти):");

    string input = Console.ReadLine();

    if (input?.ToLower() == "exit") break;

    if (input.ToLower() == "h")
    {
        Console.WriteLine("\n-- История выражений ---");
        if (history.Count == 0)
            Console.WriteLine("history empty");
        else
            foreach (string record in history)
                Console.WriteLine(record);
        Console.WriteLine("--------------------");
        continue;
    }

    double answer = calc.Calculate(input);
    string result = $'{input} = { answer}';

    history.Add(result);

    Console.WriteLine(result);
}