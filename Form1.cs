using System;
using System.Drawing;
using System.Windows.Forms;

namespace SSHTrayApp
{
    public partial class Form1 : Form
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private SSHManager sshManager;
        private Button connectButton;
        private Button disconnectButton;

        public Form1()
        {
            InitializeComponent();

            // Inicjalizacja managera SSH
            sshManager = new SSHManager();

            // Tworzenie menu tray
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Restart tunelu", null, RestartTunnel);
            trayMenu.Items.Add("Zamknij", null, ExitApp);

            // Tworzenie ikony w tray'u z własną ikoną
            trayIcon = new NotifyIcon
            {
                Icon = new Icon(@"G:\Kodowanie\.NET\RevggTunnelApp\public\revgg.ico"), // Podmień ścieżkę na własną
                ContextMenuStrip = trayMenu,
                Visible = true
            };

            // Tworzenie UI
            this.Text = "SSH Tunnel Manager";
            this.Size = new Size(300, 200);

            connectButton = new Button
            {
                Text = "Połącz",
                Location = new Point(50, 50),
                Size = new Size(100, 40)
            };
            connectButton.Click += ConnectTunnel;

            disconnectButton = new Button
            {
                Text = "Rozłącz",
                Location = new Point(150, 50),
                Size = new Size(100, 40),
                Enabled = false // Domyślnie wyłączony, bo tunel nie jest jeszcze uruchomiony
            };
            disconnectButton.Click += DisconnectTunnel;

            this.Controls.Add(connectButton);
            this.Controls.Add(disconnectButton);

            // Start tunelu
            sshManager.StartTunnel();
            UpdateButtonState(true);

            // Ukrycie okna na starcie
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
        }

        private void ConnectTunnel(object sender, EventArgs e)
        {
            sshManager.StartTunnel();
            UpdateButtonState(true);
        }

        private void DisconnectTunnel(object sender, EventArgs e)
        {
            sshManager.StopTunnel();
            UpdateButtonState(false);
        }

        private void RestartTunnel(object sender, EventArgs e)
        {
            sshManager.RestartTunnel();
            UpdateButtonState(true);
        }

        private void ExitApp(object sender, EventArgs e)
        {
            sshManager.StopTunnel();
            trayIcon.Visible = false;
            Application.Exit();
        }

        private void UpdateButtonState(bool isConnected)
        {
            connectButton.Enabled = !isConnected;
            disconnectButton.Enabled = isConnected;
        }
    }
}