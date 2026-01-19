using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Combat_Card_Game
{
    public partial class Menu : Form
    {
        
        public Menu()
        {
            InitializeComponent();
        }

        private void BNewGame_Click(object sender, EventArgs e)
        {
            GameWindow gameWindow = new GameWindow();
            gameWindow.InitializeNewGame();
            gameWindow.Show();
            
        }

        private void BContinue_Click(object sender, EventArgs e)
        {
            GameWindow gameWindow = new GameWindow();
            gameWindow.InitializeLoadGame();
            gameWindow.Show();
        }

        private void BExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BHote_Click(object sender, EventArgs e)
        {
            string role = "Hote";

            LoadingScreen loadingScreen = new LoadingScreen(role);
            loadingScreen.Show();
        }

        private void BClient_Click(object sender, EventArgs e)
        {
            string role = "Client";

            LoadingScreen loadingScreen = new LoadingScreen(role);
            loadingScreen.Show();
        }
    }
}
