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
}

static void Fight(Player player, Enemy enemy)
{
    int damage;
    int hitRandomizer;
    int poisoned = 0;
    int poisonRandomizer;

    player.HP = 100;

    Console.WriteLine($"Get ready for the battle of the ages: {player.Name} vs {enemy.Name}");

    while (player.HP > 0 && enemy.HP > 0)       //loopen fortsätter bara när båda är vid liv, d.v.s. när bådas HP är över noll
    {
        Console.WriteLine("Press enter go continue.");
        Console.ReadLine();     //väntar på att spelaren vill gå vidare

        Console.WriteLine("~~~~~~~~~New round~~~~~~~~~");

        damage = Random.Shared.Next(1, 11);
        hitRandomizer = Random.Shared.Next(4);      //väljer ett slumpmässigt tal av 0, 1, 2 eller 3 för att det ska vara 25% chans för miss & 25% för crit. 1 & 2 gör inget speciellt

        if (hitRandomizer == 0)
        {
            Console.WriteLine("Your attack missed.");     //när man missar subraheras aldrig skadan från motståndarens HP
        }
        else
        {
            if (hitRandomizer == 3)
            {
                damage = damage * 2;
                Console.WriteLine("Critical hit!");
            }
            enemy.HP -= damage;
            Console.WriteLine($"{player.Name} deals {damage} damage to {enemy.Name}.");
        }

        if (enemy.Name == "The evil witch Freya")
        {
            damage = Random.Shared.Next(5, 16);
            poisonRandomizer = Random.Shared.Next(6);       //det är 1/6 chans att bli förgiftad
            hitRandomizer = 3;      //gör så att Freya aldrig kan missa även om spelaren gjorde det

            if (poisonRandomizer == 0)
            {
                poisoned = poisoned + 4;        //poisoned lagrar hur många rundor till man ska vara förgiftad i, d.v.s. antalet rundor av förgiftning man har kvar plus 4
                Console.WriteLine("You have been poisoned.");
            }
        }
        else if (enemy.Name == "The huge tarantula")
        {
            damage = Random.Shared.Next(1, 6) * 2;
            poisonRandomizer = Random.Shared.Next(6);
            hitRandomizer = Random.Shared.Next(4);      //det är 1/4 chans att spindeln missar

            if (poisonRandomizer == 0)
            {
                poisoned = poisoned + 2;        //poisoned lagrar hur många rundor till man ska vara förgiftad i, d.v.s. antalet rundor av förgiftning man har kvar plus 2
                Console.WriteLine("You have been poisoned.");
            }
        }
        else
        {
            damage = Random.Shared.Next(1, 11);
            hitRandomizer = Random.Shared.Next(4);      //det är 1/4 chans att zombien missar
        }

        if (poisoned > 0)       //poisoned lagrar antalet rundor man ska vara förgiftad i, om det är noll är man inte förgiftad
        {
            Console.WriteLine($"You take {poisoned} poison damage.");
            damage = damage - poisoned;     //man tar mer skada om man ska vara förgiftad i många rundor för då är man "mer" förgiftad
            poisoned--;     //poisoned minskar med 1 varje runda så att man inte är förgiftad för evigt
        }

        if (hitRandomizer == 0)     //gör så att motstådaren har en chans att missa
        {
            Console.WriteLine($"{enemy.Name}'s attack missed.");
        }
        else
        {
            player.HP -= damage;
            Console.WriteLine($"{enemy.Name} deals {damage} damage to {player.Name}.");
        }

        Console.WriteLine("");

        player.HP = Math.Max(player.HP, 0);       //väljer det största talet av spelarens HP och 0, d.v.s. om HP är negativt blir den satt till 0
        enemy.HP = Math.Max(enemy.HP, 0);

        Console.WriteLine($"{player.Name} {player.HP} HP - {enemy.HP} HP {enemy.Name}");

        Console.WriteLine("");
    }

    if (player.HP <= 0 && enemy.HP <= 0)        //om båda har 0 HP blir det oavgjort
        Console.WriteLine($"You defeat {enemy.Name}, but unfortunately you died too.");
    else if (player.HP <= 0 && enemy.HP >= 0)
        Console.WriteLine($"Game over. You were killed by {enemy.Name}!");
    else if (player.HP >= 0 && enemy.HP <= 0)
        Console.WriteLine($"Congratulations! You killed {enemy.Name}");
}