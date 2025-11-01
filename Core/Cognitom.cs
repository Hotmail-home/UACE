using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UACE.CognitiveMath;

namespace UACE.Core
{
    /// <summary>
    /// Represents a cognitive atom (Cognitom) - the fundamental unit of information
    /// Each cognitom has a structure similar to a physical atom
    /// </summary>
    [Serializable]
    public class Cognitom
    {
        // Core properties
        public Guid Id { get; private set; }
        public string RawText { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastModified { get; private set; }

        // Atomic structure properties
        public Vector Nucleus { get; private set; }           // Core meaning (protons + neutrons)
        public double Protons { get; private set; }           // Atomic number - basic identity
        public double Neutrons { get; private set; }          // Contextual weight - creates isotopes
        public Vector Electrons { get; private set; }         // Variable forms (singular/plural, etc.)
        public int ElectronShell { get; private set; }        // Stability level

        // Cognitive properties
        public double SemanticMass { get; internal set; }      // Importance and frequency
        public double SemanticCharge { get; internal set; }    // Positive/negative semantic charge
        public Vector Embedding { get; internal set; }         // Vector representation
        public double Stability { get; internal set; }         // Atomic stability
        public double Energy { get; internal set; }            // Cognitive energy level

        // Linguistic properties
        public string Language { get; private set; }
        public string Category { get; internal set; }          // Word, number, symbol, emoji, etc.
        public bool IsDiacriticized { get; private set; }
        public bool HasSpellingError { get; internal set; }

        // Relationship properties
        public HashSet<Guid> Connections { get; private set; }
        public Dictionary<string, double> RelationshipStrengths { get; private set; }

        // Quantum properties
        public double QuantumState { get; internal set; }
        public bool IsEntangled { get; internal set; }
        public Guid EntangledWith { get; internal set; }

        public Cognitom(string rawText, string language = "ar", int embeddingDimension = 128)
        {
            Id = Guid.NewGuid();
            RawText = rawText?.Trim() ?? string.Empty;
            Language = language;
            CreatedAt = DateTime.Now;
            LastModified = DateTime.Now;

            // Initialize atomic structure
            Protons = CalculateAtomicNumber(RawText);
            Neutrons = CalculateContextualWeight(RawText);
            Nucleus = GenerateNucleus(embeddingDimension);
            Electrons = GenerateElectrons(embeddingDimension);
            ElectronShell = CalculateElectronShell();

            // Initialize cognitive properties
            SemanticMass = CalculateSemanticMass();
            SemanticCharge = CalculateSemanticCharge();
            Embedding = GenerateEmbedding(embeddingDimension);
            Stability = CalculateStability();
            Energy = CalculateEnergy();

            // Initialize linguistic properties
            Category = DetermineCategory();
            IsDiacriticized = CheckDiacritics();
            HasSpellingError = CheckSpellingError();

            // Initialize relationship properties
            Connections = new HashSet<Guid>();
            RelationshipStrengths = new Dictionary<string, double>();

            // Initialize quantum properties
            QuantumState = CalculateQuantumState();
            IsEntangled = false;
            EntangledWith = Guid.Empty;
        }

        #region Atomic Structure Methods

        private double CalculateAtomicNumber(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 1.0;

            // Calculate based on character complexity and uniqueness
            double baseValue = text.Length;
            double uniqueChars = text.Distinct().Count();
            double complexity = text.Count(c => char.IsLetterOrDigit(c)) / (double)Math.Max(1, text.Length);

            return baseValue * (1 + uniqueChars / text.Length) * complexity;
        }

        private double CalculateContextualWeight(string text)
        {
            // Contextual weight based on semantic complexity
            double weight = 0;
            
            // Add weight for different character types
            weight += text.Count(char.IsLetter) * 1.0;
            weight += text.Count(char.IsDigit) * 0.5;
            weight += text.Count(char.IsSymbol) * 1.5;
            weight += text.Count(char.IsWhiteSpace) * 0.1;

            // Add weight for diacritics in Arabic
            if (Language == "ar")
            {
                var diacritics = new[] { 'َ', 'ُ', 'ِ', 'ْ', 'ً', 'ٌ', 'ٍ', 'ّ', 'ـ' };
                weight += text.Count(c => diacritics.Contains(c)) * 0.3;
            }

            return Math.Max(1.0, weight);
        }

        private Vector GenerateNucleus(int dimension)
        {
            var nucleus = new Vector(dimension);
            var random = new Random((int)(Protons + Neutrons));

            // Nucleus represents stable core meaning
            for (int i = 0; i < dimension; i++)
            {
                nucleus[i] = (random.NextDouble() - 0.5) * 2.0 * Protons / (Protons + Neutrons);
            }

            return nucleus.Normalize();
        }

        private Vector GenerateElectrons(int dimension)
        {
            var electrons = new Vector(dimension);
            var random = new Random((int)Protons);

            // Electrons represent variable forms and states
            for (int i = 0; i < dimension; i++)
            {
                electrons[i] = Math.Sin(i * Protons) * Math.Cos(i * Neutrons);
            }

            return electrons.Normalize();
        }

        private int CalculateElectronShell()
        {
            // Determine electron shell based on atomic complexity
            double atomicMass = Protons + Neutrons;
            
            if (atomicMass < 5) return 1;
            if (atomicMass < 10) return 2;
            if (atomicMass < 20) return 3;
            if (atomicMass < 50) return 4;
            return 5;
        }

        #endregion

        #region Cognitive Properties Methods

        private double CalculateSemanticMass()
        {
            // Semantic mass based on importance and frequency potential
            double mass = Protons + Neutrons;
            
            // Adjust based on category
            switch (Category)
            {
                case "word": mass *= 1.2; break;
                case "number": mass *= 0.8; break;
                case "symbol": mass *= 1.5; break;
                case "emoji": mass *= 1.3; break;
                case "quranic": mass *= 2.0; break;
                default: mass *= 1.0; break;
            }

            return mass;
        }

        private double CalculateSemanticCharge()
        {
            // Calculate semantic charge based on text characteristics
            double charge = 0;

            // Positive charges for constructive elements
            if (Category == "word" || Category == "quranic")
                charge += 1.0;
            
            // Negative charges for separators or symbols
            if (Category == "symbol" && RawText.Length == 1)
                charge -= 0.5;

            // Adjust based on language
            if (Language == "ar")
                charge += 0.3;
            else if (Language == "en")
                charge += 0.1;

            return charge;
        }

        private Vector GenerateEmbedding(int dimension)
        {
            // Generate initial embedding based on text characteristics
            var embedding = new Vector(dimension);
            var random = new Random(RawText.GetHashCode());

            // Use text hash for consistent embedding generation
            int hash = RawText.GetHashCode();
            for (int i = 0; i < dimension; i++)
            {
                embedding[i] = ((hash * (i + 1)) % 1000 - 500) / 500.0;
            }

            // Normalize and add nuclear influence
            embedding = embedding.Normalize();
            embedding = embedding * 0.7 + Nucleus * 0.3;

            return embedding.Normalize();
        }

        private double CalculateStability()
        {
            // Calculate atomic stability based on electron configuration
            double stability = 1.0;

            // Ideal electron configurations are more stable
            int idealElectrons = 2 * ElectronShell * ElectronShell;
            int actualElectrons = (int)Protons;
            
            double electronRatio = Math.Abs(actualElectrons - idealElectrons) / (double)idealElectrons;
            stability *= Math.Exp(-electronRatio);

            // Diacritized text is more stable
            if (IsDiacriticized)
                stability *= 1.2;

            // Spelling errors reduce stability
            if (HasSpellingError)
                stability *= 0.5;

            return Math.Max(0.1, Math.Min(1.0, stability));
        }

        private double CalculateEnergy()
        {
            // Cognitive energy based on mass and stability
            return SemanticMass * (2.0 - Stability) * QuantumState;
        }

        #endregion

        #region Linguistic Properties Methods

        private string DetermineCategory()
        {
            if (string.IsNullOrEmpty(RawText))
                return "empty";

            // Check for Quranic text (simple heuristic)
            if (RawText.Contains("بسم الله") || RawText.Contains("الحمد لله") || 
                RawText.Any(c => c >= 0x0600 && c <= 0x06FF && IsDiacriticized))
                return "quranic";

            // Check for emoji
            if (RawText.Any(c => c >= 0x1F600 && c <= 0x1F64F) ||
                RawText.Any(c => c >= 0x1F300 && c <= 0x1F5FF))
                return "emoji";

            // Check for numbers
            if (RawText.All(char.IsDigit))
                return "number";

            // Check for symbols
            if (RawText.All(char.IsSymbol) || RawText.All(char.IsPunctuation))
                return "symbol";

            // Check for words
            if (RawText.All(char.IsLetter) || (RawText.Any(char.IsLetter) && RawText.Any(char.IsWhiteSpace)))
                return "word";

            // Mixed content
            return "mixed";
        }

        private bool CheckDiacritics()
        {
            if (Language != "ar" || string.IsNullOrEmpty(RawText))
                return false;

            var diacritics = new[] { 'َ', 'ُ', 'ِ', 'ْ', 'ً', 'ٌ', 'ٍ', 'ّ', 'ـ' };
            return RawText.Any(c => diacritics.Contains(c));
        }

        private bool CheckSpellingError()
        {
            // Simple heuristic for spelling errors
            if (string.IsNullOrEmpty(RawText) || RawText.Length < 2)
                return false;

            // Check for repeated characters (common error)
            for (int i = 1; i < RawText.Length; i++)
            {
                if (RawText[i] == RawText[i-1] && i < RawText.Length - 1 && RawText[i] == RawText[i+1])
                    return true;
            }

            // Check for unusual character sequences
            if (Language == "ar")
            {
                // Arabic-specific checks
                if (RawText.Contains("وى") || RawText.Contains("يى"))
                    return true;
            }

            return false;
        }

        private double CalculateQuantumState()
        {
            // Quantum state based on text entropy
            var random = new Random(RawText.GetHashCode());
            return random.NextDouble();
        }

        #endregion

        #region Atomic Operations

        /// <summary>
        /// Performs cognitive fusion with another cognitom
        /// </summary>
        public Cognitom Fuse(Cognitom other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            // Create new fused text
            string fusedText = $"{RawText} {other.RawText}";
            var fused = new Cognitom(fusedText, Language, Embedding.Dimension);

            // Combine atomic properties
            fused.Protons = (this.Protons + other.Protons) / 2.0;
            fused.Neutrons = (this.Neutrons + other.Neutrons) / 2.0;
            
            // Combine nuclei
            fused.Nucleus = (this.Nucleus + other.Nucleus).Normalize();
            
            // Combine embeddings
            fused.Embedding = (this.Embedding + other.Embedding).Normalize();

            // Calculate mass-energy conversion
            double massChange = (this.SemanticMass + other.SemanticMass) - fused.SemanticMass;
            fused.Energy = LinearAlgebra.CalculateCognitiveEnergy(massChange);

            // Create quantum entanglement
            fused.IsEntangled = true;
            fused.EntangledWith = other.Id;

            return fused;
        }

        /// <summary>
        /// Performs cognitive fission (splits into components)
        /// </summary>
        public List<Cognitom> Fission()
        {
            var components = new List<Cognitom>();
            
            // Split text into words
            var words = RawText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var word in words)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    var component = new Cognitom(word, Language, Embedding.Dimension);
                    component.Protons = this.Protons / words.Length;
                    component.Neutrons = this.Neutrons / words.Length;
                    components.Add(component);
                }
            }

            return components;
        }

        /// <summary>
        /// Updates the cognitom state based on new information
        /// </summary>
        public void UpdateState(string newText, double learningRate = 0.1)
        {
            if (string.IsNullOrEmpty(newText))
                return;

            LastModified = DateTime.Now;
            RawText = newText;

            // Gradually update properties
            var newEmbedding = new Cognitom(newText, Language, Embedding.Dimension).Embedding;
            Embedding = LinearAlgebra.Interpolate(Embedding, newEmbedding, learningRate);

            // Update semantic properties
            SemanticMass = SemanticMass * (1 - learningRate) + CalculateSemanticMass() * learningRate;
            SemanticCharge = SemanticCharge * (1 - learningRate) + CalculateSemanticCharge() * learningRate;

            // Recalculate stability and energy
            Stability = CalculateStability();
            Energy = CalculateEnergy();
        }

        /// <summary>
        /// Adds a connection to another cognitom
        /// </summary>
        public void AddConnection(Cognitom other, double strength = 1.0)
        {
            if (other == null || other.Id == this.Id)
                return;

            Connections.Add(other.Id);
            RelationshipStrengths[other.Id.ToString()] = strength;
        }

        /// <summary>
        /// Removes a connection to another cognitom
        /// </summary>
        public void RemoveConnection(Guid cognitomId)
        {
            Connections.Remove(cognitomId);
            RelationshipStrengths.Remove(cognitomId.ToString());
        }

        /// <summary>
        /// Gets the strength of connection to another cognitom
        /// </summary>
        public double GetConnectionStrength(Guid cognitomId)
        {
            return RelationshipStrengths.TryGetValue(cognitomId.ToString(), out double strength) ? strength : 0.0;
        }

        #endregion

        #region Utility Methods

        public override string ToString()
        {
            return $"Cognitom('{RawText}') [Mass={SemanticMass:F2}, Charge={SemanticCharge:F2}, Stability={Stability:F2}]";
        }

        public override bool Equals(object obj)
        {
            return obj is Cognitom other && Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        /// <summary>
        /// Creates a deep copy of this cognitom
        /// </summary>
        public Cognitom Clone()
        {
            var clone = new Cognitom(RawText, Language, Embedding.Dimension);
            clone.Id = Id;
            clone.CreatedAt = CreatedAt;
            clone.LastModified = LastModified;
            clone.Protons = Protons;
            clone.Neutrons = Neutrons;
            clone.Nucleus = new Vector(Nucleus);
            clone.Electrons = new Vector(Electrons);
            clone.ElectronShell = ElectronShell;
            clone.SemanticMass = SemanticMass;
            clone.SemanticCharge = SemanticCharge;
            clone.Embedding = new Vector(Embedding);
            clone.Stability = Stability;
            clone.Energy = Energy;
            clone.Category = Category;
            clone.IsDiacriticized = IsDiacriticized;
            clone.HasSpellingError = HasSpellingError;
            clone.QuantumState = QuantumState;
            clone.IsEntangled = IsEntangled;
            clone.EntangledWith = EntangledWith;
            
            foreach (var conn in Connections)
                clone.Connections.Add(conn);
            
            foreach (var rel in RelationshipStrengths)
                clone.RelationshipStrengths[rel.Key] = rel.Value;

            return clone;
        }

        #endregion
    }
}