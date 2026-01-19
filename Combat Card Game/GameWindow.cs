using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Combat_Card_Game
{
    public partial class GameWindow : Form
    {

        private Gameplay gameplay;

        private string DeckJoueur1 = "DeckNoxus.txt";
        private string DeckJoueur2 = "Deck.txt";

        private DeckControl player1Deck;
        private DeckControl player2Deck;

        TcpListener _listener;
        TcpClient _clientListener;
        private NetworkSession _net;

        private bool wasMultiplayer = false;

        bool _host;
        bool _client;
        private volatile bool _closing = false;


        #region Hand Group
        private PictureBox[] PbPlayer1Hand;
        private PictureBox[] PbPlayer2Hand;
        #endregion

        #region Board Group
        private PictureBox[] PbPlayer1Board;
        private PictureBox[] PbPlayer2Board;

        private Label[] LPlayer1BoardCardAttack;
        private Label[] LPlayer2BoardCardAttack;

        private Label[] LPlayer1BoardCardHealth;
        private Label[] LPlayer2BoardCardHealth;
        #endregion

        #region FightZone Group
        private PictureBox[] PbPlayer1FightZone;
        private PictureBox[] PbPlayer2FightZone;

        private Label[] LPlayer1FightZoneCardAttack;
        private Label[] LPlayer2FightZoneCardAttack;

        private Label[] LPlayer1FightZoneCardHealth;
        private Label[] LPlayer2FightZoneCardHealth;
        #endregion


        public GameWindow(bool host = false, bool client = false)
        {
            _host = host;
            _client = client;
        }

        #region Groups Initialisation
        #region Deck
        private void Initialize()
        {
            InitializeComponent();
            InitializePictureBoxes();
            InitializePictureBoxEvents();
            InitializeLabels();
            PbPlayer1HandCardZoom();
            PbPlayer2HandCardZoom();

        }
        public void InitializeNewGame()
        {
            Initialize();
            gameplay = new Gameplay();
            InitializeDecks();
            StartGame();
            UpdateAllDisplay();
        }
        #region Multiplayer
        #region Host
        public void InitializeNewMultiplayerGameHost(TcpListener listener = null, TcpClient clientListener = null)
        {
            _listener = listener;
            _clientListener = clientListener;

            if (_listener == null)
            {
                MessageBox.Show("Erreur : TcpListener gamewindow est null.");
                return;
            }
            if (_clientListener == null)
            {
                MessageBox.Show("Erreur : TcpClient gamewindow est null.");
                return;
            }

            // Session réseau (reader/writer + AutoFlush)
            _net = new NetworkSession(_clientListener);

            Initialize();      
            InitializeDecks();  
            gameplay = new Gameplay();

            wasMultiplayer = true;

            StartReceiveLoop();
        }
        private void SendInitToClient()
        {
            _net.SendLine("INIT_CLIENT");
            _net.SendLine($"startingRoundPlayer={gameplay.startingRoundPlayer}");

            _net.SendLine("player1Deck_BEGIN");
            foreach (var c in player1Deck.Deck)
                _net.SendLine(CardCodec.Serialize(c));
            _net.SendLine("player1Deck_END");

            _net.SendLine("player2Deck_BEGIN");
            foreach (var c in player2Deck.Deck)
                _net.SendLine(CardCodec.Serialize(c));
            _net.SendLine("player2Deck_END");

            _net.SendLine("END");
        }

        #endregion
        #region Client
        public void InitializeNewMultiplayerGameClient(TcpClient clientListener = null)
        {
            _clientListener = clientListener;

            if (_clientListener == null)
            {
                MessageBox.Show("Erreur : TcpClient gamewindow est null.");
                return;
            }

            _net = new NetworkSession(_clientListener);

            Initialize();

            wasMultiplayer = true;

            StartReceiveLoop();
            _net.SendLine("READY");
        }
        private async Task<int> ReadInitClientAsync()
        {
            string line;

            line = await _net.ReadLineAsync();
            if (line == null) throw new IOException("Connexion coupée pendant INIT (startingRoundPlayer).");

            const string startPrefix = "startingRoundPlayer=";
            if (!line.StartsWith(startPrefix))
                throw new InvalidOperationException($"INIT invalide: attendu {startPrefix}..., reçu '{line}'");

            int hostStartingRoundPlayer = int.Parse(line.Substring(startPrefix.Length));
            int clientStartingRoundPlayer = (hostStartingRoundPlayer == 1) ? 2 : 1;

            player1Deck = new DeckControl();
            player2Deck = new DeckControl();

            // host player1Deck -> client player2Deck
            line = await _net.ReadLineAsync();
            if (line == null) throw new IOException("Connexion coupée pendant INIT (player1Deck_BEGIN).");
            if (line != "player1Deck_BEGIN")
                throw new InvalidOperationException($"INIT invalide: attendu player1Deck_BEGIN, reçu '{line}'");

            while (true)
            {
                line = await _net.ReadLineAsync();
                if (line == null) throw new IOException("Connexion coupée pendant INIT (player1Deck).");
                if (line == "player1Deck_END") break;

                player2Deck.Deck.Add(CardCodec.Deserialize(line));
            }

            // host player2Deck -> client player1Deck
            line = await _net.ReadLineAsync();
            if (line == null) throw new IOException("Connexion coupée pendant INIT (player2Deck_BEGIN).");
            if (line != "player2Deck_BEGIN")
                throw new InvalidOperationException($"INIT invalide: attendu player2Deck_BEGIN, reçu '{line}'");

            while (true)
            {
                line = await _net.ReadLineAsync();
                if (line == null) throw new IOException("Connexion coupée pendant INIT (player2Deck).");
                if (line == "player2Deck_END") break;

                player1Deck.Deck.Add(CardCodec.Deserialize(line));
            }

            line = await _net.ReadLineAsync();
            if (line == null) throw new IOException("Connexion coupée pendant INIT (END).");
            if (line != "END")
                throw new InvalidOperationException($"INIT invalide: attendu END, reçu '{line}'");

            return clientStartingRoundPlayer;
        }
        #endregion
        #region CMDNetwork
        private void StartReceiveLoop()
        {
            Task.Run(async () =>
            {
                bool initDone = false;

                try
                {
                    while (!_closing)
                    {
                        if (_net == null)
                            break;

                        string line;
                        try
                        {
                            line = await _net.ReadLineAsync();
                        }
                        catch
                        {
                            break; // socket fermée
                        }

                        if (line == null || _closing)
                            break;

                        // ================= INIT =================
                        if (!initDone)
                        {
                            // Host reçoit READY
                            if (_host && line == "READY")
                            {
                                Invoke(new Action(() =>
                                {
                                    SendInitToClient();
                                    StartGame();
                                    UpdateAllDisplay();
                                }));

                                initDone = true;
                                continue;
                            }

                            // Client reçoit INIT_CLIENT
                            if (_client && line == "INIT_CLIENT")
                            {
                                int clientStartingRoundPlayer = await ReadInitClientAsync();

                                Invoke(new Action(() =>
                                {
                                    gameplay = new Gameplay(clientStartingRoundPlayer);
                                    StartGame();
                                    UpdateAllDisplay();
                                }));

                                initDone = true;
                                continue;
                            }

                            continue;
                        }

                        // ================= COMMANDES =================
                        if (!line.StartsWith("CMD_"))
                            continue;

                        var parts = line.Split('|');
                        var cmd = parts[0];

                        if (_closing)
                            break;

                        Invoke(new Action(() =>
                        {
                            if (_closing || IsDisposed)
                                return;

                            switch (cmd)
                            {
                                case "CMD_SummonCard":
                                    SummonCard(int.Parse(parts[1]), parts[2], fromNetwork: true);
                                    break;

                                case "CMD_SummonCardToFight":
                                    SummonCardToFight(int.Parse(parts[1]), parts[2], fromNetwork: true);
                                    break;

                                case "CMD_RemoveCardFromFight":
                                    RemoveCardFromFight(int.Parse(parts[1]), parts[2], fromNetwork: true);
                                    break;

                                case "CMD_ControlPhase":
                                    ControlPhase(fromNetwork: true);
                                    break;

                                case "CMD_QUIT":
                                    MessageBox.Show("L'autre joueur a quitté la partie.", "Fin de partie");
                                    CloseNetwork(sendQuit: false);
                                    Close();
                                    break;
                            }
                        }));

                    }
                }
                catch
                {
                    // aucune exception non gérée
                }
            });
        }

        #endregion

        #endregion
        private void InitializeDecks()
        {

            player1Deck = new DeckControl();
            player1Deck.LoadDeck(DeckJoueur1);
            player1Deck.ShuffleDeck();

            player2Deck = new DeckControl();
            player2Deck.LoadDeck(DeckJoueur2);
            player2Deck.ShuffleDeck();
        }
        public void InitializeLoadGame()
        {
            Initialize();
            LoadGame();
        }

        private void LoadGame()
        {
            player1Deck.LoadGame("player1");
            player2Deck.LoadGame("player2");
            gameplay.LoadGame();

            UpdateAllDisplay();
        }
        #endregion
        #region PictureBox
        private void InitializePictureBoxes()
        {
            #region Hand
            PbPlayer1Hand = new PictureBox[]
            {
                PbPlayer1HandCard0,
                PbPlayer1HandCard1,
                PbPlayer1HandCard2,
                PbPlayer1HandCard3,
                PbPlayer1HandCard4,
                PbPlayer1HandCard5,
                PbPlayer1HandCard6,
                PbPlayer1HandCard7,
                PbPlayer1HandCard8,
                PbPlayer1HandCard9,
            };
            PbPlayer2Hand = new PictureBox[]
            {
                PbPlayer2HandCard0,
                PbPlayer2HandCard1,
                PbPlayer2HandCard2,
                PbPlayer2HandCard3,
                PbPlayer2HandCard4,
                PbPlayer2HandCard5,
                PbPlayer2HandCard6,
                PbPlayer2HandCard7,
                PbPlayer2HandCard8,
                PbPlayer2HandCard9,
            };
            #endregion

            #region Board
            PbPlayer1Board = new PictureBox[]
            {
                    PbPlayer1BoardCard0,
                    PbPlayer1BoardCard1,
                    PbPlayer1BoardCard2,
                    PbPlayer1BoardCard3,
                    PbPlayer1BoardCard4,
                    PbPlayer1BoardCard5,
            };
            PbPlayer2Board = new PictureBox[]
            {
                    PbPlayer2BoardCard0,
                    PbPlayer2BoardCard1,
                    PbPlayer2BoardCard2,
                    PbPlayer2BoardCard3,
                    PbPlayer2BoardCard4,
                    PbPlayer2BoardCard5,
            };
            #endregion

            #region FightZone
            PbPlayer1FightZone = new PictureBox[]
            {
                    PbPlayer1FightZoneCard0,
                    PbPlayer1FightZoneCard1,
                    PbPlayer1FightZoneCard2,
                    PbPlayer1FightZoneCard3,
                    PbPlayer1FightZoneCard4,
                    PbPlayer1FightZoneCard5,
            };
            PbPlayer2FightZone = new PictureBox[]
            {
                    PbPlayer2FightZoneCard0,
                    PbPlayer2FightZoneCard1,
                    PbPlayer2FightZoneCard2,
                    PbPlayer2FightZoneCard3,
                    PbPlayer2FightZoneCard4,
                    PbPlayer2FightZoneCard5,
            };
            #endregion
        }
        private void InitializePictureBoxEvents()
        {
            #region Hand
            // Ajout des événements de clic pour les PictureBox de la main
            for (int i = 0; i < PbPlayer1Hand.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer1Hand[i].Click += (sender, e) => SummonCard(index, "player1");
            }

            for (int i = 0; i < PbPlayer2Hand.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer2Hand[i].Click += (sender, e) =>
                {
                    // En multi, cette machine ne doit pas jouer player2
                    if (_net != null) return;

                    SummonCard(index, "player2");
                };
            }
            #endregion

            #region Board
            // Ajout des événements de clic pour les PictureBox du board
            for (int i = 0; i < PbPlayer1Board.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer1Board[i].Click += (sender, e) => SummonCardToFight(index, "player1");
            }

            for (int i = 0; i < PbPlayer2Board.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer2Board[i].Click += (sender, e) =>
                {
                    if (_net != null) return;

                    SummonCardToFight(index, "player2");
                };
            }
            #endregion
            #region FightZone
            // Ajout des événements de clic pour les PictureBox de la fightzone
            for (int i = 0; i < PbPlayer1FightZone.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer1FightZone[i].Click += (sender, e) => RemoveCardFromFight(index, "player1");
            }

            for (int i = 0; i < PbPlayer2FightZone.Length; i++)
            {
                int index = i; // Capture l'indice pour l'utiliser dans l'événement
                PbPlayer2FightZone[i].Click += (sender, e) =>
                {
                    if (_net != null) return;

                    RemoveCardFromFight(index, "player2");
                };
            }
            #endregion
        }
        #endregion

        #region Label
        private void InitializeLabels()
        {
            #region Board
            LPlayer1BoardCardAttack = new Label[]
            {
                LPlayer1BoardCardAttack0,
                LPlayer1BoardCardAttack1,
                LPlayer1BoardCardAttack2,
                LPlayer1BoardCardAttack3,
                LPlayer1BoardCardAttack4,
                LPlayer1BoardCardAttack5,
            };
            LPlayer2BoardCardAttack = new Label[]
            {
                LPlayer2BoardCardAttack0,
                LPlayer2BoardCardAttack1,
                LPlayer2BoardCardAttack2,
                LPlayer2BoardCardAttack3,
                LPlayer2BoardCardAttack4,
                LPlayer2BoardCardAttack5,
            };

            LPlayer1BoardCardHealth = new Label[]
            {
                LPlayer1BoardCardHealth0,
                LPlayer1BoardCardHealth1,
                LPlayer1BoardCardHealth2,
                LPlayer1BoardCardHealth3,
                LPlayer1BoardCardHealth4,
                LPlayer1BoardCardHealth5,
            };
            LPlayer2BoardCardHealth = new Label[]
            {
                LPlayer2BoardCardHealth0,
                LPlayer2BoardCardHealth1,
                LPlayer2BoardCardHealth2,
                LPlayer2BoardCardHealth3,
                LPlayer2BoardCardHealth4,
                LPlayer2BoardCardHealth5,
            };
            #endregion

            #region FightZone
            LPlayer1FightZoneCardAttack = new Label[]
            {
                LPlayer1FightZoneCardAttack0,
                LPlayer1FightZoneCardAttack1,
                LPlayer1FightZoneCardAttack2,
                LPlayer1FightZoneCardAttack3,
                LPlayer1FightZoneCardAttack4,
                LPlayer1FightZoneCardAttack5,
            };
            LPlayer2FightZoneCardAttack = new Label[]
            {
                LPlayer2FightZoneCardAttack0,
                LPlayer2FightZoneCardAttack1,
                LPlayer2FightZoneCardAttack2,
                LPlayer2FightZoneCardAttack3,
                LPlayer2FightZoneCardAttack4,
                LPlayer2FightZoneCardAttack5,
            };

            LPlayer1FightZoneCardHealth = new Label[]
            {
                LPlayer1FightZoneCardHealth0,
                LPlayer1FightZoneCardHealth1,
                LPlayer1FightZoneCardHealth2,
                LPlayer1FightZoneCardHealth3,
                LPlayer1FightZoneCardHealth4,
                LPlayer1FightZoneCardHealth5,
            };
            LPlayer2FightZoneCardHealth = new Label[]
            {
                LPlayer2FightZoneCardHealth0,
                LPlayer2FightZoneCardHealth1,
                LPlayer2FightZoneCardHealth2,
                LPlayer2FightZoneCardHealth3,
                LPlayer2FightZoneCardHealth4,
                LPlayer2FightZoneCardHealth5,
            };
            #endregion
        }
        #endregion

        #region HandsZoom
        private void PbPlayer1HandCardZoom()
        {
            for (int i = 0; i < 10; i++)
            {
                PictureBox pb = this.Controls.Find("PbPlayer1HandCard" + i, true).FirstOrDefault() as PictureBox;
                if (pb != null)
                {
                    pb.MouseEnter += PbPlayer1HandCard_MouseEnter;
                    pb.MouseLeave += PbPlayer1HandCard_MouseLeave;
                }
            }
        }
        private void PbPlayer2HandCardZoom()
        {
            for (int i = 0; i < 10; i++)
            {
                PictureBox pb = this.Controls.Find("PbPlayer2HandCard" + i, true).FirstOrDefault() as PictureBox;
                if (pb != null)
                {
                    pb.MouseEnter += PbPlayer2HandCard_MouseEnter;
                    pb.MouseLeave += PbPlayer2HandCard_MouseLeave;
                }
            }
        }
        private void PbPlayer1HandCard_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int originalWidth = pb.Width;
            int originalHeight = pb.Height;

            // Agrandir l'image
            pb.Size = new Size(originalWidth * 3, originalHeight * 3);

            // Déplacer l'image vers le haut et vers l'intérieur du form
            pb.Location = new Point(pb.Location.X, pb.Location.Y - originalHeight * 2);
            pb.BringToFront(); // Amener l'image au premier plan
        }

        private void PbPlayer1HandCard_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int originalWidth = pb.Width / 3;
            int originalHeight = pb.Height / 3;

            // Réduire à la taille initiale
            pb.Size = new Size(originalWidth, originalHeight);

            // Replacer à sa position originale, partiellement hors du form
            pb.Location = new Point(pb.Location.X, pb.Location.Y + originalHeight * 2);
            pb.SendToBack(); // Remettre l'image à son niveau initial
        }

        private void PbPlayer2HandCard_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int originalWidth = pb.Width;
            int originalHeight = pb.Height;

            // Agrandir l'image
            pb.Size = new Size(originalWidth * 3, originalHeight * 3);

            // Déplacer l'image vers le bas et vers l'intérieur du form
            pb.Location = new Point(pb.Location.X, pb.Location.Y + originalHeight / 3);
            pb.BringToFront(); // Amener l'image au premier plan
        }

        private void PbPlayer2HandCard_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int originalWidth = pb.Width / 3;
            int originalHeight = pb.Height / 3;

            // Réduire à la taille initiale
            pb.Size = new Size(originalWidth, originalHeight);

            // Replacer à sa position originale, partiellement hors du form
            pb.Location = new Point(pb.Location.X, pb.Location.Y - originalHeight / 3);
            pb.SendToBack(); // Remettre l'image à son niveau initial
        }
        #endregion
        #endregion

        #region Gameplay
        private void StartGame()
        {
            for (int i = 0; i < 4; i++)
            {
                DrawCard("player1");
                DrawCard("player2");
            }

            StartRound();

            if (_net != null)
            {
                if (gameplay.currentPlayer == 1)
                    BControlPhase.Enabled = true;

                gameplay.player1Passed = false;
                gameplay.player2Passed = false;
            }
        }

        private void StartRound()
        {
            DrawCard("player1");
            DrawCard("player2");

            gameplay.StartRound();
            AttackToken(gameplay.startingRoundPlayer);
            if (gameplay.startingRoundPlayer == 1)
            {
                RemoveAttackToken(2);
            }
            else if (gameplay.startingRoundPlayer == 2)
            {
                RemoveAttackToken(1);
            }

            PlayerTurn();

            gameplay.attackPlayer = 0;

            UpdateManaDisplay("player1");
            UpdateManaMaxDisplay("player1");

            UpdateManaDisplay("player2");
            UpdateManaMaxDisplay("player2");
        }
        private void PayingMana(int manaCost, string player)
        {
            gameplay.PayingMana(manaCost, player);
            UpdateManaDisplay(player);
        }
        private void AttackToken(int player)
        {
            switch (player)
            {
                case 1:
                    gameplay.player1AttackToken = true;
                    PbPlayer1AttackToken.Visible = true;
                    break;
                case 2:
                    gameplay.player2AttackToken = true;
                    PbPlayer2AttackToken.Visible = true;
                    break;
            }
        }
        private void RemoveAttackToken(int player)
        {
            switch (player)
            {
                case 1:
                    gameplay.player1AttackToken = false;
                    gameplay.attackPlayer = 1;
                    PbPlayer1AttackToken.Visible = false;
                    break;
                case 2:
                    gameplay.player2AttackToken = false;
                    gameplay.attackPlayer = 2;
                    PbPlayer2AttackToken.Visible = false;
                    break;
            }
        }
        private void ActionPlayed()
        {
            gameplay.ActionPlayed();
            PlayerTurn();

            if (!gameplay.fightPhase)
            {
                BControlPhase.Text = "PASS";
            }
        }
        private void PassTurn()
        {
            gameplay.PassTurn();

            if (gameplay.player1Passed && gameplay.player2Passed)
            {
                gameplay.EndRound();
                BControlPhase.Text = "PASS";
                StartRound();
            }
            else
            {
                BControlPhase.Text = "END OF ROUND";
            }

            PlayerTurn();
        }

        private void BControlPhaseSwitchEnable()
        {
            if(BControlPhase.Enabled)
                BControlPhase.Enabled = false;
            else
                BControlPhase.Enabled = true;
        }

        private void PlayerTurn()
        {
            if (_net != null)
                BControlPhaseSwitchEnable();

            if (gameplay.currentPlayer == 1)
            {
                LPlayer1YourTurn.Visible = true;
                LPlayer2YourTurn.Visible = false;

                if (!gameplay.fightPhase)
                {
                    foreach (PictureBox pictureBox in PbPlayer1Hand)
                    {
                        pictureBox.Enabled = true;
                    }
                }
                if (gameplay.player1AttackToken || gameplay.fightPhase)
                {
                    foreach (PictureBox pictureBox in PbPlayer1Board)
                    {
                        pictureBox.Enabled = true;
                    }
                }
                foreach (PictureBox pictureBox in PbPlayer1FightZone)
                {
                    pictureBox.Enabled = true;
                }
                foreach (PictureBox pictureBox in PbPlayer2Hand)
                {
                    pictureBox.Enabled = false;
                }
                foreach (PictureBox pictureBox in PbPlayer2Board)
                {
                    pictureBox.Enabled = false;
                }
                foreach (PictureBox pictureBox in PbPlayer2FightZone)
                {
                    pictureBox.Enabled = false;
                }
            }
            else if (gameplay.currentPlayer == 2)
            {
                LPlayer2YourTurn.Visible = true;
                LPlayer1YourTurn.Visible = false;

                if (!gameplay.fightPhase)
                {
                    foreach (PictureBox pictureBox in PbPlayer2Hand)
                    {
                        pictureBox.Enabled = true;
                    }
                }
                if (gameplay.player2AttackToken || gameplay.fightPhase)
                {
                    foreach (PictureBox pictureBox in PbPlayer2Board)
                    {
                        pictureBox.Enabled = true;
                    }
                }
                foreach (PictureBox pictureBox in PbPlayer2FightZone)
                {
                    pictureBox.Enabled = true;
                }

                foreach (PictureBox pictureBox in PbPlayer1Hand)
                {
                    pictureBox.Enabled = false;
                }
                foreach (PictureBox pictureBox in PbPlayer1Board)
                {
                    pictureBox.Enabled = false;
                }
                foreach (PictureBox pictureBox in PbPlayer1FightZone)
                {
                    pictureBox.Enabled = false;
                }
            }
        }
        private void DisableCurrentPlayerHand()
        {
            switch (gameplay.currentPlayer)
            {
                case 1:
                    foreach (PictureBox pictureBox in PbPlayer1Hand)
                    {
                        pictureBox.Enabled = false;
                    }
                    break;
                case 2:
                    foreach (PictureBox pictureBox in PbPlayer2Hand)
                    {
                        pictureBox.Enabled = false;
                    }
                    break;
            }
        }
        private void EnableCurrentPlayerHand()
        {
            switch (gameplay.currentPlayer)
            {
                case 1:
                    foreach (PictureBox pictureBox in PbPlayer1Hand)
                    {
                        pictureBox.Enabled = true;
                    }
                    break;
                case 2:
                    foreach (PictureBox pictureBox in PbPlayer2Hand)
                    {
                        pictureBox.Enabled = true;
                    }
                    break;
            }
        }
        #endregion

        #region MoveCard
        private void DrawCard(string player)
        {
            if (player1Deck.Deck.Count == 0 && player2Deck.Deck.Count == 0)
            {
                GameOverDraw("LES 2 JOUEURS N'ONT PLUS DE CARTE DANS LEURS DECK");
            }
            else
            {
                switch (player)
                {
                    case "player1":
                        if (player1Deck.Deck.Count == 0)
                        {
                            GameOverVictory("JOUEUR 2", "LE JOUEUR 1 N'A PLUS DE CARTE DANS SON DECK");
                        }
                        else if (player1Deck.Hand.Count >= 10)
                        {
                            player1Deck.CardObliterateDeck(0);
                            MessageBox.Show("LA CARTE PIOCHEE A ETE OBLITERER", "JOUEUR 1 : MAIN PLEINE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            player1Deck.DrawCard();

                            PbPlayer1Hand[player1Deck.Hand.Count - 1].BackgroundImage = GetCardImage(player1Deck.Hand[player1Deck.Hand.Count - 1]);
                            PbPlayer1Hand[player1Deck.Hand.Count - 1].Visible = true;
                        }
                        break;
                    case "player2":
                        if (player2Deck.Deck.Count == 0)
                        {
                            GameOverVictory("JOUEUR 1", "LE JOUEUR 2 N'A PLUS DE CARTE DANS SON DECK");
                        }
                        else if (player2Deck.Hand.Count >= 10)
                        {
                            player2Deck.CardObliterateDeck(0);
                            MessageBox.Show("LA CARTE PIOCHEE A ETE OBLITERER", "JOUEUR 2 : MAIN PLEINE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            player2Deck.DrawCard();

                            if (_net == null)
                                PbPlayer2Hand[player2Deck.Hand.Count - 1].BackgroundImage = GetCardImage(player2Deck.Hand[player2Deck.Hand.Count - 1]);
                            else
                                PbPlayer2Hand[player2Deck.Hand.Count - 1].BackgroundImage = Properties.Resources.Card_Back;

                            PbPlayer2Hand[player2Deck.Hand.Count - 1].Visible = true;
                        }
                        break;
                }
                UpdateDeckCountDisplay(player);
            }
        }
        private void MoveCard(int cardIndex, string player, string fromWhere, List<Card> from, List<Card> to, PictureBox[] PbTo, Label[] LToAtk, Label[] LToHP)
        {
            switch (player)
            {
                case "player1":
                    player1Deck.MoveCard(cardIndex, from, to);
                    break;
                case "player2":
                    player2Deck.MoveCard(cardIndex, from, to);
                    break;
            }

            PbTo[to.Count - 1].BackgroundImage = GetCardImage(to[to.Count - 1]);
            PbTo[to.Count - 1].Visible = true;

            LToAtk[to.Count - 1].Text = to[to.Count - 1].attack.ToString();
            LToAtk[to.Count - 1].Visible = true;

            LToHP[to.Count - 1].Text = to[to.Count - 1].health.ToString();
            LToHP[to.Count - 1].Visible = true;

            switch (fromWhere)
            {
                case "Hand":
                    UpdateHandDisplay(player);
                    ActionPlayed();
                    break;

                case "Board":
                    UpdateBoardDisplay(player);
                    break;

                case "FightZone":
                    UpdateFightZoneDisplay(player);
                    break;
            }
        }

        private void SummonCard(int cardIndex, string player, bool fromNetwork = false)
        {

            switch (player)
            {
                case "player1":
                    if (player1Deck.Board.Count < player1Deck.boardSize)
                    {
                        if (player1Deck.Hand[cardIndex].manaCost <= gameplay.player1Mana)
                        {
                            PayingMana(player1Deck.Hand[cardIndex].manaCost, player);

                            MoveCard(cardIndex, player, "Hand", player1Deck.Hand, player1Deck.Board, PbPlayer1Board, LPlayer1BoardCardAttack, LPlayer1BoardCardHealth);
                        }
                    }
                    else
                        MessageBox.Show("VOTRE BOARD EST PLEIN (6 cartes max), VOUS NE POUVEZ PAS JOUER D'AUTRE UNITE", "JOUEUR 1 : BOARD PLEIN", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                case "player2":
                    if (player2Deck.Board.Count < player1Deck.boardSize)
                    {
                        if (player2Deck.Hand[cardIndex].manaCost <= gameplay.player2Mana)
                        {
                            PayingMana(player2Deck.Hand[cardIndex].manaCost, player);

                            MoveCard(cardIndex, player, "Hand", player2Deck.Hand, player2Deck.Board, PbPlayer2Board, LPlayer2BoardCardAttack, LPlayer2BoardCardHealth);
                        }
                    }
                    else
                        MessageBox.Show("VOTRE BOARD EST PLEIN (6 cartes max), VOUS NE POUVEZ PAS JOUER D'AUTRE UNITE", "JOUEUR 2 : BOARD PLEIN", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }

            if (_net != null && !fromNetwork)
            {
                string otherPlayer = (player == "player1") ? "player2" : "player1";
                _net.SendLine($"CMD_SummonCard|{cardIndex}|{otherPlayer}");
            }
        }

        public void SummonCardToFight(int cardIndex, string player, bool fromNetwork = false)
        {
            if (gameplay.fightPhase && BControlPhase.Text == "FIIIGHT")
            {
                switch (player)
                {
                    case "player1":
                        if (player1Deck.FightZone.Count < player2Deck.FightZone.Count)
                        {
                            if (player1Deck.FightZone.Count < player1Deck.fightZoneSize)
                                MoveCard(cardIndex, player, "Board", player1Deck.Board, player1Deck.FightZone, PbPlayer1FightZone, LPlayer1FightZoneCardAttack, LPlayer1FightZoneCardHealth);
                        }
                        break;
                    case "player2":
                        if (player2Deck.FightZone.Count < player1Deck.FightZone.Count)
                        {
                            if (player2Deck.FightZone.Count < player2Deck.fightZoneSize)
                                MoveCard(cardIndex, player, "Board", player2Deck.Board, player2Deck.FightZone, PbPlayer2FightZone, LPlayer2FightZoneCardAttack, LPlayer2FightZoneCardHealth);
                        }
                        break;
                }
            }
            else
            {
                switch (player)
                {
                    case "player1":
                        if (player1Deck.FightZone.Count < player1Deck.fightZoneSize)
                            MoveCard(cardIndex, player, "Board", player1Deck.Board, player1Deck.FightZone, PbPlayer1FightZone, LPlayer1FightZoneCardAttack, LPlayer1FightZoneCardHealth);
                        break;
                    case "player2":
                        if (player2Deck.FightZone.Count < player2Deck.fightZoneSize)
                            MoveCard(cardIndex, player, "Board", player2Deck.Board, player2Deck.FightZone, PbPlayer2FightZone, LPlayer2FightZoneCardAttack, LPlayer2FightZoneCardHealth);
                        break;
                }
                StartFightPhase();
            }

            if (_net != null && !fromNetwork)
            {
                string otherPlayer = (player == "player1") ? "player2" : "player1";
                _net.SendLine($"CMD_SummonCardToFight|{cardIndex}|{otherPlayer}");
            }
        }

        public void RemoveCardFromFight(int cardIndex, string player, bool fromNetwork = false)
        {
            switch (player)
            {
                case "player1":
                    MoveCard(cardIndex, player, "FightZone", player1Deck.FightZone, player1Deck.Board, PbPlayer1Board, LPlayer1BoardCardAttack, LPlayer1BoardCardHealth);
                    if (player1Deck.FightZone.Count == 0)
                    {
                        EndFightPhase();
                    }
                    break;
                case "player2":
                    MoveCard(cardIndex, player, "FightZone", player2Deck.FightZone, player2Deck.Board, PbPlayer2Board, LPlayer2BoardCardAttack, LPlayer2BoardCardHealth);
                    if (player2Deck.FightZone.Count == 0)
                    {
                        EndFightPhase();
                    }
                    break;
            }

            if (_net != null && !fromNetwork)
            {
                string otherPlayer = (player == "player1") ? "player2" : "player1";
                _net.SendLine($"CMD_RemoveCardFromFight|{cardIndex}|{otherPlayer}");
            }
        }

        public void CardDeathFromFight(int cardIndex, string player)
        {
            switch (player)
            {
                case "player1":
                    player1Deck.MoveCard(cardIndex, player1Deck.FightZone, player1Deck.Graveyard);
                    break;
                case "player2":
                    player2Deck.MoveCard(cardIndex, player2Deck.FightZone, player2Deck.Graveyard);
                    break;
            }
            UpdateFightZoneDisplay(player);
        }
        #region Non factorisé
        /*private void SummonCard(int cardIndex, string player)
        {
            if (player == "player1")
            {
                if (player1Deck.Hand[cardIndex].manaCost <= gameplay.player1Mana)
                {
                    PayingMana(player1Deck.Hand[cardIndex].manaCost, player);

                    if (cardIndex >= 0 && cardIndex < player1Deck.Hand.Count)
                    {
                        player1Deck.SummonCard(cardIndex);

                        PbPlayer1Board[player1Deck.Board.Count - 1].BackgroundImage = GetCardImage(player1Deck.Board[player1Deck.Board.Count - 1]);
                        PbPlayer1Board[player1Deck.Board.Count - 1].Visible = true;

                        LPlayer1BoardCardAttack[player1Deck.Board.Count - 1].Text = player1Deck.Board[player1Deck.Board.Count - 1].attack.ToString();
                        LPlayer1BoardCardAttack[player1Deck.Board.Count - 1].Visible = true;
                        LPlayer1BoardCardHealth[player1Deck.Board.Count - 1].Text = player1Deck.Board[player1Deck.Board.Count - 1].health.ToString();
                        LPlayer1BoardCardHealth[player1Deck.Board.Count - 1].Visible = true;

                        UpdateHandDisplay(player);
                    }
                    ActionPlayed();
                }
            }
            if (player == "player2")
            {
                if (player2Deck.Hand[cardIndex].manaCost <= gameplay.player2Mana)
                {
                    PayingMana(player2Deck.Hand[cardIndex].manaCost, player);

                    if (cardIndex >= 0 && cardIndex < player2Deck.Hand.Count)
                    {
                        player2Deck.SummonCard(cardIndex);

                        PbPlayer2Board[player2Deck.Board.Count - 1].BackgroundImage = GetCardImage(player2Deck.Board[player2Deck.Board.Count - 1]);
                        PbPlayer2Board[player2Deck.Board.Count - 1].Visible = true;

                        LPlayer2BoardCardAttack[player2Deck.Board.Count - 1].Text = player2Deck.Board[player2Deck.Board.Count - 1].attack.ToString();
                        LPlayer2BoardCardAttack[player2Deck.Board.Count - 1].Visible = true;
                        LPlayer2BoardCardHealth[player2Deck.Board.Count - 1].Text = player2Deck.Board[player2Deck.Board.Count - 1].health.ToString();
                        LPlayer2BoardCardHealth[player2Deck.Board.Count - 1].Visible = true;

                        UpdateHandDisplay(player);
                    }
                    ActionPlayed();
                }
            }
        }

        public void SummonCardToFight(int cardIndex, string player)
        {
            if (player == "player1")
            {
                if (cardIndex >= 0 && cardIndex < player1Deck.Board.Count)
                {
                    player1Deck.SummonCardToFight(cardIndex);

                    PbPlayer1FightZone[player1Deck.FightZone.Count - 1].BackgroundImage = GetCardImage(player1Deck.FightZone[player1Deck.FightZone.Count - 1]);
                    PbPlayer1FightZone[player1Deck.FightZone.Count - 1].Visible = true;

                    LPlayer1FightZoneCardAttack[player1Deck.FightZone.Count - 1].Text = player1Deck.FightZone[player1Deck.FightZone.Count - 1].attack.ToString();
                    LPlayer1FightZoneCardAttack[player1Deck.FightZone.Count - 1].Visible = true;
                    LPlayer1FightZoneCardHealth[player1Deck.FightZone.Count - 1].Text = player1Deck.FightZone[player1Deck.FightZone.Count - 1].health.ToString();
                    LPlayer1FightZoneCardHealth[player1Deck.FightZone.Count - 1].Visible = true;

                    UpdateBoardDisplay(player);
                }
            }
            if (player == "player2")
            {
                if (cardIndex >= 0 && cardIndex < player2Deck.Board.Count)
                {
                    player2Deck.SummonCardToFight(cardIndex);

                    PbPlayer2FightZone[player2Deck.FightZone.Count - 1].BackgroundImage = GetCardImage(player2Deck.FightZone[player2Deck.FightZone.Count - 1]);
                    PbPlayer2FightZone[player2Deck.FightZone.Count - 1].Visible = true;

                    LPlayer2FightZoneCardAttack[player2Deck.FightZone.Count - 1].Text = player2Deck.FightZone[player2Deck.FightZone.Count - 1].attack.ToString();
                    LPlayer2FightZoneCardAttack[player2Deck.FightZone.Count - 1].Visible = true;
                    LPlayer2FightZoneCardHealth[player2Deck.FightZone.Count - 1].Text = player2Deck.FightZone[player2Deck.FightZone.Count - 1].health.ToString();
                    LPlayer2FightZoneCardHealth[player2Deck.FightZone.Count - 1].Visible = true;

                    UpdateBoardDisplay(player);
                }
            }
        }

        public void RemoveCardFromFight(int cardIndex, string player)
        {
            if (player == "player1")
            {
                if (cardIndex >= 0 && cardIndex < player1Deck.FightZone.Count)
                {
                    player1Deck.RemoveCardFromFight(cardIndex);

                    PbPlayer1Board[player1Deck.Board.Count - 1].BackgroundImage = GetCardImage(player1Deck.Board[player1Deck.Board.Count - 1]);
                    PbPlayer1Board[player1Deck.Board.Count - 1].Visible = true;

                    LPlayer1BoardCardAttack[player1Deck.Board.Count - 1].Text = player1Deck.Board[player1Deck.Board.Count - 1].attack.ToString();
                    LPlayer1BoardCardAttack[player1Deck.Board.Count - 1].Visible = true;
                    LPlayer1BoardCardHealth[player1Deck.Board.Count - 1].Text = player1Deck.Board[player1Deck.Board.Count - 1].health.ToString();
                    LPlayer1BoardCardHealth[player1Deck.Board.Count - 1].Visible = true;

                    UpdateFightZoneDisplay(player);
                }
            }
            if (player == "player2")
            {
                if (cardIndex >= 0 && cardIndex < player2Deck.FightZone.Count)
                {
                    player2Deck.RemoveCardFromFight(cardIndex);

                    PbPlayer2Board[player2Deck.Board.Count - 1].BackgroundImage = GetCardImage(player2Deck.Board[player2Deck.Board.Count - 1]);
                    PbPlayer2Board[player2Deck.Board.Count - 1].Visible = true;

                    LPlayer2BoardCardAttack[player2Deck.Board.Count - 1].Text = player2Deck.Board[player2Deck.Board.Count - 1].attack.ToString();
                    LPlayer2BoardCardAttack[player2Deck.Board.Count - 1].Visible = true;
                    LPlayer2BoardCardHealth[player2Deck.Board.Count - 1].Text = player2Deck.Board[player2Deck.Board.Count - 1].health.ToString();
                    LPlayer2BoardCardHealth[player2Deck.Board.Count - 1].Visible = true;

                    UpdateFightZoneDisplay(player);
                }
            }
        }
        */
        #endregion
        #endregion

        #region UpdateDisplay

        private void UpdateAllDisplay()
        {
            UpdateDeckCountDisplay("player1");
            UpdateDeckCountDisplay("player2");

            UpdateGraveyardCountDisplay("player1");
            UpdateGraveyardCountDisplay("player2");

            UpdateHandDisplay("player1");
            UpdateHandDisplay("player2");

            UpdateBoardDisplay("player1");
            UpdateBoardDisplay("player2");

            UpdateFightZoneDisplay("player1");
            UpdateFightZoneDisplay("player2");

            UpdateNexusHPDisplay("player1");
            UpdateNexusHPDisplay("player2");

            UpdateManaDisplay("player1");
            UpdateManaDisplay("player2");

            UpdateManaMaxDisplay("player1");
            UpdateManaMaxDisplay("player2");

            UpdateButtonDisplay();
        }
        private void UpdateDeckCountDisplay(string player)
        {
            switch (player)
            {
                case "player1":
                    LPlayer1DeckCount.Text = player1Deck.Deck.Count.ToString();
                    break;
                case "player2":
                    LPlayer2DeckCount.Text = player2Deck.Deck.Count.ToString();
                    break;
            }
        }
        private void UpdateGraveyardCountDisplay(string player)
        {
            switch (player)
            {
                case "player1":
                    LPlayer1GraveyardCount.Text = player1Deck.Graveyard.Count.ToString();
                    break;
                case "player2":
                    LPlayer2GraveyardCount.Text = player2Deck.Graveyard.Count.ToString();
                    break;
            }
        }
        private void UpdateHandDisplay(string player)
        {
            if (player == "player1")
            {
                // Réinitialiser l'affichage des cartes dans la main
                for (int i = 0; i < player1Deck.Hand.Count; i++)
                {
                    // Afficher les cartes restantes dans la main du joueur 1
                    PbPlayer1Hand[i].BackgroundImage = GetCardImage(player1Deck.Hand[i]);
                    PbPlayer1Hand[i].Visible = true;
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player1Deck.Hand.Count; i < PbPlayer1Hand.Length; i++)
                {
                    PbPlayer1Hand[i].Visible = false;
                }
            }
            if (player == "player2")
            {
                // Réinitialiser l'affichage des cartes dans la main
                for (int i = 0; i < player2Deck.Hand.Count; i++)
                {
                    if(_net == null)
                        // Afficher les cartes restantes dans la main du joueur 1
                        PbPlayer2Hand[i].BackgroundImage = GetCardImage(player2Deck.Hand[i]);
                    else
                    {
                        PbPlayer2Hand[i].BackgroundImage = Properties.Resources.Card_Back;
                        PbPlayer2Hand[i].Enabled = false;
                    }
                        
                    PbPlayer2Hand[i].Visible = true;
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player2Deck.Hand.Count; i < PbPlayer2Hand.Length; i++)
                {
                    PbPlayer2Hand[i].Visible = false;
                }
            }
        }

        private void UpdateBoardDisplay(string player)
        {
            if (player == "player1")
            {
                // Réinitialiser l'affichage des cartes du board
                for (int i = 0; i < player1Deck.Board.Count; i++)
                {
                    // Afficher les cartes restantes dans la main du joueur 1
                    PbPlayer1Board[i].BackgroundImage = GetCardImage(player1Deck.Board[i]);
                    PbPlayer1Board[i].Visible = true;
                    LPlayer1BoardCardAttack[i].Text = player1Deck.Board[i].attack.ToString();
                    LPlayer1BoardCardHealth[i].Text = player1Deck.Board[i].health.ToString();
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player1Deck.Board.Count; i < PbPlayer1Board.Length; i++)
                {
                    PbPlayer1Board[i].Visible = false;
                    LPlayer1BoardCardAttack[i].Visible = false;
                    LPlayer1BoardCardHealth[i].Visible = false;
                }
            }
            if (player == "player2")
            {
                // Réinitialiser l'affichage des cartes dans la main
                for (int i = 0; i < player2Deck.Board.Count; i++)
                {
                    // Afficher les cartes restantes dans la main du joueur 1
                    PbPlayer2Board[i].BackgroundImage = GetCardImage(player2Deck.Board[i]);
                    PbPlayer2Board[i].Visible = true;
                    if (_net != null)
                        PbPlayer2Board[i].Enabled = false;

                    LPlayer2BoardCardAttack[i].Text = player2Deck.Board[i].attack.ToString();
                    LPlayer2BoardCardHealth[i].Text = player2Deck.Board[i].health.ToString();
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player2Deck.Board.Count; i < PbPlayer2Board.Length; i++)
                {
                    PbPlayer2Board[i].Visible = false;
                    LPlayer2BoardCardAttack[i].Visible = false;
                    LPlayer2BoardCardHealth[i].Visible = false;
                }
            }
        }

        private void UpdateFightZoneDisplay(string player)
        {
            if (player == "player1")
            {
                // Réinitialiser l'affichage des cartes du board
                for (int i = 0; i < player1Deck.FightZone.Count; i++)
                {
                    // Afficher les cartes restantes dans la main du joueur 1
                    PbPlayer1FightZone[i].BackgroundImage = GetCardImage(player1Deck.FightZone[i]);
                    PbPlayer1FightZone[i].Visible = true;
                    LPlayer1FightZoneCardAttack[i].Text = player1Deck.FightZone[i].attack.ToString();
                    LPlayer1FightZoneCardHealth[i].Text = player1Deck.FightZone[i].health.ToString();
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player1Deck.FightZone.Count; i < PbPlayer1FightZone.Length; i++)
                {
                    PbPlayer1FightZone[i].Visible = false;
                    LPlayer1FightZoneCardAttack[i].Visible = false;
                    LPlayer1FightZoneCardHealth[i].Visible = false;
                }
            }
            if (player == "player2")
            {
                // Réinitialiser l'affichage des cartes dans la main
                for (int i = 0; i < player2Deck.FightZone.Count; i++)
                {
                    // Afficher les cartes restantes dans la main du joueur 1
                    PbPlayer2FightZone[i].BackgroundImage = GetCardImage(player2Deck.FightZone[i]);
                    PbPlayer2FightZone[i].Visible = true;
                    if (_net != null)
                        PbPlayer2Board[i].Enabled = false;

                    LPlayer2FightZoneCardAttack[i].Text = player2Deck.FightZone[i].attack.ToString();
                    LPlayer2FightZoneCardHealth[i].Text = player2Deck.FightZone[i].health.ToString();
                }
                // Masquer les PictureBox restantes si la main est plus courte que la taille de la PictureBox array
                for (int i = player2Deck.FightZone.Count; i < PbPlayer2FightZone.Length; i++)
                {
                    PbPlayer2FightZone[i].Visible = false;
                    LPlayer2FightZoneCardAttack[i].Visible = false;
                    LPlayer2FightZoneCardHealth[i].Visible = false;
                }
            }
        }
        private void UpdateNexusHPDisplay(string player)
        {
            if (player == "player1")
            {
                LPlayer1NexusHP.Text = gameplay.player1NexusHP.ToString();
            }
            else if (player == "player2")
            {
                LPlayer2NexusHP.Text = gameplay.player2NexusHP.ToString();
            }
        }
        private void UpdateManaDisplay(string player)
        {
            if (player == "player1")
            {
                LPlayer1Mana.Text = gameplay.player1Mana.ToString();
            }
            else if (player == "player2")
            {
                LPlayer2Mana.Text = gameplay.player2Mana.ToString();
            }
        }
        private void UpdateManaMaxDisplay(string player)
        {
            if (player == "player1")
            {
                LPlayer1ManaMax.Text = gameplay.player1ManaMax.ToString();
            }
            else if (player == "player2")
            {
                LPlayer2ManaMax.Text = gameplay.player2ManaMax.ToString();
            }
        }

        private void UpdateHealthDisplay(int CardIndex, Card player1Card, Card player2Card)
        {
            LPlayer1FightZoneCardHealth[CardIndex].Text = player1Card.health.ToString();
            LPlayer2FightZoneCardHealth[CardIndex].Text = player2Card.health.ToString();
        }
        private void UpdateButtonDisplay()
        {
            if (gameplay.attackerPhase)
                BControlPhase.Text = "CHAAARGE";

            if (gameplay.defenserPhase)
                BControlPhase.Text = "FIIIGHT";
        }

        private Image GetCardImage(Card card)
        {
            // Retourner l'image associée à la carte
            string cardImageName = "Card_" + card.name;
            return (Bitmap)Properties.Resources.ResourceManager.GetObject(cardImageName);
        }
        #endregion

        #region FIGHT
        private void StartFightPhase()
        {
            if (!gameplay.fightPhase)
            {
                gameplay.fightPhase = true;
                gameplay.attackerPhase = true;
                BControlPhase.Text = "CHAAARGE";
            }
            DisableCurrentPlayerHand();

        }
        private void EndFightPhase()
        {
            if (gameplay.fightPhase)
            {
                gameplay.fightPhase = false;
            }
            EnableCurrentPlayerHand();
            BControlPhase.Text = "PASS";

        }
        private void FIGHT(string playerDefending, List<Card> attacker, List<Card> defenser, bool fromNetwork = false)
        {
            int i = 0;
            for (; i < defenser.Count; i++)
            {
                Fight(i, playerDefending, attacker[i], defenser[i]);
            }
            for (; i < attacker.Count; i++)
            {
                NexusHit(playerDefending, attacker[i]);
            }
            CheckGameOver();
            CheckDeath();

            gameplay.defenserPhase = false;
            gameplay.fightPhase = false;
            BControlPhase.Text = "PASS";
            ActionPlayed();
        }
        private void CheckDeath()
        {
            while (player1Deck.FightZone.Count != 0)
            {
                if (player1Deck.FightZone[0].health <= 0)
                {
                    CardDeathFromFight(0, "player1");
                    UpdateGraveyardCountDisplay("player1");
                }
                else
                    RemoveCardFromFight(0, "player1", fromNetwork: true);
            }
            while (player2Deck.FightZone.Count != 0)
            {
                if (player2Deck.FightZone[0].health <= 0)
                {
                    CardDeathFromFight(0, "player2");
                    UpdateGraveyardCountDisplay("player2");
                }
                else
                    RemoveCardFromFight(0, "player2", fromNetwork: true);
            }
        }

        private void Fight(int CardIndex, string playerDefending, Card attacker, Card defender)
        {
            gameplay.Attack(attacker, defender, playerDefending);
            UpdateHealthDisplay(CardIndex, attacker, defender);
            UpdateNexusHPDisplay(playerDefending);
        }

        private void NexusHit(string player, Card siege)
        {
            gameplay.NexusHit(player, siege);
            UpdateNexusHPDisplay("player1");
            UpdateNexusHPDisplay("player2");
        }
        private void CheckGameOver()
        {
            if (gameplay.player1NexusHP <= 0)
                GameOverVictory("JOUEUR 2", "LE NEXUS DU JOUEUR 1 EST DETRUIT");
            if (gameplay.player2NexusHP <= 0)
                GameOverVictory("JOUEUR 1", "LE NEXUS DU JOUEUR 2 EST DETRUIT");
        }

        private void GameOverVictory(string winner, string wincondition)
        {
            if (_net == null)
            {
                MessageBox.Show(wincondition, "VICTOIRE : " + winner, MessageBoxButtons.OK, MessageBoxIcon.Information);
                PbVictoryScreen.BackgroundImage = Properties.Resources.Board_Victory;
                PbVictoryScreen.BringToFront();
                PbVictoryScreen.Visible = true;
            }
            else
            {
                if(winner == "JOUEUR 1")
                {
                    MessageBox.Show("NEXUS ENNEMI DETRUIT", "VICTOIRE !", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PbVictoryScreen.BackgroundImage = Properties.Resources.Board_Victory;
                    PbVictoryScreen.BringToFront();
                    PbVictoryScreen.Visible = true;
                }                
                else
                {
                    MessageBox.Show("NEXUS DETRUIT", "DEFAITE !", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PbVictoryScreen.BackgroundImage = Properties.Resources.Board_Defeat;
                    PbVictoryScreen.BringToFront();
                    PbVictoryScreen.Visible = true;
                }
                    
            }

            int marginBottom = 20;
            BExit.Location = new Point(
                (PbVictoryScreen.ClientSize.Width - BExit.Width) / 2,
                PbVictoryScreen.ClientSize.Height - BExit.Height - marginBottom
            );

            BExit.BringToFront();
        }
        private void GameOverDraw(string wincondition)
        {
            MessageBox.Show(wincondition, "EGALITER !", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PbVictoryScreen.BackgroundImage = Properties.Resources.Board_Defeat;
            PbVictoryScreen.BringToFront();
            PbVictoryScreen.Visible = true;

            int marginBottom = 20;
            BExit.Location = new Point(
                (PbVictoryScreen.ClientSize.Width - BExit.Width) / 2,
                PbVictoryScreen.ClientSize.Height - BExit.Height - marginBottom
            );

            BExit.BringToFront();
        }
                
        
        #endregion

        #region Button
        private void BControlPhase_Click(object sender, EventArgs e)
        {
            ControlPhase(fromNetwork: false);
        }

        private void ControlPhase(bool fromNetwork = false)
        {
            if (gameplay.fightPhase && gameplay.attackerPhase)
            {
                if (gameplay.player1AttackToken && gameplay.currentPlayer == 1)
                {
                    RemoveAttackToken(1);
                }
                else if (gameplay.player2AttackToken && gameplay.currentPlayer == 2)
                {
                    RemoveAttackToken(2);
                }

                gameplay.attackerPhase = false;
                gameplay.defenserPhase = true;
                BControlPhase.Text = "FIIIGHT";
                ActionPlayed();
                if (_net != null && !fromNetwork)
                    _net.SendLine("CMD_ControlPhase");
            }
            else if (gameplay.fightPhase && gameplay.defenserPhase)
            {
                switch (gameplay.attackPlayer)
                {
                    case 1:
                        FIGHT("player2", player1Deck.FightZone, player2Deck.FightZone);
                    break;
                    case 2:
                        FIGHT("player1", player2Deck.FightZone, player1Deck.FightZone);
                    break;
                }

                if (_net != null && !fromNetwork)
                    _net.SendLine("CMD_ControlPhase");

            }
            else
            {
                PassTurn();
                if (_net != null && !fromNetwork)
                    _net.SendLine("CMD_ControlPhase");
            }

            
        }
        private void CloseNetwork(bool sendQuit)
        {
            if (_closing) return;
            _closing = true;

            try
            {
                if (sendQuit)
                {
                    try { _net?.SendLine("CMD_QUIT"); } catch { }
                }

                _net?.Dispose();
                _net = null;

                _clientListener?.Close();
                _clientListener = null;

                _listener?.Stop();
                _listener = null;
            }
            catch { }
        }


        private void BExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void GameWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Empêche double fermeture
            if (_closing)
                return;

            _closing = true;

            // Fermer le réseau proprement
            CloseNetwork(sendQuit: true);

            // Sauvegarde uniquement si on était en local
            if (!wasMultiplayer)
            {
                player1Deck.SaveGame("player1");
                player2Deck.SaveGame("player2");
                gameplay.SaveGame();
            }
        }


    }
}
