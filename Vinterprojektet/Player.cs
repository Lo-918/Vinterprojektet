class Player : Character
{
    public string Location;

    public int damage;

    public Player()
    {
        HP = 100;
        Name = GetName();
        MinDamage = 1;
        MaxDamage = 11;
        Chance = 4;
    }

    public override void Attack(Character attacker, Character victim)
    {
        int damage = Random.Shared.Next(attacker.MinDamage, attacker.MaxDamage);
        int hitRandomizer = Random.Shared.Next(attacker.Chance);

        if (hitRandomizer == attacker.Chance - 1)
        {
            Console.WriteLine($"{attacker.Name}'s attack missed.");
        }
        else if (hitRandomizer == 0)
        {
            Console.WriteLine("Critical hit!");
            damage *= 2;
            victim.HP -= damage;
            Console.WriteLine($"{attacker.Name} deals {damage} damage to {victim.Name}.");
        }
        else
        {
            victim.HP -= damage;
            Console.WriteLine($"{attacker.Name} deals {damage} damage to {victim.Name}.");
        }
    }

    static private string GetName()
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