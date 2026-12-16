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
}