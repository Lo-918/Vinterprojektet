class Enemy : Character
{
    protected int poisonStrength;

    public void Poison(Enemy attacker, Character victim)
    {
        int poisonRandomizer = Random.Shared.Next(6);

        if (poisonStrength != 0 && poisonRandomizer == 0)
        {
            victim.poisoned += attacker.poisonStrength;        //poisoned lagrar hur många rundor till man ska vara förgiftad i, d.v.s. antalet rundor av förgiftning man har kvar plus ett antal nya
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