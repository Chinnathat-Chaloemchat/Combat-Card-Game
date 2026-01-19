using System;
using System.Collections.Generic;
using System.IO;

namespace Combat_Card_Game
{
    public class DeckControl
    {
        public int handSize = 10;
        public int boardSize = 6;
        public int fightZoneSize = 6;

        public List<Card> Deck { get; private set; }
        public List<Card> Graveyard { get; private set; }

        public List<Card> Hand { get; private set; }
        public List<Card> Board { get; private set; }
        public List<Card> FightZone { get; private set; }

        public DeckControl()
        {
            Deck = new List<Card>();
            Graveyard = new List<Card>();
            Hand = new List<Card>();
            Board = new List<Card>();
            FightZone = new List<Card>();
        }
        public void LoadDeck(string deckName)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Decks", deckName);
            try
            {
                foreach (string line in File.ReadLines(filePath))
                {
                    string[] parts = line.Split(';');

                    // Vérifie s'il y a 5 éléments dans chaque ligne (incluant les mots-clés)
                    if (parts.Length == 6)
                    {
                        int manaCost = int.Parse(parts[0]);
                        string name = parts[1];
                        int attack = int.Parse(parts[2]);
                        int health = int.Parse(parts[3]);

                        // Parsing des mots-clés en booléens
                        bool quickAttack = bool.Parse(parts[4]);
                        bool overwhelm = bool.Parse(parts[5]);

                        // Crée la carte en utilisant le constructeur mis à jour
                        Card card = new Card(manaCost, name, health, attack, quickAttack, overwhelm);
                        Deck.Add(card);
                    }
                }
                ShuffleDeck();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du chargement du deck : " + ex.Message);
            }
        }
        public void SaveGame(string player)
        {
            string fileName = "SaveGameDeck" + player + ".txt";
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Save", fileName);
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Deck:");
                    foreach (var card in Deck)
                    {
                        writer.WriteLine(FormatCard(card));
                    }

                    writer.WriteLine("Graveyard:");
                    foreach (var card in Graveyard)
                    {
                        writer.WriteLine(FormatCard(card));
                    }

                    writer.WriteLine("Hand:");
                    foreach (var card in Hand)
                    {
                        writer.WriteLine(FormatCard(card));
                    }

                    writer.WriteLine("Board:");
                    foreach (var card in Board)
                    {
                        writer.WriteLine(FormatCard(card));
                    }

                    writer.WriteLine("FightZone:");
                    foreach (var card in FightZone)
                    {
                        writer.WriteLine(FormatCard(card));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la sauvegarde du jeu : " + ex.Message);
            }
        }

        // Méthode pour formater les données de la carte en chaîne de caractères
        private string FormatCard(Card card)
        {
            return $"{card.manaCost};{card.name};{card.attack};{card.health};{card.quickAttack};{card.overwhelm};";
        }

        // Méthode pour charger les listes à partir de fichiers
        public void LoadGame(string player)
        {
            string fileName = "SaveGameDeck" + player + ".txt";
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Save", fileName);
            try
            {
                if (!File.Exists(filePath))
                    return;

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string section = null;
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (line == "Deck:")
                        {
                            section = "Deck";
                        }
                        else if (line == "Graveyard:")
                        {
                            section = "Graveyard";
                        }
                        else if (line == "Hand:")
                        {
                            section = "Hand";
                        }
                        else if (line == "Board:")
                        {
                            section = "Board";
                        }
                        else if (line == "FightZone:")
                        {
                            section = "FightZone";
                        }
                        else
                        {
                            // Parse card information
                            if (section != null)
                            {
                                string[] parts = line.Split(';');
                                if (parts.Length == 6)
                                {
                                    int manaCost = int.Parse(parts[0]);
                                    string name = parts[1];
                                    int attack = int.Parse(parts[2]);
                                    int health = int.Parse(parts[3]);
                                    bool quickAttack = bool.Parse(parts[4]);
                                    bool overwhelm = bool.Parse(parts[5]);

                                    Card card = new Card(manaCost, name, health, attack, quickAttack, overwhelm);

                                    switch (section)
                                    {
                                        case "Deck":
                                            Deck.Add(card);
                                            break;
                                        case "Graveyard":
                                            Graveyard.Add(card);
                                            break;
                                        case "Hand":
                                            Hand.Add(card);
                                            break;
                                        case "Board":
                                            Board.Add(card);
                                            break;
                                        case "FightZone":
                                            FightZone.Add(card);
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du chargement du jeu : " + ex.Message);
            }
        }
        public void ShuffleDeck()
        {
            Random rng = new Random();
            int n = Deck.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Card value = Deck[k];
                Deck[k] = Deck[n];
                Deck[n] = value;
            }
        }

        public void MoveCard(int CardIndex, List<Card> from, List<Card> to)
        {
            to.Add(from[CardIndex]);
            RemoveCard(CardIndex, from);
        }
        public void RemoveCard(int CardIndex, List<Card> from)
        {
            from.RemoveAt(CardIndex);
        }
        #region obsolète
        public void DrawCard()
        {
                MoveCard(0, Deck, Hand);
        }
        public void SummonCard(int CardIndex)
        {
            MoveCard(CardIndex, Hand, Board);
        }
        public void SummonCardToFight(int CardIndex)
        {
            MoveCard(CardIndex, Board, FightZone);
        }
        public void RemoveCardFromFight(int CardIndex)
        {
            MoveCard(CardIndex, FightZone, Board);
        }
        
        public void CardDeathFromFight(int CardIndex)
        {
            MoveCard(CardIndex, FightZone, Graveyard);
        }
        #endregion
        public void CardObliterateDeck(int CardIndex)
        {
            RemoveCard(CardIndex, Deck);
        }
    }
}
