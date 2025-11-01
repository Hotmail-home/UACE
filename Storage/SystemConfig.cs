using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using UACE.Core;

namespace UACE.Storage
{
    /// <summary>
    /// System Configuration Manager - manages application settings
    /// Handles all system configuration and preferences
    /// </summary>
    public class SystemConfig
    {
        private readonly string configPath;
        private SystemConfiguration configuration;

        // Default configuration
        private readonly SystemConfiguration defaultConfig = new SystemConfiguration
        {
            // Physics settings
            GravitationalConstant = 1.0,
            CoulombConstant = 1.0,
            NuclearBindingConstant = 100.0,
            CognitiveSpeedOfLight = 299792458.0,
            NuclearForceExponent = 6,
            QuantumUncertainty = 0.1,
            EntropyConstant = 0.5,

            // Atomicizer settings
            MinTokenLength = 1,
            MaxTokenLength = 50,
            PreserveWhitespace = false,
            MergeSimilarTokens = true,
            SimilarityThreshold = 0.8,
            HandleDiacritics = true,
            DetectSpellingErrors = true,
            ExtractEmojis = true,
            ParseCode = true,

            // Web scraper settings
            TimeoutSeconds = 30,
            UserAgent = "UACE-WebScraper/1.0 (Educational Purpose)",
            MaxRetries = 3,
            FollowRedirects = true,
            RespectRobotsTxt = true,
            ExtractTitle = true,
            ExtractMeta = true,
            ExtractLinks = true,
            ExtractImages = false,
            CleanHTML = true,
            PreserveStructure = false,

            // Storage settings
            EnableAutoSave = true,
            AutoSaveIntervalMinutes = 5,
            MaxBackupFiles = 10,
            EnableCompression = true,
            EnableEncryption = false,
            EncryptionKey = "",

            // UI settings
            Theme = "Default",
            Language = "ar",
            FontSize = 12,
            FontFamily = "Tahoma",
            WindowWidth = 1200,
            WindowHeight = 800,
            ShowConsole = true,
            AutoScrollConsole = true,
            MaxConsoleLines = 1000,

            // Training settings
            LearningRate = 0.1,
            MaxTrainingIterations = 100,
            ConvergenceThreshold = 0.001,
            EnableQuantumEffects = true,
            EnableFusion = true,
            EnableFission = true,
            MinStabilityForFission = 0.7,
            MinBindingEnergyForFusion = -10,

            // Performance settings
            MaxConcurrentOperations = 4,
            MemoryLimitMB = 1024,
            EnableMultithreading = true,
            CacheSize = 1000,
            GCTimeInterval = 60,

            // Logging settings
            LogLevel = "Info",
            EnableFileLogging = true,
            LogFilePath = "Logs/UACE.log",
            MaxLogFileSizeMB = 10,
            LogRetentionDays = 30,

            // Advanced settings
            EnableExperimentalFeatures = false,
            DebugMode = false,
            ProfilingEnabled = false,
            EnableTelemetry = false,
            TelemetryEndpoint = "",

            // System info
            Version = "1.0.0",
            InstallDate = DateTime.Now,
            LastRunDate = DateTime.Now,
            RunCount = 0,
            TotalTrainingTime = TimeSpan.Zero,
            TotalAtomsProcessed = 0,
            TotalInteractions = 0
        };

        public SystemConfig(string configDirectory = "Config")
        {
            // Create config directory
            if (!Directory.Exists(configDirectory))
                Directory.CreateDirectory(configDirectory);

            configPath = Path.Combine(configDirectory, "SystemConfig.bin");

            // Load configuration
            LoadConfiguration();
        }

        #region Configuration Access

        /// <summary>
        /// Gets the current configuration
        /// </summary>
        public SystemConfiguration Configuration => configuration;

        /// <summary>
        /// Gets a configuration value
        /// </summary>
        public T GetValue<T>(string key, T defaultValue = default(T))
        {
            try
            {
                var property = typeof(SystemConfiguration).GetProperty(key);
                if (property != null)
                {
                    return (T)property.GetValue(configuration);
                }
            }
            catch
            {
                // Return default value if property doesn't exist or access fails
            }
            return defaultValue;
        }

        /// <summary>
        /// Sets a configuration value
        /// </summary>
        public bool SetValue<T>(string key, T value)
        {
            try
            {
                var property = typeof(SystemConfiguration).GetProperty(key);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(configuration, value);
                    return true;
                }
            }
            catch
            {
                // Return false if property doesn't exist or set fails
            }
            return false;
        }

        /// <summary>
        /// Gets physics settings
        /// </summary>
        public PhysicsSettings GetPhysicsSettings()
        {
            return new PhysicsSettings
            {
                GravitationalConstant = configuration.GravitationalConstant,
                CoulombConstant = configuration.CoulombConstant,
                NuclearBindingConstant = configuration.NuclearBindingConstant,
                CognitiveSpeedOfLight = configuration.CognitiveSpeedOfLight,
                NuclearForceExponent = configuration.NuclearForceExponent,
                QuantumUncertainty = configuration.QuantumUncertainty,
                EntropyConstant = configuration.EntropyConstant
            };
        }

        /// <summary>
        /// Sets physics settings
        /// </summary>
        public void SetPhysicsSettings(PhysicsSettings settings)
        {
            configuration.GravitationalConstant = settings.GravitationalConstant;
            configuration.CoulombConstant = settings.CoulombConstant;
            configuration.NuclearBindingConstant = settings.NuclearBindingConstant;
            configuration.CognitiveSpeedOfLight = settings.CognitiveSpeedOfLight;
            configuration.NuclearForceExponent = settings.NuclearForceExponent;
            configuration.QuantumUncertainty = settings.QuantumUncertainty;
            configuration.EntropyConstant = settings.EntropyConstant;
            SaveConfiguration();
        }

        /// <summary>
        /// Gets UI settings
        /// </summary>
        public UISettings GetUISettings()
        {
            return new UISettings
            {
                Theme = configuration.Theme,
                Language = configuration.Language,
                FontSize = configuration.FontSize,
                FontFamily = configuration.FontFamily,
                WindowWidth = configuration.WindowWidth,
                WindowHeight = configuration.WindowHeight,
                ShowConsole = configuration.ShowConsole,
                AutoScrollConsole = configuration.AutoScrollConsole,
                MaxConsoleLines = configuration.MaxConsoleLines
            };
        }

        /// <summary>
        /// Sets UI settings
        /// </summary>
        public void SetUISettings(UISettings settings)
        {
            configuration.Theme = settings.Theme;
            configuration.Language = settings.Language;
            configuration.FontSize = settings.FontSize;
            configuration.FontFamily = settings.FontFamily;
            configuration.WindowWidth = settings.WindowWidth;
            configuration.WindowHeight = settings.WindowHeight;
            configuration.ShowConsole = settings.ShowConsole;
            configuration.AutoScrollConsole = settings.AutoScrollConsole;
            configuration.MaxConsoleLines = settings.MaxConsoleLines;
            SaveConfiguration();
        }

        #endregion

        #region Configuration Persistence

        /// <summary>
        /// Loads configuration from file
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    configuration = JsonSerializer.Deserialize<SystemConfiguration>(json) ?? defaultConfig;
                }
                else
                {
                    configuration = defaultConfig;
                    SaveConfiguration();
                }
            }
            catch (Exception ex)
            {
                // If loading fails, use default configuration
                configuration = defaultConfig;
            }
            // Update run statistics
            UpdateRunStatistics();
        }
        

      

        /// <summary>
        /// Saves configuration to file
        /// </summary>
        public bool SaveConfiguration()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string json = JsonSerializer.Serialize(configuration, options);
                File.WriteAllText(configPath, json);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Resets configuration to defaults
        /// </summary>
        public void ResetToDefaults()
        {
            configuration = new SystemConfiguration
            {
                // Copy all default values
                GravitationalConstant = defaultConfig.GravitationalConstant,
                CoulombConstant = defaultConfig.CoulombConstant,
                NuclearBindingConstant = defaultConfig.NuclearBindingConstant,
                CognitiveSpeedOfLight = defaultConfig.CognitiveSpeedOfLight,
                NuclearForceExponent = defaultConfig.NuclearForceExponent,
                QuantumUncertainty = defaultConfig.QuantumUncertainty,
                EntropyConstant = defaultConfig.EntropyConstant,
                MinTokenLength = defaultConfig.MinTokenLength,
                MaxTokenLength = defaultConfig.MaxTokenLength,
                PreserveWhitespace = defaultConfig.PreserveWhitespace,
                MergeSimilarTokens = defaultConfig.MergeSimilarTokens,
                SimilarityThreshold = defaultConfig.SimilarityThreshold,
                HandleDiacritics = defaultConfig.HandleDiacritics,
                DetectSpellingErrors = defaultConfig.DetectSpellingErrors,
                ExtractEmojis = defaultConfig.ExtractEmojis,
                ParseCode = defaultConfig.ParseCode,
                TimeoutSeconds = defaultConfig.TimeoutSeconds,
                UserAgent = defaultConfig.UserAgent,
                MaxRetries = defaultConfig.MaxRetries,
                FollowRedirects = defaultConfig.FollowRedirects,
                RespectRobotsTxt = defaultConfig.RespectRobotsTxt,
                ExtractTitle = defaultConfig.ExtractTitle,
                ExtractMeta = defaultConfig.ExtractMeta,
                ExtractLinks = defaultConfig.ExtractLinks,
                ExtractImages = defaultConfig.ExtractImages,
                CleanHTML = defaultConfig.CleanHTML,
                PreserveStructure = defaultConfig.PreserveStructure,
                EnableAutoSave = defaultConfig.EnableAutoSave,
                AutoSaveIntervalMinutes = defaultConfig.AutoSaveIntervalMinutes,
                MaxBackupFiles = defaultConfig.MaxBackupFiles,
                EnableCompression = defaultConfig.EnableCompression,
                EnableEncryption = defaultConfig.EnableEncryption,
                EncryptionKey = defaultConfig.EncryptionKey,
                Theme = defaultConfig.Theme,
                Language = defaultConfig.Language,
                FontSize = defaultConfig.FontSize,
                FontFamily = defaultConfig.FontFamily,
                WindowWidth = defaultConfig.WindowWidth,
                WindowHeight = defaultConfig.WindowHeight,
                ShowConsole = defaultConfig.ShowConsole,
                AutoScrollConsole = defaultConfig.AutoScrollConsole,
                MaxConsoleLines = defaultConfig.MaxConsoleLines,
                LearningRate = defaultConfig.LearningRate,
                MaxTrainingIterations = defaultConfig.MaxTrainingIterations,
                ConvergenceThreshold = defaultConfig.ConvergenceThreshold,
                EnableQuantumEffects = defaultConfig.EnableQuantumEffects,
                EnableFusion = defaultConfig.EnableFusion,
                EnableFission = defaultConfig.EnableFission,
                MinStabilityForFission = defaultConfig.MinStabilityForFission,
                MinBindingEnergyForFusion = defaultConfig.MinBindingEnergyForFusion,
                MaxConcurrentOperations = defaultConfig.MaxConcurrentOperations,
                MemoryLimitMB = defaultConfig.MemoryLimitMB,
                EnableMultithreading = defaultConfig.EnableMultithreading,
                CacheSize = defaultConfig.CacheSize,
                GCTimeInterval = defaultConfig.GCTimeInterval,
                LogLevel = defaultConfig.LogLevel,
                EnableFileLogging = defaultConfig.EnableFileLogging,
                LogFilePath = defaultConfig.LogFilePath,
                MaxLogFileSizeMB = defaultConfig.MaxLogFileSizeMB,
                LogRetentionDays = defaultConfig.LogRetentionDays,
                EnableExperimentalFeatures = defaultConfig.EnableExperimentalFeatures,
                DebugMode = defaultConfig.DebugMode,
                ProfilingEnabled = defaultConfig.ProfilingEnabled,
                EnableTelemetry = defaultConfig.EnableTelemetry,
                TelemetryEndpoint = defaultConfig.TelemetryEndpoint,
                Version = defaultConfig.Version,
                InstallDate = configuration.InstallDate, // Keep original install date
                LastRunDate = DateTime.Now,
                RunCount = configuration.RunCount + 1,
                TotalTrainingTime = configuration.TotalTrainingTime,
                TotalAtomsProcessed = configuration.TotalAtomsProcessed,
                TotalInteractions = configuration.TotalInteractions
            };

            SaveConfiguration();
        }

        /// <summary>
        /// Updates run statistics
        /// </summary>
        private void UpdateRunStatistics()
        {
            configuration.LastRunDate = DateTime.Now;
            configuration.RunCount++;
            SaveConfiguration();
        }

        /// <summary>
        /// Updates training statistics
        /// </summary>
        public void UpdateTrainingStats(TimeSpan trainingTime, int atomsProcessed, int interactions)
        {
            configuration.TotalTrainingTime = configuration.TotalTrainingTime.Add(trainingTime);
            configuration.TotalAtomsProcessed += atomsProcessed;
            configuration.TotalInteractions += interactions;
            SaveConfiguration();
        }

        #endregion

        #region Configuration Validation

        /// <summary>
        /// Validates current configuration
        /// </summary>
        public List<string> ValidateConfiguration()
        {
            var errors = new List<string>();

            // Validate physics settings
            if (configuration.GravitationalConstant <= 0)
                errors.Add("Gravitational constant must be positive");

            if (configuration.CoulombConstant <= 0)
                errors.Add("Coulomb constant must be positive");

            if (configuration.NuclearBindingConstant <= 0)
                errors.Add("Nuclear binding constant must be positive");

            if (configuration.NuclearForceExponent <= 0)
                errors.Add("Nuclear force exponent must be positive");

            // Validate atomicizer settings
            if (configuration.MinTokenLength < 1)
                errors.Add("Minimum token length must be at least 1");

            if (configuration.MaxTokenLength < configuration.MinTokenLength)
                errors.Add("Maximum token length must be greater than minimum token length");

            if (configuration.SimilarityThreshold < 0 || configuration.SimilarityThreshold > 1)
                errors.Add("Similarity threshold must be between 0 and 1");

            // Validate web scraper settings
            if (configuration.TimeoutSeconds <= 0)
                errors.Add("Timeout must be positive");

            if (configuration.MaxRetries < 0)
                errors.Add("Max retries cannot be negative");

            // Validate storage settings
            if (configuration.AutoSaveIntervalMinutes <= 0)
                errors.Add("Auto-save interval must be positive");

            if (configuration.MaxBackupFiles < 0)
                errors.Add("Max backup files cannot be negative");

            // Validate UI settings
            if (configuration.FontSize <= 0)
                errors.Add("Font size must be positive");

            if (configuration.WindowWidth <= 0 || configuration.WindowHeight <= 0)
                errors.Add("Window dimensions must be positive");

            // Validate training settings
            if (configuration.LearningRate <= 0 || configuration.LearningRate > 1)
                errors.Add("Learning rate must be between 0 and 1");

            if (configuration.MaxTrainingIterations <= 0)
                errors.Add("Max training iterations must be positive");

            // Validate performance settings
            if (configuration.MaxConcurrentOperations <= 0)
                errors.Add("Max concurrent operations must be positive");

            if (configuration.MemoryLimitMB <= 0)
                errors.Add("Memory limit must be positive");

            return errors;
        }

        /// <summary>
        /// Checks if configuration is valid
        /// </summary>
        public bool IsValidConfiguration()
        {
            return ValidateConfiguration().Count == 0;
        }

        #endregion

        #region Import/Export

        /// <summary>
        /// Exports configuration to file
        /// </summary>
        public bool ExportConfiguration(string filePath)
        {
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(stream, configuration);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Imports configuration from file
        /// </summary>
        public bool ImportConfiguration(string filePath)
        {
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    var formatter = new BinaryFormatter();
                    var importedConfig = formatter.Deserialize(stream) as SystemConfiguration;

                    if (importedConfig != null)
                    {
                        configuration = importedConfig;
                        SaveConfiguration();
                        return true;
                    }
                }
            }
            catch
            {
                // Import failed
            }
            return false;
        }

        #endregion
    }
}

    #region Configuration Data Structures

    /// <summary>
    /// Complete system configuration
    /// </summary>
    [Serializable]
    public class SystemConfiguration
    {
        // Physics settings
        public double GravitationalConstant { get; set; }
        public double CoulombConstant { get; set; }
        public double NuclearBindingConstant { get; set; }
        public double CognitiveSpeedOfLight { get; set; }
        public int NuclearForceExponent { get; set; }
        public double QuantumUncertainty { get; set; }
        public double EntropyConstant { get; set; }

        // Atomicizer settings
        public int MinTokenLength { get; set; }
        public int MaxTokenLength { get; set; }
        public bool PreserveWhitespace { get; set; }
        public bool MergeSimilarTokens { get; set; }
        public double SimilarityThreshold { get; set; }
        public bool HandleDiacritics { get; set; }
        public bool DetectSpellingErrors { get; set; }
        public bool ExtractEmojis { get; set; }
        public bool ParseCode { get; set; }

        // Web scraper settings
        public int TimeoutSeconds { get; set; }
        public string UserAgent { get; set; }
        public int MaxRetries { get; set; }
        public bool FollowRedirects { get; set; }
        public bool RespectRobotsTxt { get; set; }
        public bool ExtractTitle { get; set; }
        public bool ExtractMeta { get; set; }
        public bool ExtractLinks { get; set; }
        public bool ExtractImages { get; set; }
        public bool CleanHTML { get; set; }
        public bool PreserveStructure { get; set; }

        // Storage settings
        public bool EnableAutoSave { get; set; }
        public int AutoSaveIntervalMinutes { get; set; }
        public int MaxBackupFiles { get; set; }
        public bool EnableCompression { get; set; }
        public bool EnableEncryption { get; set; }
        public string EncryptionKey { get; set; }

        // UI settings
        public string Theme { get; set; }
        public string Language { get; set; }
        public int FontSize { get; set; }
        public string FontFamily { get; set; }
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }
        public bool ShowConsole { get; set; }
        public bool AutoScrollConsole { get; set; }
        public int MaxConsoleLines { get; set; }

        // Training settings
        public double LearningRate { get; set; }
        public int MaxTrainingIterations { get; set; }
        public double ConvergenceThreshold { get; set; }
        public bool EnableQuantumEffects { get; set; }
        public bool EnableFusion { get; set; }
        public bool EnableFission { get; set; }
        public double MinStabilityForFission { get; set; }
        public double MinBindingEnergyForFusion { get; set; }

        // Performance settings
        public int MaxConcurrentOperations { get; set; }
        public int MemoryLimitMB { get; set; }
        public bool EnableMultithreading { get; set; }
        public int CacheSize { get; set; }
        public int GCTimeInterval { get; set; }

        // Logging settings
        public string LogLevel { get; set; }
        public bool EnableFileLogging { get; set; }
        public string LogFilePath { get; set; }
        public int MaxLogFileSizeMB { get; set; }
        public int LogRetentionDays { get; set; }

        // Advanced settings
        public bool EnableExperimentalFeatures { get; set; }
        public bool DebugMode { get; set; }
        public bool ProfilingEnabled { get; set; }
        public bool EnableTelemetry { get; set; }
        public string TelemetryEndpoint { get; set; }

        // System info
        public string Version { get; set; }
        public DateTime InstallDate { get; set; }
        public DateTime LastRunDate { get; set; }
        public int RunCount { get; set; }
        public TimeSpan TotalTrainingTime { get; set; }
        public long TotalAtomsProcessed { get; set; }
        public long TotalInteractions { get; set; }
    }

    /// <summary>
    /// Physics settings subset
    /// </summary>
    public class PhysicsSettings
    {
        public double GravitationalConstant { get; set; }
        public double CoulombConstant { get; set; }
        public double NuclearBindingConstant { get; set; }
        public double CognitiveSpeedOfLight { get; set; }
        public int NuclearForceExponent { get; set; }
        public double QuantumUncertainty { get; set; }
        public double EntropyConstant { get; set; }
    }

    /// <summary>
    /// UI settings subset
    /// </summary>
    public class UISettings
    {
        public string Theme { get; set; }
        public string Language { get; set; }
        public int FontSize { get; set; }
        public string FontFamily { get; set; }
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }
        public bool ShowConsole { get; set; }
        public bool AutoScrollConsole { get; set; }
        public int MaxConsoleLines { get; set; }
    }

    #endregion
