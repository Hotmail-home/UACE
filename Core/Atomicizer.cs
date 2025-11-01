using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UACE.CognitiveMath;

namespace UACE.Core
{
    /// <summary>
    /// Universal Atomicizer - breaks down any information into cognitive atoms
    /// Handles text, numbers, symbols, emojis, Quranic verses, and code
    /// </summary>
    public class Atomicizer
    {
        // Language detection patterns
        private  Dictionary<string, Regex> languagePatterns;
        private  Regex arabicRegex;
        private  Regex englishRegex;
        private  Regex numberRegex;
        private  Regex symbolRegex;
        private  Regex emojiRegex;
        private  Regex quranicRegex;
        private  Regex codeRegex;
        private  Regex urlRegex;
        private  Regex emailRegex;

        // Tokenization settings
        public int MinTokenLength { get; set; } = 1;
        public int MaxTokenLength { get; set; } = 50;
        public bool PreserveWhitespace { get; set; } = false;
        public bool MergeSimilarTokens { get; set; } = true;
        public double SimilarityThreshold { get; set; } = 0.8;

        // Special handling
        public bool HandleDiacritics { get; set; } = true;
        public bool DetectSpellingErrors { get; set; } = true;
        public bool ExtractEmojis { get; set; } = true;
        public bool ParseCode { get; set; } = true;

        public Atomicizer()
        {
            InitializePatterns();
        }

        #region Pattern Initialization

        private void InitializePatterns()
        {
            // Arabic pattern (including diacritics)
            arabicRegex = new Regex(@"[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF]+", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // English pattern
            englishRegex = new Regex(@"[a-zA-Z]+", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // Number pattern (integers, decimals, scientific notation)
            numberRegex = new Regex(@"\d+\.?\d*([eE][+-]?\d+)?", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // Symbol pattern
            symbolRegex = new Regex(@"[^\w\s\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF]", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // Emoji pattern (Unicode emojis)
            emojiRegex = new Regex(@"[\u1F600-\u1F64F]|[\u1F300-\u1F5FF]|[\u1F680-\u1F6FF]|[\u1F1E0-\u1F1FF]|[\u2600-\u26FF]|[\u2700-\u27BF]", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // Quranic pattern (detects Quranic text markers)
            quranicRegex = new Regex(@"(بسم الله الرحمن الرحيم|الحمد لله رب العالمين|الرحمن الرحيم|مالك يوم الدين|إياك نعبد وإياك نستعين|اهدنا الصراط المستقيم|صراط الذين أنعمت عليهم|غير المغضوب عليهم ولا الضالين|صلى الله عليه وسلم|عز وجل|سبحانه وتعالى)", 
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Code pattern (detects programming constructs)
            codeRegex = new Regex(@"(function|class|def|var|let|const|if|else|for|while|return|import|export|public|private|static|void|int|string|bool|true|false|null|undefined)\b|[\{\}\(\)\[\];,\.=+\-*/%<>!&|]+", 
                RegexOptions.Compiled | RegexOptions.Multiline);

            // URL pattern
            urlRegex = new Regex(@"https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)", 
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Email pattern
            emailRegex = new Regex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}", 
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            languagePatterns = new Dictionary<string, Regex>
            {
                { "ar", arabicRegex },
                { "en", englishRegex },
                { "number", numberRegex },
                { "symbol", symbolRegex },
                { "emoji", emojiRegex },
                { "quranic", quranicRegex },
                { "code", codeRegex },
                { "url", urlRegex },
                { "email", emailRegex }
            };
        }

        #endregion

        #region Main Atomicization Methods

        /// <summary>
        /// Atomicizes text into cognitive atoms
        /// </summary>
        public List<Cognitom> Atomicize(string text, string defaultLanguage = "auto")
        {
            if (string.IsNullOrEmpty(text))
                return new List<Cognitom>();

            var atoms = new List<Cognitom>();
            var detectedLanguage = DetectLanguage(text, defaultLanguage);

            // Preprocess text
            var processedText = PreprocessText(text);

            // Extract different types of tokens
            var tokens = ExtractTokens(processedText, detectedLanguage);

            // Create cognitoms from tokens
            foreach (var token in tokens)
            {
                var atom = CreateCognitomFromToken(token, detectedLanguage);
                if (atom != null)
                {
                    atoms.Add(atom);
                }
            }

            // Post-process atoms
            PostProcessAtoms(atoms);

            return atoms;
        }

        /// <summary>
        /// Atomicizes a file into cognitive atoms
        /// </summary>
        public List<Cognitom> AtomicizeFile(string filePath)
        {
            try
            {
                string content = System.IO.File.ReadAllText(filePath);
                string extension = System.IO.Path.GetExtension(filePath).ToLower();
                string language = DetectLanguageFromExtension(extension);

                return Atomicize(content, language);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to atomicize file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Atomicizes web content from URL
        /// </summary>
        public List<Cognitom> AtomicizeWebContent(string url)
        {
            try
            {
                string content = ExtractWebContent(url);
                return Atomicize(content, "auto");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to atomicize web content: {ex.Message}", ex);
            }
        }

        #endregion

        #region Language Detection

        /// <summary>
        /// Detects the primary language of the text
        /// </summary>
        private string DetectLanguage(string text, string defaultLanguage)
        {
            if (defaultLanguage != "auto")
                return defaultLanguage;

            var matches = new Dictionary<string, int>();

            foreach (var pattern in languagePatterns)
            {
                var count = pattern.Value.Matches(text).Count;
                if (count > 0)
                    matches[pattern.Key] = count;
            }

            if (matches.Count == 0)
                return "unknown";

            // Determine dominant language
            var dominantLanguage = matches.OrderByDescending(kvp => kvp.Value).First().Key;

            // Special cases
            if (dominantLanguage == "quranic")
                return "ar";

            return dominantLanguage;
        }

        /// <summary>
        /// Detects language from file extension
        /// </summary>
        private string DetectLanguageFromExtension(string extension)
        {
            return extension switch
            {
                ".txt" => "auto",
                ".ar" => "ar",
                ".en" => "en",
                ".json" => "code",
                ".xml" => "code",
                ".html" => "code",
                ".css" => "code",
                ".js" => "code",
                ".cs" => "code",
                ".py" => "code",
                ".java" => "code",
                ".cpp" => "code",
                ".c" => "code",
                ".h" => "code",
                _ => "auto"
            };
        }

        #endregion

        #region Text Preprocessing

        /// <summary>
        /// Preprocesses text for better atomicization
        /// </summary>
        private string PreprocessText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var processed = text;

            // Normalize whitespace
            processed = Regex.Replace(processed, @"\s+", " ");

            // Handle special cases
            if (HandleDiacritics)
            {
                processed = NormalizeDiacritics(processed);
            }

            // Preserve important structure
            processed = processed.Replace("\n", " \n ");
            processed = processed.Replace("\t", " \t ");

            return processed.Trim();
        }

        /// <summary>
        /// Normalizes Arabic diacritics
        /// </summary>
        private string NormalizeDiacritics(string text)
        {
            // Ensure consistent diacritic representation
            var diacriticMap = new Dictionary<char, char>
            {
                { 'ً', 'َ' },
                { 'ٌ', 'ُ' },
                { 'ٍ', 'ِ' },
                { 'ّ', 'ْ' }
            };

            var normalized = new StringBuilder(text);
            for (int i = 0; i < normalized.Length; i++)
            {
                if (diacriticMap.TryGetValue(normalized[i], out char replacement))
                {
                    normalized[i] = replacement;
                }
            }

            return normalized.ToString();
        }

        #endregion

        #region Token Extraction

        /// <summary>
        /// Extracts tokens from text based on language patterns
        /// </summary>
        private List<Token> ExtractTokens(string text, string language)
        {
            var tokens = new List<Token>();
            int position = 0;

            while (position < text.Length)
            {
                var bestMatch = FindBestTokenMatch(text, position, language);
                
                if (bestMatch != null)
                {
                    tokens.Add(bestMatch);
                    position += bestMatch.Text.Length;
                }
                else
                {
                    // Handle unknown character
                    tokens.Add(new Token
                    {
                        Text = text[position].ToString(),
                        Type = "unknown",
                        Language = language,
                        Position = position
                    });
                    position++;
                }
            }

            return tokens;
        }

        /// <summary>
        /// Finds the best matching token at the given position
        /// </summary>
        private Token FindBestTokenMatch(string text, int position, string language)
        {
            Token bestMatch = null;
            int maxLength = 0;

            // Try each pattern in order of priority
            var patternPriority = new[] { "url", "email", "quranic", "emoji", "number", "code", "ar", "en", "symbol" };

            foreach (var patternName in patternPriority)
            {
                if (!languagePatterns.ContainsKey(patternName))
                    continue;

                var regex = languagePatterns[patternName];
                var match = regex.Match(text, position);

                if (match.Success && match.Index == position)
                {
                    if (match.Length > maxLength)
                    {
                        maxLength = match.Length;
                        bestMatch = new Token
                        {
                            Text = match.Value,
                            Type = patternName,
                            Language = DetermineTokenLanguage(patternName, language),
                            Position = position
                        };
                    }
                }
            }

            return bestMatch;
        }

        /// <summary>
        /// Determines the language for a specific token
        /// </summary>
        private string DetermineTokenLanguage(string tokenType, string defaultLanguage)
        {
            return tokenType switch
            {
                "ar" => "ar",
                "en" => "en",
                "quranic" => "ar",
                "number" => "number",
                "symbol" => "symbol",
                "emoji" => "emoji",
                "code" => "code",
                "url" => "url",
                "email" => "email",
                _ => defaultLanguage
            };
        }

        #endregion

        #region Cognitom Creation

        /// <summary>
        /// Creates a cognitom from a token
        /// </summary>
        private Cognitom CreateCognitomFromToken(Token token, string contextLanguage)
        {
            if (string.IsNullOrEmpty(token.Text) || token.Text.Length < MinTokenLength || token.Text.Length > MaxTokenLength)
                return null;

            var atom = new Cognitom(token.Text, token.Language);

            // Set special properties based on token type
            switch (token.Type)
            {
                case "quranic":
                    atom.Category = "quranic";
                    atom.SemanticMass *= 2.0; // Quranic text has higher semantic mass
                    break;

                case "emoji":
                    atom.Category = "emoji";
                    atom.SemanticCharge *= 1.5; // Emojis have stronger emotional charge
                    break;

                case "number":
                    atom.Category = "number";
                    atom.SemanticMass *= 0.8; // Numbers have lower semantic mass
                    break;

                case "code":
                    atom.Category = "code";
                    atom.SemanticMass *= 1.2; // Code has higher semantic mass
                    break;

                case "url":
                case "email":
                    atom.Category = "reference";
                    atom.SemanticMass *= 1.1;
                    break;
            }

            // Add position information to embedding
            var positionVector = CreatePositionVector(token.Position);
            atom.Embedding = (atom.Embedding * 0.9 + positionVector * 0.1).Normalize();

            return atom;
        }

        /// <summary>
        /// Creates a position vector for token position
        /// </summary>
        private Vector CreatePositionVector(int position)
        {
            var positionVector = new Vector(128);
            
            // Encode position using sine and cosine functions (like positional encoding)
            for (int i = 0; i < 64; i++)
            {
                double frequency = Math.Pow(10000, (2.0 * i) / 128);
                positionVector[i * 2] = Math.Sin(position / frequency);
                positionVector[i * 2 + 1] = Math.Cos(position / frequency);
            }

            return positionVector.Normalize();
        }

        #endregion

        #region Post-processing

        /// <summary>
        /// Post-processes the list of cognitoms
        /// </summary>
        private void PostProcessAtoms(List<Cognitom> atoms)
        {
            if (atoms.Count == 0)
                return;

            // Merge similar tokens if enabled
            if (MergeSimilarTokens)
            {
                MergeSimilarAtoms(atoms);
            }

            // Detect spelling errors if enabled
            if (DetectSpellingErrors)
            {
                DetectSpellingErrorsInAtoms(atoms);
            }

            // Update atomic properties based on context
            UpdateContextualProperties(atoms);
        }

        /// <summary>
        /// Merges similar atoms to reduce redundancy
        /// </summary>
        private void MergeSimilarAtoms(List<Cognitom> atoms)
        {
            var toRemove = new HashSet<Guid>();

            for (int i = 0; i < atoms.Count; i++)
            {
                if (toRemove.Contains(atoms[i].Id))
                    continue;

                for (int j = i + 1; j < atoms.Count; j++)
                {
                    if (toRemove.Contains(atoms[j].Id))
                        continue;

                    double similarity = atoms[i].Embedding.CosineSimilarity(atoms[j].Embedding);
                    
                    if (similarity > SimilarityThreshold && atoms[i].RawText == atoms[j].RawText)
                    {
                        // Merge atoms
                        atoms[i].SemanticMass = (atoms[i].SemanticMass + atoms[j].SemanticMass) / 2.0;
                        atoms[i].Stability = Math.Max(atoms[i].Stability, atoms[j].Stability);
                        toRemove.Add(atoms[j].Id);
                    }
                }
            }

            // Remove merged atoms
            atoms.RemoveAll(atom => toRemove.Contains(atom.Id));
        }

        /// <summary>
        /// Detects spelling errors in atoms
        /// </summary>
        private void DetectSpellingErrorsInAtoms(List<Cognitom> atoms)
        {
            foreach (var atom in atoms)
            {
                if (atom.Category == "word" || atom.Category == "quranic")
                {
                    atom.HasSpellingError = DetectSpellingError(atom.RawText, atom.Language);
                }
            }
        }

        /// <summary>
        /// Detects spelling error in a single word
        /// </summary>
        private bool DetectSpellingError(string word, string language)
        {
            if (string.IsNullOrEmpty(word) || word.Length < 2)
                return false;

            // Simple heuristics for spelling error detection
            if (language == "ar")
            {
                // Arabic-specific checks
                if (word.Contains("وى") || word.Contains("يى") || word.Contains("ةة"))
                    return true;

                // Check for repeated characters
                for (int i = 1; i < word.Length - 1; i++)
                {
                    if (word[i] == word[i-1] && word[i] == word[i+1])
                        return true;
                }
            }
            else if (language == "en")
            {
                // English-specific checks
                if (word.EndsWith("ee") || word.EndsWith("oo"))
                    return true;

                // Check for repeated characters
                for (int i = 1; i < word.Length - 1; i++)
                {
                    if (word[i] == word[i-1] && word[i] == word[i+1])
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Updates atomic properties based on contextual information
        /// </summary>
        private void UpdateContextualProperties(List<Cognitom> atoms)
        {
            for (int i = 0; i < atoms.Count; i++)
            {
                var atom = atoms[i];
                
                // Update based on neighbors
                var neighbors = GetNeighborAtoms(atoms, i, 2);
                
                foreach (var neighbor in neighbors)
                {
                    // Strengthen connections between similar atoms
                    double similarity = atom.Embedding.CosineSimilarity(neighbor.Embedding);
                    if (similarity > 0.5)
                    {
                        atom.AddConnection(neighbor, similarity);
                    }
                }

                // Update stability based on context
                double contextStability = neighbors.Count > 0 ? 
                    neighbors.Average(n => n.Stability) : atom.Stability;
                atom.Stability = (atom.Stability + contextStability) / 2.0;
            }
        }

        /// <summary>
        /// Gets neighbor atoms within a window
        /// </summary>
        private List<Cognitom> GetNeighborAtoms(List<Cognitom> atoms, int index, int windowSize)
        {
            var neighbors = new List<Cognitom>();
            
            for (int i = Math.Max(0, index - windowSize); i <= Math.Min(atoms.Count - 1, index + windowSize); i++)
            {
                if (i != index)
                {
                    neighbors.Add(atoms[i]);
                }
            }

            return neighbors;
        }

        #endregion

        #region Web Content Extraction

        /// <summary>
        /// Extracts main content from a web page
        /// </summary>
        private string ExtractWebContent(string url)
        {
            // Simple web content extraction (in a real implementation, you'd use a proper HTML parser)
            try
            {
                using (var client = new System.Net.WebClient())
                {
                    client.Headers.Add("User-Agent", "UACE-WebScraper/1.0");
                    string html = client.DownloadString(url);

                    // Extract text content (simplified)
                    var textExtractor = new Regex(@"<[^>]*>");
                    string content = textExtractor.Replace(html, " ");
                    
                    // Clean up whitespace
                    content = Regex.Replace(content, @"\s+", " ");
                    
                    return content.Trim();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to extract web content from {url}: {ex.Message}", ex);
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Gets statistics about the atomicization process
        /// </summary>
        public AtomicizationStatistics GetStatistics(List<Cognitom> atoms)
        {
            var stats = new AtomicizationStatistics();

            if (atoms.Count == 0)
                return stats;

            stats.TotalAtoms = atoms.Count;
            stats.Categories = atoms.GroupBy(a => a.Category).ToDictionary(g => g.Key, g => g.Count());
            stats.Languages = atoms.GroupBy(a => a.Language).ToDictionary(g => g.Key, g => g.Count());
            stats.AverageSemanticMass = atoms.Average(a => a.SemanticMass);
            stats.AverageStability = atoms.Average(a => a.Stability);
            stats.SpellingErrors = atoms.Count(a => a.HasSpellingError);
            stats.Diacriticized = atoms.Count(a => a.IsDiacriticized);
            stats.EntangledAtoms = atoms.Count(a => a.IsEntangled);

            return stats;
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Represents a token extracted from text
    /// </summary>
    public class Token
    {
        public string Text { get; set; }
        public string Type { get; set; }
        public string Language { get; set; }
        public int Position { get; set; }
        public int Length => Text?.Length ?? 0;

        public override string ToString()
        {
            return $"Token('{Text}') [{Type}:{Language}] @ {Position}";
        }
    }

    /// <summary>
    /// Statistics about the atomicization process
    /// </summary>
    public class AtomicizationStatistics
    {
        public int TotalAtoms { get; set; }
        public Dictionary<string, int> Categories { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Languages { get; set; } = new Dictionary<string, int>();
        public double AverageSemanticMass { get; set; }
        public double AverageStability { get; set; }
        public int SpellingErrors { get; set; }
        public int Diacriticized { get; set; }
        public int EntangledAtoms { get; set; }

        public override string ToString()
        {
            return $"Atomicization Statistics:\n" +
                   $"  Total Atoms: {TotalAtoms}\n" +
                   $"  Categories: {string.Join(", ", Categories.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}\n" +
                   $"  Languages: {string.Join(", ", Languages.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}\n" +
                   $"  Average Semantic Mass: {AverageSemanticMass:F3}\n" +
                   $"  Average Stability: {AverageStability:F3}\n" +
                   $"  Spelling Errors: {SpellingErrors}\n" +
                   $"  Diacriticized: {Diacriticized}\n" +
                   $"  Entangled Atoms: {EntangledAtoms}";
        }
    }

    #endregion
}