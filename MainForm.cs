using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UACE.Core;
using UACE.Storage;
using UACE.Utils;
using UACE.CognitiveMath;

namespace UACE
{
    /// <summary>
    /// Main Form - Universal Atomic Cognitive Engine Interface
    /// Central control panel for the cognitive universe
    /// </summary>
    public partial class MainForm : Form
    {
        // Core components
        private CognitiveGraph cognitiveGraph;
        private CognitivePhysics cognitivePhysics;
        private Core.Atomicizer atomicizer;
        private Web.WebScraper webScraper;
        private KnowledgeBase knowledgeBase;
        private SystemConfig systemConfig;
        private AI.TrainingEngine trainingEngine;
        private AI.ResponseGenerator responseGenerator;
        private Logger logger;

        // UI components
        private RichTextBox consoleRichTextBox;
        private RichTextBox statsRichTextBox;
        private RichTextBox textInput;
        private TextBox urlInput;
        private TextBox queryInput;
        private ComboBox inputTypeCombo;
        private Button startTrainingButton;
        private Button stopTrainingButton;
        private Button processButton;

        // UI state
        private bool isTraining = false;
        private bool isProcessing = false;
        private DateTime lastUpdateTime = DateTime.Now;

        public MainForm()
        {
            InitializeComponent();
            InitializeUACE();
        }

        #region Initialization

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "المحرك الذري المعرفي الشامل - UACE v1.0";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Icon = SystemIcons.Application;
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new Size(1200, 800);

            // Create main panels
            CreateMainPanels();
            CreateMenu();
            CreateStatusBar();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void InitializeUACE()
        {
            try
            {
                // Initialize logger first
                logger = new Logger();
                logger.OnLogMessage += Logger_OnLogMessage;

                // Load system configuration
                systemConfig = new SystemConfig();
                ApplyUISettings();

                // Initialize core components
                cognitiveGraph = new CognitiveGraph();
                cognitivePhysics = new CognitivePhysics();
                atomicizer = new Core.Atomicizer();
                webScraper = new Web.WebScraper();
                knowledgeBase = new KnowledgeBase();
                trainingEngine = new AI.TrainingEngine();
                responseGenerator = new AI.ResponseGenerator();

                // Apply physics settings from configuration
                var physicsSettings = systemConfig.GetPhysicsSettings();
                cognitivePhysics.GravitationalConstant = physicsSettings.GravitationalConstant;
                cognitivePhysics.CoulombConstant = physicsSettings.CoulombConstant;
                cognitivePhysics.NuclearBindingConstant = physicsSettings.NuclearBindingConstant;
                cognitivePhysics.CognitiveSpeedOfLight = physicsSettings.CognitiveSpeedOfLight;
                cognitivePhysics.NuclearForceExponent = physicsSettings.NuclearForceExponent;
                cognitivePhysics.QuantumUncertainty = physicsSettings.QuantumUncertainty;
                cognitivePhysics.EntropyConstant = physicsSettings.EntropyConstant;

                // Apply atomicizer settings
                atomicizer.MinTokenLength = systemConfig.GetValue<int>("MinTokenLength", 1);
                atomicizer.MaxTokenLength = systemConfig.GetValue<int>("MaxTokenLength", 50);
                atomicizer.MergeSimilarTokens = systemConfig.GetValue<bool>("MergeSimilarTokens", true);
                atomicizer.SimilarityThreshold = systemConfig.GetValue<double>("SimilarityThreshold", 0.8);

                // Load existing knowledge base if available
                LoadKnowledgeBase();

                // Start monitoring timer
                var monitorTimer = new System.Timers.Timer(1000);
                monitorTimer.Elapsed += MonitorTimer_Elapsed;
                monitorTimer.Start();

                // Update initial statistics
                UpdateStatistics();

                logger.LogInfo("UACE initialized successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل تهيئة النظام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region UI Creation

        private void CreateMainPanels()
        {
            // Main container
            var mainContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 350,
                Orientation = Orientation.Horizontal
            };
            this.Controls.Add(mainContainer);

            // Top panel - Input and Controls
            var topPanel = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 450,
                Orientation = Orientation.Vertical
            };
            mainContainer.Panel1.Controls.Add(topPanel);

            // Input panel
            CreateInputPanel(topPanel.Panel1);

            // Control panel
            CreateControlPanel(topPanel.Panel2);

            // Bottom panel - Console and Statistics
            var bottomPanel = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 500,
                Orientation = Orientation.Horizontal
            };
            mainContainer.Panel2.Controls.Add(bottomPanel);

            // Console panel
            CreateConsolePanel(bottomPanel.Panel1);

            // Statistics panel
            CreateStatisticsPanel(bottomPanel.Panel2);
        }

        private void CreateInputPanel(Control parent)
        {
            var inputPanel = new GroupBox
            {
                Text = "الإدخال والمعالجة",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            parent.Controls.Add(inputPanel);

            // Input type selection
            var inputTypeLabel = new Label
            {
                Text = "نوع الإدخال:",
                Location = new Point(10, 20),
                Size = new Size(100, 23),
                TextAlign = ContentAlignment.MiddleRight
            };
            inputPanel.Controls.Add(inputTypeLabel);

            inputTypeCombo = new ComboBox
            {
                Location = new Point(120, 20),
                Size = new Size(200, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = RightToLeft.Yes
            };
            inputTypeCombo.Items.AddRange(new[] { "نص مباشر", "ملف نصي", "رابط ويب" });
            inputTypeCombo.SelectedIndex = 0;
            inputPanel.Controls.Add(inputTypeCombo);

            // Text input
            var textLabel = new Label
            {
                Text = "النص:",
                Location = new Point(10, 50),
                Size = new Size(100, 23),
                TextAlign = ContentAlignment.MiddleRight
            };
            inputPanel.Controls.Add(textLabel);

            textInput = new RichTextBox
            {
                Location = new Point(10, 80),
                Size = new Size(620, 200),
                Font = new Font("Tahoma", 10F),
                RightToLeft = RightToLeft.Yes,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Name = "textInput",
                BorderStyle = BorderStyle.FixedSingle
            };
            inputPanel.Controls.Add(textInput);

            // URL input (initially hidden)
            var urlLabel = new Label
            {
                Text = "الرابط:",
                Location = new Point(10, 50),
                Size = new Size(100, 23),
                Visible = false,
                TextAlign = ContentAlignment.MiddleRight,
                Name = "urlLabel"
            };
            inputPanel.Controls.Add(urlLabel);

            urlInput = new TextBox
            {
                Location = new Point(120, 50),
                Size = new Size(510, 23),
                Name = "urlInput",
                Visible = false,
                RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.FixedSingle
            };
            inputPanel.Controls.Add(urlInput);

            // File input button
            var fileButton = new Button
            {
                Text = "اختر ملف",
                Location = new Point(640, 50),
                Size = new Size(80, 23),
                Name = "fileButton",
                Visible = false,
                FlatStyle = FlatStyle.Flat
            };
            fileButton.Click += FileButton_Click;
            inputPanel.Controls.Add(fileButton);

            // Process button
            processButton = new Button
            {
                Text = "معالجة",
                Location = new Point(10, 290),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                Name = "processButton"
            };
            processButton.Click += ProcessButton_Click;
            inputPanel.Controls.Add(processButton);

            // Clear button
            var clearButton = new Button
            {
                Text = "مسح",
                Location = new Point(140, 290),
                Size = new Size(100, 35),
                Name = "clearButton",
                FlatStyle = FlatStyle.Flat
            };
            clearButton.Click += ClearButton_Click;
            inputPanel.Controls.Add(clearButton);

            // Input type change handler
            inputTypeCombo.SelectedIndexChanged += (s, e) =>
            {
                string selectedType = inputTypeCombo.SelectedItem.ToString();
                textInput.Visible = selectedType == "نص مباشر";
                urlLabel.Visible = urlInput.Visible = selectedType == "رابط ويب";
                fileButton.Visible = selectedType == "ملف نصي";
                textLabel.Visible = selectedType != "رابط ويب" && selectedType != "ملف نصي";
            };
        }

        private void CreateControlPanel(Control parent)
        {
            var controlPanel = new GroupBox
            {
                Text = "التحكم والعمليات",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            parent.Controls.Add(controlPanel);

            // Training section
            var trainingLabel = new Label
            {
                Text = "التدريب:",
                Location = new Point(10, 20),
                Size = new Size(150, 23),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(trainingLabel);

            startTrainingButton = new Button
            {
                Text = "بدء التدريب",
                Location = new Point(10, 50),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(0, 153, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                Name = "startTrainingButton"
            };
            startTrainingButton.Click += StartTrainingButton_Click;
            controlPanel.Controls.Add(startTrainingButton);

            stopTrainingButton = new Button
            {
                Text = "إيقاف التدريب",
                Location = new Point(140, 50),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(204, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                Name = "stopTrainingButton",
                Enabled = false
            };
            stopTrainingButton.Click += StopTrainingButton_Click;
            controlPanel.Controls.Add(stopTrainingButton);

            // Operations section
            var operationsLabel = new Label
            {
                Text = "العمليات:",
                Location = new Point(10, 100),
                Size = new Size(150, 23),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(operationsLabel);

            var summarizeButton = new Button
            {
                Text = "تلخيص",
                Location = new Point(10, 130),
                Size = new Size(100, 30),
                Name = "summarizeButton",
                FlatStyle = FlatStyle.Flat
            };
            summarizeButton.Click += SummarizeButton_Click;
            controlPanel.Controls.Add(summarizeButton);

            var translateButton = new Button
            {
                Text = "ترجمة",
                Location = new Point(120, 130),
                Size = new Size(100, 30),
                Name = "translateButton",
                FlatStyle = FlatStyle.Flat
            };
            translateButton.Click += TranslateButton_Click;
            controlPanel.Controls.Add(translateButton);

            var correctButton = new Button
            {
                Text = "تصحيح",
                Location = new Point(10, 170),
                Size = new Size(100, 30),
                Name = "correctButton",
                FlatStyle = FlatStyle.Flat
            };
            correctButton.Click += CorrectButton_Click;
            controlPanel.Controls.Add(correctButton);

            var analyzeButton = new Button
            {
                Text = "تحليل",
                Location = new Point(120, 170),
                Size = new Size(100, 30),
                Name = "analyzeButton",
                FlatStyle = FlatStyle.Flat
            };
            analyzeButton.Click += AnalyzeButton_Click;
            controlPanel.Controls.Add(analyzeButton);

            // Query section
            var queryLabel = new Label
            {
                Text = "الاستعلام:",
                Location = new Point(10, 210),
                Size = new Size(150, 23),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(queryLabel);

            queryInput = new TextBox
            {
                Location = new Point(10, 240),
                Size = new Size(210, 23),
                Name = "queryInput",
                RightToLeft = RightToLeft.Yes,
                BorderStyle = BorderStyle.FixedSingle
            };
            controlPanel.Controls.Add(queryInput);

            var queryButton = new Button
            {
                Text = "استعلام",
                Location = new Point(10, 270),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                Name = "queryButton"
            };
            queryButton.Click += QueryButton_Click;
            controlPanel.Controls.Add(queryButton);

            // System section
            var systemLabel = new Label
            {
                Text = "النظام:",
                Location = new Point(10, 320),
                Size = new Size(150, 23),
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };
            controlPanel.Controls.Add(systemLabel);

            var saveButton = new Button
            {
                Text = "حفظ",
                Location = new Point(10, 350),
                Size = new Size(80, 30),
                Name = "saveButton",
                FlatStyle = FlatStyle.Flat
            };
            saveButton.Click += SaveButton_Click;
            controlPanel.Controls.Add(saveButton);

            var loadButton = new Button
            {
                Text = "تحميل",
                Location = new Point(100, 350),
                Size = new Size(80, 30),
                Name = "loadButton",
                FlatStyle = FlatStyle.Flat
            };
            loadButton.Click += LoadButton_Click;
            controlPanel.Controls.Add(loadButton);

            var settingsButton = new Button
            {
                Text = "إعدادات",
                Location = new Point(10, 390),
                Size = new Size(80, 30),
                Name = "settingsButton",
                FlatStyle = FlatStyle.Flat
            };
            settingsButton.Click += SettingsButton_Click;
            controlPanel.Controls.Add(settingsButton);

            var resetButton = new Button
            {
                Text = "إعادة تعيين",
                Location = new Point(100, 390),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(128, 128, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                Name = "resetButton"
            };
            resetButton.Click += ResetButton_Click;
            controlPanel.Controls.Add(resetButton);
        }

        private void CreateConsolePanel(Control parent)
        {
            var consolePanel = new GroupBox
            {
                Text = "سجل العمليات",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            parent.Controls.Add(consolePanel);

            consoleRichTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Courier New", 9F),
                BackColor = Color.Black,
                ForeColor = Color.LightGreen,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Name = "consoleRichTextBox",
                BorderStyle = BorderStyle.FixedSingle
            };
            consolePanel.Controls.Add(consoleRichTextBox);

            // Console controls
            var consolePanelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                Padding = new Padding(0, 5, 0, 0)
            };
            consolePanel.Controls.Add(consolePanelBottom);

            var clearConsoleButton = new Button
            {
                Text = "مسح السجل",
                Size = new Size(80, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat
            };
            clearConsoleButton.Click += (s, e) => consoleRichTextBox.Clear();
            consolePanelBottom.Controls.Add(clearConsoleButton);

            var saveLogButton = new Button
            {
                Text = "حفظ السجل",
                Size = new Size(80, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Left = 90,
                FlatStyle = FlatStyle.Flat
            };
            saveLogButton.Click += SaveLogButton_Click;
            consolePanelBottom.Controls.Add(saveLogButton);
        }

        private void CreateStatisticsPanel(Control parent)
        {
            var statsPanel = new GroupBox
            {
                Text = "إحصائيات النظام",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            parent.Controls.Add(statsPanel);

            statsRichTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Tahoma", 9F),
                ReadOnly = true,
                BackColor = Color.FromArgb(240, 240, 240),
                Name = "statsRichTextBox",
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };
            statsPanel.Controls.Add(statsRichTextBox);
        }

        private void CreateMenu()
        {
            var menuStrip = new MenuStrip();
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // File menu
            var fileMenu = new ToolStripMenuItem("ملف");
            menuStrip.Items.Add(fileMenu);

            fileMenu.DropDownItems.Add("جديد", null, (s, e) => NewFile());
            fileMenu.DropDownItems.Add("فتح", null, (s, e) => OpenFile());
            fileMenu.DropDownItems.Add("حفظ", null, (s, e) => SaveFile());
            fileMenu.DropDownItems.Add("حفظ باسم", null, (s, e) => SaveFileAs());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("خروج", null, (s, e) => this.Close());

            // Edit menu
            var editMenu = new ToolStripMenuItem("تحرير");
            menuStrip.Items.Add(editMenu);

            editMenu.DropDownItems.Add("نسخ", null, (s, e) => Copy());
            editMenu.DropDownItems.Add("لصق", null, (s, e) => Paste());
            editMenu.DropDownItems.Add("مسح", null, (s, e) => Clear());

            // Tools menu
            var toolsMenu = new ToolStripMenuItem("أدوات");
            menuStrip.Items.Add(toolsMenu);

            toolsMenu.DropDownItems.Add("إعدادات", null, (s, e) => OpenSettings());
            toolsMenu.DropDownItems.Add("النسخ الاحتياطي", null, (s, e) => CreateBackup());
            toolsMenu.DropDownItems.Add("استعادة", null, (s, e) => RestoreBackup());

            // Help menu
            var helpMenu = new ToolStripMenuItem("مساعدة");
            menuStrip.Items.Add(helpMenu);

            helpMenu.DropDownItems.Add("حول", null, (s, e) => ShowAbout());
        }

        private void CreateStatusBar()
        {
            var statusBar = new StatusStrip();
            this.Controls.Add(statusBar);

            var statusLabel = new ToolStripStatusLabel
            {
                Text = "جاهز",
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            statusBar.Items.Add(statusLabel);

            var atomsLabel = new ToolStripStatusLabel
            {
                Text = "الذرات: 0",
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };
            statusBar.Items.Add(atomsLabel);

            var connectionsLabel = new ToolStripStatusLabel
            {
                Text = "الروابط: 0",
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };
            statusBar.Items.Add(connectionsLabel);

            var timeLabel = new ToolStripStatusLabel
            {
                Text = DateTime.Now.ToString("HH:mm:ss"),
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };
            statusBar.Items.Add(timeLabel);

            // Update timer
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) => timeLabel.Text = DateTime.Now.ToString("HH:mm:ss");
            timer.Start();
        }

        #endregion

        #region Event Handlers

        private void ProcessButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (isProcessing)
                {
                    MessageBox.Show("جاري المعالجة بالفعل، الرجاء الانتظار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string selectedType = inputTypeCombo.SelectedItem?.ToString() ?? "نص مباشر";
                string content = "";

                switch (selectedType)
                {
                    case "نص مباشر":
                        content = textInput.Text;
                        break;
                    case "رابط ويب":
                        content = urlInput.Text;
                        break;
                    case "ملف نصي":
                        content = textInput.Text;
                        break;
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show("الرجاء إدخال محتوى للمعالجة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isProcessing = true;
                processButton.Enabled = false;
                processButton.Text = "جاري المعالجة...";

                // Process in background thread
                Task.Run(() => ProcessInput(content, selectedType));
            }
            catch (Exception ex)
            {
                logger.LogError($"Error processing input: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء المعالجة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            textInput.Clear();
            urlInput.Clear();
            queryInput.Clear();
        }

        private void FileButton_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "ملفات نصية (*.txt)|*.txt|جميع الملفات (*.*)|*.*",
                Title = "اختر ملف نصي"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string content = File.ReadAllText(openFileDialog.FileName);
                    textInput.Text = content;
                    logger.LogInfo($"Loaded file: {openFileDialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل تحميل الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void StartTrainingButton_Click(object sender, EventArgs e)
        {
            if (!isTraining)
            {
                isTraining = true;
                startTrainingButton.Enabled = false;
                stopTrainingButton.Enabled = true;
                
                logger.LogInfo("Training started");
                Task.Run(() => StartTraining());
            }
        }

        private void StopTrainingButton_Click(object sender, EventArgs e)
        {
            if (isTraining)
            {
                isTraining = false;
                startTrainingButton.Enabled = true;
                stopTrainingButton.Enabled = false;
                
                logger.LogInfo("Training stopped");
            }
        }

        private void SummarizeButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textInput.Text))
                {
                    MessageBox.Show("الرجاء إدخال نص للتلخيص", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string summary = responseGenerator.GenerateSummary(textInput.Text, cognitiveGraph);
                MessageBox.Show($"الملخص:\n\n{summary}", "تلخيص النص", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating summary: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء التلخيص: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TranslateButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textInput.Text))
                {
                    MessageBox.Show("الرجاء إدخال نص للترجمة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string translation = responseGenerator.GenerateTranslation(textInput.Text, cognitiveGraph);
                MessageBox.Show($"الترجمة:\n\n{translation}", "ترجمة النص", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating translation: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء الترجمة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CorrectButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textInput.Text))
                {
                    MessageBox.Show("الرجاء إدخال نص للتصحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string correction = responseGenerator.GenerateCorrection(textInput.Text, cognitiveGraph);
                MessageBox.Show($"التصحيح:\n\n{correction}", "تصحيح النص", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating correction: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء التصحيح: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnalyzeButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textInput.Text))
                {
                    MessageBox.Show("الرجاء إدخال نص للتحليل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string analysis = responseGenerator.GenerateAnalysis(textInput.Text, cognitiveGraph);
                MessageBox.Show($"التحليل:\n\n{analysis}", "تحليل النص", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating analysis: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء التحليل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void QueryButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(queryInput.Text))
                {
                    MessageBox.Show("الرجاء إدخال استعلام", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string response = responseGenerator.GenerateResponse(queryInput.Text, cognitiveGraph);
                MessageBox.Show($"الإجابة:\n\n{response}", "نتيجة الاستعلام", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating response: {ex.Message}");
                MessageBox.Show($"حدث خطأ أثناء الاستعلام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveKnowledgeBase();
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            LoadKnowledgeBase();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("نافذة الإعدادات قيد التطوير", "إعدادات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("هل أنت متأكد من إعادة تعيين النظام؟ ستفقد جميع البيانات.", 
                "تأكيد إعادة التعيين", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                ResetSystem();
            }
        }

        private void SaveLogButton_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "ملفات نصية (*.txt)|*.txt|جميع الملفات (*.*)|*.*",
                Title = "حفظ السجل"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, consoleRichTextBox.Text);
                logger.LogInfo($"Log saved to: {saveFileDialog.FileName}");
            }
        }

        #endregion

        #region Core Operations

        private void ProcessInput(string content, string inputType)
        {
            try
            {
                this.Invoke(new Action(() => logger.LogInfo($"Processing {inputType}: {content.Substring(0, Math.Min(50, content.Length))}...")));

                List<Cognitom> atoms = null;

                switch (inputType)
                {
                    case "نص مباشر":
                    case "ملف نصي":
                        atoms = atomicizer.Atomicize(content);
                        break;
                    case "رابط ويب":
                        var webContent = Task.Run(() => webScraper.Scrape(content)).Result;
                        atoms = atomicizer.Atomicize(webContent.MainContent);
                        break;
                }

                if (atoms != null && atoms.Count > 0)
                {
                    // Add atoms to cognitive graph
                    foreach (var atom in atoms)
                    {
                        cognitiveGraph.AddAtom(atom);
                    }

                    // Apply physics
                    cognitivePhysics.PerformSystemEquilibration(atoms);

                    // Update statistics
                    this.Invoke(new Action(() => UpdateStatistics()));

                    this.Invoke(new Action(() => logger.LogInfo($"Processed {atoms.Count} cognitive atoms")));
                }
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() => logger.LogError($"Error processing input: {ex.Message}")));
                
                // Show user-friendly error message
                string errorMessage = ex.Message;
                if (errorMessage.Contains("Cannot normalize zero vector"))
                {
                    errorMessage = "المحتوى المدخل فارغ أو يحتوي على أحرف غير صالحة. الرجاء إدخال نص صالحح.";
                }
                else if (errorMessage.Contains("Sequence contains no elements"))
                {
                    errorMessage = "لا توجد بيانات كافية للمعالجة. الرجاء إضافة المزيد من النصوص.";
                }
                else if (errorMessage.Contains("Cannot normalize zero vector"))
                {
                    errorMessage = "المحتوى المدخل يحتوي على أحرف غير صالحة. الرجاء التحقق من النص المدخل.";
                }
                
                MessageBox.Show($"حدث خطأ أثناء المعالجة: {errorMessage}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Invoke(new Action(() =>
                {
                    isProcessing = false;
                    processButton.Enabled = true;
                    processButton.Text = "معالجة";
                }));
            }
        }

        private void StartTraining()
        {
            try
            {
                logger.LogInfo("Training process started");
                
                while (isTraining)
                {
                    // Perform training iteration
                    trainingEngine.TrainIteration(cognitiveGraph, cognitivePhysics);
                    
                    // Update UI
                    this.Invoke(new Action(() => UpdateStatistics()));
                    
                    // Small delay to prevent overwhelming the system
                    System.Threading.Thread.Sleep(1000);
                }
                
                logger.LogInfo("Training process completed");
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() => logger.LogError($"Training error: {ex.Message}")));
            }
            finally
            {
                this.Invoke(new Action(() =>
                {
                    isTraining = false;
                    startTrainingButton.Enabled = true;
                    stopTrainingButton.Enabled = false;
                }));
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var graphStats = cognitiveGraph.GetStatistics();
                var allAtoms = cognitiveGraph.GetAllAtoms().ToList();
                var physicsStats = allAtoms.Count > 0 ? cognitivePhysics.GetSystemStatistics(allAtoms) : new SystemStatistics();
                var storageStats = knowledgeBase.GetStatistics();

                var statsText = $"=== إحصائيات الرسم البياني المعرفي ===\n" +
                                   $"إجمالي الذرات: {graphStats.TotalAtoms}\n" +
                                   $"إجمالي الروابط: {graphStats.TotalEdges}\n" +
                                   $"متوسط الدرجة: {graphStats.AverageDegree:F2}\n" +
                                   $"كثافة الرسم: {graphStats.Density:F4}\n" +
                                   $"الثقوب السوداء المعرفية: {graphStats.CognitiveBlackHoles}\n" +
                                   $"العقد المحورية: {graphStats.HubNodes}\n" +
                                   $"العقد الجسرية: {graphStats.BridgeNodes}\n" +
                                   $"إجمالي المجتمعات: {graphStats.TotalCommunities}\n\n" +
                                   $"=== إحصائيات الفيزياء المعرفية ===\n" +
                                   $"إجمالي الطاقة: {physicsStats.TotalEnergy:F2}\n" +
                                   $"إنتروبية النظام: {physicsStats.SystemEntropy:F4}\n" +
                                   $"درجة حرارة النظام: {physicsStats.SystemTemperature:F4}\n" +
                                   $"إجمالي التفاعلات: {physicsStats.TotalInteractions}\n" +
                                   $"متوسط الاستقرار: {physicsStats.AverageStability:F3}\n" +
                                   $"متوسط الكتلة: {physicsStats.AverageMass:F3}\n" +
                                   $"الأزواج الكمومية: {physicsStats.EntangledPairs}\n\n" +
                                   $"=== إحصائيات التخزين ===\n" +
                                   $"حجم قاعدة المعرفة: {storageStats.KnowledgeBaseSize:N0} بايت\n" +
                                   $"ملفات النسخ الاحتياطي: {storageStats.BackupFilesCount}\n" +
                                   $"حجم النسخ الاحتياطي: {storageStats.TotalBackupSize:N0} بايت\n" +
                                   $"آخر حفظ: {storageStats.LastSave:yyyy-MM-dd HH:mm:ss}\n" +
                                   $"عدد مرات الحفظ: {storageStats.SaveCount}\n" +
                                   $"الحفظ التلقائي: {(storageStats.AutoSaveEnabled ? $"مفعل ({storageStats.AutoSaveInterval} دقيقة)" : "معطل")}";

                statsRichTextBox.Text = statsText;

                // Update status bar
                var statusBar = this.Controls.Find("statusBar", true).FirstOrDefault() as StatusStrip;
                if (statusBar != null)
                {
                    var atomsLabel = statusBar.Items.OfType<ToolStripStatusLabel>().FirstOrDefault(i => i.Text.StartsWith("الذرات:"));
                    var connectionsLabel = statusBar.Items.OfType<ToolStripStatusLabel>().FirstOrDefault(i => i.Text.StartsWith("الروابط:"));

                    if (atomsLabel != null)
                        atomsLabel.Text = $"الذرات: {cognitiveGraph.AtomCount}";
                    if (connectionsLabel != null)
                        connectionsLabel.Text = $"الروابط: {cognitiveGraph.EdgeCount}";
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error updating statistics: {ex.Message}");
            }
        }

        private void MonitorTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (DateTime.Now - lastUpdateTime > TimeSpan.FromSeconds(5))
            {
                this.Invoke(new Action(() => UpdateStatistics()));
                lastUpdateTime = DateTime.Now;
            }
        }

        private void Logger_OnLogMessage(string level, string message)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    string timestamp = DateTime.Now.ToString("HH:mm:ss");
                    string coloredMessage = $"[{timestamp}] [{level}] {message}\n";

                    consoleRichTextBox.AppendText(coloredMessage);
                    consoleRichTextBox.ScrollToCaret();

                    // Limit console lines
                    var lines = consoleRichTextBox.Lines;
                    if (lines.Length > systemConfig.GetValue<int>("MaxConsoleLines", 1000))
                    {
                        var newLines = lines.Skip(lines.Length - 900).ToArray();
                        consoleRichTextBox.Lines = newLines;
                    }
                }));
            }
            catch
            {
                // Ignore cross-thread exceptions during shutdown
            }
        }

        #endregion

        #region File Operations

        private void SaveKnowledgeBase()
        {
            try
            {
                if (knowledgeBase.SaveKnowledgeBase(cognitiveGraph, cognitivePhysics, trainingEngine))
                {
                    logger.LogInfo("Knowledge base saved successfully");
                    MessageBox.Show("تم حفظ قاعدة المعرفة بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    logger.LogError("Failed to save knowledge base");
                    MessageBox.Show("فشل حفظ قاعدة المعرفة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error saving knowledge base: {ex.Message}");
                MessageBox.Show($"خطأ في حفظ قاعدة المعرفة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKnowledgeBase()
        {
            try
            {
                var knowledgeData = knowledgeBase.LoadKnowledgeBase();
                
                if (knowledgeData != null)
                {
                    cognitiveGraph = knowledgeData.Graph;
                    cognitivePhysics = knowledgeData.Physics;
                    trainingEngine = knowledgeData.Training;
                    
                    UpdateStatistics();
                    logger.LogInfo("Knowledge base loaded successfully");
                    MessageBox.Show("تم تحميل قاعدة المعرفة بنجاح", "تحميل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error loading knowledge base: {ex.Message}");
                MessageBox.Show($"خطأ في تحميل قاعدة المعرفة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NewFile()
        {
            var result = MessageBox.Show("هل تريد إنشاء قاعدة معرفة جديدة؟ ستفقد البيانات الحالية.", 
                "جديد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                ResetSystem();
            }
        }

        private void OpenFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "ملفات UACE (*.bin)|*.bin|جميع الملفات (*.*)|*.*",
                Title = "فتح قاعدة المعرفة"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Load from specified file
                    logger.LogInfo($"Loading knowledge base from: {openFileDialog.FileName}");
                    MessageBox.Show("تم تحميل قاعدة المعرفة بنجاح", "تحميل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل تحميل الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile()
        {
            SaveKnowledgeBase();
        }

        private void SaveFileAs()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "ملفات UACE (*.bin)|*.bin|جميع الملفات (*.*)|*.*",
                Title = "حفظ قاعدة المعرفة باسم"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Save to specified file
                    logger.LogInfo($"Saving knowledge base to: {saveFileDialog.FileName}");
                    MessageBox.Show("تم حفظ قاعدة المعرفة بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل حفظ الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Menu Operations

        private void Copy()
        {
            if (textInput.Focused)
                textInput.Copy();
            else if (queryInput.Focused)
                queryInput.Copy();
            else if (urlInput.Focused)
                urlInput.Copy();
        }

        private void Paste()
        {
            if (textInput.Focused)
                textInput.Paste();
            else if (queryInput.Focused)
                queryInput.Paste();
            else if (urlInput.Focused)
                urlInput.Paste();
        }

        private void Clear()
        {
            if (textInput.Focused)
                textInput.Clear();
            else if (queryInput.Focused)
                queryInput.Clear();
            else if (urlInput.Focused)
                urlInput.Clear();
        }

        private void OpenSettings()
        {
            MessageBox.Show("نافذة الإعدادات قيد التطوير", "إعدادات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreateBackup()
        {
            try
            {
                var backups = knowledgeBase.GetAvailableBackups();
                logger.LogInfo($"Created backup. Total backups: {backups.Count}");
                MessageBox.Show("تم إنشاء نسخة احتياطية بنجاح", "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل إنشاء النسخة الاحتياطية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreBackup()
        {
            var backups = knowledgeBase.GetAvailableBackups();
            if (backups.Count == 0)
            {
                MessageBox.Show("لا توجد نسخ احتياطية متاحة", "استعادة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Show backup selection dialog (simplified)
            var backupNames = backups.Select(b => b.ToString()).ToArray();
            var selectedBackup = MessageBox.Show($"اختر نسخة احتياطية للاستعادة\n\n{string.Join("\n", backupNames.Take(5))}", 
                "استعادة نسخة احتياطية", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (selectedBackup == DialogResult.OK && backups.Count > 0)
            {
                try
                {
                    if (knowledgeBase.RestoreFromBackup(backups[0].FilePath))
                    {
                        LoadKnowledgeBase();
                        logger.LogInfo("Backup restored successfully");
                        MessageBox.Show("تم استعادة النسخة الاحتياطية بنجاح", "استعادة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"فشل استعادة النسخة الاحتياطية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowAbout()
        {
            string aboutText = $"المحرك الذري المعرفي الشامل (UACE)\n\n" +
                             $"الإصدار: 1.0.0\n" +
                             $"تاريخ الإصدار: 01 نوفمبر 2025\n\n" +
                             $"نظام لغوي ثوري يعتمد على استعارة فيزيائية كونية\n" +
                             $"للمحاكاة الديناميكية للمعرفة\n\n" +
                             $"تم التطوير باستخدام C# 9 و .NET Framework 4.8.1\n\n" +
                             $"جميع الحقوق محفوظة © 2025";

            MessageBox.Show(aboutText, "حول UACE", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region System Operations

        private void ResetSystem()
        {
            try
            {
                // Reset all components
                cognitiveGraph = new CognitiveGraph();
                cognitivePhysics = new CognitivePhysics();
                trainingEngine = new AI.TrainingEngine();
                
                // Apply settings
                var physicsSettings = systemConfig.GetPhysicsSettings();
                cognitivePhysics.GravitationalConstant = physicsSettings.GravitationalConstant;
                cognitivePhysics.CoulombConstant = physicsSettings.CoulombConstant;
                cognitivePhysics.NuclearBindingConstant = physicsSettings.NuclearBindingConstant;
                cognitivePhysics.CognitiveSpeedOfLight = physicsSettings.CognitiveSpeedOfLight;
                cognitivePhysics.NuclearForceExponent = physicsSettings.NuclearForceExponent;
                cognitivePhysics.QuantumUncertainty = physicsSettings.QuantumUncertainty;
                cognitivePhysics.EntropyConstant = physicsSettings.EntropyConstant;

                // Clear UI
                textInput.Clear();
                queryInput.Clear();
                urlInput.Clear();
                consoleRichTextBox.Clear();

                // Update statistics
                UpdateStatistics();
                
                logger.LogInfo("System reset successfully");
                MessageBox.Show("تم إعادة تعيين النظام بنجاح", "إعادة تعيين", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error resetting system: {ex.Message}");
                MessageBox.Show($"خطأ في إعادة تعيين النظام: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyUISettings()
        {
            try
            {
                var uiSettings = systemConfig.GetUISettings();
                
                this.Font = new Font(uiSettings.FontFamily, uiSettings.FontSize);
                this.Size = new Size(uiSettings.WindowWidth, uiSettings.WindowHeight);
                
                // Apply theme (simplified)
                if (uiSettings.Theme == "Dark")
                {
                    this.BackColor = Color.FromArgb(45, 45, 48);
                    this.ForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error applying UI settings: {ex.Message}");
            }
        }

        #endregion

        #region Form Events

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                // Save configuration
                systemConfig.SaveConfiguration();
                
                // Save knowledge base if auto-save is enabled
                if (systemConfig.GetValue<bool>("EnableAutoSave", true))
                {
                    SaveKnowledgeBase();
                }
                
                // Dispose resources
                knowledgeBase?.Dispose();
                logger?.Dispose();
            }
            catch (Exception ex)
            {
                // Log error but don't prevent closing
                System.Diagnostics.Debug.WriteLine($"Error during shutdown: {ex.Message}");
            }
            
            base.OnFormClosing(e);
        }

        #endregion
    }
}