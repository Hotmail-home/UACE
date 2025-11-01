using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using UACE.AI;
using UACE.Core;

namespace UACE.Storage
{
    /// <summary>
    /// Knowledge Base Storage - manages persistence of cognitive data
    /// Handles saving and loading of the complete knowledge universe
    /// </summary>
    public class KnowledgeBase
    {
        // Storage paths
        private readonly string knowledgeBasePath;
        private readonly string backupPath;
        private readonly string indexPath;

        // Storage configuration
        public bool EnableAutoSave { get; set; } = true;
        public int AutoSaveIntervalMinutes { get; set; } = 5;
        public int MaxBackupFiles { get; set; } = 10;
        public bool EnableCompression { get; set; } = true;
        public bool EnableEncryption { get; set; } = false;
        public string EncryptionKey { get; set; } = string.Empty;

        // Storage statistics
        public long TotalSize { get; private set; }
        public int SaveCount { get; private set; }
        public int LoadCount { get; private set; }
        public DateTime LastSave { get; private set; }
        public DateTime LastLoad { get; private set; }

        // Auto-save timer
        private System.Timers.Timer autoSaveTimer;

        public KnowledgeBase(string storageDirectory = "KnowledgeBase")
        {
            // Create storage directory
            if (!Directory.Exists(storageDirectory))
                Directory.CreateDirectory(storageDirectory);

            knowledgeBasePath = Path.Combine(storageDirectory, "KnowledgeBase.bin");
            backupPath = Path.Combine(storageDirectory, "Backups");
            indexPath = Path.Combine(storageDirectory, "Index.json");

            // Create backup directory
            if (!Directory.Exists(backupPath))
                Directory.CreateDirectory(backupPath);

            // Initialize auto-save timer
            InitializeAutoSaveTimer();

            // Load index if exists
            LoadIndex();
        }

        #region Save and Load Operations

        /// <summary>
        /// Saves the complete knowledge base
        /// </summary>
        public bool SaveKnowledgeBase(CognitiveGraph graph, CognitivePhysics physics, TrainingEngine training)
        {
            try
            {
                var knowledgeData = new KnowledgeData
                {
                    Graph = graph,
                    Physics = physics,
                    Training = training,
                    Metadata = CreateMetadata()
                };

                // Create backup before saving
                CreateBackup();

                // Save main knowledge base
                if (SaveToFile(knowledgeData, knowledgeBasePath))
                {
                    SaveCount++;
                    LastSave = DateTime.Now;
                    TotalSize = new FileInfo(knowledgeBasePath).Length;

                    // Save index
                    SaveIndex();

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save knowledge base: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Loads the complete knowledge base
        /// </summary>
        public KnowledgeData LoadKnowledgeBase()
        {
            try
            {
                if (!File.Exists(knowledgeBasePath))
                    return CreateEmptyKnowledgeBase();

                var knowledgeData = LoadFromFile(knowledgeBasePath);
                
                if (knowledgeData != null)
                {
                    LoadCount++;
                    LastLoad = DateTime.Now;
                    TotalSize = new FileInfo(knowledgeBasePath).Length;

                    return knowledgeData;
                }

                return CreateEmptyKnowledgeBase();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load knowledge base: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Saves knowledge base to specific file
        /// </summary>
        private bool SaveToFile(KnowledgeData data, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filePath, json);

                return true;
            }
            catch (Exception ex)
            {
                // Log error here
                return false;
            }
        }

        /// <summary>
        /// Loads knowledge base from specific file
        /// </summary>
        private KnowledgeData LoadFromFile(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<KnowledgeData>(json);
            }
            catch (Exception ex)
            {
                // Log error here
                return null;
            }
        }

        #endregion

        #region Backup Operations

        /// <summary>
        /// Creates a backup of the current knowledge base
        /// </summary>
        private void CreateBackup()
        {
            if (!File.Exists(knowledgeBasePath))
                return;

            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFile = Path.Combine(backupPath, $"KnowledgeBase_{timestamp}.bin");
                
                File.Copy(knowledgeBasePath, backupFile);

                // Clean up old backups
                CleanupOldBackups();
            }
            catch (Exception ex)
            {
                // Log error but don't fail the main save operation
            }
        }

        /// <summary>
        /// Cleans up old backup files
        /// </summary>
        private void CleanupOldBackups()
        {
            try
            {
                var backupFiles = Directory.GetFiles(backupPath, "KnowledgeBase_*.bin")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .ToList();

                if (backupFiles.Count > MaxBackupFiles)
                {
                    foreach (var file in backupFiles.Skip(MaxBackupFiles))
                    {
                        file.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
            }
        }

        /// <summary>
        /// Restores from a backup file
        /// </summary>
        public bool RestoreFromBackup(string backupFile)
        {
            try
            {
                if (!File.Exists(backupFile))
                    return false;

                // Create backup of current state before restoring
                CreateBackup();

                // Copy backup to main file
                File.Copy(backupFile, knowledgeBasePath, true);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Gets list of available backup files
        /// </summary>
        public List<BackupInfo> GetAvailableBackups()
        {
            try
            {
                return Directory.GetFiles(backupPath, "KnowledgeBase_*.bin")
                    .Select(f => new FileInfo(f))
                    .Select(f => new BackupInfo
                    {
                        FileName = f.Name,
                        FilePath = f.FullName,
                        Size = f.Length,
                        CreatedAt = f.CreationTime,
                        Timestamp = ExtractTimestampFromFileName(f.Name)
                    })
                    .OrderByDescending(b => b.CreatedAt)
                    .ToList();
            }
            catch (Exception ex)
            {
                return new List<BackupInfo>();
            }
        }

        #endregion

        #region Index Management

        /// <summary>
        /// Saves index information
        /// </summary>
        private void SaveIndex()
        {
            try
            {
                // For now, skip JSON serialization and use binary format
                // In a real implementation, you would use a proper JSON library
                var index = new KnowledgeIndex
                {
                    LastSave = LastSave,
                    LastLoad = LastLoad,
                    SaveCount = SaveCount,
                    LoadCount = LoadCount,
                    TotalSize = TotalSize,
                    Version = GetCurrentVersion()
                };

                // Save as JSON
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(index, options);
                File.WriteAllText(indexPath, json);
            }
            catch (Exception ex)
            {
                // Log error
            }
        }

        /// <summary>
        /// Loads index information
        /// </summary>
        private void LoadIndex()
        {
            try
            {
                if (File.Exists(indexPath))
                {
                    // Load as JSON
                    string json = File.ReadAllText(indexPath);
                    var index = JsonSerializer.Deserialize<KnowledgeIndex>(json);

                    if (index != null)
                    {
                        LastSave = index.LastSave;
                        LastLoad = index.LastLoad;
                        SaveCount = index.SaveCount;
                        LoadCount = index.LoadCount;
                        TotalSize = index.TotalSize;
                    }
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ مع التفاصيل الكاملة
                Trace.TraceError($"Error loading knowledge index: {ex.Message}");
                Trace.TraceError($"Stack Trace: {ex.StackTrace}");

                // إذا كان هناك استثناء داخلي، قم بتسجيله أيضاً
                if (ex.InnerException != null)
                {
                    Trace.TraceError($"Inner Exception: {ex.InnerException.Message}");
                    Trace.TraceError($"Inner Stack Trace: {ex.InnerException.StackTrace}");
                }


            }
        }

        #endregion

            #region Auto-Save Management

            /// <summary>
            /// Initializes auto-save timer
            /// </summary>
        private void InitializeAutoSaveTimer()
        {
            autoSaveTimer = new System.Timers.Timer();
            autoSaveTimer.Interval = AutoSaveIntervalMinutes * 60 * 1000;
            autoSaveTimer.Elapsed += AutoSaveTimer_Elapsed;
            autoSaveTimer.AutoReset = true;
            
            if (EnableAutoSave)
                autoSaveTimer.Start();
        }

        /// <summary>
        /// Handles auto-save timer events
        /// </summary>
        private void AutoSaveTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            // This would need to be connected to the main application
            // For now, just log that auto-save was triggered
            // In a real implementation, you'd have a callback to the main form
        }

        /// <summary>
        /// Enables or disables auto-save
        /// </summary>
        public void SetAutoSave(bool enabled)
        {
            EnableAutoSave = enabled;
            
            if (enabled)
                autoSaveTimer.Start();
            else
                autoSaveTimer.Stop();
        }

        /// <summary>
        /// Triggers immediate save
        /// </summary>
        public void TriggerAutoSave()
        {
            if (EnableAutoSave)
            {
                // This would trigger the save operation
                // In a real implementation, you'd have a callback to the main form
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Creates metadata for the knowledge base
        /// </summary>
        private KnowledgeMetadata CreateMetadata()
        {
            return new KnowledgeMetadata
            {
                Version = GetCurrentVersion(),
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                Platform = Environment.OSVersion.ToString(),
                Runtime = Environment.Version.ToString(),
                MachineName = Environment.MachineName,
                UserName = Environment.UserName,
                CompressionEnabled = EnableCompression,
                EncryptionEnabled = EnableEncryption
            };
        }

        /// <summary>
        /// Creates empty knowledge base
        /// </summary>
        private KnowledgeData CreateEmptyKnowledgeBase()
        {
            return new KnowledgeData
            {
                Graph = new CognitiveGraph(),
                Physics = new CognitivePhysics(),
                Training = new TrainingEngine(),
                Metadata = CreateMetadata()
            };
        }

        /// <summary>
        /// Gets current version
        /// </summary>
        private string GetCurrentVersion()
        {
            return "1.0.0";
        }

        /// <summary>
        /// Extracts timestamp from backup file name
        /// </summary>
        private DateTime ExtractTimestampFromFileName(string fileName)
        {
            try
            {
                string timestamp = fileName.Replace("KnowledgeBase_", "").Replace(".bin", "");
                return DateTime.ParseExact(timestamp, "yyyyMMdd_HHmmss", null);
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Creates encrypted stream
        /// </summary>
        private Stream CreateEncryptedStream(Stream stream, string key)
        {
            // Simplified encryption - in a real implementation, use proper encryption
            // For now, just return the original stream
            return stream;
        }

        /// <summary>
        /// Creates decrypted stream
        /// </summary>
        private Stream CreateDecryptedStream(Stream stream, string key)
        {
            // Simplified decryption - in a real implementation, use proper decryption
            // For now, just return the original stream
            return stream;
        }

        /// <summary>
        /// Gets storage statistics
        /// </summary>
        public StorageStatistics GetStatistics()
        {
            return new StorageStatistics
            {
                KnowledgeBaseSize = File.Exists(knowledgeBasePath) ? new FileInfo(knowledgeBasePath).Length : 0,
                BackupFilesCount = Directory.GetFiles(backupPath).Length,
                TotalBackupSize = Directory.GetFiles(backupPath).Sum(f => new FileInfo(f).Length),
                LastSave = LastSave,
                LastLoad = LastLoad,
                SaveCount = SaveCount,
                LoadCount = LoadCount,
                AutoSaveEnabled = EnableAutoSave,
                AutoSaveInterval = AutoSaveIntervalMinutes
            };
        }

        /// <summary>
        /// Validates knowledge base integrity
        /// </summary>
        public bool ValidateIntegrity()
        {
            try
            {
                if (!File.Exists(knowledgeBasePath))
                    return false;

                // Try to load the knowledge base to validate it
                var data = LoadFromFile(knowledgeBasePath);
                return data != null && data.Graph != null && data.Physics != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Compacts the knowledge base (removes unused space)
        /// </summary>
        public bool Compact()
        {
            try
            {
                // Load current knowledge base
                var data = LoadFromFile(knowledgeBasePath);
                if (data == null)
                    return false;

                // Save it back to compact the file
                return SaveToFile(data, knowledgeBasePath);
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Cleanup

        /// <summary>
        /// Disposes resources
        /// </summary>
        public void Dispose()
        {
            autoSaveTimer?.Stop();
            autoSaveTimer?.Dispose();
        }

        #endregion
    }

    #region Data Structures

    /// <summary>
    /// Complete knowledge data container
    /// </summary>
    [Serializable]
    public class KnowledgeData
    {
        public CognitiveGraph Graph { get; set; }
        public CognitivePhysics Physics { get; set; }
        public TrainingEngine Training { get; set; }
        public KnowledgeMetadata Metadata { get; set; }
    }

    /// <summary>
    /// Knowledge base metadata
    /// </summary>
    [Serializable]
    public class KnowledgeMetadata
    {
        public string Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public string Platform { get; set; }
        public string Runtime { get; set; }
        public string MachineName { get; set; }
        public string UserName { get; set; }
        public bool CompressionEnabled { get; set; }
        public bool EncryptionEnabled { get; set; }
    }

    /// <summary>
    /// Knowledge base index
    /// </summary>
    public class KnowledgeIndex
    {
        public DateTime LastSave { get; set; }
        public DateTime LastLoad { get; set; }
        public int SaveCount { get; set; }
        public int LoadCount { get; set; }
        public long TotalSize { get; set; }
        public string Version { get; set; }
    }

    /// <summary>
    /// Backup information
    /// </summary>
    public class BackupInfo
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long Size { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime Timestamp { get; set; }

        public override string ToString()
        {
            return $"{FileName} ({Size:N0} bytes, {CreatedAt:yyyy-MM-dd HH:mm:ss})";
        }
    }

    /// <summary>
    /// Storage statistics
    /// </summary>
    public class StorageStatistics
    {
        public long KnowledgeBaseSize { get; set; }
        public int BackupFilesCount { get; set; }
        public long TotalBackupSize { get; set; }
        public DateTime LastSave { get; set; }
        public DateTime LastLoad { get; set; }
        public int SaveCount { get; set; }
        public int LoadCount { get; set; }
        public bool AutoSaveEnabled { get; set; }
        public int AutoSaveInterval { get; set; }

        public override string ToString()
        {
            return $"Storage Statistics:\n" +
                   $"Knowledge Base Size: {KnowledgeBaseSize:N0} bytes\n" +
                   $"Backup Files: {BackupFilesCount}\n" +
                   $"Total Backup Size: {TotalBackupSize:N0} bytes\n" +
                   $"Last Save: {LastSave:yyyy-MM-dd HH:mm:ss}\n" +
                   $"Last Load: {LastLoad:yyyy-MM-dd HH:mm:ss}\n" +
                   $"Save Count: {SaveCount}\n" +
                   $"Load Count: {LoadCount}\n" +
                   $"Auto-Save: {(AutoSaveEnabled ? $"Enabled ({AutoSaveInterval} min)" : "Disabled")}";
        }
    }

    #endregion
}