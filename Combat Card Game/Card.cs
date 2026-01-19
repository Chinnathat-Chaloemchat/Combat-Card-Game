namespace Combat_Card_Game
{
    public class Card
    {
        public int manaCost { get; set; }
        public string name { get; set; }
        public int attack { get; set; }
        public int baseAttack { get; set; }
        public int health { get; set; }
        public int baseHealth { get; set; }
        public bool quickAttack { get; set; }
        public bool overwhelm { get; set; }

        public Card(int manaCost, string name, int health, int attack, bool quickAttack, bool overwhelm)
        {
            this.manaCost = manaCost;

            this.name = name;

            this.attack = attack;
            this.baseAttack = attack;

            this.health = health;
            this.baseHealth = health;

            this.quickAttack = quickAttack;
            this.overwhelm = overwhelm;
        }
    }
}
