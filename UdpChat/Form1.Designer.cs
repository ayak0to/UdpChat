namespace UdpChat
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
            label1 = new Label();
            userNameTextBox = new TextBox();
            loginButton = new Button();
            logoutButton = new Button();
            chatTextBox = new RichTextBox();
            sendButton = new Button();
            messageTextBox = new TextBox();
            hostTextBox = new TextBox();
            portTextBox = new TextBox();
            saveLogButton = new Button();
            fontButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 17);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(71, 14);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(265, 23);
            userNameTextBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(355, 14);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(75, 23);
            loginButton.TabIndex = 2;
            loginButton.Text = "Log in";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // logoutButton
            // 
            logoutButton.Location = new Point(436, 14);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(75, 23);
            logoutButton.TabIndex = 2;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = true;
            logoutButton.Click += logoutButton_Click;
            // 
            // chatTextBox
            // 
            chatTextBox.Location = new Point(23, 54);
            chatTextBox.Name = "chatTextBox";
            chatTextBox.Size = new Size(488, 353);
            chatTextBox.TabIndex = 3;
            chatTextBox.Text = "";
            // 
            // sendButton
            // 
            sendButton.Location = new Point(436, 425);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(75, 23);
            sendButton.TabIndex = 4;
            sendButton.Text = "Send";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // messageTextBox
            // 
            messageTextBox.Location = new Point(25, 423);
            messageTextBox.Name = "messageTextBox";
            messageTextBox.Size = new Size(405, 23);
            messageTextBox.TabIndex = 5;
            // 
            // hostTextBox
            // 
            hostTextBox.Location = new Point(27, 469);
            hostTextBox.Name = "hostTextBox";
            hostTextBox.PlaceholderText = "IP-address";
            hostTextBox.Size = new Size(100, 23);
            hostTextBox.TabIndex = 6;
            // 
            // portTextBox
            // 
            portTextBox.Location = new Point(133, 469);
            portTextBox.Name = "portTextBox";
            portTextBox.PlaceholderText = "Port";
            portTextBox.Size = new Size(100, 23);
            portTextBox.TabIndex = 6;
            // 
            // saveLogButton
            // 
            saveLogButton.Location = new Point(239, 469);
            saveLogButton.Name = "saveLogButton";
            saveLogButton.Size = new Size(75, 23);
            saveLogButton.TabIndex = 4;
            saveLogButton.Text = "Log";
            saveLogButton.UseVisualStyleBackColor = true;
            saveLogButton.Click += saveLogButton_Click;
            // 
            // fontButton
            // 
            fontButton.Location = new Point(320, 469);
            fontButton.Name = "fontButton";
            fontButton.Size = new Size(75, 23);
            fontButton.TabIndex = 4;
            fontButton.Text = "Font";
            fontButton.UseVisualStyleBackColor = true;
            fontButton.Click += fontButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 519);
            Controls.Add(portTextBox);
            Controls.Add(hostTextBox);
            Controls.Add(messageTextBox);
            Controls.Add(fontButton);
            Controls.Add(saveLogButton);
            Controls.Add(sendButton);
            Controls.Add(chatTextBox);
            Controls.Add(logoutButton);
            Controls.Add(loginButton);
            Controls.Add(userNameTextBox);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox userNameTextBox;
        private Button loginButton;
        private Button logoutButton;
        private RichTextBox chatTextBox;
        private Button sendButton;
        private TextBox messageTextBox;
        private TextBox hostTextBox;
        private TextBox portTextBox;
        private Button saveLogButton;
        private Button fontButton;
    }
}
