using System;
using System.Collections.Generic;
using System.Linq;

namespace UACE.CognitiveMath
{
    /// <summary>
    /// Represents a mathematical matrix for cognitive operations
    /// </summary>
    public class Matrix
    {
        private double[,] data;

        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public double this[int row, int column]
        {
            get => data[row, column];
            set => data[row, column] = value;
        }

        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new ArgumentException("Dimensions must be positive");
            
            Rows = rows;
            Columns = columns;
            data = new double[rows, columns];
        }

        public Matrix(double[,] values)
        {
            Rows = values.GetLength(0);
            Columns = values.GetLength(1);
            data = (double[,])values.Clone();
        }

        public Matrix(Matrix other)
        {
            Rows = other.Rows;
            Columns = other.Columns;
            data = (double[,])other.data.Clone();
        }

        /// <summary>
        /// Creates a zero matrix
        /// </summary>
        public static Matrix Zero(int rows, int columns)
        {
            return new Matrix(rows, columns);
        }

        /// <summary>
        /// Creates an identity matrix
        /// </summary>
        public static Matrix Identity(int size)
        {
            var result = new Matrix(size, size);
            for (int i = 0; i < size; i++)
            {
                result[i, i] = 1.0;
            }
            return result;
        }

        /// <summary>
        /// Creates a diagonal matrix
        /// </summary>
        public static Matrix Diagonal(double[] values)
        {
            var result = new Matrix(values.Length, values.Length);
            for (int i = 0; i < values.Length; i++)
            {
                result[i, i] = values[i];
            }
            return result;
        }

        /// <summary>
        /// Matrix addition
        /// </summary>
        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Matrices must have same dimensions");

            var result = new Matrix(a.Rows, a.Columns);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }
            return result;
        }

        /// <summary>
        /// Matrix subtraction
        /// </summary>
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a.Rows != b.Rows || a.Columns != b.Columns)
                throw new ArgumentException("Matrices must have same dimensions");

            var result = new Matrix(a.Rows, a.Columns);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Columns; j++)
                {
                    result[i, j] = a[i, j] - b[i, j];
                }
            }
            return result;
        }

        /// <summary>
        /// Scalar multiplication
        /// </summary>
        public static Matrix operator *(Matrix matrix, double scalar)
        {
            var result = new Matrix(matrix.Rows, matrix.Columns);
            for (int i = 0; i < matrix.Rows; i++)
            {
                for (int j = 0; j < matrix.Columns; j++)
                {
                    result[i, j] = matrix[i, j] * scalar;
                }
            }
            return result;
        }

        /// <summary>
        /// Scalar multiplication (reverse order)
        /// </summary>
        public static Matrix operator *(double scalar, Matrix matrix)
        {
            return matrix * scalar;
        }

        /// <summary>
        /// Matrix multiplication
        /// </summary>
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.Columns != b.Rows)
                throw new ArgumentException("Number of columns in first matrix must equal number of rows in second matrix");

            var result = new Matrix(a.Rows, b.Columns);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < b.Columns; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.Columns; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }

        /// <summary>
        /// Matrix-vector multiplication
        /// </summary>
        public Vector Multiply(Vector vector)
        {
            if (Columns != vector.Dimension)
                throw new ArgumentException("Matrix columns must equal vector dimension");

            var result = new Vector(Rows);
            for (int i = 0; i < Rows; i++)
            {
                double sum = 0;
                for (int j = 0; j < Columns; j++)
                {
                    sum += this[i, j] * vector[j];
                }
                result[i] = sum;
            }
            return result;
        }

        /// <summary>
        /// Transpose of the matrix
        /// </summary>
        public Matrix Transpose()
        {
            var result = new Matrix(Columns, Rows);
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    result[j, i] = this[i, j];
                }
            }
            return result;
        }

        /// <summary>
        /// Gets a specific row as a vector
        /// </summary>
        public Vector GetRow(int row)
        {
            if (row < 0 || row >= Rows)
                throw new ArgumentOutOfRangeException(nameof(row));

            var result = new Vector(Columns);
            for (int j = 0; j < Columns; j++)
            {
                result[j] = this[row, j];
            }
            return result;
        }

        /// <summary>
        /// Gets a specific column as a vector
        /// </summary>
        public Vector GetColumn(int column)
        {
            if (column < 0 || column >= Columns)
                throw new ArgumentOutOfRangeException(nameof(column));

            var result = new Vector(Rows);
            for (int i = 0; i < Rows; i++)
            {
                result[i] = this[i, column];
            }
            return result;
        }

        /// <summary>
        /// Sets a specific row from a vector
        /// </summary>
        public void SetRow(int row, Vector vector)
        {
            if (row < 0 || row >= Rows)
                throw new ArgumentOutOfRangeException(nameof(row));
            if (vector.Dimension != Columns)
                throw new ArgumentException("Vector dimension must equal number of columns");

            for (int j = 0; j < Columns; j++)
            {
                this[row, j] = vector[j];
            }
        }

        /// <summary>
        /// Sets a specific column from a vector
        /// </summary>
        public void SetColumn(int column, Vector vector)
        {
            if (column < 0 || column >= Columns)
                throw new ArgumentOutOfRangeException(nameof(column));
            if (vector.Dimension != Rows)
                throw new ArgumentException("Vector dimension must equal number of rows");

            for (int i = 0; i < Rows; i++)
            {
                this[i, column] = vector[i];
            }
        }

        /// <summary>
        /// Calculates the determinant (for square matrices only)
        /// </summary>
        public double Determinant()
        {
            if (Rows != Columns)
                throw new InvalidOperationException("Determinant can only be calculated for square matrices");

            return CalculateDeterminant(this);
        }

        private double CalculateDeterminant(Matrix matrix)
        {
            int n = matrix.Rows;
            
            if (n == 1)
                return matrix[0, 0];
            if (n == 2)
                return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

            double det = 0;
            for (int j = 0; j < n; j++)
            {
                det += Math.Pow(-1, j) * matrix[0, j] * CalculateDeterminant(GetMinor(matrix, 0, j));
            }
            return det;
        }

        private Matrix GetMinor(Matrix matrix, int row, int column)
        {
            int n = matrix.Rows;
            var result = new Matrix(n - 1, n - 1);
            
            int r = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == row) continue;
                
                int c = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == column) continue;
                    result[r, c] = matrix[i, j];
                    c++;
                }
                r++;
            }
            return result;
        }

        /// <summary>
        /// Frobenius norm
        /// </summary>
        public double Norm()
        {
            double sum = 0;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    sum += this[i, j] * this[i, j];
                }
            }
            return Math.Sqrt(sum);
        }

        /// <summary>
        /// Converts matrix to 2D array
        /// </summary>
        public double[,] ToArray()
        {
            return (double[,])data.Clone();
        }

        /// <summary>
        /// Creates matrix from 2D array
        /// </summary>
        public static Matrix FromArray(double[,] array)
        {
            return new Matrix(array);
        }

        public override string ToString()
        {
            var rows = new List<string>();
            for (int i = 0; i < Rows; i++)
            {
                var rowValues = new List<double>();
                for (int j = 0; j < Columns; j++)
                {
                    rowValues.Add(this[i, j]);
                }
                rows.Add($"[{string.Join(", ", rowValues)}]");
            }
            return $"[{string.Join(",\n ", rows)}]";
        }

        public override bool Equals(object obj)
        {
            if (obj is Matrix other)
            {
                if (Rows != other.Rows || Columns != other.Columns)
                    return false;
                
                for (int i = 0; i < Rows; i++)
                {
                    for (int j = 0; j < Columns; j++)
                    {
                        if (Math.Abs(this[i, j] - other[i, j]) > 1e-10)
                            return false;
                    }
                }
                return true;
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    hash = hash * 31 + this[i, j].GetHashCode();
                }
            }
            return hash;
        }
    }
}