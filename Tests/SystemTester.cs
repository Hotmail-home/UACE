using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UACE.Core;
using UACE.CognitiveMath;
using UACE.AI;

namespace UACE.Tests
{
    /// <summary>
    /// System Testing and Validation - performs comprehensive testing
    /// Validates all UACE components according to specifications
    /// </summary>
    public class SystemTester
    {
        private CognitiveGraph graph;
        private CognitivePhysics physics;
        private Core.Atomicizer atomicizer;
        private TrainingEngine trainingEngine;
        private AI.ResponseGenerator responseGenerator;
        private List<TestResult> testResults;

        public SystemTester()
        {
            testResults = new List<TestResult>();
        }

        /// <summary>
        /// Runs all system tests
        /// </summary>
        public TestSuite RunAllTests()
        {
            InitializeComponents();
            
            var testSuite = new TestSuite
            {
                StartTime = DateTime.Now,
                TestResults = new List<TestResult>()
            };

            try
            {
                // Test 1: Basic Atomic Structure
                testSuite.TestResults.Add(TestAtomicStructure());

                // Test 2: Cognitive Physics Equations
                testSuite.TestResults.Add(TestCognitivePhysics());

                // Test 3: Graph Operations
                testSuite.TestResults.Add(TestGraphOperations());

                // Test 4: Atomicizer Functionality
                testSuite.TestResults.Add(TestAtomicizer());

                // Test 5: Training Engine
                testSuite.TestResults.Add(TestTrainingEngine());

                // Test 6: Response Generation
                testSuite.TestResults.Add(TestResponseGeneration());

                // Test 7: Integration Test with Sample Data
                testSuite.TestResults.Add(TestSampleDataIntegration());

                // Test 8: Performance Test
                testSuite.TestResults.Add(TestPerformance());

                // Test 9: Memory Management
                testSuite.TestResults.Add(TestMemoryManagement());

                // Test 10: System Stability
                testSuite.TestResults.Add(TestSystemStability());
            }
            catch (Exception ex)
            {
                testSuite.TestResults.Add(new TestResult
                {
                    TestName = "System Test Suite",
                    Success = false,
                    Message = $"Test suite failed: {ex.Message}",
                    Duration = DateTime.Now - testSuite.StartTime
                });
            }
            finally
            {
                testSuite.EndTime = DateTime.Now;
                testSuite.TotalDuration = testSuite.EndTime - testSuite.StartTime;
                testSuite.PassedTests = testSuite.TestResults.Count(t => t.Success);
                testSuite.FailedTests = testSuite.TestResults.Count(t => !t.Success);
                testSuite.TotalTests = testSuite.TestResults.Count;
            }

            return testSuite;
        }

        /// <summary>
        /// Initializes test components
        /// </summary>
        private void InitializeComponents()
        {
            graph = new CognitiveGraph();
            physics = new CognitivePhysics();
            atomicizer = new Core.Atomicizer();
            trainingEngine = new TrainingEngine();
            responseGenerator = new AI.ResponseGenerator();
        }

        /// <summary>
        /// Tests atomic structure
        /// </summary>
        private TestResult TestAtomicStructure()
        {
            var result = new TestResult { TestName = "Atomic Structure Test", StartTime = DateTime.Now };
            
            try
            {
                // Test cognitom creation
                var atom = new Cognitom("ماء", "ar");
                
                // Validate atomic properties
                if (atom.Protons <= 0)
                    throw new Exception("Invalid proton count");
                
                if (atom.Neutrons < 0)
                    throw new Exception("Invalid neutron count");
                
                if (atom.Embedding.Dimension != 128)
                    throw new Exception("Invalid embedding dimension");
                
                if (atom.SemanticMass <= 0)
                    throw new Exception("Invalid semantic mass");
                
                if (atom.Stability < 0 || atom.Stability > 1)
                    throw new Exception("Invalid stability value");
                
                // Test nuclear operations
                var atom2 = new Cognitom("حياة", "ar");
                var fusedAtom = atom.Fuse(atom2);
                
                if (fusedAtom == null)
                    throw new Exception("Fusion failed");
                
                var fissionProducts = fusedAtom.Fission();
                if (fissionProducts.Count == 0)
                    throw new Exception("Fission failed");
                
                result.Success = true;
                result.Message = "All atomic structure tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests cognitive physics equations
        /// </summary>
        private TestResult TestCognitivePhysics()
        {
            var result = new TestResult { TestName = "Cognitive Physics Test", StartTime = DateTime.Now };
            
            try
            {
                var atom1 = new Cognitom("ماء", "ar");
                var atom2 = new Cognitom("حياة", "ar");
                
                // Test semantic attraction
                var attraction = physics.CalculateSemanticAttraction(atom1, atom2);
                if (attraction.Magnitude < 0)
                    throw new Exception("Invalid attraction force");
                
                // Test semantic repulsion
                var repulsion = physics.CalculateSemanticRepulsion(atom1, atom2);
                if (repulsion.Magnitude < 0)
                    throw new Exception("Invalid repulsion force");
                
                // Test nuclear binding energy
                var bindingEnergy = physics.CalculateNuclearBindingEnergy(atom1, atom2);
                if (bindingEnergy >= 0) // Should be negative for stable binding
                    throw new Exception("Invalid binding energy");
                
                // Test mass-energy equivalence
                var energy = physics.CalculateCognitiveEnergy(1.0);
                if (energy <= 0)
                    throw new Exception("Invalid cognitive energy");
                
                // Test quantum operations
                physics.CreateEntanglement(atom1, atom2);
                if (!atom1.IsEntangled || !atom2.IsEntangled)
                    throw new Exception("Quantum entanglement failed");
                
                result.Success = true;
                result.Message = "All cognitive physics tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests graph operations
        /// </summary>
        private TestResult TestGraphOperations()
        {
            var result = new TestResult { TestName = "Graph Operations Test", StartTime = DateTime.Now };
            
            try
            {
                var atom1 = new Cognitom("ماء", "ar");
                var atom2 = new Cognitom("حياة", "ar");
                var atom3 = new Cognitom("علم", "ar");
                
                // Test atom addition
                if (!graph.AddAtom(atom1))
                    throw new Exception("Failed to add atom");
                
                if (!graph.AddAtom(atom2))
                    throw new Exception("Failed to add atom");
                
                if (!graph.AddAtom(atom3))
                    throw new Exception("Failed to add atom");
                
                if (graph.AtomCount != 3)
                    throw new Exception("Incorrect atom count");
                
                // Test edge operations
                if (!graph.AddEdge(atom1.Id, atom2.Id, 0.8))
                    throw new Exception("Failed to add edge");
                
                if (graph.EdgeCount != 1)
                    throw new Exception("Incorrect edge count");
                
                // Test neighbor queries
                var neighbors = graph.GetNeighbors(atom1.Id);
                if (neighbors.Count != 1 || neighbors[0].Id != atom2.Id)
                    throw new Exception("Incorrect neighbor query result");
                
                // Test shortest path
                var path = graph.FindShortestPath(atom1.Id, atom3.Id);
                if (path.Count == 0)
                    throw new Exception("Failed to find path");
                
                // Test special node identification
                graph.UpdateCognitiveBlackHoles();
                graph.UpdateHubNodes();
                graph.UpdateBridgeNodes();
                
                result.Success = true;
                result.Message = "All graph operations tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests atomicizer functionality
        /// </summary>
        private TestResult TestAtomicizer()
        {
            var result = new TestResult { TestName = "Atomicizer Test", StartTime = DateTime.Now };
            
            try
            {
                // Test Arabic text
                var arabicText = "الماء هو أساس الحياة";
                var arabicAtoms = atomicizer.Atomicize(arabicText);
                
                if (arabicAtoms.Count == 0)
                    throw new Exception("Failed to atomicize Arabic text");
                
                if (arabicAtoms.Any(a => a.Language != "ar"))
                    throw new Exception("Incorrect language detection");
                
                // Test English text
                var englishText = "Water is the foundation of life";
                var englishAtoms = atomicizer.Atomicize(englishText);
                
                if (englishAtoms.Count == 0)
                    throw new Exception("Failed to atomicize English text");
                
                if (englishAtoms.Any(a => a.Language != "en"))
                    throw new Exception("Incorrect language detection");
                
                // Test mixed content
                var mixedText = "ماء Water 123 😊";
                var mixedAtoms = atomicizer.Atomicize(mixedText);
                
                if (mixedAtoms.Count < 3)
                    throw new Exception("Failed to atomicize mixed content");
                
                var categories = mixedAtoms.Select(a => a.Category).Distinct().ToList();
                if (!categories.Contains("word") || !categories.Contains("number") || !categories.Contains("emoji"))
                    throw new Exception("Missing expected categories");
                
                result.Success = true;
                result.Message = "All atomicizer tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests training engine
        /// </summary>
        private TestResult TestTrainingEngine()
        {
            var result = new TestResult { TestName = "Training Engine Test", StartTime = DateTime.Now };
            
            try
            {
                // Add some atoms to graph
                for (int i = 0; i < 10; i++)
                {
                    var atom = new Cognitom($"كلمة{i}", "ar");
                    graph.AddAtom(atom);
                }
                
                var initialAtomCount = graph.AtomCount;
                var initialEdgeCount = graph.EdgeCount;
                
                // Run training iterations
                for (int i = 0; i < 5; i++)
                {
                    trainingEngine.TrainIteration(graph, physics);
                }
                
                // Check that training occurred
                if (trainingEngine.TotalIterations != 5)
                    throw new Exception("Training iteration count incorrect");
                
                if (trainingEngine.TotalAtomsProcessed < 10)
                    throw new Exception("Atoms processed count incorrect");
                
                // Test training on new content
                var newAtoms = new List<Cognitom>
                {
                    new Cognitom("جديد", "ar"),
                    new Cognitom("محتوى", "ar")
                };
                
                var trainingResult = trainingEngine.TrainOnContent(graph, physics, newAtoms);
                if (!trainingResult.Success)
                    throw new Exception("Content training failed");
                
                result.Success = true;
                result.Message = "All training engine tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests response generation
        /// </summary>
        private TestResult TestResponseGeneration()
        {
            var result = new TestResult { TestName = "Response Generation Test", StartTime = DateTime.Now };
            
            try
            {
                // Test question answering
                var question = "ما هو الماء؟";
                var answer = responseGenerator.GenerateResponse(question, graph);
                
                if (string.IsNullOrEmpty(answer))
                    throw new Exception("Failed to generate answer");
                
                // Test summarization
                var text = "الماء هو سائل شفاف عديم اللون والرائحة، يعتبر أساس الحياة على الأرض. يتكون من جزيئات الهيدروجين والأكسجين.";
                var summary = responseGenerator.GenerateSummary(text, graph);
                
                if (string.IsNullOrEmpty(summary))
                    throw new Exception("Failed to generate summary");
                
                // Test translation
                var translation = responseGenerator.GenerateTranslation(text, graph);
                
                if (string.IsNullOrEmpty(translation))
                    throw new Exception("Failed to generate translation");
                
                // Test correction
                var incorrectText = "الماء هما اساس الحياه";
                var correction = responseGenerator.GenerateCorrection(incorrectText, graph);
                
                if (string.IsNullOrEmpty(correction))
                    throw new Exception("Failed to generate correction");
                
                // Test analysis
                var analysis = responseGenerator.GenerateAnalysis(text, graph);
                
                if (string.IsNullOrEmpty(analysis))
                    throw new Exception("Failed to generate analysis");
                
                result.Success = true;
                result.Message = "All response generation tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests integration with sample data
        /// </summary>
        private TestResult TestSampleDataIntegration()
        {
            var result = new TestResult { TestName = "Sample Data Integration Test", StartTime = DateTime.Now };
            
            try
            {
                // Sample texts from specification
                var sampleTexts = new[]
                {
                    "الماء هو اساس الحياة على كوكب الارض. يتكون من جزيئات ترتبط ببعضها البعض. يوجد في ثلاث حالات: سائل، صلب، وبخار. بدون ماء، لا يمكن للكائنات الحية أن تعيش. وهو ضروري للزراعة والصناعة.",
                    "Water, a simple molecule of hydrogen and oxygen, is the cornerstone of existence. It covers most of our planet and exists in three primary states: liquid, solid, and gas. All known forms of life depend on it for survival.",
                    "الْمَاءُ هُوَ أَسَاسُ الْحَيَاةِ عَلَى كَوْكَبِ الْأَرْضِ. يَتَكَوَّنُ مِنْ جُزَيْئَاتٍ تَرْتَبِطُ بِبَعْضِهَا الْبَعْضِ. يُوجَدُ فِي ثَلَاثِ حَالَاتٍ: سَائِلٍ، صَلْبٍ، وَبُخَارٍ.",
                    "صدى الظل يرقص على مرآة الصمت، حيث تلتقي الألوان المفقودة بالزمن المتوقف."
                };
                
                // Process each sample text
                foreach (var text in sampleTexts)
                {
                    var atoms = atomicizer.Atomicize(text);
                    
                    foreach (var atom in atoms)
                    {
                        graph.AddAtom(atom);
                    }
                    
                    // Train on the content
                    trainingEngine.TrainOnContent(graph, physics, atoms);
                }
                
                // Test expected capabilities
                
                // 1. Summarize water texts
                var waterSummary = responseGenerator.GenerateSummary(sampleTexts[0], graph);
                if (string.IsNullOrEmpty(waterSummary))
                    throw new Exception("Failed to summarize water text");
                
                // 2. Translate "الماء هو اساس الحياة"
                var translation = responseGenerator.GenerateTranslation("الماء هو اساس الحياة", graph);
                if (string.IsNullOrEmpty(translation))
                    throw new Exception("Failed to translate water phrase");
                
                // 3. Correct "الماء هما اساس الحياه"
                var correction = responseGenerator.GenerateCorrection("الماء هما اساس الحياه", graph);
                if (string.IsNullOrEmpty(correction))
                    throw new Exception("Failed to correct water phrase");
                
                // 4. Find essence of water topic
                var essenceQuery = "ما هو جوهر موضوع الماء؟";
                var essenceResponse = responseGenerator.GenerateResponse(essenceQuery, graph);
                if (string.IsNullOrEmpty(essenceResponse))
                    throw new Exception("Failed to find water essence");
                
                result.Success = true;
                result.Message = "All sample data integration tests passed";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests system performance
        /// </summary>
        private TestResult TestPerformance()
        {
            var result = new TestResult { TestName = "Performance Test", StartTime = DateTime.Now };
            
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                
                // Test atomicization performance
                var largeText = string.Join(" ", Enumerable.Repeat("ماء حياة علم معرفة", 100));
                var atoms = atomicizer.Atomicize(largeText);
                
                stopwatch.Stop();
                var atomicizationTime = stopwatch.ElapsedMilliseconds;
                
                if (atomicizationTime > 5000) // 5 seconds max
                    throw new Exception($"Atomicization too slow: {atomicizationTime}ms");
                
                // Test training performance
                stopwatch.Restart();
                
                for (int i = 0; i < 10; i++)
                {
                    trainingEngine.TrainIteration(graph, physics);
                }
                
                stopwatch.Stop();
                var trainingTime = stopwatch.ElapsedMilliseconds;
                
                if (trainingTime > 10000) // 10 seconds max
                    throw new Exception($"Training too slow: {trainingTime}ms");
                
                // Test response generation performance
                stopwatch.Restart();
                
                var response = responseGenerator.GenerateResponse("اختبار الأداء", graph);
                
                stopwatch.Stop();
                var responseTime = stopwatch.ElapsedMilliseconds;
                
                if (responseTime > 3000) // 3 seconds max
                    throw new Exception($"Response generation too slow: {responseTime}ms");
                
                result.Success = true;
                result.Message = $"Performance test passed - Atomicization: {atomicizationTime}ms, Training: {trainingTime}ms, Response: {responseTime}ms";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests memory management
        /// </summary>
        private TestResult TestMemoryManagement()
        {
            var result = new TestResult { TestName = "Memory Management Test", StartTime = DateTime.Now };
            
            try
            {
                var initialMemory = GC.GetTotalMemory(false);
                
                // Create many atoms
                var atoms = new List<Cognitom>();
                for (int i = 0; i < 1000; i++)
                {
                    atoms.Add(new Cognitom($"atom{i}", "ar"));
                }
                
                var peakMemory = GC.GetTotalMemory(false);
                
                // Clear references
                atoms.Clear();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                var finalMemory = GC.GetTotalMemory(false);
                
                // Check memory was reclaimed
                var memoryReclaimed = peakMemory - finalMemory;
                if (memoryReclaimed < peakMemory * 0.5) // At least 50% reclaimed
                    throw new Exception($"Insufficient memory reclamation: {memoryReclaimed} bytes");
                
                result.Success = true;
                result.Message = $"Memory management test passed - Initial: {initialMemory:N0}, Peak: {peakMemory:N0}, Final: {finalMemory:N0}, Reclaimed: {memoryReclaimed:N0}";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }

        /// <summary>
        /// Tests system stability
        /// </summary>
        private TestResult TestSystemStability()
        {
            var result = new TestResult { TestName = "System Stability Test", StartTime = DateTime.Now };
            
            try
            {
                // Test stress conditions
                var random = new Random();
                var exceptions = new List<Exception>();
                
                // Run many random operations
                for (int i = 0; i < 100; i++)
                {
                    try
                    {
                        // Random operation
                        switch (random.Next(5))
                        {
                            case 0:
                                var atom = new Cognitom($"test{i}", "ar");
                                graph.AddAtom(atom);
                                break;
                            case 1:
                                trainingEngine.TrainIteration(graph, physics);
                                break;
                            case 2:
                                responseGenerator.GenerateResponse($"test query {i}", graph);
                                break;
                            case 3:
                                var text = "test text for atomicization";
                                atomicizer.Atomicize(text);
                                break;
                            case 4:
                                graph.PruneWeakEdges(0.1);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        exceptions.Add(ex);
                    }
                }
                
                // Check that system remained stable (few exceptions)
                if (exceptions.Count > 5) // Allow some exceptions in stress test
                    throw new Exception($"Too many exceptions in stability test: {exceptions.Count}");
                
                result.Success = true;
                result.Message = $"System stability test passed - {exceptions.Count} exceptions out of 100 operations";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
            }
            finally
            {
                result.EndTime = DateTime.Now;
                result.Duration = result.EndTime - result.StartTime;
            }
            
            return result;
        }
    }

    #region Supporting Classes

    /// <summary>
    /// Test result information
    /// </summary>
    public class TestResult
    {
        public string TestName { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration { get; set; }
    }

    /// <summary>
    /// Test suite information
    /// </summary>
    public class TestSuite
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public List<TestResult> TestResults { get; set; }
        public int TotalTests { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
        public double SuccessRate => TotalTests > 0 ? (double)PassedTests / TotalTests * 100 : 0;

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== UACE System Test Results ===");
            sb.AppendLine($"Start Time: {StartTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"End Time: {EndTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Total Duration: {TotalDuration.TotalSeconds:F2} seconds");
            sb.AppendLine($"Total Tests: {TotalTests}");
            sb.AppendLine($"Passed: {PassedTests}");
            sb.AppendLine($"Failed: {FailedTests}");
            sb.AppendLine($"Success Rate: {SuccessRate:F1}%");
            sb.AppendLine();
            
            foreach (var result in TestResults)
            {
                sb.AppendLine($"[{(result.Success ? "PASS" : "FAIL")}] {result.TestName}");
                sb.AppendLine($"  Duration: {result.Duration.TotalMilliseconds:F0}ms");
                sb.AppendLine($"  Message: {result.Message}");
                sb.AppendLine();
            }
            
            return sb.ToString();
        }
    }

    #endregion
}