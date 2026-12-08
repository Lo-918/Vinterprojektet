class Player
{
    public int HP;

    public string Name = GetPlayerName();

    public string Location;

    public bool Poisoned;

    static string GetPlayerName()
    {
        Console.WriteLine("What is your name? Press enter to confirm.");
        string name = Console.ReadLine();

        while (name.Length == 0 || name.Length >= 12)       //name.Length läser hur många tecken som finns i name och tesar om det är noll (ingen text) eller mer än 12 tecken
        {
            Console.WriteLine("Please input a name with a maximum of 12 characters.");
            name = Console.ReadLine();        //man måste skriva ett namn och det får inte vara längre än 12 tecken, annars behöver man skriva ett nytt namn
        }

        return name;
    }
}