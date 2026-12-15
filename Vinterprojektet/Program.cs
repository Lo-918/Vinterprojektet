using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.Diagnostics.Tracing;

bool gameRunning = true;       //variablen är satt till sant redan från början så att loopen körs en första gång

while (gameRunning)      //hela spelet är i while loopen eftersom det ska kunna göras flera gånger om man vill starta om
{
    Player player = new();
    Witch witch = new();
    Zombie zombie = new();
    Spider spider = new();

    player.Location = "witchhut";

    if (player.Location == "witchhut")
    {
        Fight(player, witch);
    }
    else if (player.Location == "graveyard")
    {
        Fight(player, zombie);
    }
    else if (player.Location == "forest")
    {
        Fight(player, spider);
    }

    Console.WriteLine("Press R to restart. Press any other key to end.");

    //ReadKey läser det första tecknet man skriver (inget enter krävs)
    //KeyChar gör om det till ett tecken
    //ToString gör om det till en string
    //ToUpper gör om det till versaler
    if (Console.ReadKey().KeyChar.ToString().ToUpper() == "R")
        gameRunning = true;
    else
        gameRunning = false;

    Console.WriteLine("");
}

static void Fight(Player player, Character enemy)
{
    Console.WriteLine($"Get ready for the battle of the ages: {player.Name} vs {enemy.Name}");

    while (player.HP > 0 && enemy.HP > 0)       //loopen fortsätter bara när båda är vid liv, d.v.s. när bådas HP är över noll
    {
        Console.WriteLine("Press enter go continue.");
        Console.ReadLine();     //väntar på att spelaren vill gå vidare

        Console.WriteLine("~~~~~~~~~New round~~~~~~~~~");

        player.Attack(player, enemy);

        enemy.Poison(enemy, player);

        enemy.Attack(enemy, player);

        Console.WriteLine("");

        player.HP = Math.Max(player.HP, 0);       //väljer det största talet av spelarens HP och 0, d.v.s. om HP är negativt blir den satt till 0
        enemy.HP = Math.Max(enemy.HP, 0);

        Console.WriteLine($"{player.Name}: {player.HP} HP - {enemy.Name}: {enemy.HP} HP");

        Console.WriteLine("");
    }

    if (player.HP <= 0 && enemy.HP <= 0)        //om båda har 0 HP blir det oavgjort
        Console.WriteLine($"You defeat {enemy.Name}, but unfortunately you died too.");
    else if (player.HP <= 0 && enemy.HP >= 0)
        Console.WriteLine($"Game over. You were killed by {enemy.Name}!");
    else if (player.HP >= 0 && enemy.HP <= 0)
        Console.WriteLine($"Congratulations! You killed {enemy.Name}");
}