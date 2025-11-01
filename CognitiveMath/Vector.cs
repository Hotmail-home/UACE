using System;
using System.Collections.Generic;
using System.Linq;

namespace UACE.CognitiveMath
{
    /// <summary>
    /// Represents a mathematical vector for cognitive operations
    /// </summary>
    public class Vector
    {
        private double[] components;

        public int Dimension => components.Length;
        public double this[int index]
        {
            get => components[index];
            set => components[index] = value;
        }

        public Vector(int dimension)
        {
            if (dimension <= 0)
                throw new ArgumentException("Dimension must be positive");
            components = new double[dimension];
        }

        public Vector(double[] values)
        {
            components = (double[])values.Clone();
        }

        public Vector(Vector other)
        {
            components = (double[])other.components.Clone();
        }

        /// <summary>
        /// Creates a zero vector
        /// </summary>
        public static Vector Zero(int dimension)
        {
            return new Vector(dimension);
        }

        /// <summary>
        /// Creates a unit vector
        /// </summary>
        public static Vector Unit(int dimension, int index)
        {
            var result = new Vector(dimension);
            result[index] = 1.0;
            return result;
        }

        /// <summary>
        /// Vector addition
        /// </summary>
        public static Vector operator +(Vector a, Vector b)
        {
            if (a.Dimension != b.Dimension)
                throw new ArgumentException("Vectors must have same dimension");

            var result = new Vector(a.Dimension);
            for (int i = 0; i < a.Dimension; i++)
            {
                result[i] = a[i] + b[i];
            }
            return result;
        }

        /// <summary>
        /// Vector subtraction
        /// </summary>
        public static Vector operator -(Vector a, Vector b)
        {
            if (a.Dimension != b.Dimension)
                throw new ArgumentException("Vectors must have same dimension");

            var result = new Vector(a.Dimension);
            for (int i = 0; i < a.Dimension; i++)
            {
                result[i] = a[i] - b[i];
            }
            return result;
        }

        /// <summary>
        /// Scalar multiplication
        /// </summary>
        public static Vector operator *(Vector vector, double scalar)
        {
            var result = new Vector(vector.Dimension);
            for (int i = 0; i < vector.Dimension; i++)
            {
                result[i] = vector[i] * scalar;
            }
            return result;
        }

        /// <summary>
        /// Scalar multiplication (reverse order)
        /// </summary>
        public static Vector operator *(double scalar, Vector vector)
        {
            return vector * scalar;
        }

        /// <summary>
        /// Dot product
        /// </summary>
        public double Dot(Vector other)
        {
            if (Dimension != other.Dimension)
                throw new ArgumentException("Vectors must have same dimension");

            double sum = 0;
            for (int i = 0; i < Dimension; i++)
            {
                sum += this[i] * other[i];
            }
            return sum;
        }

        /// <summary>
        /// Euclidean norm (magnitude)
        /// </summary>
        public double Norm()
        {
            return Math.Sqrt(Dot(this));
        }

        /// <summary>
        /// Squared norm (for performance optimization)
        /// </summary>
        public double NormSquared()
        {
            return Dot(this);
        }

        /// <summary>
        /// Normalizes the vector to unit length
        /// </summary>
        public Vector Normalize()
        {
            double norm = Norm();
            if (norm == 0)
                return new Vector(Dimension); // Return zero vector instead of throwing
            return this * (1.0 / norm);
        }

        /// <summary>
        /// Returns a normalized copy of this vector
        /// </summary>
        public Vector Normalized()
        {
            return Normalize();
        }

        /// <summary>
        /// Euclidean distance between two vectors
        /// </summary>
        public double Distance(Vector other)
        {
            return (this - other).Norm();
        }

        /// <summary>
        /// Cosine similarity between two vectors
        /// </summary>
        public double CosineSimilarity(Vector other)
        {
            double dotProduct = Dot(other);
            double normProduct = Norm() * other.Norm();
            
            if (normProduct == 0)
                return 0;
            
            return dotProduct / normProduct;
        }

        /// <summary>
        /// Conceptual distance (inverse of similarity)
        /// </summary>
        public double ConceptualDistance(Vector other)
        {
            double similarity = CosineSimilarity(other);
            return similarity > 0 ? 1.0 / similarity : double.MaxValue;
        }

        /// <summary>
        /// Checks if vector is zero vector
        /// </summary>
        public bool IsZero(double tolerance = 1e-10)
        {
            return Norm() < tolerance;
        }

        /// <summary>
        /// Converts vector to array
        /// </summary>
        public double[] ToArray()
        {
            return (double[])components.Clone();
        }

        /// <summary>
        /// Creates vector from array
        /// </summary>
        public static Vector FromArray(double[] array)
        {
            return new Vector(array);
        }

        public override string ToString()
        {
            return $"[{string.Join(", ", components)}]";
        }

        public override bool Equals(object obj)
        {
            if (obj is Vector other)
            {
                if (Dimension != other.Dimension)
                    return false;
                
                for (int i = 0; i < Dimension; i++)
                {
                    if (Math.Abs(this[i] - other[i]) > 1e-10)
                        return false;
                }
                return true;
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            foreach (double component in components)
            {
                hash = hash * 31 + component.GetHashCode();
            }
            return hash;
        }
    }
}