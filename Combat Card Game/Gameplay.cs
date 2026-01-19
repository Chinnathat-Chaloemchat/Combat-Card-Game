using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Policy;
using System.Windows.Forms;

namespace Combat_Card_Game
{
    class Gameplay
    {
        public bool player1Passed = false;
        public bool player2Passed = false;

        public int currentPlayer = 1;
        public int startingRoundPlayer = 0;

        public bool player1AttackToken = false;
        public bool player2AttackToken = false;
        public int attackPlayer = 0;

        public bool fightPhase = false;
        public bool attackerPhase = false;
        public bool defenserPhase = false;

        public int player1NexusHP { get; set; }
        public int player2NexusHP { get; set; }
        public int player1ManaMax { get; set; }
        public int player2ManaMax { get; set; }
        public int player1Mana { get; set; }
        public int player2Mana { get; set; }

        public Gameplay(int startingRoundPlayerClient = 0)
        {
            player1NexusHP = 20;
            player2NexusHP = 20;

            player1ManaMax = 0;
            player2ManaMax = 0;

            if(startingRoundPlayerClient == 0)
            {
                Random random = new Random();
                startingRoundPlayer = random.Next(0, 2) == 0 ? 1 : 2;
            }
            else
            {
                startingRoundPlayer = startingRoundPlayerClient;
            }
        }

        public void PassTurn()
        {
            if (currentPlayer == 1)
            {
                player1Passed = true;
            }
            else if (currentPlayer == 2)
            {
                player2Passed = true;
            }

            SwitchPlayer();
        }

        public void ActionPlayed()
        {
            player1Passed = false;
            player2Passed = false;

            SwitchPlayer();
        }

        public void StartRound()
        {
            currentPlayer = startingRoundPlayer;

            if (player1ManaMax < 12)
                player1ManaMax++;
            if (player2ManaMax < 12)
                player2ManaMax++;

            player1Mana = player1ManaMax;
            player2Mana = player2ManaMax;

            player1Passed = false;
            player2Passed = false;
        }
        public void EndRound()
        {
            startingRoundPlayer = (startingRoundPlayer == 1) ? 2 : 1;
        }
        public void PayingMana(int manaCost, string player)
        {
            if (player == "player1")
            {
                player1Mana = player1Mana - manaCost;
            }
            else if (player == "player2")
            {
                player2Mana = player2Mana - manaCost;
            }
        }
        public void SwitchPlayer()
        {
            currentPlayer = (currentPlayer == 1) ? 2 : 1;
        }
        public void Attack(Card attacker, Card defender, string playerDefending)
        {
            if (attacker.quickAttack)
            {
                if (attacker.overwhelm)
                {
                    AttackOverwhelm(attacker, defender, playerDefending);
                }

                defender.health = defender.health - attacker.attack;
                if (defender.health > 0)
                {
                    attacker.health = attacker.health - defender.attack;
                }
            }
            else
            {
                if (attacker.overwhelm)
                {
                    AttackOverwhelm(attacker, defender, playerDefending);
                }

                defender.health = defender.health - attacker.attack;
                attacker.health = attacker.health - defender.attack;
            }
        }

        private void AttackOverwhelm(Card attacker, Card defender, string playerDefending)
        {
            int excessDamage = attacker.attack - defender.health;

            if (excessDamage > 0)
            {
                switch (playerDefending)
                {
                    case "player1":
                        player1NexusHP -= excessDamage;
                        break;
                    case "player2":
                        player2NexusHP -= excessDamage;
                        break;
                }
            }
        }

        public void NexusHit(string player, Card siege)
        {
            switch (player)
            {
                case "player1":
                    player1NexusHP = player1NexusHP - siege.attack;
                    break;
                case "player2":
                    player2NexusHP = player2NexusHP - siege.attack;
                    break;
            }
        }
        public void SaveGame()
        {
            string fileName = "SaveGame.txt";
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Save", fileName);
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Sauvegarde des informations de gameplay
                    writer.WriteLine("Gameplay:");
                    writer.WriteLine($"currentPlayer={currentPlayer}");
                    writer.WriteLine($"startingRoundPlayer={startingRoundPlayer}");
                    writer.WriteLine($"player1NexusHP={player1NexusHP}");
                    writer.WriteLine($"player2NexusHP={player2NexusHP}");
                    writer.WriteLine($"player1ManaMax={player1ManaMax}");
                    writer.WriteLine($"player2ManaMax={player2ManaMax}");
                    writer.WriteLine($"player1Mana={player1Mana}");
                    writer.WriteLine($"player2Mana={player2Mana}");
                    writer.WriteLine($"player1Passed={player1Passed}");
                    writer.WriteLine($"player2Passed={player2Passed}");
                    writer.WriteLine($"player1AttackToken={player1AttackToken}");
                    writer.WriteLine($"player2AttackToken={player2AttackToken}");
                    writer.WriteLine($"fightPhase={fightPhase}");
                    writer.WriteLine($"attackerPhase={attackerPhase}");
                    writer.WriteLine($"defenserPhase={defenserPhase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la sauvegarde du jeu : " + ex.Message);
            }
        }

        public void LoadGame()
        {
            string fileName = "SaveGame.txt";
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Save", fileName);
            try
            {
                if (!File.Exists(filePath))
                    return;

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.StartsWith("Gameplay:"))
                        {
                            continue; // Passer la ligne de titre
                        }

                        string[] parts = line.Split('=');
                        if (parts.Length == 2)
                        {
                            string key = parts[0].Trim();
                            string value = parts[1].Trim();

                            switch (key)
                            {
                                case "currentPlayer":
                                    currentPlayer = int.Parse(value);
                                    break;
                                case "startingRoundPlayer":
                                    startingRoundPlayer = int.Parse(value);
                                    break;
                                case "player1NexusHP":
                                    player1NexusHP = int.Parse(value);
                                    break;
                                case "player2NexusHP":
                                    player2NexusHP = int.Parse(value);
                                    break;
                                case "player1ManaMax":
                                    player1ManaMax = int.Parse(value);
                                    break;
                                case "player2ManaMax":
                                    player2ManaMax = int.Parse(value);
                                    break;
                                case "player1Mana":
                                    player1Mana = int.Parse(value);
                                    break;
                                case "player2Mana":
                                    player2Mana = int.Parse(value);
                                    break;
                                case "player1Passed":
                                    player1Passed = bool.Parse(value);
                                    break;
                                case "player2Passed":
                                    player2Passed = bool.Parse(value);
                                    break;
                                case "player1AttackToken":
                                    player1AttackToken = bool.Parse(value);
                                    break;
                                case "player2AttackToken":
                                    player2AttackToken = bool.Parse(value);
                                    break;
                                case "fightPhase":
                                    fightPhase = bool.Parse(value);
                                    break;
                                case "attackerPhase":
                                    attackerPhase = bool.Parse(value);
                                    break;
                                case "defenserPhase":
                                    defenserPhase = bool.Parse(value);
                                    break;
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


    }
}
