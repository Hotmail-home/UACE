using System;
using System.Collections.Generic;
using System.Linq;
using UACE.CognitiveMath;

namespace UACE.Core
{
    /// <summary>
    /// Cognitive Physics Engine - implements all cognitive physics equations
    /// Simulates physical forces and interactions between cognitive atoms
    /// </summary>
    public class CognitivePhysics
    {
        // Physical constants (adjustable for system tuning)
        public double GravitationalConstant { get; set; } = 1.0;      // G for semantic attraction
        public double CoulombConstant { get; set; } = 1.0;           // k for semantic repulsion
        public double NuclearBindingConstant { get; set; } = 100.0;  // A for grammatical cohesion
        public double CognitiveSpeedOfLight { get; set; } = 299792458.0; // c for mass-energy conversion
        public double NuclearForceExponent { get; set; } = 6;        // n for short-range nuclear force
        public double QuantumUncertainty { get; set; } = 0.1;        // Heisenberg uncertainty
        public double EntropyConstant { get; set; } = 0.5;           // System entropy factor

        // System state
        public double TotalSystemEnergy { get; private set; }
        public double SystemEntropy { get; private set; }
        public double SystemTemperature { get; private set; }
        public int TotalInteractions { get; private set; }

        public CognitivePhysics()
        {
            ResetSystemState();
        }

        #region Fundamental Forces

        /// <summary>
        /// Calculates semantic attraction force between two cognitive atoms
        /// Based on Newton's law: F = G * (m1 * m2) / d^2
        /// </summary>
        public CognitiveForce CalculateSemanticAttraction(Cognitom atom1, Cognitom atom2)
        {
            if (atom1 == null || atom2 == null)
                return new CognitiveForce(0, new Vector(128));

            double mass1 = atom1.SemanticMass;
            double mass2 = atom2.SemanticMass;
            double distance = atom1.Embedding.ConceptualDistance(atom2.Embedding);

            // Apply Newton's law of universal gravitation
            double forceMagnitude = LinearAlgebra.CalculateSemanticAttraction(
                mass1, mass2, distance, GravitationalConstant);

            // Calculate force direction (from atom1 to atom2)
            Vector direction = (atom2.Embedding - atom1.Embedding).Normalize();

            return new CognitiveForce(forceMagnitude, direction);
        }

        /// <summary>
        /// Calculates semantic repulsion force between two cognitive atoms
        /// Based on Coulomb's law: F = k * (q1 * q2) / d^2
        /// </summary>
        public CognitiveForce CalculateSemanticRepulsion(Cognitom atom1, Cognitom atom2)
        {
            if (atom1 == null || atom2 == null)
                return new CognitiveForce(0, new Vector(128));

            double charge1 = atom1.SemanticCharge;
            double charge2 = atom2.SemanticCharge;
            double distance = atom1.Embedding.ConceptualDistance(atom2.Embedding);

            // Apply Coulomb's law
            double forceMagnitude = LinearAlgebra.CalculateSemanticRepulsion(
                charge1, charge2, distance, CoulombConstant);

            // Repulsion force points away from the other atom
            Vector direction = (atom1.Embedding - atom2.Embedding).Normalize();

            return new CognitiveForce(forceMagnitude, direction);
        }

        /// <summary>
        /// Calculates nuclear binding energy for grammatical cohesion
        /// Based on nuclear force: E = -A / r^n
        /// </summary>
        public double CalculateNuclearBindingEnergy(Cognitom atom1, Cognitom atom2)
        {
            if (atom1 == null || atom2 == null)
                return 0;

            double distance = atom1.Embedding.ConceptualDistance(atom2.Embedding);
            
            // Apply nuclear binding energy equation
            return LinearAlgebra.CalculateBindingEnergy(
                NuclearBindingConstant, distance, (int)NuclearForceExponent);
        }

        /// <summary>
        /// Calculates cognitive mass-energy equivalence for fusion and fission
        /// Based on Einstein's equation: E = Δm * c^2
        /// </summary>
        public double CalculateCognitiveEnergy(double massChange)
        {
            return LinearAlgebra.CalculateCognitiveEnergy(massChange, CognitiveSpeedOfLight);
        }

        #endregion

        #region Advanced Interactions

        /// <summary>
        /// Performs cognitive fusion between two atoms
        /// Creates a new atom with combined properties
        /// </summary>
        public Cognitom PerformFusion(Cognitom atom1, Cognitom atom2)
        {
            if (atom1 == null || atom2 == null)
                throw new ArgumentNullException("Both atoms must be provided for fusion");

            // Check if fusion is energetically favorable
            double bindingEnergy = CalculateNuclearBindingEnergy(atom1, atom2);
            if (bindingEnergy > -10) // Threshold for favorable fusion
                throw new InvalidOperationException("Fusion not energetically favorable");

            // Perform fusion
            Cognitom fusedAtom = atom1.Fuse(atom2);

            // Calculate energy released
            double massBefore = atom1.SemanticMass + atom2.SemanticMass;
            double massAfter = fusedAtom.SemanticMass;
            double massChange = massBefore - massAfter;
            double energyReleased = CalculateCognitiveEnergy(massChange);

            // Update system state
            TotalSystemEnergy += energyReleased;
            TotalInteractions++;

            return fusedAtom;
        }

        /// <summary>
        /// Performs cognitive fission (splits an atom into components)
        /// </summary>
        public List<Cognitom> PerformFission(Cognitom atom)
        {
            if (atom == null)
                throw new ArgumentNullException("Atom must be provided for fission");

            // Check if fission is energetically favorable
            if (atom.Stability > 0.7) // High stability atoms resist fission
                throw new InvalidOperationException("Atom too stable for fission");

            // Perform fission
            var fissionProducts = atom.Fission();

            // Calculate energy required/released
            double totalProductMass = fissionProducts.Sum(a => a.SemanticMass);
            double massChange = atom.SemanticMass - totalProductMass;
            double energyChange = CalculateCognitiveEnergy(massChange);

            // Update system state
            TotalSystemEnergy += energyChange;
            TotalInteractions++;

            return fissionProducts;
        }

        /// <summary>
        /// Simulates quantum entanglement between two atoms
        /// </summary>
        public void CreateEntanglement(Cognitom atom1, Cognitom atom2)
        {
            if (atom1 == null || atom2 == null)
                return;

            // Create quantum correlation
            atom1.IsEntangled = true;
            atom1.EntangledWith = atom2.Id;
            atom2.IsEntangled = true;
            atom2.EntangledWith = atom1.Id;

            // Synchronize quantum states
            double averageState = (atom1.QuantumState + atom2.QuantumState) / 2.0;
            atom1.QuantumState = averageState;
            atom2.QuantumState = averageState;
        }

        /// <summary>
        /// Breaks quantum entanglement between two atoms
        /// </summary>
        public void BreakEntanglement(Cognitom atom)
        {
            if (atom == null || !atom.IsEntangled)
                return;

            atom.IsEntangled = false;
            atom.QuantumState = new Random().NextDouble(); // Collapse to random state
            atom.EntangledWith = Guid.Empty;
        }

        #endregion

        #region System Dynamics

        /// <summary>
        /// Calculates the total force on an atom from all other atoms
        /// </summary>
        public CognitiveForce CalculateNetForce(Cognitom targetAtom, IEnumerable<Cognitom> allAtoms)
        {
            var netForce = new CognitiveForce(0, new Vector(targetAtom.Embedding.Dimension));

            foreach (var otherAtom in allAtoms)
            {
                if (otherAtom.Id == targetAtom.Id)
                    continue;

                // Calculate attraction force
                var attraction = CalculateSemanticAttraction(targetAtom, otherAtom);
                
                // Calculate repulsion force
                var repulsion = CalculateSemanticRepulsion(targetAtom, otherAtom);
                
                // Calculate nuclear binding (if close enough)
                double distance = targetAtom.Embedding.ConceptualDistance(otherAtom.Embedding);
                double bindingForce = 0;
                if (distance < 2.0) // Nuclear force range
                {
                    bindingForce = -CalculateNuclearBindingEnergy(targetAtom, otherAtom) / distance;
                }

                // Sum all forces
                double totalMagnitude = attraction.Magnitude - repulsion.Magnitude + bindingForce;
                Vector totalDirection = attraction.Direction; // Simplified - should be vector sum

                netForce = new CognitiveForce(
                    netForce.Magnitude + totalMagnitude,
                    netForce.Direction + totalDirection
                );
            }

            return netForce;
        }

        /// <summary>
        /// Updates atom positions based on forces (Newton's second law)
        /// </summary>
        public void UpdateAtomPositions(IEnumerable<Cognitom> atoms, double timeStep = 0.01)
        {
            var atomList = atoms.ToList();
            var newPositions = new List<Vector>();

            foreach (var atom in atomList)
            {
                // Calculate net force
                var netForce = CalculateNetForce(atom, atomList);
                
                // Calculate acceleration (F = ma, so a = F/m)
                Vector acceleration = netForce.Direction * (netForce.Magnitude / atom.SemanticMass);
                
                // Update velocity and position
                Vector newEmbedding = atom.Embedding + acceleration * timeStep;
                newPositions.Add(newEmbedding.Normalize());
            }

            // Apply new positions
            for (int i = 0; i < atomList.Count; i++)
            {
                atomList[i].Embedding = newPositions[i];
            }
        }

        /// <summary>
        /// Calculates system entropy based on atom distribution
        /// </summary>
        public double CalculateSystemEntropy(IEnumerable<Cognitom> atoms)
        {
            var atomList = atoms.ToList();
            if (atomList.Count == 0)
                return 0;

            // Calculate entropy based on embedding distribution
            var centerOfMass = CalculateCenterOfMass(atomList);
            double totalVariance = 0;

            foreach (var atom in atomList)
            {
                double distance = atom.Embedding.Distance(centerOfMass);
                totalVariance += distance * distance;
            }

            // Entropy is proportional to variance
            SystemEntropy = EntropyConstant * Math.Log(1 + totalVariance / atomList.Count);
            return SystemEntropy;
        }

        /// <summary>
        /// Calculates system temperature based on average kinetic energy
        /// </summary>
        public double CalculateSystemTemperature(IEnumerable<Cognitom> atoms)
        {
            var atomList = atoms.ToList();
            if (atomList.Count == 0)
                return 0;

            double totalKineticEnergy = 0;
            foreach (var atom in atomList)
            {
                totalKineticEnergy += 0.5 * atom.SemanticMass * atom.Energy * atom.Energy;
            }

            // Temperature proportional to average kinetic energy
            SystemTemperature = totalKineticEnergy / atomList.Count;
            return SystemTemperature;
        }

        /// <summary>
        /// Calculates the center of mass of the cognitive system
        /// </summary>
        public Vector CalculateCenterOfMass(IEnumerable<Cognitom> atoms)
        {
            var atomList = atoms.ToList();
            if (atomList.Count == 0)
                return new Vector(128); // Default dimension

            double totalMass = atomList.Sum(a => a.SemanticMass);
            if (totalMass == 0)
                return new Vector(128);

            var centerOfMass = new Vector(atomList[0].Embedding.Dimension);
            foreach (var atom in atomList)
            {
                centerOfMass = centerOfMass + (atom.Embedding * (atom.SemanticMass / totalMass));
            }

            return centerOfMass;
        }

        /// <summary>
        /// Identifies cognitive black holes (high-density knowledge centers)
        /// </summary>
        public List<Cognitom> IdentifyCognitiveBlackHoles(IEnumerable<Cognitom> atoms, double densityThreshold = 5.0)
        {
            var blackHoles = new List<Cognitom>();
            var atomList = atoms.ToList();

            foreach (var atom in atomList)
            {
                // Calculate local density
                int nearbyAtoms = 0;
                double totalDistance = 0;

                foreach (var other in atomList)
                {
                    if (other.Id == atom.Id) continue;
                    
                    double distance = atom.Embedding.ConceptualDistance(other.Embedding);
                    if (distance < 2.0) // Within influence range
                    {
                        nearbyAtoms++;
                        totalDistance += distance;
                    }
                }

                // Calculate density
                double averageDistance = nearbyAtoms > 0 ? totalDistance / nearbyAtoms : double.MaxValue;
                double density = nearbyAtoms / Math.Max(0.1, averageDistance);

                if (density > densityThreshold)
                {
                    blackHoles.Add(atom);
                }
            }

            return blackHoles;
        }

        #endregion

        #region Quantum Mechanics

        /// <summary>
        /// Applies quantum uncertainty to atom properties
        /// </summary>
        public void ApplyQuantumUncertainty(Cognitom atom)
        {
            if (atom == null)
                return;

            var random = new Random();
            
            // Add uncertainty to quantum state
            atom.QuantumState += (random.NextDouble() - 0.5) * QuantumUncertainty;
            atom.QuantumState = Math.Max(0, Math.Min(1, atom.QuantumState));

            // Add small perturbation to embedding
            var perturbation = new Vector(atom.Embedding.Dimension);
            for (int i = 0; i < atom.Embedding.Dimension; i++)
            {
                perturbation[i] = (random.NextDouble() - 0.5) * QuantumUncertainty * 0.1;
            }
            
            atom.Embedding = (atom.Embedding + perturbation).Normalize();
        }

        /// <summary>
        /// Simulates quantum tunneling between atoms
        /// </summary>
        public bool AttemptQuantumTunneling(Cognitom atom1, Cognitom atom2, double barrierHeight = 1.0)
        {
            if (atom1 == null || atom2 == null)
                return false;

            // Calculate tunneling probability based on quantum states
            double combinedQuantumState = (atom1.QuantumState + atom2.QuantumState) / 2.0;
            double tunnelingProbability = Math.Exp(-barrierHeight / combinedQuantumState);

            var random = new Random();
            return random.NextDouble() < tunnelingProbability;
        }

        #endregion

        #region System Management

        /// <summary>
        /// Resets the system state to initial conditions
        /// </summary>
        public void ResetSystemState()
        {
            TotalSystemEnergy = 0;
            SystemEntropy = 0;
            SystemTemperature = 0;
            TotalInteractions = 0;
        }

        /// <summary>
        /// Performs system equilibration to stabilize the cognitive universe
        /// </summary>
        public void PerformSystemEquilibration(IEnumerable<Cognitom> atoms, int iterations = 10)
        {
            var atomList = atoms.ToList();

            for (int iteration = 0; iteration < iterations; iteration++)
            {
                // Update positions based on forces
                UpdateAtomPositions(atomList, 0.01);

                // Apply quantum uncertainty
                foreach (var atom in atomList)
                {
                    ApplyQuantumUncertainty(atom);
                }

                // Update system properties
                CalculateSystemEntropy(atomList);
                CalculateSystemTemperature(atomList);
            }
        }

        /// <summary>
        /// Gets system statistics for monitoring
        /// </summary>
        public SystemStatistics GetSystemStatistics(IEnumerable<Cognitom> atoms)
        {
            var atomList = atoms.ToList();
            
            return new SystemStatistics
            {
                TotalAtoms = atomList.Count,
                TotalEnergy = TotalSystemEnergy,
                SystemEntropy = SystemEntropy,
                SystemTemperature = SystemTemperature,
                TotalInteractions = TotalInteractions,
                AverageStability = atomList.Count > 0 ? atomList.Average(a => a.Stability) : 0,
                AverageMass = atomList.Count > 0 ? atomList.Average(a => a.SemanticMass) : 0,
                EntangledPairs = atomList.Count(a => a.IsEntangled) / 2,
                BlackHoles = IdentifyCognitiveBlackHoles(atomList).Count
            };
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Represents a cognitive force with magnitude and direction
    /// </summary>
    public class CognitiveForce
    {
        public double Magnitude { get; set; }
        public Vector Direction { get; set; }

        public CognitiveForce(double magnitude, Vector direction)
        {
            Magnitude = magnitude;
            Direction = direction ?? new Vector(128);
        }

        public static CognitiveForce operator +(CognitiveForce a, CognitiveForce b)
        {
            return new CognitiveForce(
                a.Magnitude + b.Magnitude,
                a.Direction + b.Direction
            );
        }

        public override string ToString()
        {
            return $"Force: {Magnitude:F3} in direction {Direction}";
        }
    }

    /// <summary>
    /// System statistics for monitoring the cognitive universe
    /// </summary>
    public class SystemStatistics
    {
        public int TotalAtoms { get; set; }
        public double TotalEnergy { get; set; }
        public double SystemEntropy { get; set; }
        public double SystemTemperature { get; set; }
        public int TotalInteractions { get; set; }
        public double AverageStability { get; set; }
        public double AverageMass { get; set; }
        public int EntangledPairs { get; set; }
        public int BlackHoles { get; set; }

        public override string ToString()
        {
            return $"Cognitive Universe Statistics:\n" +
                   $"  Total Atoms: {TotalAtoms}\n" +
                   $"  Total Energy: {TotalEnergy:F2}\n" +
                   $"  System Entropy: {SystemEntropy:F4}\n" +
                   $"  System Temperature: {SystemTemperature:F4}\n" +
                   $"  Total Interactions: {TotalInteractions}\n" +
                   $"  Average Stability: {AverageStability:F3}\n" +
                   $"  Average Mass: {AverageMass:F3}\n" +
                   $"  Entangled Pairs: {EntangledPairs}\n" +
                   $"  Cognitive Black Holes: {BlackHoles}";
        }
    }

    #endregion
}