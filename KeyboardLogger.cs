using System;
using System.IO;
using System.Text;

namespace KeyloggerDetector
{
    public class KeyboardLogger
    {
        private readonly string _logDirectory;
        private readonly StringBuilder _currentSession;
        private string _currentLogFile;
        private readonly object _lockObject = new object();
        private bool _isLogging = false;

        public KeyboardLogger(string logDirectory = null)
        {
            _logDirectory = logDirectory ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KeyloggerDetector", "Logs");
            
            _currentSession = new StringBuilder();
            
            // Create log directory if it doesn't exist
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }

        public void StartLogging()
        {
            lock (_lockObject)
            {
                _isLogging = true;
                _currentLogFile = Path.Combine(_logDirectory, $"keyboard_log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
                _currentSession.Clear();
                LogEntry("=== Logging Started ===");
            }
        }

        public void StopLogging()
        {
            lock (_lockObject)
            {
                _isLogging = false;
                LogEntry("=== Logging Stopped ===");
                SaveCurrentSession();
            }
        }

        public void LogKeyPress(Keys key, DateTime timestamp)
        {
            if (!_isLogging) return;

            lock (_lockObject)
            {
                string keyName = GetKeyName(key);
                string logEntry = $"[{timestamp:HH:mm:ss.fff}] {keyName}";
                _currentSession.AppendLine(logEntry);

                // Auto-save every 500 entries
                if (_currentSession.Length > 50000) // Rough estimate
                {
                    SaveCurrentSession();
                    _currentSession.Clear();
                }
            }
        }

        public void LogSuspiciousActivity(SuspiciousActivityEventArgs args)
        {
            lock (_lockObject)
            {
                StringBuilder alertLog = new StringBuilder();
                alertLog.AppendLine();
                alertLog.AppendLine($"[ALERT] {args.Timestamp:yyyy-MM-dd HH:mm:ss}");
                alertLog.AppendLine($"Suspicion Score: {args.SuspicionScore:P1}");
                alertLog.AppendLine($"Keystrokes Analyzed: {args.KeystrokeCount}");
                alertLog.AppendLine("Reasons:");
                foreach (var reason in args.Reasons)
                {
                    alertLog.AppendLine($"  - {reason}");
                }
                alertLog.AppendLine();

                string alertFile = Path.Combine(_logDirectory, $"alerts_{DateTime.Now:yyyy-MM-dd}.txt");
                
                try
                {
                    File.AppendAllText(alertFile, alertLog.ToString());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error writing alert: {ex.Message}");
                }
            }
        }

        private void LogEntry(string entry)
        {
            _currentSession.AppendLine($"[{DateTime.Now:HH:mm:ss}] {entry}");
        }

        private void SaveCurrentSession()
        {
            try
            {
                if (_currentLogFile != null && _currentSession.Length > 0)
                {
                    File.AppendAllText(_currentLogFile, _currentSession.ToString());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving log: {ex.Message}");
            }
        }

        private string GetKeyName(Keys key)
        {
            return key switch
            {
                Keys.Back => "[BACKSPACE]",
                Keys.Enter => "[ENTER]",
                Keys.Escape => "[ESC]",
                Keys.Tab => "[TAB]",
                Keys.Space => "[SPACE]",
                Keys.Delete => "[DELETE]",
                Keys.Up => "[UP]",
                Keys.Down => "[DOWN]",
                Keys.Left => "[LEFT]",
                Keys.Right => "[RIGHT]",
                Keys.Home => "[HOME]",
                Keys.End => "[END]",
                Keys.PageUp => "[PGUP]",
                Keys.PageDown => "[PGDN]",
                Keys.LControlKey => "[LCTRL]",
                Keys.RControlKey => "[RCTRL]",
                Keys.LShiftKey => "[LSHIFT]",
                Keys.RShiftKey => "[RSHIFT]",
                Keys.LMenu => "[LALT]",
                Keys.RMenu => "[RALT]",
                Keys.LWin => "[LWIN]",
                Keys.RWin => "[RWIN]",
                Keys.PrintScreen => "[PRINT]",
                Keys.CapsLock => "[CAPS]",
                Keys.NumLock => "[NUMLOCK]",
                Keys.Pause => "[PAUSE]",
                _ => key.ToString()
            };
        }

        public string GetLogDirectory() => _logDirectory;

        public void ClearOldLogs(int daysToKeep = 7)
        {
            try
            {
                var oldDate = DateTime.Now.AddDays(-daysToKeep);
                var directory = new DirectoryInfo(_logDirectory);

                foreach (var file in directory.GetFiles("keyboard_log_*.txt"))
                {
                    if (file.CreationTime < oldDate)
                    {
                        file.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing old logs: {ex.Message}");
            }
        }
    }
}
