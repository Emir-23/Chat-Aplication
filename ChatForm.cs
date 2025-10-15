using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChatApp
{
    public partial class ChatForm : Form
    {
        private ChatClient? _client;
        private ChatServer? _server;

        // UI Controls
        private TextBox txtMessage = null!;
        private TextBox txtChat = null!;
        private TextBox txtUsername = null!;
        private TextBox txtServerIP = null!;
        private TextBox txtPort = null!;
        private Button btnSend = null!;
        private Button btnConnect = null!;
        private Button btnDisconnect = null!;
        private Button btnStartServer = null!;
        private Button btnStopServer = null!;
        private Label lblStatus = null!;
        private Label lblUsername = null!;
        private Label lblServerIP = null!;
        private Label lblPort = null!;
        private GroupBox grpConnection = null!;
        private GroupBox grpServer = null!;

        public ChatForm()
        {
            InitializeComponent();
            SetupEventHandlers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "Chat Uygulaması";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Chat area
            txtChat = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Location = new Point(10, 10),
                Size = new Size(560, 250),
                BackColor = Color.White,
                Font = new Font("Consolas", 9)
            };

            // Message input
            txtMessage = new TextBox
            {
                Location = new Point(10, 270),
                Size = new Size(450, 25),
                Font = new Font("Arial", 10)
            };

            // Send button
            btnSend = new Button
            {
                Text = "Gönder",
                Location = new Point(470, 270),
                Size = new Size(100, 25),
                Enabled = false
            };

            // Connection group
            grpConnection = new GroupBox
            {
                Text = "Bağlantı Ayarları",
                Location = new Point(10, 310),
                Size = new Size(280, 120)
            };

            lblUsername = new Label
            {
                Text = "Kullanıcı Adı:",
                Location = new Point(10, 25),
                Size = new Size(80, 20)
            };

            txtUsername = new TextBox
            {
                Location = new Point(95, 23),
                Size = new Size(170, 20)
            };

            lblServerIP = new Label
            {
                Text = "Sunucu IP:",
                Location = new Point(10, 50),
                Size = new Size(80, 20)
            };

            txtServerIP = new TextBox
            {
                Text = "127.0.0.1",
                Location = new Point(95, 48),
                Size = new Size(100, 20)
            };

            lblPort = new Label
            {
                Text = "Port:",
                Location = new Point(200, 50),
                Size = new Size(30, 20)
            };

            txtPort = new TextBox
            {
                Text = "8888",
                Location = new Point(230, 48),
                Size = new Size(35, 20)
            };

            btnConnect = new Button
            {
                Text = "Bağlan",
                Location = new Point(10, 80),
                Size = new Size(80, 25)
            };

            btnDisconnect = new Button
            {
                Text = "Bağlantıyı Kes",
                Location = new Point(95, 80),
                Size = new Size(100, 25),
                Enabled = false
            };

            // Server group
            grpServer = new GroupBox
            {
                Text = "Sunucu Modu",
                Location = new Point(300, 310),
                Size = new Size(270, 120)
            };

            btnStartServer = new Button
            {
                Text = "Sunucuyu Başlat",
                Location = new Point(10, 30),
                Size = new Size(120, 25)
            };

            btnStopServer = new Button
            {
                Text = "Sunucuyu Durdur",
                Location = new Point(140, 30),
                Size = new Size(120, 25),
                Enabled = false
            };

            // Status label
            lblStatus = new Label
            {
                Text = "Bağlantı bekleniyor...",
                Location = new Point(10, 440),
                Size = new Size(560, 20),
                ForeColor = Color.Blue
            };

            // Add controls to groups
            grpConnection.Controls.AddRange(new Control[] {
                lblUsername, txtUsername, lblServerIP, txtServerIP, lblPort, txtPort,
                btnConnect, btnDisconnect
            });

            grpServer.Controls.AddRange(new Control[] {
                btnStartServer, btnStopServer
            });

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                txtChat, txtMessage, btnSend, grpConnection, grpServer, lblStatus
            });

            this.ResumeLayout(false);
        }

        private void SetupEventHandlers()
        {
            btnSend.Click += BtnSend_Click;
            btnConnect.Click += BtnConnect_Click;
            btnDisconnect.Click += BtnDisconnect_Click;
            btnStartServer.Click += BtnStartServer_Click;
            btnStopServer.Click += BtnStopServer_Click;
            txtMessage.KeyPress += TxtMessage_KeyPress;
        }

        private void BtnSend_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMessage.Text) && _client?.IsConnected == true)
            {
                _client.SendMessage(txtMessage.Text);
                txtMessage.Clear();
            }
        }

        private void BtnConnect_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adınızı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(txtPort.Text, out int port))
            {
                _client = new ChatClient(txtServerIP.Text, port);
                _client.MessageReceived += OnMessageReceived;
                _client.ConnectionStatusChanged += OnConnectionStatusChanged;

                if (_client.Connect(txtUsername.Text))
                {
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                    btnSend.Enabled = true;
                    txtUsername.Enabled = false;
                    txtServerIP.Enabled = false;
                    txtPort.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("Geçerli bir port numarası girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            _client?.Disconnect();
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            btnSend.Enabled = false;
            txtUsername.Enabled = true;
            txtServerIP.Enabled = true;
            txtPort.Enabled = true;
        }

        private void BtnStartServer_Click(object? sender, EventArgs e)
        {
            if (int.TryParse(txtPort.Text, out int port))
            {
                _server = new ChatServer(port);
                _server.MessageReceived += OnMessageReceived;
                _server.ClientConnected += OnClientConnected;
                _server.ClientDisconnected += OnClientDisconnected;

                Thread serverThread = new Thread(() => _server.Start());
                serverThread.Start();

                btnStartServer.Enabled = false;
                btnStopServer.Enabled = true;
                lblStatus.Text = $"Sunucu başlatıldı - Port: {port}";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                MessageBox.Show("Geçerli bir port numarası girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStopServer_Click(object? sender, EventArgs e)
        {
            _server?.Stop();
            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
            lblStatus.Text = "Sunucu durduruldu";
            lblStatus.ForeColor = Color.Red;
        }

        private void TxtMessage_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnSend_Click(sender, e);
                e.Handled = true;
            }
        }

        private void OnMessageReceived(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnMessageReceived), message);
                return;
            }

            txtChat.AppendText($"{DateTime.Now:HH:mm:ss} - {message}\r\n");
            txtChat.ScrollToCaret();
        }

        private void OnConnectionStatusChanged(string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnConnectionStatusChanged), status);
                return;
            }

            lblStatus.Text = status;
            lblStatus.ForeColor = status.Contains("Bağlandı") ? Color.Green : Color.Red;
        }

        private void OnClientConnected(string clientInfo)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnClientConnected), clientInfo);
                return;
            }

            txtChat.AppendText($"{DateTime.Now:HH:mm:ss} - Client bağlandı: {clientInfo}\r\n");
            txtChat.ScrollToCaret();
        }

        private void OnClientDisconnected(string clientInfo)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnClientDisconnected), clientInfo);
                return;
            }

            txtChat.AppendText($"{DateTime.Now:HH:mm:ss} - Client ayrıldı: {clientInfo}\r\n");
            txtChat.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _client?.Disconnect();
            _server?.Stop();
            base.OnFormClosing(e);
        }
    }
}
