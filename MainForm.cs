using System;
using System.Windows.Forms;

namespace KeyloggerDetector
{
    public partial class MainForm : Form
    {
        private KeyboardHook _keyboardHook;
        private ActivityDetector _detector;
        private KeyboardLogger _logger;
        private bool _isMonitoring = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeComponents();
            SetupEventHandlers();
        }

        private void InitializeComponents()
        {
            this.Text = "Keylogger Detector";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            // Title
            var titleLabel = new Label
            {
                Text = "Keylogger Detector & Monitor",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            // Status
            var statusLabel = new Label
            {
                Text = "Status: Idle",
                Location = new System.Drawing.Point(20, 60),
                AutoSize = true,
                Name = "statusLabel"
            };

            // Start Button
            var startBtn = new Button
            {
                Text = "Start Monitoring",
                Location = new System.Drawing.Point(20, 100),
                Size = new System.Drawing.Size(150, 40),
                Name = "startBtn"
            };
            startBtn.Click += StartBtn_Click;

            // Stop Button
            var stopBtn = new Button
            {
                Text = "Stop Monitoring",
                Location = new System.Drawing.Point(180, 100),
                Size = new System.Drawing.Size(150, 40),
                Name = "stopBtn",
                Enabled = false
            };
            stopBtn.Click += StopBtn_Click;

            // Clear Button
            var clearBtn = new Button
            {
                Text = "Clear Log",
                Location = new System.Drawing.Point(340, 100),
                Size = new System.Drawing.Size(150, 40),
                Name = "clearBtn"
            };
            clearBtn.Click += ClearBtn_Click;

            // Recent Activity
            var activityLabel = new Label
            {
                Text = "Recent Activity:",
                Location = new System.Drawing.Point(20, 160),
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var activityBox = new ListBox
            {
                Location = new System.Drawing.Point(20, 190),
                Size = new System.Drawing.Size(750, 150),
                Name = "activityBox"
            };

            // Alerts
            var alertLabel = new Label
            {
                Text = "Suspicious Activity Alerts:",
                Location = new System.Drawing.Point(20, 360),
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var alertBox = new ListBox
            {
                Location = new System.Drawing.Point(20, 390),
                Size = new System.Drawing.Size(750, 150),
                Name = "alertBox",
                BackColor = System.Drawing.Color.LightPink
            };

            // Add controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(statusLabel);
            this.Controls.Add(startBtn);
            this.Controls.Add(stopBtn);
            this.Controls.Add(clearBtn);
            this.Controls.Add(activityLabel);
            this.Controls.Add(activityBox);
            this.Controls.Add(alertLabel);
            this.Controls.Add(alertBox);

            // Initialize backend
            _detector = new ActivityDetector();
            _logger = new KeyboardLogger();
        }

        private void SetupEventHandlers()
        {
            _detector.SuspiciousActivityDetected += (s, args) =>
            {
                this.Invoke(new Action(() =>
                {
                    var alertBox = this.Controls["alertBox"] as ListBox;
                    alertBox.Items.Insert(0, $"[{args.Timestamp:HH:mm:ss}] Score: {args.SuspicionScore:P1}");
                    _logger.LogSuspiciousActivity(args);
                }));
            };
        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            try
            {
                _keyboardHook = new KeyboardHook();
                _keyboardHook.KeyPressed += KeyboardHook_KeyPressed;
                _keyboardHook.Install();
                _logger.StartLogging();
                _isMonitoring = true;

                (this.Controls["statusLabel"] as Label).Text = "Status: Monitoring Active";
                (this.Controls["startBtn"] as Button).Enabled = false;
                (this.Controls["stopBtn"] as Button).Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting monitor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_keyboardHook != null)
                {
                    _keyboardHook.Uninstall();
                    _keyboardHook = null;
                }
                _logger.StopLogging();
                _isMonitoring = false;

                (this.Controls["statusLabel"] as Label).Text = "Status: Idle";
                (this.Controls["startBtn"] as Button).Enabled = true;
                (this.Controls["stopBtn"] as Button).Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping monitor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            _detector.ClearHistory();
            (this.Controls["activityBox"] as ListBox).Items.Clear();
        }

        private void KeyboardHook_KeyPressed(object sender, KeyEventArgs e)
        {
            _detector.AddKeyEvent(e.Key, e.Timestamp);
            _logger.LogKeyPress(e.Key, e.Timestamp);

            this.Invoke(new Action(() =>
            {
                var activityBox = this.Controls["activityBox"] as ListBox;
                string keyName = e.Key.ToString();
                activityBox.Items.Insert(0, $"[{e.Timestamp:HH:mm:ss.fff}] {keyName}");

                // Keep only last 50 items
                while (activityBox.Items.Count > 50)
                {
                    activityBox.Items.RemoveAt(activityBox.Items.Count - 1);
                }
            }));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isMonitoring)
            {
                _keyboardHook?.Uninstall();
                _logger?.StopLogging();
            }
            base.OnFormClosing(e);
        }
    }
}
