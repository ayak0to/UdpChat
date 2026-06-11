using System;
using System.Drawing;
using System.IO; 
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UdpChat
{
    public partial class Form1 : Form
    {
        bool alive = false;
        UdpClient client;

        int localPort = 8001;
        int remotePort = 8001;
        int ttl = 20;
        string host = "235.5.5.1";
        IPAddress groupAddress;
        string userName;

        public Form1()
        {
            InitializeComponent();
            loginButton.Enabled = true;   // Кнопка входу активна
            logoutButton.Enabled = false; // Кнопка виходу неактивна
            sendButton.Enabled = false;   // Кнопка відправки неактивна
            chatTextBox.ReadOnly = true;  // Чат тільки для читання

            // Заповнюємо поля налаштувань стандартними значеннями
            hostTextBox.Text = host;
            portTextBox.Text = localPort.ToString();
        }

        // Обробник натискання кнопки "Вхід"
        private void loginButton_Click(object sender, EventArgs e)
        {
            userName = userNameTextBox.Text;
            userNameTextBox.ReadOnly = true;

            host = hostTextBox.Text;
            if (!int.TryParse(portTextBox.Text, out localPort))
            {
                MessageBox.Show("Введіть правильний числовий порт!");
                return;
            }
            remotePort = localPort;

            try
            {
                groupAddress = IPAddress.Parse(host);
                client = new UdpClient(localPort);

                // Підєднання до групового розсилання (мультикаст)
                client.JoinMulticastGroup(groupAddress, ttl);

                // Запускаємо окрему задачу на приймання повідомлень
                alive = true;
                Task receiveTask = new Task(ReceiveMessages);
                receiveTask.Start();

                // Перше повідомлення про те, що новий користувач зайшов
                string message = userName + " доєднався до чату";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, host, remotePort);

                // Міняємо доступність кнопок
                loginButton.Enabled = false;
                logoutButton.Enabled = true;
                sendButton.Enabled = true;

                // Блокуємо зміну налаштувань під час чату
                hostTextBox.ReadOnly = true;
                portTextBox.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Метод для приймання повідомлень (працює у фоні)
        private void ReceiveMessages()
        {
            try
            {
                while (alive)
                {
                    IPEndPoint remoteIp = null;
                    byte[] data = client.Receive(ref remoteIp);
                    string message = Encoding.Unicode.GetString(data);

                    // Додаємо отримане повідомлення в текстове поле через Invoke (безпечно для потоків)
                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToShortTimeString();
                        chatTextBox.Text = time + " " + message + "\r\n" + chatTextBox.Text;
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
                if (!alive) return;
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Обробник натискання кнопки "Відправити"
        private void sendButton_Click(object sender, EventArgs e)
        {
            try
            {
                string message = String.Format("{0}: {1}", userName, messageTextBox.Text);
                byte[] data = Encoding.Unicode.GetBytes(message);

                client.Send(data, data.Length, host, remotePort);
                messageTextBox.Clear(); // Очищаємо поле введення
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Обробник натискання кнопки "Вихід"
        private void logoutButton_Click(object sender, EventArgs e)
        {
            ExitChat();
        }

        // Метод для безпечного виходу з чату
        private void ExitChat()
        {
            try
            {
                // Надсилаємо повідомлення, що ми йдемо
                string message = userName + " покидает чат";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, host, remotePort);

                // Покидаємо мультикаст групу та закриваємо клієнт
                client.DropMulticastGroup(groupAddress);
                alive = false;
                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            // Повертаємо кнопкам початковий стан
            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;

            userNameTextBox.ReadOnly = false;
            hostTextBox.ReadOnly = false;
            portTextBox.ReadOnly = false;
        }

        // Обробник події закриття самої форми
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (alive)
            {
                ExitChat();
            }
        }

        private void fontButton_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = chatTextBox.Font; // Беремо поточний шрифт для старту

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                chatTextBox.Font = fontDialog.Font; // Змінюємо шрифт у вікні чату
            }
        }

        private void saveLogButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
            saveFileDialog.Title = "Зберегти історію чату";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Записуємо весь вміст chatTextBox у вибраний файл
                    File.WriteAllText(saveFileDialog.FileName, chatTextBox.Text);
                    MessageBox.Show("Чат успішно збережено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не вдалося зберегти файл: " + ex.Message);
                }
            }
        }
    }
}