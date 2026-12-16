class Witch : Enemy
{
    public Witch()
    {
        HP = 80;
        Name = "The evil witch Freya";
        MinDamage = 5;
        MaxDamage = 16;
        Chance = 0;     //0 gör att häxan inte kan missa
        poisonStrength = 4;
    }
}