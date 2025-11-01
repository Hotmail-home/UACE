using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UACE.Core;
using UACE.CognitiveMath;

namespace UACE.AI
{
    /// <summary>
    /// Training Engine - implements autonomous incremental training
    /// Handles continuous learning and system optimization
    /// </summary>
    public class TrainingEngine
    {
        // Training configuration
        public double LearningRate { get; set; } = 0.1;
        public int MaxIterations { get; set; } = 100;
        public double ConvergenceThreshold { get; set; } = 0.001;
        public bool EnableQuantumEffects { get; set; } = true;
        public bool EnableFusion { get; set; } = true;
        public bool EnableFission { get; set; } = true;
        public double MinStabilityForFission { get; set; } = 0.7;
        public double MinBindingEnergyForFusion { get; set; } = -10;

        // Training state
        private int currentIteration;
        private double lastError;
        private bool isTraining;
        private DateTime trainingStartTime;
        private List<TrainingMetrics> trainingHistory;

        // Training statistics
        public int TotalIterations { get; private set; }
        public TimeSpan TotalTrainingTime { get; private set; }
        public int TotalAtomsProcessed { get; private set; }
        public int TotalFusions { get; private set; }
        public int TotalFissions { get; private set; }
        public int TotalConnections { get; private set; }

        public TrainingEngine()
        {
            trainingHistory = new List<TrainingMetrics>();
            Reset();
        }

        #region Main Training Methods

        /// <summary>
        /// Performs a single training iteration
        /// </summary>
        public void TrainIteration(CognitiveGraph graph, CognitivePhysics physics)
        {
            if (graph == null || physics == null)
                throw new ArgumentNullException("Graph and physics cannot be null");

            var iterationStartTime = DateTime.Now;
            
            try
            {
                currentIteration++;
                var atoms = graph.GetAllAtoms().ToList();
                
                if (atoms.Count == 0)
                    return;

                // Phase 1: Atomic Analysis and Force Calculation
                AnalyzeAtomicInteractions(atoms, physics);

                // Phase 2: Cognitive Equilibration
                PerformCognitiveEquilibration(atoms, physics);

                // Phase 3: Quantum Operations
                if (EnableQuantumEffects)
                {
                    PerformQuantumOperations(atoms, physics);
                }

                // Phase 4: Fusion and Fission
                if (EnableFusion)
                {
                    PerformCognitiveFusion(graph, physics);
                }

                if (EnableFission)
                {
                    PerformCognitiveFission(graph, physics);
                }

                // Phase 5: Graph Optimization
                OptimizeGraphStructure(graph, physics);

                // Phase 6: Update Learning Metrics
                UpdateTrainingMetrics(graph, physics, iterationStartTime);

                TotalIterations++;
                TotalAtomsProcessed += atoms.Count;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Training iteration {currentIteration} failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Performs complete training cycle
        /// </summary>
        public async Task<bool> TrainCompleteAsync(CognitiveGraph graph, CognitivePhysics physics, IProgress<TrainingProgress> progress = null)
        {
            if (isTraining)
                throw new InvalidOperationException("Training is already in progress");

            isTraining = true;
            trainingStartTime = DateTime.Now;
            Reset();

            try
            {
                for (int iteration = 0; iteration < MaxIterations; iteration++)
                {
                    currentIteration = iteration + 1;
                    
                    // Perform training iteration
                    TrainIteration(graph, physics);

                    // Report progress
                    progress?.Report(new TrainingProgress
                    {
                        Iteration = currentIteration,
                        MaxIterations = MaxIterations,
                        CurrentError = lastError,
                        ConvergenceRate = CalculateConvergenceRate(),
                        EstimatedTimeRemaining = EstimateTimeRemaining()
                    });

                    // Check convergence
                    if (HasConverged())
                    {
                        await Task.Delay(100); // Small delay for UI updates
                        break;
                    }

                    // Allow async operation
                    await Task.Delay(10);
                }

                TotalTrainingTime = DateTime.Now - trainingStartTime;
                return true;
            }
            finally
            {
                isTraining = false;
            }
        }

        /// <summary>
        /// Trains on specific content
        /// </summary>
        public TrainingResult TrainOnContent(CognitiveGraph graph, CognitivePhysics physics, List<Cognitom> newAtoms)
        {
            if (newAtoms == null || newAtoms.Count == 0)
                return new TrainingResult { Success = false, Message = "No atoms to train on" };

            var result = new TrainingResult
            {
                StartTime = DateTime.Now,
                InitialAtomCount = graph.AtomCount,
                InitialEdgeCount = graph.EdgeCount
            };

            try
            {
                // Add new atoms to graph
                foreach (var atom in newAtoms)
                {
                    graph.AddAtom(atom);
                }

                // Perform focused training on new atoms
                var allAtoms = graph.GetAllAtoms().ToList();
                
                // Phase 1: Integrate new atoms
                IntegrateNewAtoms(newAtoms, allAtoms, physics);

                // Phase 2: Update connections
                UpdateConnections(newAtoms, allAtoms, graph);

                // Phase 3: Optimize local structure
                OptimizeLocalStructure(newAtoms, graph, physics);

                // Calculate results
                result.EndTime = DateTime.Now;
                result.FinalAtomCount = graph.AtomCount;
                result.FinalEdgeCount = graph.EdgeCount;
                result.ProcessedAtoms = newAtoms.Count;
                result.NewConnections = result.FinalEdgeCount - result.InitialEdgeCount;
                result.Success = true;
                result.Message = $"Successfully trained on {newAtoms.Count} atoms";

                TotalAtomsProcessed += newAtoms.Count;
                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Training failed: {ex.Message}";
                result.EndTime = DateTime.Now;
                return result;
            }
        }

        #endregion

        #region Training Phases

        /// <summary>
        /// Analyzes atomic interactions and calculates forces
        /// </summary>
        private void AnalyzeAtomicInteractions(List<Cognitom> atoms, CognitivePhysics physics)
        {
            for (int i = 0; i < atoms.Count; i++)
            {
                for (int j = i + 1; j < atoms.Count; j++)
                {
                    var atom1 = atoms[i];
                    var atom2 = atoms[j];

                    // Calculate semantic forces
                    var attraction = physics.CalculateSemanticAttraction(atom1, atom2);
                    var repulsion = physics.CalculateSemanticRepulsion(atom1, atom2);
                    var bindingEnergy = physics.CalculateNuclearBindingEnergy(atom1, atom2);

                    // Update atom properties based on forces
                    UpdateAtomFromForces(atom1, attraction, repulsion, bindingEnergy);
                    UpdateAtomFromForces(atom2, attraction, repulsion, bindingEnergy);
                }
            }
        }

        /// <summary>
        /// Performs cognitive equilibration
        /// </summary>
        private void PerformCognitiveEquilibration(List<Cognitom> atoms, CognitivePhysics physics)
        {
            // Update positions based on forces
            physics.UpdateAtomPositions(atoms, LearningRate);

            // Apply quantum uncertainty
            foreach (var atom in atoms)
            {
                physics.ApplyQuantumUncertainty(atom);
            }

            // Recalculate system properties
            physics.CalculateSystemEntropy(atoms);
            physics.CalculateSystemTemperature(atoms);
        }

        /// <summary>
        /// Performs quantum operations
        /// </summary>
        private void PerformQuantumOperations(List<Cognitom> atoms, CognitivePhysics physics)
        {
            var random = new Random();

            for (int i = 0; i < atoms.Count; i++)
            {
                for (int j = i + 1; j < atoms.Count; j++)
                {
                    var atom1 = atoms[i];
                    var atom2 = atoms[j];

                    // Check for quantum tunneling
                    if (physics.AttemptQuantumTunneling(atom1, atom2))
                    {
                        // Create quantum entanglement
                        physics.CreateEntanglement(atom1, atom2);
                    }

                    // Random quantum state collapse
                    if (random.NextDouble() < 0.01) // 1% chance
                    {
                        if (atom1.IsEntangled)
                        {
                            physics.BreakEntanglement(atom1);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Performs cognitive fusion
        /// </summary>
        private void PerformCognitiveFusion(CognitiveGraph graph, CognitivePhysics physics)
        {
            var atoms = graph.GetAllAtoms().ToList();
            var fusionCandidates = new List<(Cognitom, Cognitom)>();

            // Find fusion candidates
            for (int i = 0; i < atoms.Count; i++)
            {
                for (int j = i + 1; j < atoms.Count; j++)
                {
                    var atom1 = atoms[i];
                    var atom2 = atoms[j];

                    // Check if fusion is favorable
                    double bindingEnergy = physics.CalculateNuclearBindingEnergy(atom1, atom2);
                    if (bindingEnergy < MinBindingEnergyForFusion)
                    {
                        double similarity = atom1.Embedding.CosineSimilarity(atom2.Embedding);
                        if (similarity > 0.7) // High similarity threshold
                        {
                            fusionCandidates.Add((atom1, atom2));
                        }
                    }
                }
            }

            // Perform fusions
            foreach (var (atom1, atom2) in fusionCandidates)
            {
                try
                {
                    var fusedAtom = physics.PerformFusion(atom1, atom2);
                    
                    // Remove original atoms
                    graph.RemoveAtom(atom1.Id);
                    graph.RemoveAtom(atom2.Id);
                    
                    // Add fused atom
                    graph.AddAtom(fusedAtom);
                    
                    TotalFusions++;
                }
                catch
                {
                    // Fusion failed, continue with others
                }
            }
        }

        /// <summary>
        /// Performs cognitive fission
        /// </summary>
        private void PerformCognitiveFission(CognitiveGraph graph, CognitivePhysics physics)
        {
            var atoms = graph.GetAllAtoms().ToList();
            var fissionCandidates = atoms.Where(a => a.Stability < MinStabilityForFission).ToList();

            foreach (var atom in fissionCandidates)
            {
                try
                {
                    var fissionProducts = physics.PerformFission(atom);
                    
                    // Remove original atom
                    graph.RemoveAtom(atom.Id);
                    
                    // Add fission products
                    foreach (var product in fissionProducts)
                    {
                        graph.AddAtom(product);
                    }
                    
                    TotalFissions++;
                }
                catch
                {
                    // Fission failed, continue with others
                }
            }
        }

        /// <summary>
        /// Optimizes graph structure
        /// </summary>
        private void OptimizeGraphStructure(CognitiveGraph graph, CognitivePhysics physics)
        {
            // Prune weak connections
            int prunedEdges = graph.PruneWeakEdges(0.1);
            TotalConnections -= prunedEdges;

            // Strengthen similar connections
            int strengthenedEdges = graph.StrengthenSimilarConnections(0.6, 0.05);
            TotalConnections += strengthenedEdges;

            // Update special nodes
            graph.UpdateCognitiveBlackHoles();
            graph.UpdateHubNodes();
            graph.UpdateBridgeNodes();

            // Reorganize graph if needed
            if (currentIteration % 10 == 0) // Every 10 iterations
            {
                graph.ReorganizeGraph();
            }
        }

        #endregion

        #region Content-Specific Training

        /// <summary>
        /// Integrates new atoms into existing system
        /// </summary>
        private void IntegrateNewAtoms(List<Cognitom> newAtoms, List<Cognitom> allAtoms, CognitivePhysics physics)
        {
            foreach (var newAtom in newAtoms)
            {
                // Find similar existing atoms
                var similarAtoms = allAtoms
                    .Where(a => a.Id != newAtom.Id)
                    .Select(a => new { Atom = a, Similarity = newAtom.Embedding.CosineSimilarity(a.Embedding) })
                    .Where(x => x.Similarity > 0.5)
                    .OrderByDescending(x => x.Similarity)
                    .Take(5)
                    .Select(x => x.Atom)
                    .ToList();

                // Update new atom properties based on similar atoms
                if (similarAtoms.Count > 0)
                {
                    double avgStability = similarAtoms.Average(a => a.Stability);
                    double avgMass = similarAtoms.Average(a => a.SemanticMass);
                    
                    newAtom.Stability = (newAtom.Stability + avgStability) / 2.0;
                    newAtom.SemanticMass = (newAtom.SemanticMass + avgMass) / 2.0;
                }
            }
        }

        /// <summary>
        /// Updates connections for new atoms
        /// </summary>
        private void UpdateConnections(List<Cognitom> newAtoms, List<Cognitom> allAtoms, CognitiveGraph graph)
        {
            foreach (var newAtom in newAtoms)
            {
                foreach (var existingAtom in allAtoms)
                {
                    if (newAtom.Id == existingAtom.Id)
                        continue;

                    double similarity = newAtom.Embedding.CosineSimilarity(existingAtom.Embedding);
                    
                    if (similarity > 0.3) // Connection threshold
                    {
                        graph.AddEdge(newAtom.Id, existingAtom.Id, similarity);
                        TotalConnections++;
                    }
                }
            }
        }

        /// <summary>
        /// Optimizes local structure around new atoms
        /// </summary>
        private void OptimizeLocalStructure(List<Cognitom> newAtoms, CognitiveGraph graph, CognitivePhysics physics)
        {
            foreach (var newAtom in newAtoms)
            {
                var neighbors = graph.GetNeighbors(newAtom.Id);
                
                if (neighbors.Count > 0)
                {
                    // Perform local equilibration
                    var localAtoms = neighbors.Concat(new[] { newAtom }).ToList();
                    physics.PerformSystemEquilibration(localAtoms, 5);
                }
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Updates atom properties from forces
        /// </summary>
        private void UpdateAtomFromForces(Cognitom atom, CognitiveForce attraction, CognitiveForce repulsion, double bindingEnergy)
        {
            // Update semantic mass based on forces
            double netForce = attraction.Magnitude - repulsion.Magnitude;
            atom.SemanticMass += netForce * LearningRate * 0.01;
            atom.SemanticMass = Math.Max(0.1, atom.SemanticMass); // Ensure positive mass

            // Update stability based on binding energy
            atom.Stability += bindingEnergy * LearningRate * 0.001;
            atom.Stability = Math.Max(0.1, Math.Min(1.0, atom.Stability)); // Clamp to [0.1, 1.0]

            // Update energy
            atom.Energy = atom.SemanticMass * (2.0 - atom.Stability) * atom.QuantumState;
        }

        /// <summary>
        /// Updates training metrics
        /// </summary>
        private void UpdateTrainingMetrics(CognitiveGraph graph, CognitivePhysics physics, DateTime iterationStartTime)
        {
            var metrics = new TrainingMetrics
            {
                Iteration = currentIteration,
                Timestamp = DateTime.Now,
                Duration = DateTime.Now - iterationStartTime,
                AtomCount = graph.AtomCount,
                EdgeCount = graph.EdgeCount,
                SystemEnergy = physics.TotalSystemEnergy,
                SystemEntropy = physics.SystemEntropy,
                SystemTemperature = physics.SystemTemperature,
                AverageStability = graph.GetAllAtoms().Average(a => a.Stability),
                AverageMass = graph.GetAllAtoms().Average(a => a.SemanticMass),
                ConvergenceRate = CalculateConvergenceRate()
            };

            trainingHistory.Add(metrics);
            lastError = metrics.SystemEntropy; // Use entropy as error metric

            // Keep only recent history
            if (trainingHistory.Count > 1000)
            {
                trainingHistory.RemoveAt(0);
            }
        }

        /// <summary>
        /// Calculates convergence rate
        /// </summary>
        private double CalculateConvergenceRate()
        {
            if (trainingHistory.Count < 2)
                return 0;

            var recent = trainingHistory.Skip(Math.Max(0, trainingHistory.Count - 10)).ToList();
            if (recent.Count < 2)
                return 0;

            double startError = recent.First().SystemEntropy;
            double endError = recent.Last().SystemEntropy;
            
            return Math.Abs(startError - endError) / recent.Count;
        }

        /// <summary>
        /// Estimates remaining training time
        /// </summary>
        private TimeSpan EstimateTimeRemaining()
        {
            if (currentIteration == 0 || trainingHistory.Count == 0)
                return TimeSpan.MaxValue;

            var avgIterationTime = trainingHistory.Average(m => m.Duration.TotalMilliseconds);
            var remainingIterations = MaxIterations - currentIteration;
            
            return TimeSpan.FromMilliseconds(avgIterationTime * remainingIterations);
        }

        /// <summary>
        /// Checks if training has converged
        /// </summary>
        private bool HasConverged()
        {
            if (trainingHistory.Count < 10)
                return false;

            var recentErrors = trainingHistory.Skip(Math.Max(0, trainingHistory.Count - 10)).Select(m => m.SystemEntropy).ToList();
            double errorVariance = CalculateVariance(recentErrors);
            
            return errorVariance < ConvergenceThreshold;
        }

        /// <summary>
        /// Calculates variance of values
        /// </summary>
        private double CalculateVariance(List<double> values)
        {
            if (values.Count == 0)
                return 0;

            double mean = values.Average();
            double sumOfSquares = values.Sum(v => Math.Pow(v - mean, 2));
            
            return sumOfSquares / values.Count;
        }

        /// <summary>
        /// Resets training state
        /// </summary>
        public void Reset()
        {
            currentIteration = 0;
            lastError = double.MaxValue;
            isTraining = false;
            trainingHistory.Clear();
            TotalIterations = 0;
            TotalTrainingTime = TimeSpan.Zero;
            TotalAtomsProcessed = 0;
            TotalFusions = 0;
            TotalFissions = 0;
            TotalConnections = 0;
        }

        #endregion

        #region Statistics and Reporting

        /// <summary>
        /// Gets training statistics
        /// </summary>
        public TrainingStatistics GetStatistics()
        {
            return new TrainingStatistics
            {
                TotalIterations = TotalIterations,
                TotalTrainingTime = TotalTrainingTime,
                TotalAtomsProcessed = TotalAtomsProcessed,
                TotalFusions = TotalFusions,
                TotalFissions = TotalFissions,
                TotalConnections = TotalConnections,
                AverageIterationTime = trainingHistory.Count > 0 ? 
                    TimeSpan.FromMilliseconds(trainingHistory.Average(m => m.Duration.TotalMilliseconds)) : 
                    TimeSpan.Zero,
                CurrentIteration = currentIteration,
                IsTraining = isTraining,
                ConvergenceRate = CalculateConvergenceRate(),
                LastTrainingSession = trainingStartTime,
                TrainingHistory = trainingHistory.ToList()
            };
        }

        /// <summary>
        /// Gets recent training metrics
        /// </summary>
        public List<TrainingMetrics> GetRecentMetrics(int count = 50)
        {
            return trainingHistory.Skip(Math.Max(0, trainingHistory.Count - count)).ToList();
        }

        /// <summary>
        /// Exports training history
        /// </summary>
        public string ExportTrainingHistory()
        {
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Iteration,Timestamp,Duration(ms),AtomCount,EdgeCount,SystemEnergy,SystemEntropy,SystemTemperature,AverageStability,AverageMass,ConvergenceRate");

            foreach (var metrics in trainingHistory)
            {
                csv.AppendLine($"{metrics.Iteration},{metrics.Timestamp:yyyy-MM-dd HH:mm:ss},{metrics.Duration.TotalMilliseconds},{metrics.AtomCount},{metrics.EdgeCount},{metrics.SystemEnergy},{metrics.SystemEntropy},{metrics.SystemTemperature},{metrics.AverageStability},{metrics.AverageMass},{metrics.ConvergenceRate}");
            }

            return csv.ToString();
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Training progress information
    /// </summary>
    public class TrainingProgress
    {
        public int Iteration { get; set; }
        public int MaxIterations { get; set; }
        public double CurrentError { get; set; }
        public double ConvergenceRate { get; set; }
        public TimeSpan EstimatedTimeRemaining { get; set; }
        public double ProgressPercentage => MaxIterations > 0 ? (double)Iteration / MaxIterations * 100 : 0;
    }

    /// <summary>
    /// Training result information
    /// </summary>
    public class TrainingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int InitialAtomCount { get; set; }
        public int FinalAtomCount { get; set; }
        public int InitialEdgeCount { get; set; }
        public int FinalEdgeCount { get; set; }
        public int ProcessedAtoms { get; set; }
        public int NewConnections { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
    }

    /// <summary>
    /// Training metrics for a single iteration
    /// </summary>
    public class TrainingMetrics
    {
        public int Iteration { get; set; }
        public DateTime Timestamp { get; set; }
        public TimeSpan Duration { get; set; }
        public int AtomCount { get; set; }
        public int EdgeCount { get; set; }
        public double SystemEnergy { get; set; }
        public double SystemEntropy { get; set; }
        public double SystemTemperature { get; set; }
        public double AverageStability { get; set; }
        public double AverageMass { get; set; }
        public double ConvergenceRate { get; set; }
    }

    /// <summary>
    /// Training statistics summary
    /// </summary>
    public class TrainingStatistics
    {
        public int TotalIterations { get; set; }
        public TimeSpan TotalTrainingTime { get; set; }
        public int TotalAtomsProcessed { get; set; }
        public int TotalFusions { get; set; }
        public int TotalFissions { get; set; }
        public int TotalConnections { get; set; }
        public TimeSpan AverageIterationTime { get; set; }
        public int CurrentIteration { get; set; }
        public bool IsTraining { get; set; }
        public double ConvergenceRate { get; set; }
        public DateTime LastTrainingSession { get; set; }
        public List<TrainingMetrics> TrainingHistory { get; set; }

        public override string ToString()
        {
            return $"Training Statistics:\n" +
                   $"  Total Iterations: {TotalIterations}\n" +
                   $"  Total Training Time: {TotalTrainingTime}\n" +
                   $"  Total Atoms Processed: {TotalAtomsProcessed:N0}\n" +
                   $"  Total Fusions: {TotalFusions}\n" +
                   $"  Total Fissions: {TotalFissions}\n" +
                   $"  Total Connections: {TotalConnections}\n" +
                   $"  Average Iteration Time: {AverageIterationTime.TotalMilliseconds:F2} ms\n" +
                   $"  Current Iteration: {CurrentIteration}\n" +
                   $"  Is Training: {IsTraining}\n" +
                   $"  Convergence Rate: {ConvergenceRate:F6}\n" +
                   $"  Last Training Session: {LastTrainingSession:yyyy-MM-dd HH:mm:ss}";
        }
    }

    #endregion
}