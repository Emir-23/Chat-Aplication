using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatApp
{
    public class ChatClient
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private bool _isConnected = false;
        private string _serverIP;
        private int _serverPort;
        private string _username = "";

        public event Action<string>? MessageReceived;
        public event Action<string>? ConnectionStatusChanged;

        public ChatClient(string serverIP = "127.0.0.1", int serverPort = 8888)
        {
            _serverIP = serverIP;
            _serverPort = serverPort;
        }

        public bool Connect(string username)
        {
            try
            {
                _username = username;
                _client = new TcpClient();
                _client.Connect(_serverIP, _serverPort);
                _stream = _client.GetStream();
                _isConnected = true;

                ConnectionStatusChanged?.Invoke("Bağlandı");
                
                // Sunucuya kullanıcı adını gönder
                SendMessage($"[{_username}] sohbete katıldı");

                // Mesaj dinleme thread'ini başlat
                Thread receiveThread = new Thread(ReceiveMessages);
                receiveThread.Start();

                return true;
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke($"Bağlantı hatası: {ex.Message}");
                return false;
            }
        }

        public void Disconnect()
        {
            try
            {
                if (_isConnected)
                {
                    SendMessage($"[{_username}] sohbetten ayrıldı");
                }
            }
            catch { }

            _isConnected = false;
            _stream?.Close();
            _client?.Close();
            ConnectionStatusChanged?.Invoke("Bağlantı kesildi");
        }

        public void SendMessage(string message)
        {
            if (_isConnected && _stream != null)
            {
                try
                {
                    string fullMessage = $"[{_username}]: {message}";
                    byte[] data = Encoding.UTF8.GetBytes(fullMessage);
                    _stream.Write(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    ConnectionStatusChanged?.Invoke($"Mesaj gönderme hatası: {ex.Message}");
                }
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (_isConnected && _stream != null)
                {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        MessageReceived?.Invoke(message);
                    }
                }
            }
            catch (Exception ex)
            {
                if (_isConnected)
                {
                    ConnectionStatusChanged?.Invoke($"Mesaj alma hatası: {ex.Message}");
                }
            }
        }

        public bool IsConnected => _isConnected;
        public string Username => _username;
    }
}
