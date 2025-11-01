using System;

namespace UACE.CognitiveMath
{
    /// <summary>
    /// Linear algebra utilities for cognitive operations
    /// </summary>
    public static class LinearAlgebra
    {
        /// <summary>
        /// Calculates semantic attraction force between two cognitive atoms
        /// Based on Newton's law of universal gravitation: F = G * (m1 * m2) / d^2
        /// </summary>
        public static double CalculateSemanticAttraction(double mass1, double mass2, double conceptualDistance, double gravitationalConstant = 1.0)
        {
            if (conceptualDistance <= 0)
                return double.MaxValue;
            
            return gravitationalConstant * (mass1 * mass2) / (conceptualDistance * conceptualDistance);
        }

        /// <summary>
        /// Calculates semantic repulsion force between two cognitive atoms
        /// Based on Coulomb's law: F = k * (q1 * q2) / d^2
        /// </summary>
        public static double CalculateSemanticRepulsion(double charge1, double charge2, double conceptualDistance, double coulombConstant = 1.0)
        {
            if (conceptualDistance <= 0)
                return double.MaxValue;
            
            return coulombConstant * Math.Abs(charge1 * charge2) / (conceptualDistance * conceptualDistance);
        }

        /// <summary>
        /// Calculates nuclear binding energy for grammatical cohesion
        /// Based on nuclear force: E = -A / r^n
        /// </summary>
        public static double CalculateBindingEnergy(double bindingConstant, double distance, int exponent = 6)
        {
            if (distance <= 0)
                return double.MinValue;
            
            return -bindingConstant / Math.Pow(distance, exponent);
        }

        /// <summary>
        /// Calculates cognitive mass-energy equivalence for fusion and fission
        /// Based on Einstein's equation: E = Δm * c^2
        /// </summary>
        public static double CalculateCognitiveEnergy(double massChange, double cognitiveSpeedOfLight = 299792458.0)
        {
            return massChange * cognitiveSpeedOfLight * cognitiveSpeedOfLight;
        }

        /// <summary>
        /// Applies sigmoid activation function
        /// </summary>
        public static double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }

        /// <summary>
        /// Applies hyperbolic tangent activation function
        /// </summary>
        public static double Tanh(double x)
        {
            return Math.Tanh(x);
        }

        /// <summary>
        /// Applies ReLU activation function
        /// </summary>
        public static double ReLU(double x)
        {
            return Math.Max(0, x);
        }

        /// <summary>
        /// Applies softmax function to a vector
        /// </summary>
        public static Vector Softmax(Vector input)
        {
            var max = input[0];
            for (int i = 1; i < input.Dimension; i++)
            {
                if (input[i] > max)
                    max = input[i];
            }

            var exp = new Vector(input.Dimension);
            double sum = 0;
            for (int i = 0; i < input.Dimension; i++)
            {
                exp[i] = Math.Exp(input[i] - max);
                sum += exp[i];
            }

            var result = new Vector(input.Dimension);
            for (int i = 0; i < input.Dimension; i++)
            {
                result[i] = exp[i] / sum;
            }

            return result;
        }

        /// <summary>
        /// Calculates the weighted average of vectors
        /// </summary>
        public static Vector WeightedAverage(Vector[] vectors, double[] weights)
        {
            if (vectors.Length == 0)
                throw new ArgumentException("At least one vector is required");
            if (vectors.Length != weights.Length)
                throw new ArgumentException("Number of vectors must equal number of weights");

            int dimension = vectors[0].Dimension;
            for (int i = 1; i < vectors.Length; i++)
            {
                if (vectors[i].Dimension != dimension)
                    throw new ArgumentException("All vectors must have the same dimension");
            }

            var result = new Vector(dimension);
            double totalWeight = 0;

            for (int i = 0; i < vectors.Length; i++)
            {
                result = result + weights[i] * vectors[i];
                totalWeight += weights[i];
            }

            if (totalWeight > 0)
                result = result * (1.0 / totalWeight);

            return result;
        }

        /// <summary>
        /// Interpolates between two vectors
        /// </summary>
        public static Vector Interpolate(Vector start, Vector end, double t)
        {
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            
            return start * (1 - t) + end * t;
        }

        /// <summary>
        /// Calculates the angle between two vectors in radians
        /// </summary>
        public static double AngleBetween(Vector a, Vector b)
        {
            double cosAngle = a.CosineSimilarity(b);
            // Clamp to avoid numerical errors
            cosAngle = Math.Max(-1.0, Math.Min(1.0, cosAngle));
            return Math.Acos(cosAngle);
        }

        /// <summary>
        /// Projects vector a onto vector b
        /// </summary>
        public static Vector Project(Vector a, Vector b)
        {
            double bNormSquared = b.NormSquared();
            if (bNormSquared == 0)
                throw new InvalidOperationException("Cannot project onto zero vector");
            
            double scalar = a.Dot(b) / bNormSquared;
            return b * scalar;
        }

        /// <summary>
        /// Calculates the orthogonal component of vector a relative to vector b
        /// </summary>
        public static Vector Orthogonal(Vector a, Vector b)
        {
            return a - Project(a, b);
        }

        /// <summary>
        /// Applies Gaussian smoothing to a vector
        /// </summary>
        public static Vector GaussianSmooth(Vector input, double sigma = 1.0)
        {
            var result = new Vector(input.Dimension);
            double kernelSum = 0;

            for (int i = 0; i < input.Dimension; i++)
            {
                double weightedSum = 0;
                double weightSum = 0;

                for (int j = 0; j < input.Dimension; j++)
                {
                    double distance = Math.Abs(i - j);
                    double weight = Math.Exp(-(distance * distance) / (2 * sigma * sigma));
                    weightedSum += weight * input[j];
                    weightSum += weight;
                }

                result[i] = weightSum > 0 ? weightedSum / weightSum : input[i];
            }

            return result;
        }

        /// <summary>
        /// Normalizes a vector to have unit L2 norm
        /// </summary>
        public static Vector Normalize(Vector vector)
        {
            return vector.Normalize();
        }

        /// <summary>
        /// Normalizes a vector to have values between 0 and 1
        /// </summary>
        public static Vector NormalizeToRange(Vector vector)
        {
            double min = vector[0];
            double max = vector[0];

            for (int i = 1; i < vector.Dimension; i++)
            {
                if (vector[i] < min) min = vector[i];
                if (vector[i] > max) max = vector[i];
            }

            if (Math.Abs(max - min) < 1e-10)
                return new Vector(vector.Dimension);

            var result = new Vector(vector.Dimension);
            double range = max - min;
            for (int i = 0; i < vector.Dimension; i++)
            {
                result[i] = (vector[i] - min) / range;
            }

            return result;
        }

        /// <summary>
        /// Calculates the entropy of a probability distribution
        /// </summary>
        public static double CalculateEntropy(Vector probabilities)
        {
            double entropy = 0;
            for (int i = 0; i < probabilities.Dimension; i++)
            {
                if (probabilities[i] > 0)
                {
                    entropy -= probabilities[i] * Math.Log(probabilities[i]);
                }
            }
            return entropy;
        }

        /// <summary>
        /// Calculates the KL divergence between two probability distributions
        /// </summary>
        public static double CalculateKLDivergence(Vector p, Vector q)
        {
            if (p.Dimension != q.Dimension)
                throw new ArgumentException("Vectors must have same dimension");

            double divergence = 0;
            for (int i = 0; i < p.Dimension; i++)
            {
                if (p[i] > 0 && q[i] > 0)
                {
                    divergence += p[i] * Math.Log(p[i] / q[i]);
                }
            }
            return divergence;
        }
    }
}