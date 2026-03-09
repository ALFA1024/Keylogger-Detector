# Keylogger Detector

A comprehensive C# Windows application that **monitors keyboard activity** and **detects suspicious patterns** that indicate automated keylogging or input automation attacks.

## Features

### 1. **Real-Time Keyboard Monitoring**
- Captures all keyboard inputs using Windows low-level keyboard hook
- Non-invasive monitoring with minimal performance impact
- Logs every keystroke with precise timestamps

### 2. **Intelligent Suspicious Activity Detection**
Detects automated keylogging through pattern analysis:

- **Timing Analysis**: Identifies unnaturally consistent keystroke intervals (humans vary; bots don't)
- **Speed Detection**: Flags typing speeds exceeding human capabilities (<30ms per key)
- **Pattern Recognition**: Detects repeating keystroke sequences (common in macro bots)
- **Key Usage Anomalies**: Identifies unusual proportions of control keys vs. characters
- **Zero-Delay Detection**: Catches impossible simultaneous keypresses

### 3. **Comprehensive Logging**
- All keyboard activity stored with timestamps
- Separate alert log for suspicious activities
- Automatic log rotation to prevent excessive disk usage
- Organized by date in `%APPDATA%\KeyloggerDetector\Logs\`

### 4. **User-Friendly GUI**
- Start/Stop monitoring with single clicks
- Real-time activity display (recent 50 keystrokes)
- Alert notifications with suspicion scores
- Clear history button for manual cleanup

## System Requirements

- **OS**: Windows 7 or later (tested on Windows 10/11)
- **.NET Framework**: .NET 6.0 or later
- **Permissions**: Administrator privileges recommended for accurate monitoring

## Installation & Setup

### Option 1: Build from Source

```bash
cd "C:\Users\Hasithamuthumal\OneDrive\Desktop\projects git hub\Keylogger Detector"
dotnet restore
dotnet build -c Release
```

### Option 2: Run Directly

```bash
dotnet run
```

## Usage

1. **Launch the application**: Execute the compiled `.exe` or run with `dotnet run`
2. **Click "Start Monitoring"**: The application begins capturing keyboard input
3. **Monitor Activity**: 
   - View recent keystrokes in the activity box
   - Suspicious activities appear in the alerts section with red highlighting
4. **View Logs**: Check `%APPDATA%\KeyloggerDetector\Logs\` for detailed records
5. **Stop Monitoring**: Click "Stop Monitoring" to end the session

## Technical Details

### Suspicion Scoring System

The detector assigns scores (0-1.0) based on multiple indicators:

| Factor | Weight | Trigger |
|--------|--------|---------|
| Consistent timing + fast speed | 30% | StdDev < 10ms, Avg < 100ms |
| Superhuman typing speed | 20% | Avg keystroke delay < 30ms |
| Repeating patterns | 25% | 4+ repetitions of same sequence |
| Control key overuse | 15% | >40% non-printable keys |
| Zero-delay gaps | 10% | >10% of intervals < 5ms |

**Alert Threshold**: 70% (0.7) combined suspicion score

### Log File Format

**Keyboard Log** (`keyboard_log_YYYY-MM-DD_HH-mm-ss.txt`):
```
[12:34:56.789] A
[12:34:56.945] B
[12:34:57.102] C
[12:34:57.234] [ENTER]
```

**Alert Log** (`alerts_YYYY-MM-DD.txt`):
```
[ALERT] 2026-03-10 12:35:45
Suspicion Score: 87.5%
Keystrokes Analyzed: 100
Reasons:
  - Typing speed exceeds human capability
  - Abnormally consistent keystroke timing
  - Detected repeating keystroke pattern
```

## Architecture

### Components

1. **KeyboardHook.cs**: Windows API integration for low-level keyboard monitoring
2. **ActivityDetector.cs**: Pattern analysis engine with multi-factor detection
3. **KeyboardLogger.cs**: File-based logging with automatic rotation
4. **MainForm.cs**: Windows Forms GUI
5. **Program.cs**: Application entry point

## Important Notes

⚠️ **Security & Privacy**
- This tool is designed for **system protection and monitoring your own device**
- Only use with proper authorization on devices you own or administer
- Comply with local privacy laws and regulations
- Unauthorized monitoring of others' keyboards is illegal

⚠️ **Administrator Privileges**
- Some features require admin rights for full effectiveness
- Launch with "Run as Administrator" for complete monitoring

## Troubleshooting

### Hook Failed to Install
- **Solution**: Run application as Administrator
- **Check**: Windows Defender may block keyboard hooks (disable if trusted)

### No Activity Logged
- **Solution**: Ensure administrator privileges
- **Check**: Try restarting the application

### False Positives
- Users typing very consistently may trigger alerts
- Adjust `_suspiciousThreshold` in `ActivityDetector.cs` (higher = fewer alerts)

## Future Enhancements

- [ ] Network traffic monitoring
- [ ] Mouse activity detection
- [ ] Process identification (which app was active during suspicious activity)
- [ ] Whitelist for trusted applications
- [ ] Email alerts for critical detections
- [ ] Historical trend analysis dashboard
- [ ] Machine learning-based pattern detection

## License

Educational/Personal Use Only - Modify as needed for your security needs.

## Support

For issues or questions, check logs in `%APPDATA%\KeyloggerDetector\Logs\` for detailed diagnostic information.

---

**Stay Secure!** 🔒
