using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace EntryToNetwork_1._0
{
    public partial class Form1 : Form
    {
        private Socket _socket;
        byte[] messageLogin;

        public Form1()
        {
            InitializeComponent();
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        private async void connectBtn_Click(object sender, EventArgs e)
        {
            if (_socket.Connected)
            {
                MessageBox.Show("Ти вже підключений");
                return;
            }

            if (textBox3.Text == "")
            {
                MessageBox.Show("Введіть логин!");
            }

            await _socket.ConnectAsync(IPAddress.Loopback, 5000);
            messageLogin = Encoding.UTF8.GetBytes(textBox3.Text);
            await _socket.SendAsync(messageLogin);
            MessageBox.Show("Авторізація успішна!");
        }

        private async void sendBtn_Click(object sender, EventArgs e)
        {
            if (!_socket.Connected)
            {
                MessageBox.Show("Ти не підключений!");
                return;
            }

            try
            {
                byte[] message = Encoding.UTF8.GetBytes(textBox1.Text);
                await _socket.SendAsync(message);
                messageLogin = Encoding.UTF8.GetBytes(textBox3.Text);
                await _socket.SendAsync(messageLogin);

                //byte[] buffer = new byte[1024];
                //int received = await _socket.ReceiveAsync(buffer);
                //textBox2.Text = Encoding.UTF8.GetString(buffer, 0, received);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void disconnectBtn_Click(object sender, EventArgs e)
        {
            if (!_socket.Connected)
            {
                MessageBox.Show("Ти i так не підключений!");
                return;
            }

            await _socket.DisconnectAsync(true);
            MessageBox.Show("відключились успішно!");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private async void ReadBtn_Click(object sender, EventArgs e)
        {
            if (!_socket.Connected)
            {
                MessageBox.Show("Ти не підключений!");
                return;
            }

            try
            {
                byte[] message = Encoding.UTF8.GetBytes("lol");
                await _socket.SendAsync(message);

                byte[] buffer = new byte[1024];
                int received = await _socket.ReceiveAsync(buffer);
                textBox2.Text = Encoding.UTF8.GetString(buffer, 0, received);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
