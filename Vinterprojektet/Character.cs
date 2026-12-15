using System.Data;

class Character
{
    public int HP;

    public string Name;

    public int MinDamage;
    public int MaxDamage;
    public int Chance;

    public int poisoned = 0;

    public virtual void Attack(Character attacker, Character victim)
    {
        int damage = Random.Shared.Next(attacker.MinDamage, attacker.MaxDamage);
        int hitRandomizer = Random.Shared.Next(attacker.Chance);

        if (hitRandomizer == attacker.Chance - 1)
        {
            Console.WriteLine($"{attacker.Name}'s attack missed.");
        }
        else
        {
            victim.HP -= damage;
            Console.WriteLine($"{attacker.Name} deals {damage} damage to {victim.Name}.");
        }
    }

    public void Poison(Character attacker, Character victim)
    {
        int poisonRandomizer = Random.Shared.Next(6);

        if (attacker.GetType() == typeof(Spider) && poisonRandomizer == 0)
        {
            victim.poisoned += 2;        //poisoned lagrar hur många rundor till man ska vara förgiftad i, d.v.s. antalet rundor av förgiftning man har kvar plus 2
            Console.WriteLine($"{victim.Name} has been poisoned.");
        }
        else if (attacker.GetType() == typeof(Witch) && poisonRandomizer == 0)
        {
            victim.poisoned += 4;
            Console.WriteLine($"{victim.Name} has been poisoned.");
        }

        if (victim.poisoned > 0)       //poisoned lagrar antalet rundor man ska vara förgiftad i, om det är noll är man inte förgiftad
        {
            Console.WriteLine($"{victim.Name} takes {victim.poisoned} poison damage.");
            victim.HP -= victim.poisoned;     //man tar mer skada om man ska vara förgiftad i många rundor för då är man "mer" förgiftad
            victim.poisoned--;     //poisoned minskar med 1 varje runda så att man inte är förgiftad för evigt
        }
    }
}