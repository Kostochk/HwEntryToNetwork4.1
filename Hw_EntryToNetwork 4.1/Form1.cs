using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Hw_EntryToNetwork_4._1
{
    public partial class Form1 : Form
    {
        private UdpClient _client;
        private int _port = 8888;
        private string _multicastIP = "239.0.0.222";
        private bool _isListening = false;
        private Dictionary<string, MessageInfo> _messageData;

        public Form1()
        {
            InitializeComponent();
            _messageData = new Dictionary<string, MessageInfo>();
            this.FormClosing += Form1_FormClosing;
            cmbTypeMessage.Items.AddRange(new object[]
          {
                "Work" , "Hang out" , "Timetable" , "Holidays"
          });
            cmbTypeMessage.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BtnConnect_Click(sender, e);
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (_isListening)
                return;

            try
            {
                _multicastIP = txtServerAddress.Text;
                _port = (int)numPort.Value;

                _client = new UdpClient();
                _client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _client.ExclusiveAddressUse = false;

                IPEndPoint localEP = new IPEndPoint(IPAddress.Any, _port);
                _client.Client.Bind(localEP);

                _client.JoinMulticastGroup(IPAddress.Parse(_multicastIP));

                _isListening = true;

                UpdateConnectionStatus(true, $"Connected to {_multicastIP}:{_port}");
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                txtServerAddress.Enabled = false;
                numPort.Enabled = false;

                StartListening();

                MessageBox.Show("Successfully connected to multicast group!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _isListening = false;
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            StopListening();
            UpdateConnectionStatus(false, "Disconnected");
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            txtServerAddress.Enabled = true;
            numPort.Enabled = true;
        }

        private void StartListening()
        {
            Task.Run(() =>
            {
                IPEndPoint remoteEP = null;
                while (_isListening)
                {
                    try
                    {
                        byte[] data = _client.Receive(ref remoteEP);
                        string message = Encoding.UTF8.GetString(data);
                        string[] parts = message.Split(';')
                                                .Select(s => s.Trim())
                                                .Where(s => !string.IsNullOrEmpty(s))
                                                .ToArray();
                        string typeMessage = GetTypeMessage(cmbTypeMessage.SelectedItem?.ToString() ?? "Work");

                        if (parts[0] == typeMessage)
                        {

                            ProcessReceivedMessage(parts[1], remoteEP);
                        }
                        else if (parts[0] == typeMessage)
                        {

                            ProcessReceivedMessage(parts[1], remoteEP);
                        }
                        else if (parts[0] == typeMessage)
                        {

                            ProcessReceivedMessage(parts[1], remoteEP);
                        }
                        else if (parts[0] == typeMessage)
                        {
                            ProcessReceivedMessage(parts[1], remoteEP);
                        }
                        else if (parts[0] == "extra")
                        {
                            ProcessReceivedMessage(parts[1], remoteEP);
                        }



                    }
                    catch (SocketException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (_isListening)
                        {
                            Invoke(new Action(() =>
                            {
                                MessageBox.Show($"Error receiving message: {ex.Message}",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }));
                        }
                        break;
                    }
                }
            });
        }

        private void ProcessReceivedMessage(string message, IPEndPoint sender)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ProcessReceivedMessage(message, sender)));
                return;
            }

            DateTime timestamp = DateTime.Now;
            string senderInfo = sender != null ? $"{sender.Address}:{sender.Port}" : "Unknown";

            string displayText = $"[{timestamp:HH:mm:ss}] From: {senderInfo}";

            lstMessages.Items.Insert(0, displayText);

            var messageInfo = new MessageInfo
            {
                Message = message,
                Timestamp = timestamp,
                Sender = senderInfo
            };
            _messageData[displayText] = messageInfo;

            lblStatusValue.Text = $"Message received at {timestamp:HH:mm:ss}";
            lblStatusValue.ForeColor = System.Drawing.Color.Green;
        }

        private void LstMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMessages.SelectedItem == null)
                return;

            string selectedKey = lstMessages.SelectedItem.ToString();

            if (_messageData.ContainsKey(selectedKey))
            {
                var msg = _messageData[selectedKey];
                rtbMessageDetails.Clear();
                rtbMessageDetails.AppendText($"Timestamp: {msg.Timestamp:yyyy-MM-dd HH:mm:ss}\n\n");
                rtbMessageDetails.AppendText($"Sender: {msg.Sender}\n\n");
                rtbMessageDetails.AppendText($"Message:\n{msg.Message}");
            }
        }

        private void BtnClearMessages_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Clear all messages?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lstMessages.Items.Clear();
                rtbMessageDetails.Clear();
                _messageData.Clear();
            }
        }

        private void BtnExportLog_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.FileName = $"messages_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter writer = new System.IO.StreamWriter(sfd.FileName))
                        {
                            writer.WriteLine("=== Message Log ===");
                            writer.WriteLine($"Export Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                            writer.WriteLine($"Total Messages: {lstMessages.Items.Count}");
                            writer.WriteLine(new string('=', 50));
                            writer.WriteLine();

                            foreach (var item in lstMessages.Items)
                            {
                                string key = item.ToString();
                                if (_messageData.ContainsKey(key))
                                {
                                    var msg = _messageData[key];
                                    writer.WriteLine($"Timestamp: {msg.Timestamp:yyyy-MM-dd HH:mm:ss}");
                                    writer.WriteLine($"Sender: {msg.Sender}");
                                    writer.WriteLine($"Message: {msg.Message}");
                                    writer.WriteLine(new string('-', 50));
                                }
                            }
                        }

                        MessageBox.Show("Messages exported successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Export error: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateConnectionStatus(bool isConnected, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateConnectionStatus(isConnected, message)));
                return;
            }

            lblStatusValue.Text = message;
            lblStatusValue.ForeColor = isConnected ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void StopListening()
        {
            _isListening = false;

            if (_client != null)
            {
                try
                {
                    _client.DropMulticastGroup(IPAddress.Parse(_multicastIP));
                    _client.Close();
                }
                catch { }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopListening();
        }

        private class MessageInfo
        {
            public string Message { get; set; }
            public DateTime Timestamp { get; set; }
            public string Sender { get; set; }
        }

        private string GetTypeMessage(string typeMessage)
        {
            return typeMessage.ToLower() switch
            {
                "work" => "work",
                "hang out" => "hang out",
                "timetable" => "timetable",
                "holidays" => "holidays",
                _ => "work"
            };
        }
    }
}
