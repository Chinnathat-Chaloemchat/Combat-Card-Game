namespace Combat_Card_Game
{
    public static class CardCodec
    {
        public static string Serialize(Card c)
            => $"{c.manaCost};{c.name};{c.attack};{c.health};{c.quickAttack};{c.overwhelm}";

        public static Card Deserialize(string line)
        {
            var p = line.Split(';');
            int mana = int.Parse(p[0]);
            string name = p[1];
            int atk = int.Parse(p[2]);
            int hp = int.Parse(p[3]);
            bool quick = bool.Parse(p[4]);
            bool over = bool.Parse(p[5]);
            return new Card(mana, name, hp, atk, quick, over);
        }
    }
}
