using System;
using System.Diagnostics;
using System.Threading;

namespace SSHTrayApp
{
    public class SSHManager
    {
        private Process sshProcess;
        private string sshPath = @"C:\Windows\System32\OpenSSH\ssh.exe";
        private string privateKey = @"C:\Users\Meanwhile\.ssh\priv";
        private string remoteUser = "";
        private string remoteHost = "";
        private string remotePort = "2233";
        private string localPort1 = "40110";
        private string localPort2 = "40120";
        private string localPort3 = "40130";

        public void StartTunnel()
        {
            StopTunnel(); // Upewniamy się, że tunel nie działa

            string sshCommand = $"-v -i \"{privateKey}\" -L 127.0.0.1:{localPort1}:127.0.0.1:{localPort1} " +
                                $"-L 127.0.0.1:{localPort2}:127.0.0.1:{localPort2} " +
                                $"-L 127.0.0.1:{localPort3}:127.0.0.1:{localPort3} {remoteUser}@{remoteHost} -p {remotePort} -N";

            sshProcess = new Process
            {
                StartInfo =
                {
                    FileName = sshPath,
                    Arguments = sshCommand,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true
                }
            };

            sshProcess.OutputDataReceived += (sender, e) => Console.WriteLine(e.Data);
            sshProcess.ErrorDataReceived += (sender, e) => Console.WriteLine("ERROR: " + e.Data);

            sshProcess.Start();
            sshProcess.BeginOutputReadLine();
            sshProcess.BeginErrorReadLine();
        }

        public void StopTunnel()
        {
            if (sshProcess != null && !sshProcess.HasExited)
            {
                sshProcess.Kill();
                sshProcess.WaitForExit();
            }
        }

        public void RestartTunnel()
        {
            StopTunnel();
            Thread.Sleep(2000); // Czekamy 2 sekundy przed restartem
            StartTunnel();
        }
    }
}