using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Combat_Card_Game
{
    public sealed class NetworkSession : IDisposable
    {
        public TcpClient Client { get; }

        private readonly NetworkStream _stream;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;

        private bool _disposed;

        public NetworkSession(TcpClient client)
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));

            _stream = client.GetStream();
            _reader = new StreamReader(_stream, Encoding.UTF8);
            _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };
        }

        public void SendLine(string line)
        {
            if (_disposed) return;
            try
            {
                _writer.WriteLine(line);
            }
            catch
            {
                // Connexion probablement fermée
            }
        }

        public async Task<string> ReadLineAsync()
        {
            if (_disposed) return null;
            try
            {
                return await _reader.ReadLineAsync();
            }
            catch
            {
                return null;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try { _writer?.Dispose(); } catch { }
            try { _reader?.Dispose(); } catch { }
            try { _stream?.Close(); } catch { }
            try { Client?.Close(); } catch { }
        }
    }
}
