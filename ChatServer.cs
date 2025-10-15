using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatApp
{
    public class ChatServer
    {
        private TcpListener? _listener;
        private List<TcpClient> _clients = new List<TcpClient>();
        private bool _isRunning = false;
        private int _port;

        public event Action<string>? MessageReceived;
        public event Action<string>? ClientConnected;
        public event Action<string>? ClientDisconnected;

        public ChatServer(int port = 8888)
        {
            _port = port;
        }

        public void Start()
        {
            try
            {
                _listener = new TcpListener(IPAddress.Any, _port);
                _listener.Start();
                _isRunning = true;

                Console.WriteLine($"Server başlatıldı. Port: {_port}");

                while (_isRunning)
                {
                    if (_listener.Pending())
                    {
                        TcpClient client = _listener.AcceptTcpClient();
                        _clients.Add(client);
                        
                        string clientInfo = $"{(client.Client.RemoteEndPoint as IPEndPoint)?.Address}:{(client.Client.RemoteEndPoint as IPEndPoint)?.Port}";
                        ClientConnected?.Invoke(clientInfo);
                        
                        Thread clientThread = new Thread(() => HandleClient(client));
                        clientThread.Start();
                    }
                    Thread.Sleep(10);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server hatası: {ex.Message}");
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (client.Connected)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        MessageReceived?.Invoke(message);
                        BroadcastMessage(message, client);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client işleme hatası: {ex.Message}");
            }
            finally
            {
                _clients.Remove(client);
                string clientInfo = $"{(client.Client.RemoteEndPoint as IPEndPoint)?.Address}:{(client.Client.RemoteEndPoint as IPEndPoint)?.Port}";
                ClientDisconnected?.Invoke(clientInfo);
                client.Close();
            }
        }

        private void BroadcastMessage(string message, TcpClient sender)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            
            for (int i = _clients.Count - 1; i >= 0; i--)
            {
                try
                {
                    if (_clients[i] != sender && _clients[i].Connected)
                    {
                        NetworkStream stream = _clients[i].GetStream();
                        stream.Write(data, 0, data.Length);
                    }
                }
                catch
                {
                    _clients.RemoveAt(i);
                }
            }
        }

        public void Stop()
        {
            _isRunning = false;
            foreach (var client in _clients)
            {
                client.Close();
            }
            _clients.Clear();
            _listener?.Stop();
            Console.WriteLine("Server durduruldu.");
        }
    }
}
