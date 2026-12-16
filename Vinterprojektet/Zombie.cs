class Zombie : Enemy
{
    public Zombie()
    {
        HP = 100;
        Name = "The rotting zombie";
        MinDamage = 1;
        MaxDamage = 11;
        Chance = 4;
        poisonStrength = 0;     //0 gör att man zombien inte kan förgifta någons
    }
}