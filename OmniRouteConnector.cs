using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OmniRouteLauncher
{
    public class MainForm : Form
    {
        private static Mutex singleInstanceMutex = new Mutex(true, "OmniRouteLauncherSingleInstanceMutex");

        private Panel headerPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel statusCard;
        private Label lblStatusBadge;
        private Label lblStatusText;
        private ProgressBar progressBar;
        private RichTextBox txtLog;
        private Button btnStartServer;
        private Button btnLaunchClaude;
        private Button btnOpenDashboard;
        private Button btnStopServer;
        
        private System.Windows.Forms.Timer pollTimer;
        private Process serverProcess;
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private bool isServerRunning = false;
        private bool isChecking = false;

        public MainForm()
        {
            InitializeComponent();
            SetWindowIcon();
            ConfigureTrayIcon();
            LogMessage("🚀 OmniRoute Gateway Controller Initialized.");
            ConfigureEnvironment();
            StartServerCheck();
        }

        private void SetWindowIcon()
        {
            try
            {
                string iconPath = @"C:\omniroute\app_icon.ico";
                if (File.Exists(iconPath))
                {
                    this.Icon = new Icon(iconPath);
                }
            }
            catch { }
        }

        private void InitializeComponent()
        {
            this.Text = "OmniRoute AI Gateway Control Center";
            this.Size = new Size(540, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 23, 42); // Dark slate #0F172A
            this.ForeColor = Color.White;

            // 1. Header Panel
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 70;
            headerPanel.BackColor = Color.FromArgb(30, 41, 59);
            this.Controls.Add(headerPanel);

            lblTitle = new Label();
            lblTitle.Text = "OmniRoute AI Gateway";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(56, 189, 248);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Size = new Size(400, 30);
            headerPanel.Controls.Add(lblTitle);

            lblSubtitle = new Label();
            lblSubtitle.Text = "Universal Free AI Gateway & Claude Code Controller";
            lblSubtitle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Size = new Size(450, 20);
            headerPanel.Controls.Add(lblSubtitle);

            // 2. Status Card
            statusCard = new Panel();
            statusCard.Location = new Point(20, 85);
            statusCard.Size = new Size(484, 85);
            statusCard.BackColor = Color.FromArgb(30, 41, 59);
            this.Controls.Add(statusCard);

            lblStatusBadge = new Label();
            lblStatusBadge.Text = " 🟡 INITIALIZING ";
            lblStatusBadge.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblStatusBadge.BackColor = Color.FromArgb(234, 179, 8);
            lblStatusBadge.ForeColor = Color.Black;
            lblStatusBadge.Location = new Point(16, 16);
            lblStatusBadge.Size = new Size(130, 24);
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            statusCard.Controls.Add(lblStatusBadge);

            lblStatusText = new Label();
            lblStatusText.Text = "Checking gateway status on http://127.0.0.1:20128...";
            lblStatusText.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            lblStatusText.ForeColor = Color.FromArgb(226, 232, 240);
            lblStatusText.Location = new Point(16, 48);
            lblStatusText.Size = new Size(450, 25);
            statusCard.Controls.Add(lblStatusText);

            progressBar = new ProgressBar();
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Location = new Point(20, 178);
            progressBar.Size = new Size(484, 6);
            this.Controls.Add(progressBar);

            // 3. Live Console Log Box
            txtLog = new RichTextBox();
            txtLog.Location = new Point(20, 192);
            txtLog.Size = new Size(484, 170);
            txtLog.BackColor = Color.FromArgb(2, 6, 23);
            txtLog.ForeColor = Color.FromArgb(74, 222, 128);
            txtLog.Font = new Font("Consolas", 9f, FontStyle.Regular);
            txtLog.ReadOnly = true;
            txtLog.BorderStyle = BorderStyle.None;
            this.Controls.Add(txtLog);

            // 4. Action Buttons Grid
            btnStartServer = CreateStyledButton("⚡ Start Gateway", Color.FromArgb(14, 165, 233), new Point(20, 375), new Size(234, 40));
            btnStartServer.Click += (s, e) => { StartServerCheck(); };
            this.Controls.Add(btnStartServer);

            btnLaunchClaude = CreateStyledButton("🤖 Launch Claude Code", Color.FromArgb(139, 92, 246), new Point(270, 375), new Size(234, 40));
            btnLaunchClaude.Enabled = false;
            btnLaunchClaude.Click += BtnLaunchClaude_Click;
            this.Controls.Add(btnLaunchClaude);

            btnOpenDashboard = CreateStyledButton("🌐 Open Dashboard", Color.FromArgb(51, 65, 85), new Point(20, 425), new Size(234, 38));
            btnOpenDashboard.Enabled = false;
            btnOpenDashboard.Click += BtnOpenDashboard_Click;
            this.Controls.Add(btnOpenDashboard);

            btnStopServer = CreateStyledButton("🛑 Stop Server", Color.FromArgb(225, 29, 72), new Point(270, 425), new Size(234, 38));
            btnStopServer.Click += BtnStopServer_Click;
            this.Controls.Add(btnStopServer);

            // Ultra-fast 400ms polling timer
            pollTimer = new System.Windows.Forms.Timer();
            pollTimer.Interval = 400;
            pollTimer.Tick += PollTimer_Tick;
        }

        private Button CreateStyledButton(string text, Color backColor, Point loc, Size size)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Location = loc;
            btn.Size = size;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void LogMessage(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => LogMessage(msg)));
                return;
            }
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            txtLog.AppendText("[" + timestamp + "] " + msg + "\n");
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void ConfigureEnvironment()
        {
            try
            {
                string appDataNpm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "npm");
                string nodeJsPath = @"C:\Program Files\nodejs";
                string currentPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process) ?? "";

                if (!currentPath.Contains(appDataNpm))
                    currentPath = appDataNpm + ";" + currentPath;
                if (!currentPath.Contains(nodeJsPath))
                    currentPath = nodeJsPath + ";" + currentPath;

                Environment.SetEnvironmentVariable("PATH", currentPath, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("ANTHROPIC_BASE_URL", "http://localhost:20128/v1", EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", "omniroute", EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("ANTHROPIC_AUTH_TOKEN", "omniroute", EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("ANTHROPIC_MODEL", "auto", EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("CLAUDE_CODE_DISABLE_UNKNOWN_MODEL_WINDOW_ENFORCEMENT", "1", EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("OMNIROUTE_AUTO_FREE_FALLBACK_TO_FULL_POOL", "true", EnvironmentVariableTarget.Process);

                LogMessage("✅ System Environment variables configured.");
            }
            catch (Exception ex)
            {
                LogMessage("⚠️ Env setup error: " + ex.Message);
            }
        }

        private void ConfigureTrayIcon()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add(new ToolStripMenuItem("⚡ Show Control Center", null, (s, e) => RestoreWindow()));
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(new ToolStripMenuItem("🤖 Launch Claude Code", null, BtnLaunchClaude_Click));
            trayMenu.Items.Add(new ToolStripMenuItem("🌐 Open Dashboard", null, BtnOpenDashboard_Click));
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(new ToolStripMenuItem("🛑 Stop & Exit Completely", null, (s, e) => ExitApplication()));

            trayIcon = new NotifyIcon();
            trayIcon.Text = "OmniRoute AI Gateway";
            trayIcon.Icon = this.Icon ?? SystemIcons.Application;
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += (s, e) => RestoreWindow();
        }

        private void RestoreWindow()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.BringToFront();
            this.Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                trayIcon.ShowBalloonTip(2000, "OmniRoute Active in Tray", "Gateway server is running near your clock. Double-click tray icon to open window.", ToolTipIcon.Info);
            }
            else
            {
                base.OnFormClosing(e);
            }
        }

        private void StartServerCheck()
        {
            lblStatusBadge.Text = " 🟡 CONNECTING ";
            lblStatusBadge.BackColor = Color.FromArgb(234, 179, 8);
            lblStatusText.Text = "Checking gateway server on http://127.0.0.1:20128...";
            progressBar.Visible = true;
            LogMessage("🔍 Verifying OmniRoute connection on port 20128...");

            Task.Run(() =>
            {
                if (!IsPortOpen(20128))
                {
                    LogMessage("⚡ OmniRoute server not active on port 20128. Starting background service...");
                    StartOmniRouteProcess();
                }
                else
                {
                    LogMessage("🟢 Port 20128 active! Gateway server responding.");
                }
            });

            pollTimer.Start();
        }

        // Fast TCP port test (sub-millisecond execution)
        private bool IsPortOpen(int port)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    var result = client.BeginConnect("127.0.0.1", port, null, null);
                    bool success = result.AsyncWaitHandle.WaitOne(200, false);
                    if (success)
                    {
                        client.EndConnect(result);
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        private void StartOmniRouteProcess()
        {
            try
            {
                string appDataNpm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "npm");
                string omnirouteCmd = Path.Combine(appDataNpm, "omniroute.cmd");

                ProcessStartInfo psi = new ProcessStartInfo();

                if (File.Exists(omnirouteCmd))
                {
                    psi.FileName = omnirouteCmd;
                    psi.Arguments = "serve --no-open";
                }
                else
                {
                    psi.FileName = "cmd.exe";
                    psi.Arguments = "/c npx --yes --legacy-peer-deps omniroute@latest serve --no-open";
                }

                psi.WorkingDirectory = @"C:\omniroute";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;

                // Pass environment variables to child process
                psi.EnvironmentVariables["PATH"] = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process);
                psi.EnvironmentVariables["ANTHROPIC_BASE_URL"] = "http://localhost:20128/v1";
                psi.EnvironmentVariables["ANTHROPIC_API_KEY"] = "omniroute";
                psi.EnvironmentVariables["OMNIROUTE_AUTO_FREE_FALLBACK_TO_FULL_POOL"] = "true";

                serverProcess = new Process();
                serverProcess.StartInfo = psi;

                serverProcess.OutputDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        if (args.Data.Contains("OmniRoute is running") || args.Data.Contains("Loaded env") || args.Data.Contains("Ready"))
                        {
                            LogMessage("📋 " + args.Data.Trim());
                        }
                    }
                };

                serverProcess.ErrorDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        if (!args.Data.Contains("npm warn"))
                        {
                            LogMessage("⚡ " + args.Data.Trim());
                        }
                    }
                };

                serverProcess.Start();
                serverProcess.BeginOutputReadLine();
                serverProcess.BeginErrorReadLine();

                LogMessage("🚀 Server process started PID: " + serverProcess.Id);
            }
            catch (Exception ex)
            {
                LogMessage("❌ Failed to start server process: " + ex.Message);
            }
        }

        private void PollTimer_Tick(object sender, EventArgs e)
        {
            if (isChecking) return;
            isChecking = true;

            Task.Run(() =>
            {
                bool active = IsPortOpen(20128);
                this.Invoke(new Action(() =>
                {
                    if (active)
                    {
                        if (!isServerRunning)
                        {
                            isServerRunning = true;
                            LogMessage("🟢 SUCCESS! OmniRoute Gateway is ONLINE & READY on http://localhost:20128");
                        }

                        lblStatusBadge.Text = " 🟢 ONLINE ";
                        lblStatusBadge.BackColor = Color.FromArgb(16, 185, 129);
                        lblStatusText.Text = "Gateway ONLINE on http://localhost:20128 (Ready for Claude)";
                        progressBar.Visible = false;
                        btnLaunchClaude.Enabled = true;
                        btnOpenDashboard.Enabled = true;
                    }
                    else
                    {
                        isServerRunning = false;
                        lblStatusBadge.Text = " 🟡 WAITING ";
                        lblStatusBadge.BackColor = Color.FromArgb(234, 179, 8);
                        lblStatusText.Text = "Starting OmniRoute server... Please wait a few seconds.";
                        progressBar.Visible = true;
                    }
                    isChecking = false;
                }));
            });
        }

        private void BtnLaunchClaude_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage("🤖 Launching Claude Code in terminal...");
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-NoExit -Command \"$env:ANTHROPIC_BASE_URL='http://localhost:20128/v1'; $env:ANTHROPIC_API_KEY='omniroute'; $env:ANTHROPIC_AUTH_TOKEN='omniroute'; $env:ANTHROPIC_MODEL='auto'; $env:PATH='$env:APPDATA\\npm;C:\\Program Files\\nodejs;' + $env:PATH; npx omniroute launch --profile auto-coding\"";
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                LogMessage("❌ Launch Error: " + ex.Message);
            }
        }

        private void BtnOpenDashboard_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage("🌐 Opening Web Dashboard http://localhost:20128");
                Process.Start(new ProcessStartInfo("http://localhost:20128") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                LogMessage("❌ Dashboard Error: " + ex.Message);
            }
        }

        private void BtnStopServer_Click(object sender, EventArgs e)
        {
            LogMessage("🛑 Stopping OmniRoute server processes...");
            StopAllNodeProcesses();
            lblStatusBadge.Text = " 🔴 OFFLINE ";
            lblStatusBadge.BackColor = Color.FromArgb(225, 29, 72);
            lblStatusText.Text = "Gateway server is stopped.";
            btnLaunchClaude.Enabled = false;
            btnOpenDashboard.Enabled = false;
            progressBar.Visible = false;
            isServerRunning = false;
        }

        private void StopAllNodeProcesses()
        {
            try
            {
                pollTimer.Stop();
                if (serverProcess != null && !serverProcess.HasExited)
                {
                    serverProcess.Kill();
                }

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-Command \"Get-Process -Name node -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue\"";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                Process p = Process.Start(psi);
                p.WaitForExit(3000);
                LogMessage("🛑 All Node.js background processes terminated.");
            }
            catch (Exception ex)
            {
                LogMessage("⚠️ Error stopping processes: " + ex.Message);
            }
        }

        private void ExitApplication()
        {
            StopAllNodeProcesses();
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
            }
            Application.ExitThread();
            Environment.Exit(0);
        }

        [STAThread]
        public static void Main()
        {
            if (!singleInstanceMutex.WaitOne(TimeSpan.Zero, true))
            {
                MessageBox.Show("OmniRoute Gateway Control Center is ALREADY RUNNING in your system tray (near the clock).", "OmniRoute Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
