using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UACE.Utils
{
    /// <summary>
    /// Logger - centralized logging system for UACE
    /// Replaces Console.WriteLine and MessageBox.Show with proper logging
    /// </summary>
    public class Logger
    {
        // Log levels
        public enum LogLevel
        {
            Debug = 0,
            Info = 1,
            Warning = 2,
            Error = 3,
            Critical = 4
        }

        // Configuration
        public LogLevel MinLogLevel { get; set; } = LogLevel.Info;
        public bool EnableFileLogging { get; set; } = true;
        public bool EnableConsoleLogging { get; set; } = true;
        public string LogFilePath { get; set; } = "Logs/UACE.log";
        public int MaxLogFileSize { get; set; } = 10 * 1024 * 1024; // 10MB
        public int MaxLogFiles { get; set; } = 5;

        // Event for UI updates
        public event Action<string, string> OnLogMessage;

        // Log queue for thread safety
        private readonly Queue<LogEntry> logQueue;
        private readonly object lockObject;

        public Logger()
        {
            logQueue = new Queue<LogEntry>();
            lockObject = new object();
            
            // Ensure log directory exists
            var logDirectory = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(logDirectory) && !Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
        }

        /// <summary>
        /// Logs debug message
        /// </summary>
        public void LogDebug(string message)
        {
            Log(LogLevel.Debug, message);
        }

        /// <summary>
        /// Logs info message
        /// </summary>
        public void LogInfo(string message)
        {
            Log(LogLevel.Info, message);
        }

        /// <summary>
        /// Logs warning message
        /// </summary>
        public void LogWarning(string message)
        {
            Log(LogLevel.Warning, message);
        }

        /// <summary>
        /// Logs error message
        /// </summary>
        public void LogError(string message)
        {
            Log(LogLevel.Error, message);
        }

        /// <summary>
        /// Logs critical error message
        /// </summary>
        public void LogCritical(string message)
        {
            Log(LogLevel.Critical, message);
        }

        /// <summary>
        /// Logs message with exception
        /// </summary>
        public void LogException(string message, Exception exception)
        {
            var fullMessage = $"{message}\nException: {exception.Message}\nStack Trace: {exception.StackTrace}";
            Log(LogLevel.Error, fullMessage);
        }

        /// <summary>
        /// Main logging method
        /// </summary>
        public void Log(LogLevel level, string message)
        {
            if (level < MinLogLevel)
                return;

            var logEntry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Message = message,
                ThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId
            };

            lock (lockObject)
            {
                logQueue.Enqueue(logEntry);
                
                // Process log entry
                ProcessLogEntry(logEntry);
            }
        }

        /// <summary>
        /// Processes a single log entry
        /// </summary>
        private void ProcessLogEntry(LogEntry entry)
        {
            string formattedMessage = FormatLogEntry(entry);

            // Send to UI
            OnLogMessage?.Invoke(entry.Level.ToString().ToUpper(), formattedMessage);

            // Write to file
            if (EnableFileLogging)
            {
                WriteToFile(formattedMessage);
            }

            // Write to console (if in debug mode)
            if (EnableConsoleLogging && System.Diagnostics.Debugger.IsAttached)
            {
                System.Diagnostics.Debug.WriteLine(formattedMessage);
            }
        }

        /// <summary>
        /// Formats log entry into string
        /// </summary>
        private string FormatLogEntry(LogEntry entry)
        {
            return $"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{entry.Level.ToString().ToUpper()}] [T{entry.ThreadId}] {entry.Message}";
        }

        /// <summary>
        /// Writes log entry to file
        /// </summary>
        private void WriteToFile(string message)
        {
            try
            {
                // Check file size and rotate if necessary
                if (File.Exists(LogFilePath))
                {
                    var fileInfo = new FileInfo(LogFilePath);
                    if (fileInfo.Length > MaxLogFileSize)
                    {
                        RotateLogFiles();
                    }
                }

                // Write to file
                File.AppendAllText(LogFilePath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Avoid infinite recursion by not logging errors from logging
                System.Diagnostics.Debug.WriteLine($"Failed to write to log file: {ex.Message}");
            }
        }

        /// <summary>
        /// Rotates log files when they get too large
        /// </summary>
        private void RotateLogFiles()
        {
            try
            {
                // Move existing log files
                for (int i = MaxLogFiles - 1; i >= 1; i--)
                {
                    string oldFile = $"{LogFilePath}.{i}";
                    string newFile = $"{LogFilePath}.{i + 1}";

                    if (File.Exists(oldFile))
                    {
                        if (File.Exists(newFile))
                            File.Delete(newFile);
                        File.Move(oldFile, newFile);
                    }
                }

                // Move current log file
                string firstBackup = $"{LogFilePath}.1";
                if (File.Exists(firstBackup))
                    File.Delete(firstBackup);
                File.Move(LogFilePath, firstBackup);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to rotate log files: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets recent log entries
        /// </summary>
        public List<LogEntry> GetRecentEntries(int count = 100)
        {
            lock (lockObject)
            {
                var entries = logQueue.ToList();
                return entries.Skip(Math.Max(0, entries.Count - count)).ToList();
            }
        }

        /// <summary>
        /// Clears log queue
        /// </summary>
        public void ClearLogs()
        {
            lock (lockObject)
            {
                logQueue.Clear();
            }
        }

        /// <summary>
        /// Gets log statistics
        /// </summary>
        public LogStatistics GetStatistics()
        {
            lock (lockObject)
            {
                var entries = logQueue.ToList();
                
                return new LogStatistics
                {
                    TotalEntries = entries.Count,
                    DebugEntries = entries.Count(e => e.Level == LogLevel.Debug),
                    InfoEntries = entries.Count(e => e.Level == LogLevel.Info),
                    WarningEntries = entries.Count(e => e.Level == LogLevel.Warning),
                    ErrorEntries = entries.Count(e => e.Level == LogLevel.Error),
                    CriticalEntries = entries.Count(e => e.Level == LogLevel.Critical),
                    OldestEntry = entries.Count > 0 ? entries.Min(e => e.Timestamp) : DateTime.MinValue,
                    NewestEntry = entries.Count > 0 ? entries.Max(e => e.Timestamp) : DateTime.MinValue
                };
            }
        }

        /// <summary>
        /// Exports logs to file
        /// </summary>
        public bool ExportLogs(string filePath)
        {
            try
            {
                var sb = new StringBuilder();
                
                lock (lockObject)
                {
                    foreach (var entry in logQueue)
                    {
                        sb.AppendLine(FormatLogEntry(entry));
                    }
                }

                File.WriteAllText(filePath, sb.ToString());
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Disposes logger resources
        /// </summary>
        public void Dispose()
        {
            // Flush any remaining logs
            lock (lockObject)
            {
                while (logQueue.Count > 0)
                {
                    var entry = logQueue.Dequeue();
                    ProcessLogEntry(entry);
                }
            }
        }
    }

    #region Supporting Classes

    /// <summary>
    /// Represents a single log entry
    /// </summary>
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public Logger.LogLevel Level { get; set; }
        public string Message { get; set; }
        public int ThreadId { get; set; }
    }

    /// <summary>
    /// Log statistics information
    /// </summary>
    public class LogStatistics
    {
        public int TotalEntries { get; set; }
        public int DebugEntries { get; set; }
        public int InfoEntries { get; set; }
        public int WarningEntries { get; set; }
        public int ErrorEntries { get; set; }
        public int CriticalEntries { get; set; }
        public DateTime OldestEntry { get; set; }
        public DateTime NewestEntry { get; set; }

        public override string ToString()
        {
            return $"Log Statistics:\n" +
                   $"  Total Entries: {TotalEntries}\n" +
                   $"  Debug: {DebugEntries}\n" +
                   $"  Info: {InfoEntries}\n" +
                   $"  Warning: {WarningEntries}\n" +
                   $"  Error: {ErrorEntries}\n" +
                   $"  Critical: {CriticalEntries}\n" +
                   $"  Time Range: {OldestEntry:yyyy-MM-dd HH:mm:ss} - {NewestEntry:yyyy-MM-dd HH:mm:ss}";
        }
    }

    #endregion
}