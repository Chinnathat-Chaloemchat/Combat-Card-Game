using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Combat_Card_Game
{
    public static class NetworkService
    {
        public static IPAddress GetLocalIPv4()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip;
            }
            throw new Exception("Aucune adresse IP locale IPv4 trouvée !");
        }

        public static TcpListener CreateListener(IPAddress ipAddress, int port)
        {
            var listener = new TcpListener(ipAddress, port);
            listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            return listener;
        }

        public static async Task<(TcpClient client, TcpListener listener)> AcceptOneClientAsync(
            TcpListener listener,
            CancellationToken token)
        {
            listener.Start();

            try
            {
                // Attendre la connexion d’un client (s’arrête si cancel)
                var acceptTask = listener.AcceptTcpClientAsync();

                // cancellation propre sans bloquer
                var completed = await Task.WhenAny(acceptTask, Task.Delay(Timeout.Infinite, token));
                if (completed != acceptTask)
                    throw new OperationCanceledException(token);

                var client = await acceptTask;
                return (client, listener);
            }
            catch
            {
                // si tu veux, tu peux Stop() ici, mais on laisse le caller décider
                throw;
            }
        }

        public static TcpClient Connect(string hostIp, int port)
        {
            var client = new TcpClient();
            client.Connect(hostIp, port);
            return client;
        }

        public static void SafeClose(TcpClient client)
        {
            try { client?.Close(); } catch { }
        }

        public static void SafeStop(TcpListener listener)
        {
            try { listener?.Stop(); } catch { }
        }
    }
}
