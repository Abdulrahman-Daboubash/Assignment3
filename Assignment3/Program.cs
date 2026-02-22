using Assignment3.Classes;
//The first word: I have called the functions within the Constructor
splitWord test1 = new splitWord();
bool test = true;
while (test)
{
    Console.WriteLine();
    Console.WriteLine("1- If you want another chance insert (yes)\n2- If you don't want another chance insert (no)");
    Console.WriteLine("Write your choice :");
    string? chance = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(chance))
    {
        Console.WriteLine("Write your choice :");
        chance = Console.ReadLine();
    }
    Console.WriteLine();
    chance = chance.Trim().ToLower();
    if (chance == "yes")
    {
        test1.clearDic();
        Console.WriteLine("Enter your input :");
        string? input = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Enter your input :");
            input = Console.ReadLine();
        }
        test1.countChar(input);
        test1.printWord();
        Console.WriteLine();


    }
    else if (chance == "no")
    {
        Console.WriteLine();
        Console.WriteLine($"The program has ended.\nThank You.");
        test = false;

    }
    else
    {
        Console.WriteLine("Invalid choice.\nPlease rewrite your choice.");
    }
}
