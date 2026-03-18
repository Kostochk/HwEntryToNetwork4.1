namespace Hw_EntryToNetwork_4._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            topPanel = new Panel();
            lblTitle = new Label();
            lblServer = new Label();
            txtServerAddress = new TextBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            btnConnect = new Button();
            cmbTypeMessage = new ComboBox();
            btnDisconnect = new Button();
            lblStatus = new Label();
            lblStatusValue = new Label();
            centerPanel = new Panel();
            lblMessages = new Label();
            lstMessages = new ListBox();
            lblDetails = new Label();
            rtbMessageDetails = new RichTextBox();
            bottomPanel = new Panel();
            btnClearMessages = new Button();
            btnExportLog = new Button();
            lbTypeMessage = new Label();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            centerPanel.SuspendLayout();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(240, 240, 240);
            topPanel.Controls.Add(lbTypeMessage);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblServer);
            topPanel.Controls.Add(txtServerAddress);
            topPanel.Controls.Add(lblPort);
            topPanel.Controls.Add(numPort);
            topPanel.Controls.Add(btnConnect);
            topPanel.Controls.Add(cmbTypeMessage);
            topPanel.Controls.Add(btnDisconnect);
            topPanel.Controls.Add(lblStatus);
            topPanel.Controls.Add(lblStatusValue);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(15);
            topPanel.Size = new Size(900, 120);
            topPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblTitle.Location = new Point(15, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(194, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📨 Message Receiver";
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(15, 50);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(72, 15);
            lblServer.TabIndex = 1;
            lblServer.Text = "Multicast IP:";
            // 
            // txtServerAddress
            // 
            txtServerAddress.Location = new Point(110, 47);
            txtServerAddress.Name = "txtServerAddress";
            txtServerAddress.Size = new Size(200, 23);
            txtServerAddress.TabIndex = 2;
            txtServerAddress.Text = "239.0.0.222";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(330, 50);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 3;
            lblPort.Text = "Port:";
            // 
            // numPort
            // 
            numPort.Location = new Point(370, 47);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(80, 23);
            numPort.TabIndex = 4;
            numPort.Value = new decimal(new int[] { 8888, 0, 0, 0 });
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.FromArgb(0, 120, 215);
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(470, 45);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(100, 30);
            btnConnect.TabIndex = 5;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += BtnConnect_Click;
            // 
            // cmbTypeMessage
            // 
            cmbTypeMessage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTypeMessage.FormattingEnabled = true;
            cmbTypeMessage.Location = new Point(706, 52);
            cmbTypeMessage.Margin = new Padding(3, 2, 3, 2);
            cmbTypeMessage.Name = "cmbTypeMessage";
            cmbTypeMessage.Size = new Size(176, 23);
            cmbTypeMessage.TabIndex = 10;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.FromArgb(200, 50, 50);
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Enabled = false;
            btnDisconnect.FlatAppearance.BorderSize = 0;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.Location = new Point(580, 45);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(100, 30);
            btnDisconnect.TabIndex = 6;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += BtnDisconnect_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(15, 85);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(45, 15);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status:";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 9F);
            lblStatusValue.ForeColor = Color.Red;
            lblStatusValue.Location = new Point(70, 85);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(79, 15);
            lblStatusValue.TabIndex = 8;
            lblStatusValue.Text = "Disconnected";
            // 
            // centerPanel
            // 
            centerPanel.BackColor = Color.White;
            centerPanel.Controls.Add(lblMessages);
            centerPanel.Controls.Add(lstMessages);
            centerPanel.Controls.Add(lblDetails);
            centerPanel.Controls.Add(rtbMessageDetails);
            centerPanel.Dock = DockStyle.Fill;
            centerPanel.Location = new Point(0, 120);
            centerPanel.Name = "centerPanel";
            centerPanel.Padding = new Padding(15);
            centerPanel.Size = new Size(900, 370);
            centerPanel.TabIndex = 1;
            // 
            // lblMessages
            // 
            lblMessages.AutoSize = true;
            lblMessages.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMessages.ForeColor = Color.FromArgb(50, 50, 50);
            lblMessages.Location = new Point(15, 10);
            lblMessages.Name = "lblMessages";
            lblMessages.Size = new Size(142, 19);
            lblMessages.TabIndex = 0;
            lblMessages.Text = "Received Messages:";
            // 
            // lstMessages
            // 
            lstMessages.BorderStyle = BorderStyle.FixedSingle;
            lstMessages.Font = new Font("Consolas", 9F);
            lstMessages.FormattingEnabled = true;
            lstMessages.Location = new Point(15, 35);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(400, 310);
            lstMessages.TabIndex = 1;
            lstMessages.SelectedIndexChanged += LstMessages_SelectedIndexChanged;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetails.ForeColor = Color.FromArgb(50, 50, 50);
            lblDetails.Location = new Point(430, 10);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(120, 19);
            lblDetails.TabIndex = 2;
            lblDetails.Text = "Message Details:";
            // 
            // rtbMessageDetails
            // 
            rtbMessageDetails.BackColor = Color.FromArgb(250, 250, 250);
            rtbMessageDetails.BorderStyle = BorderStyle.FixedSingle;
            rtbMessageDetails.Font = new Font("Segoe UI", 9F);
            rtbMessageDetails.Location = new Point(430, 35);
            rtbMessageDetails.Name = "rtbMessageDetails";
            rtbMessageDetails.ReadOnly = true;
            rtbMessageDetails.Size = new Size(455, 310);
            rtbMessageDetails.TabIndex = 3;
            rtbMessageDetails.Text = "";
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.FromArgb(240, 240, 240);
            bottomPanel.Controls.Add(btnClearMessages);
            bottomPanel.Controls.Add(btnExportLog);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 490);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Padding = new Padding(15);
            bottomPanel.Size = new Size(900, 60);
            bottomPanel.TabIndex = 2;
            // 
            // btnClearMessages
            // 
            btnClearMessages.BackColor = Color.FromArgb(100, 100, 100);
            btnClearMessages.Cursor = Cursors.Hand;
            btnClearMessages.FlatAppearance.BorderSize = 0;
            btnClearMessages.FlatStyle = FlatStyle.Flat;
            btnClearMessages.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearMessages.ForeColor = Color.White;
            btnClearMessages.Location = new Point(15, 12);
            btnClearMessages.Name = "btnClearMessages";
            btnClearMessages.Size = new Size(130, 36);
            btnClearMessages.TabIndex = 0;
            btnClearMessages.Text = "Clear Messages";
            btnClearMessages.UseVisualStyleBackColor = false;
            btnClearMessages.Click += BtnClearMessages_Click;
            // 
            // btnExportLog
            // 
            btnExportLog.BackColor = Color.FromArgb(0, 150, 100);
            btnExportLog.Cursor = Cursors.Hand;
            btnExportLog.FlatAppearance.BorderSize = 0;
            btnExportLog.FlatStyle = FlatStyle.Flat;
            btnExportLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportLog.ForeColor = Color.White;
            btnExportLog.Location = new Point(155, 12);
            btnExportLog.Name = "btnExportLog";
            btnExportLog.Size = new Size(130, 36);
            btnExportLog.TabIndex = 1;
            btnExportLog.Text = "Export Log";
            btnExportLog.UseVisualStyleBackColor = false;
            btnExportLog.Click += BtnExportLog_Click;
            // 
            // lbTypeMessage
            // 
            lbTypeMessage.AutoSize = true;
            lbTypeMessage.Location = new Point(742, 18);
            lbTypeMessage.Name = "lbTypeMessage";
            lbTypeMessage.Size = new Size(97, 15);
            lbTypeMessage.TabIndex = 11;
            lbTypeMessage.Text = "Type of Message:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(centerPanel);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);
            MinimumSize = new Size(700, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Company Messaging System - Client";
            Load += Form1_Load;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            centerPanel.ResumeLayout(false);
            centerPanel.PerformLayout();
            bottomPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServerAddress;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStatusValue;
        private ComboBox cmbTypeMessage;

        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblMessages;
        private System.Windows.Forms.ListBox lstMessages;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.RichTextBox rtbMessageDetails;

        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Button btnClearMessages;
        private System.Windows.Forms.Button btnExportLog;
        private Label lbTypeMessage;
    }
}
