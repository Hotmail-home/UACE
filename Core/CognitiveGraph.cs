using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UACE.CognitiveMath;

namespace UACE.Core
{
    /// <summary>
    /// Cognitive Graph Engine - manages the cosmic graph of cognitive atoms
    /// Represents the entire knowledge universe as a connected graph
    /// </summary>
    public class CognitiveGraph
    {
        // Core graph structure
        private Dictionary<Guid, Cognitom> atoms;
        private Dictionary<Guid, HashSet<Guid>> adjacencyList;
        private Dictionary<string, HashSet<Guid>> categoryIndex;
        private Dictionary<string, HashSet<Guid>> languageIndex;
        private Dictionary<Guid, double> edgeWeights;

        // Graph metrics and properties
        public int AtomCount => atoms.Count;
        public int EdgeCount => edgeWeights.Count;
        public double AverageDegree => AtomCount > 0 ? (double)EdgeCount * 2 / AtomCount : 0;
        public double Density => AtomCount > 1 ? (double)EdgeCount / (AtomCount * (AtomCount - 1) / 2) : 0;

        // Special nodes
        public List<Guid> CognitiveBlackHoles { get; private set; }
        public List<Guid> HubNodes { get; private set; }
        public List<Guid> BridgeNodes { get; private set; }

        // Graph evolution
        public DateTime LastModification { get; private set; }
        public long TotalOperations { get; private set; }

        public CognitiveGraph()
        {
            atoms = new Dictionary<Guid, Cognitom>();
            adjacencyList = new Dictionary<Guid, HashSet<Guid>>();
            categoryIndex = new Dictionary<string, HashSet<Guid>>();
            languageIndex = new Dictionary<string, HashSet<Guid>>();
            edgeWeights = new Dictionary<Guid, double>();

            CognitiveBlackHoles = new List<Guid>();
            HubNodes = new List<Guid>();
            BridgeNodes = new List<Guid>();

            LastModification = DateTime.Now;
            TotalOperations = 0;
        }

        #region Atom Management

        /// <summary>
        /// Adds a new cognitive atom to the graph
        /// </summary>
        public bool AddAtom(Cognitom atom)
        {
            if (atom == null || atoms.ContainsKey(atom.Id))
                return false;

            atoms[atom.Id] = atom;
            adjacencyList[atom.Id] = new HashSet<Guid>();

            // Update indices
            AddToCategoryIndex(atom);
            AddToLanguageIndex(atom);

            // Create initial connections based on similarity
            CreateInitialConnections(atom);

            LastModification = DateTime.Now;
            TotalOperations++;

            return true;
        }

        /// <summary>
        /// Removes a cognitive atom from the graph
        /// </summary>
        public bool RemoveAtom(Guid atomId)
        {
            if (!atoms.ContainsKey(atomId))
                return false;

            var atom = atoms[atomId];

            // Remove all connections
            var connections = adjacencyList[atomId].ToList();
            foreach (var connectedId in connections)
            {
                RemoveEdge(atomId, connectedId);
            }

            // Remove from indices
            RemoveFromCategoryIndex(atom);
            RemoveFromLanguageIndex(atom);

            // Remove from graph
            atoms.Remove(atomId);
            adjacencyList.Remove(atomId);

            // Update special nodes
            CognitiveBlackHoles.Remove(atomId);
            HubNodes.Remove(atomId);
            BridgeNodes.Remove(atomId);

            LastModification = DateTime.Now;
            TotalOperations++;

            return true;
        }

        /// <summary>
        /// Gets a cognitive atom by ID
        /// </summary>
        public Cognitom GetAtom(Guid atomId)
        {
            return atoms.TryGetValue(atomId, out Cognitom atom) ? atom : null;
        }

        /// <summary>
        /// Gets all atoms in the graph
        /// </summary>
        public IEnumerable<Cognitom> GetAllAtoms()
        {
            return atoms.Values;
        }

        /// <summary>
        /// Finds atoms by text content
        /// </summary>
        public List<Cognitom> FindAtomsByText(string searchText, bool exactMatch = false)
        {
            if (string.IsNullOrEmpty(searchText))
                return new List<Cognitom>();

            var results = new List<Cognitom>();
            var searchLower = searchText.ToLower();

            foreach (var atom in atoms.Values)
            {
                if (exactMatch)
                {
                    if (atom.RawText.Equals(searchText, StringComparison.OrdinalIgnoreCase))
                        results.Add(atom);
                }
                else
                {
                    if (atom.RawText.ToLower().Contains(searchLower))
                        results.Add(atom);
                }
            }

            return results;
        }

        /// <summary>
        /// Finds atoms by category
        /// </summary>
        public List<Cognitom> FindAtomsByCategory(string category)
        {
            if (string.IsNullOrEmpty(category) || !categoryIndex.ContainsKey(category))
                return new List<Cognitom>();

            return categoryIndex[category].Select(id => atoms[id]).ToList();
        }

        /// <summary>
        /// Finds atoms by language
        /// </summary>
        public List<Cognitom> FindAtomsByLanguage(string language)
        {
            if (string.IsNullOrEmpty(language) || !languageIndex.ContainsKey(language))
                return new List<Cognitom>();

            return languageIndex[language].Select(id => atoms[id]).ToList();
        }

        #endregion

        #region Edge Management

        /// <summary>
        /// Creates an edge between two atoms with specified weight
        /// </summary>
        public bool AddEdge(Guid atom1Id, Guid atom2Id, double weight = 1.0)
        {
            if (!atoms.ContainsKey(atom1Id) || !atoms.ContainsKey(atom2Id) || atom1Id == atom2Id)
                return false;

            // Add to adjacency lists
            adjacencyList[atom1Id].Add(atom2Id);
            adjacencyList[atom2Id].Add(atom1Id);

            // Store edge weight
            var edgeKey = CreateEdgeKey(atom1Id, atom2Id);
            edgeWeights[edgeKey] = Math.Max(0, weight);

            // Update atom connections
            atoms[atom1Id].AddConnection(atoms[atom2Id], weight);
            atoms[atom2Id].AddConnection(atoms[atom1Id], weight);

            LastModification = DateTime.Now;
            TotalOperations++;

            return true;
        }

        /// <summary>
        /// Removes an edge between two atoms
        /// </summary>
        public bool RemoveEdge(Guid atom1Id, Guid atom2Id)
        {
            if (!adjacencyList.ContainsKey(atom1Id) || !adjacencyList.ContainsKey(atom2Id))
                return false;

            // Remove from adjacency lists
            adjacencyList[atom1Id].Remove(atom2Id);
            adjacencyList[atom2Id].Remove(atom1Id);

            // Remove edge weight
            var edgeKey = CreateEdgeKey(atom1Id, atom2Id);
            edgeWeights.Remove(edgeKey);

            // Update atom connections
            atoms[atom1Id].RemoveConnection(atom2Id);
            atoms[atom2Id].RemoveConnection(atom1Id);

            LastModification = DateTime.Now;
            TotalOperations++;

            return true;
        }

        /// <summary>
        /// Gets the weight of edge between two atoms
        /// </summary>
        public double GetEdgeWeight(Guid atom1Id, Guid atom2Id)
        {
            var edgeKey = CreateEdgeKey(atom1Id, atom2Id);
            return edgeWeights.TryGetValue(edgeKey, out double weight) ? weight : 0;
        }

        /// <summary>
        /// Updates the weight of an edge
        /// </summary>
        public bool UpdateEdgeWeight(Guid atom1Id, Guid atom2Id, double newWeight)
        {
            if (!adjacencyList.ContainsKey(atom1Id) || !adjacencyList.ContainsKey(atom2Id))
                return false;

            var edgeKey = CreateEdgeKey(atom1Id, atom2Id);
            if (!edgeWeights.ContainsKey(edgeKey))
                return false;

            edgeWeights[edgeKey] = Math.Max(0, newWeight);
            atoms[atom1Id].AddConnection(atoms[atom2Id], newWeight);
            atoms[atom2Id].AddConnection(atoms[atom1Id], newWeight);

            LastModification = DateTime.Now;
            TotalOperations++;

            return true;
        }

        /// <summary>
        /// Gets all neighbors of an atom
        /// </summary>
        public List<Cognitom> GetNeighbors(Guid atomId)
        {
            if (!adjacencyList.ContainsKey(atomId))
                return new List<Cognitom>();

            return adjacencyList[atomId].Select(id => atoms[id]).ToList();
        }

        /// <summary>
        /// Gets the degree (number of connections) of an atom
        /// </summary>
        public int GetDegree(Guid atomId)
        {
            return adjacencyList.ContainsKey(atomId) ? adjacencyList[atomId].Count : 0;
        }

        #endregion

        #region Graph Algorithms

        /// <summary>
        /// Finds the shortest path between two atoms using Dijkstra's algorithm
        /// </summary>
        public List<Guid> FindShortestPath(Guid startId, Guid endId)
        {
            if (!atoms.ContainsKey(startId) || !atoms.ContainsKey(endId))
                return new List<Guid>();

            if (startId == endId)
                return new List<Guid> { startId };

            var distances = new Dictionary<Guid, double>();
            var previous = new Dictionary<Guid, Guid>();
            var unvisited = new HashSet<Guid>();

            // Initialize
            foreach (var atomId in atoms.Keys)
            {
                distances[atomId] = double.MaxValue;
                previous[atomId] = Guid.Empty;
                unvisited.Add(atomId);
            }
            distances[startId] = 0;

            while (unvisited.Count > 0)
            {
                // Find unvisited node with minimum distance
                var current = unvisited.OrderBy(id => distances[id]).First();
                unvisited.Remove(current);

                if (current == endId)
                    break;

                // Update distances to neighbors
                foreach (var neighborId in adjacencyList[current])
                {
                    if (!unvisited.Contains(neighborId))
                        continue;

                    var edgeKey = CreateEdgeKey(current, neighborId);
                    double edgeWeight = edgeWeights.TryGetValue(edgeKey, out double weight) ? weight : 1.0;
                    double altDistance = distances[current] + edgeWeight;

                    if (altDistance < distances[neighborId])
                    {
                        distances[neighborId] = altDistance;
                        previous[neighborId] = current;
                    }
                }
            }

            // Reconstruct path
            var path = new List<Guid>();
            var currentId = endId;

            while (currentId != Guid.Empty)
            {
                path.Insert(0, currentId);
                currentId = previous[currentId];
            }

            return path[0] == startId ? path : new List<Guid>();
        }

        /// <summary>
        /// Finds atoms similar to the given atom using cosine similarity
        /// </summary>
        public List<(Cognitom atom, double similarity)> FindSimilarAtoms(Cognitom targetAtom, int maxResults = 10, double minSimilarity = 0.1)
        {
            var similarities = new List<(Cognitom, double)>();

            foreach (var atom in atoms.Values)
            {
                if (atom.Id == targetAtom.Id)
                    continue;

                double similarity = targetAtom.Embedding.CosineSimilarity(atom.Embedding);
                if (similarity >= minSimilarity)
                {
                    similarities.Add((atom, similarity));
                }
            }

            return similarities.OrderByDescending(s => s.Item2).Take(maxResults).ToList();
        }

        /// <summary>
        /// Finds atoms similar to the given atom using cosine similarity (by ID)
        /// </summary>
        public List<(Cognitom atom, double similarity)> FindSimilarAtoms(Guid atomId, int maxResults = 10, double minSimilarity = 0.1)
        {
            if (!atoms.ContainsKey(atomId))
                return new List<(Cognitom, double)>();

            var targetAtom = atoms[atomId];
            return FindSimilarAtoms(targetAtom, maxResults, minSimilarity);
        }

        /// <summary>
        /// Performs community detection using simple modularity optimization
        /// </summary>
        public Dictionary<Guid, int> DetectCommunities()
        {
            var communities = new Dictionary<Guid, int>();
            var currentCommunity = 0;

            // Simple community assignment based on connectivity
            var visited = new HashSet<Guid>();

            foreach (var atomId in atoms.Keys)
            {
                if (visited.Contains(atomId))
                    continue;

                // BFS to find connected component
                var queue = new Queue<Guid>();
                queue.Enqueue(atomId);
                visited.Add(atomId);

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    communities[current] = currentCommunity;

                    foreach (var neighborId in adjacencyList[current])
                    {
                        if (!visited.Contains(neighborId))
                        {
                            visited.Add(neighborId);
                            queue.Enqueue(neighborId);
                        }
                    }
                }

                currentCommunity++;
            }

            return communities;
        }

        /// <summary>
        /// Calculates PageRank for all atoms
        /// </summary>
        public Dictionary<Guid, double> CalculatePageRank(double dampingFactor = 0.85, int iterations = 100, double tolerance = 1e-6)
        {
            var pageRank = new Dictionary<Guid, double>();
            var n = atoms.Count;

            // Initialize
            foreach (var atomId in atoms.Keys)
            {
                pageRank[atomId] = 1.0 / n;
            }

            // Iterate
            for (int iter = 0; iter < iterations; iter++)
            {
                var newPageRank = new Dictionary<Guid, double>();
                double maxChange = 0;

                foreach (var atomId in atoms.Keys)
                {
                    double rank = (1 - dampingFactor) / n;

                    foreach (var neighborId in adjacencyList.Keys)
                    {
                        if (adjacencyList[neighborId].Contains(atomId))
                        {
                            int neighborDegree = adjacencyList[neighborId].Count;
                            rank += dampingFactor * pageRank[neighborId] / neighborDegree;
                        }
                    }

                    newPageRank[atomId] = rank;
                    maxChange = Math.Max(maxChange, Math.Abs(rank - pageRank[atomId]));
                }

                pageRank = newPageRank;

                if (maxChange < tolerance)
                    break;
            }

            return pageRank;
        }

        #endregion

        #region Special Node Identification

        /// <summary>
        /// Identifies cognitive black holes (high-density knowledge centers)
        /// </summary>
        public void UpdateCognitiveBlackHoles(double densityThreshold = 5.0)
        {
            CognitiveBlackHoles.Clear();

            foreach (var atom in atoms.Values)
            {
                int degree = GetDegree(atom.Id);
                double averageWeight = degree > 0 ? 
                    adjacencyList[atom.Id].Sum(neighborId => GetEdgeWeight(atom.Id, neighborId)) / degree : 0;

                double density = degree * averageWeight;
                if (density > densityThreshold)
                {
                    CognitiveBlackHoles.Add(atom.Id);
                }
            }
        }

        /// <summary>
        /// Identifies hub nodes (highly connected atoms)
        /// </summary>
        public void UpdateHubNodes(double degreeThreshold = 10)
        {
            HubNodes.Clear();

            foreach (var atomId in atoms.Keys)
            {
                if (GetDegree(atomId) >= degreeThreshold)
                {
                    HubNodes.Add(atomId);
                }
            }
        }

        /// <summary>
        /// Identifies bridge nodes (atoms that connect different communities)
        /// </summary>
        public void UpdateBridgeNodes()
        {
            BridgeNodes.Clear();
            var communities = DetectCommunities();

            foreach (var atomId in atoms.Keys)
            {
                var neighborCommunities = adjacencyList[atomId]
                    .Select(neighborId => communities[neighborId])
                    .Distinct()
                    .ToList();

                // If atom connects to multiple communities, it's a bridge
                if (neighborCommunities.Count > 1)
                {
                    BridgeNodes.Add(atomId);
                }
            }
        }

        #endregion

        #region Graph Evolution

        /// <summary>
        /// Prunes weak connections to maintain graph health
        /// </summary>
        public int PruneWeakEdges(double weightThreshold = 0.1)
        {
            var edgesToRemove = new List<(Guid, Guid)>();

            foreach (var edgeKey in edgeWeights.Keys.ToList())
            {
                if (edgeWeights[edgeKey] < weightThreshold)
                {
                    var atomIds = ParseEdgeKey(edgeKey);
                    edgesToRemove.Add((atomIds.Item1, atomIds.Item2));
                }
            }

            foreach (var (atom1Id, atom2Id) in edgesToRemove)
            {
                RemoveEdge(atom1Id, atom2Id);
            }

            return edgesToRemove.Count;
        }

        /// <summary>
        /// Strengthens connections between similar atoms
        /// </summary>
        public int StrengthenSimilarConnections(double similarityThreshold = 0.7, double strengthIncrease = 0.1)
        {
            int strengthened = 0;

            foreach (var atom1 in atoms.Values)
            {
                var similarAtoms = FindSimilarAtoms(atom1, 20, similarityThreshold);
                
                foreach (var (atom2, similarity) in similarAtoms)
                {
                    if (adjacencyList[atom1.Id].Contains(atom2.Id))
                    {
                        double currentWeight = GetEdgeWeight(atom1.Id, atom2.Id);
                        double newWeight = Math.Min(1.0, currentWeight + strengthIncrease);
                        UpdateEdgeWeight(atom1.Id, atom2.Id, newWeight);
                        strengthened++;
                    }
                    else
                    {
                        AddEdge(atom1.Id, atom2.Id, similarity * 0.5);
                        strengthened++;
                    }
                }
            }

            return strengthened;
        }

        /// <summary>
        /// Performs graph reorganization to optimize structure
        /// </summary>
        public void ReorganizeGraph()
        {
            // Prune weak connections
            PruneWeakEdges(0.05);

            // Strengthen similar connections
            StrengthenSimilarConnections(0.6, 0.05);

            // Update special nodes
            UpdateCognitiveBlackHoles();
            UpdateHubNodes();
            UpdateBridgeNodes();

            LastModification = DateTime.Now;
            TotalOperations++;
        }

        #endregion

        #region Private Helper Methods

        private void AddToCategoryIndex(Cognitom atom)
        {
            if (!categoryIndex.ContainsKey(atom.Category))
                categoryIndex[atom.Category] = new HashSet<Guid>();

            categoryIndex[atom.Category].Add(atom.Id);
        }

        private void RemoveFromCategoryIndex(Cognitom atom)
        {
            if (categoryIndex.ContainsKey(atom.Category))
                categoryIndex[atom.Category].Remove(atom.Id);
        }

        private void AddToLanguageIndex(Cognitom atom)
        {
            if (!languageIndex.ContainsKey(atom.Language))
                languageIndex[atom.Language] = new HashSet<Guid>();

            languageIndex[atom.Language].Add(atom.Id);
        }

        private void RemoveFromLanguageIndex(Cognitom atom)
        {
            if (languageIndex.ContainsKey(atom.Language))
                languageIndex[atom.Language].Remove(atom.Id);
        }

        private void CreateInitialConnections(Cognitom newAtom)
        {
            // Connect to similar existing atoms
            var similarAtoms = FindSimilarAtoms(newAtom, 5, 0.3);
            
            foreach (var (similarAtom, similarity) in similarAtoms)
            {
                AddEdge(newAtom.Id, similarAtom.Id, similarity * 0.7);
            }
        }

        private Guid CreateEdgeKey(Guid atom1Id, Guid atom2Id)
        {
            // Create consistent edge key regardless of order
            return atom1Id.CompareTo(atom2Id) < 0 ? 
                new Guid(atom1Id.ToByteArray().Concat(atom2Id.ToByteArray()).ToArray()) :
                new Guid(atom2Id.ToByteArray().Concat(atom1Id.ToByteArray()).ToArray());
        }

        private Tuple<Guid, Guid> ParseEdgeKey(Guid edgeKey)
        {
            // This is a simplified version - in practice, you'd need a better way to store/retrieve edge pairs
            var bytes = edgeKey.ToByteArray();
            var guid1Bytes = bytes.Take(16).ToArray();
            var guid2Bytes = bytes.Skip(16).Take(16).ToArray();
            return Tuple.Create(new Guid(guid1Bytes), new Guid(guid2Bytes));
        }

        #endregion

        #region Graph Statistics

        /// <summary>
        /// Gets comprehensive graph statistics
        /// </summary>
        public GraphStatistics GetStatistics()
        {
            var degrees = atoms.Keys.Select(GetDegree).ToList();
            var pageRanks = CalculatePageRank();

            return new GraphStatistics
            {
                TotalAtoms = AtomCount,
                TotalEdges = EdgeCount,
                AverageDegree = AverageDegree,
                Density = Density,
                MaxDegree = degrees.Count > 0 ? degrees.Max() : 0,
                MinDegree = degrees.Count > 0 ? degrees.Min() : 0,
                AveragePageRank = pageRanks.Count > 0 ? pageRanks.Values.Average() : 0,
                MaxPageRank = pageRanks.Count > 0 ? pageRanks.Values.Max() : 0,
                CognitiveBlackHoles = CognitiveBlackHoles.Count,
                HubNodes = HubNodes.Count,
                BridgeNodes = BridgeNodes.Count,
                TotalCommunities = DetectCommunities().Values.Distinct().Count(),
                LastModification = LastModification,
                TotalOperations = TotalOperations
            };
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Graph statistics for monitoring and analysis
    /// </summary>
    public class GraphStatistics
    {
        public int TotalAtoms { get; set; }
        public int TotalEdges { get; set; }
        public double AverageDegree { get; set; }
        public double Density { get; set; }
        public int MaxDegree { get; set; }
        public int MinDegree { get; set; }
        public double AveragePageRank { get; set; }
        public double MaxPageRank { get; set; }
        public int CognitiveBlackHoles { get; set; }
        public int HubNodes { get; set; }
        public int BridgeNodes { get; set; }
        public int TotalCommunities { get; set; }
        public DateTime LastModification { get; set; }
        public long TotalOperations { get; set; }

        public override string ToString()
        {
            return $"Cognitive Graph Statistics:\n" +
                   $"  Total Atoms: {TotalAtoms}\n" +
                   $"  Total Edges: {TotalEdges}\n" +
                   $"  Average Degree: {AverageDegree:F2}\n" +
                   $"  Graph Density: {Density:F4}\n" +
                   $"  Degree Range: {MinDegree} - {MaxDegree}\n" +
                   $"  Average PageRank: {AveragePageRank:F4}\n" +
                   $"  Max PageRank: {MaxPageRank:F4}\n" +
                   $"  Cognitive Black Holes: {CognitiveBlackHoles}\n" +
                   $"  Hub Nodes: {HubNodes}\n" +
                   $"  Bridge Nodes: {BridgeNodes}\n" +
                   $"  Total Communities: {TotalCommunities}\n" +
                   $"  Last Modification: {LastModification}\n" +
                   $"  Total Operations: {TotalOperations}";
        }
    }

    #endregion
}