using System;

namespace systems_of_linear_algebraic_equations.Models
{
    /// <summary>
    /// СЛАУ вида A·X + B = 0. Хранит матрицу A (N×N) и вектор B (N).
    /// </summary>
    public sealed class SlaeSystem
    {
        public const int MinSize = 2;
        public const int MaxSize = 50;

        public int Size { get; private set; }
        public double[,] MatrixA { get; private set; }
        public double[] VectorB { get; private set; }

        public SlaeSystem(double[,] matrixA, double[] vectorB)
        {
            if (matrixA == null) throw new ArgumentNullException(nameof(matrixA));
            if (vectorB == null) throw new ArgumentNullException(nameof(vectorB));

            int n = matrixA.GetLength(0);
            if (matrixA.GetLength(1) != n)
                throw new ArgumentException("Матрица A должна быть квадратной.");
            if (vectorB.Length != n)
                throw new ArgumentException("Длина вектора B должна совпадать с размерностью матрицы A.");
            if (n < MinSize || n > MaxSize)
                throw new ArgumentException(string.Format("Размерность N должна быть в диапазоне от {0} до {1}.", MinSize, MaxSize));

            Size = n;
            MatrixA = matrixA;
            VectorB = vectorB;
        }

        /// <summary>Глубокая копия системы.</summary>
        public SlaeSystem Clone()
        {
            return new SlaeSystem((double[,])MatrixA.Clone(), (double[])VectorB.Clone());
        }
    }
}
