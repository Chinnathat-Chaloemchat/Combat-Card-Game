using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Combat_Card_Game
{
    public partial class LoadingScreen : Form
    {
        private int _port = 8000;

        public string _role;
        public bool _host = false;
        public bool _client = false;

        private TcpListener _listener;
        private TcpClient _clientListener;

        private CancellationTokenSource _cts;

        public LoadingScreen(string role)
        {
            InitializeComponent();
            _role = role;

            LRole.Text = role;

            if (role == "Hote")
            {
                _host = true;
                Host();
            }
            else
            {
                _client = true;
                SetupClientUi();
            }
        }

        #region Host

        private async void Host()
        {
            try
            {
                IPAddress localIP = NetworkService.GetLocalIPv4();

                LIPHost.Text = "IP locale : " + localIP;
                LIPHost.Visible = true;

                _cts = new CancellationTokenSource();

                _listener = NetworkService.CreateListener(localIP, _port);

                // attend 1 client
                var result = await NetworkService.AcceptOneClientAsync(_listener, _cts.Token);
                _clientListener = result.client;

                SuccessConnect(true, _clientListener, _listener);
            }
            catch (OperationCanceledException)
            {
                // annulé: rien à faire
            }
            catch (Exception)
            {
                // tu peux afficher un message si tu veux
                // MessageBox.Show("Erreur host: " + ex.Message);
            }
        }

        #endregion

        #region Client

        private void SetupClientUi()
        {
            LIPClient.Visible = true;
            LIPClient.Enabled = true;

            TbIPClient.Visible = true;
            TbIPClient.Enabled = true;

            BConnect.Visible = true;
            BConnect.Enabled = true;
        }

        private void ConnectToHost(string hostIP, int port)
        {
            try
            {
                _clientListener = NetworkService.Connect(hostIP, port);
                SuccessConnect(true, _clientListener);
            }
            catch
            {
                MessageBox.Show("Pas d'hôte trouvé à cette adresse IP");
            }
        }

        #endregion

        private void BCancel_Click(object sender, EventArgs e)
        {
            if (_role == "Hote")
            {
                try { _cts?.Cancel(); } catch { }
                NetworkService.SafeStop(_listener);
                _listener = null;
            }

            if (_role == "Client")
            {
                NetworkService.SafeClose(_clientListener);
                _clientListener = null;
            }

            Close();
        }

        private void BConnect_Click(object sender, EventArgs e)
        {
            string hostIP = TbIPClient.Text;
            ConnectToHost(hostIP, _port);
        }

        private void SuccessConnect(bool connected, TcpClient clientListener = null, TcpListener listener = null)
        {
            if (!connected) return;

            GameWindow gameWindow = new GameWindow(_host, _client);

            if (_host)
            {
                gameWindow.InitializeNewMultiplayerGameHost(listener, clientListener);
            }
            else // client
            {
                gameWindow.InitializeNewMultiplayerGameClient(clientListener);
            }

            gameWindow.Show();
            this.Close();
        }

    }
}
