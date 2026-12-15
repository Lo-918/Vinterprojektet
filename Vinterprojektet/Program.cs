using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.Diagnostics.Tracing;

bool gameRunning = true;       //variablen är satt till sant redan från början så att loopen körs en första gång

while (gameRunning)      //hela spelet är i while loopen eftersom det ska kunna göras flera gånger om man vill starta om
{
    Player player = new();

    List<string> locations = ["witchhut", "graveyard", "forest"];

    player.Location = locations[Random.Shared.Next(locations.Count)];

    if (player.Location == "witchhut")
    {
        Witch witch = new();
        Fight(player, witch);
    }
    else if (player.Location == "graveyard")
    {
        Zombie zombie = new();
        Fight(player, zombie);
    }
    else if (player.Location == "forest")
    {
        Spider spider = new();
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

static void Store()
{
    int money = Random.Shared.Next(1, 5) * 50;
    string buyItem = "";        //lagrar 1, 2 eller 3, vilket talar om vilken låda spelaren vill köpa
    int buyNumber;      //lagrar hur många av lådan spelaren vill köpa
    int cost = 0;       //lagrar den totala kostnaden för det spelaren vill köpa
                        //cost är noll för att if-satsen som kollar om cost är större än money klagar om cost inte är satt till ett värde

    while (money > 0)
    {
        Console.WriteLine($"Du har {money} kronor.");
        Console.WriteLine("Vad vill du köpa?");
        Console.WriteLine("1. En grön låda   --   10 kronor");
        Console.WriteLine("2. En röd låda   --   70 kronor");
        Console.WriteLine("3. En lila låda   --   200 kronor");

        while (buyItem != "1" && buyItem != "2" && buyItem != "3")      //låter inte spelaren gå vidare förräns hen har valt 1, 2 eller 3
        {
            Console.WriteLine("");
            Console.WriteLine("Välj en låda genom att skriva 1, 2 eller 3.");
            buyItem = Console.ReadKey().KeyChar.ToString();
            //ReadKey läser det första tecknet man skriver (inget enter krävs)
            //KeyChar gör om det till ett tecken
            //ToString gör om det till en string
        }

        Console.WriteLine("");
        Console.WriteLine("Hur många lådor vill du köpa? Bekräfta genom att trycka enter.");
        int.TryParse(Console.ReadLine(), out buyNumber);
        //läser vad spelaren skriver (string) och omvandlar det till en int (som lagras i buyNumber) om det är ett tal
        //om det inte är ett tal sätts buyNumber till 0

        while (buyNumber == 0)
        {
            Console.WriteLine("Ange hur många lådor du vill köpa genom att skriva ett positivt heltal och sedan trycka enter.");
            int.TryParse(Console.ReadLine(), out buyNumber);
        }

        if (buyItem == "1")
        {
            cost = 10 * buyNumber;
        }
        else if (buyItem == "2")
        {
            cost = 70 * buyNumber;
        }
        else if (buyItem == "3")
        {
            cost = 200 * buyNumber;
        }

        if (cost <= money)
        {
            money = money - cost;
        }
        else
        {
            Console.WriteLine("Du har inte råd med detta.");
        }

        buyItem = "";
    }

    Console.WriteLine("Dina pengar tog slut.");
    Console.WriteLine("Tryck enter för att avsluta.");

    Console.ReadLine();
}