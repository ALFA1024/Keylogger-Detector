using System;
using System.Collections.Generic;
using System.Linq;

namespace KeyloggerDetector
{
    public class ActivityDetector
    {
        private List<KeyboardEvent> _keyboardEvents = new List<KeyboardEvent>();
        private readonly int _windowSize = 100; // Number of keystrokes to analyze
        private readonly double _suspiciousThreshold = 0.7; // 70% confidence threshold
        
        public event EventHandler<SuspiciousActivityEventArgs> SuspiciousActivityDetected;

        public class KeyboardEvent
        {
            public DateTime Timestamp { get; set; }
            public Keys Key { get; set; }
            public TimeSpan InterKeyDelay { get; set; }
        }

        public void AddKeyEvent(Keys key, DateTime timestamp)
        {
            lock (_keyboardEvents)
            {
                if (_keyboardEvents.Count > 0)
                {
                    var lastEvent = _keyboardEvents.Last();
                    var delay = timestamp - lastEvent.Timestamp;
                    _keyboardEvents.Add(new KeyboardEvent
                    {
                        Key = key,
                        Timestamp = timestamp,
                        InterKeyDelay = delay
                    });
                }
                else
                {
                    _keyboardEvents.Add(new KeyboardEvent
                    {
                        Key = key,
                        Timestamp = timestamp,
                        InterKeyDelay = TimeSpan.Zero
                    });
                }

                // Keep only recent events
                if (_keyboardEvents.Count > _windowSize)
                {
                    _keyboardEvents.RemoveAt(0);
                }

                AnalyzePatterns();
            }
        }

        private void AnalyzePatterns()
        {
            if (_keyboardEvents.Count < 20) return;

            var suspicionScore = 0.0;
            var reasons = new List<string>();

            // Check 1: Abnormally consistent inter-key delays (automation signature)
            var delays = _keyboardEvents.Skip(1).Select(e => e.InterKeyDelay.TotalMilliseconds).ToList();
            var avgDelay = delays.Average();
            var delayVariance = CalculateVariance(delays);
            var delayStdDev = Math.Sqrt(delayVariance);

            if (delayStdDev < 10 && avgDelay < 100) // Very consistent, very fast
            {
                suspicionScore += 0.3;
                reasons.Add("Abnormally consistent keystroke timing");
            }

            // Check 2: Extremely fast typing (humam average is 40-60ms per key)
            if (avgDelay < 30)
            {
                suspicionScore += 0.2;
                reasons.Add("Typing speed exceeds human capability");
            }

            // Check 3: Detect patterns in key sequences (repeated sequences = macro bot)
            var keySequence = string.Concat(_keyboardEvents.Skip(Math.Max(0, _keyboardEvents.Count - 30))
                .Select(e => e.Key.ToString()[0]));
            
            if (HasRepeatingPattern(keySequence))
            {
                suspicionScore += 0.25;
                reasons.Add("Detected repeating keystroke pattern");
            }

            // Check 4: High frequency of non-printable keys (navigation/control keys)
            var nonPrintableCount = _keyboardEvents.Count(e => 
                e.Key == Keys.Up || e.Key == Keys.Down || e.Key == Keys.Left || 
                e.Key == Keys.Right || e.Key == Keys.Tab || e.Key == Keys.Delete);
            
            if (nonPrintableCount > _keyboardEvents.Count * 0.4)
            {
                suspicionScore += 0.15;
                reasons.Add("Unusual proportion of control keys");
            }

            // Check 5: Zero delay gaps (impossible for human)
            var zeroDelayCount = delays.Count(d => d < 5);
            if (zeroDelayCount > delays.Count * 0.1)
            {
                suspicionScore += 0.1;
                reasons.Add("Multiple zero-delay keystroke intervals detected");
            }

            // Trigger alert if suspicion exceeds threshold
            if (suspicionScore >= _suspiciousThreshold)
            {
                SuspiciousActivityDetected?.Invoke(this, new SuspiciousActivityEventArgs
                {
                    SuspicionScore = suspicionScore,
                    Reasons = reasons,
                    Timestamp = DateTime.Now,
                    KeystrokeCount = _keyboardEvents.Count
                });
            }
        }

        private double CalculateVariance(List<double> values)
        {
            if (values.Count == 0) return 0;
            var avg = values.Average();
            return values.Sum(v => Math.Pow(v - avg, 2)) / values.Count;
        }

        private bool HasRepeatingPattern(string sequence)
        {
            // Look for 3+ character patterns that repeat
            for (int patternLen = 2; patternLen <= sequence.Length / 2; patternLen++)
            {
                var pattern = sequence.Substring(0, patternLen);
                int occurrences = 0;
                
                for (int i = 0; i <= sequence.Length - patternLen; i++)
                {
                    if (sequence.Substring(i, patternLen) == pattern)
                    {
                        occurrences++;
                    }
                }

                if (occurrences >= 4) // Pattern appears 4+ times
                {
                    return true;
                }
            }

            return false;
        }

        public void ClearHistory()
        {
            lock (_keyboardEvents)
            {
                _keyboardEvents.Clear();
            }
        }

        public List<KeyboardEvent> GetRecentEvents(int count = 20)
        {
            lock (_keyboardEvents)
            {
                return _keyboardEvents.TakeLast(count).ToList();
            }
        }
    }

    public class SuspiciousActivityEventArgs : EventArgs
    {
        public double SuspicionScore { get; set; }
        public List<string> Reasons { get; set; }
        public DateTime Timestamp { get; set; }
        public int KeystrokeCount { get; set; }
    }
}
