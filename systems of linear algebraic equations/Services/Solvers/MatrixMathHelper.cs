using System;
using System.Threading;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Вспомогательные матричные операции, общие для всех методов.
    /// </summary>
    public static class MatrixMathHelper
    {
        /// <summary>Относительный порог для определения нулевого ведущего элемента.</summary>
        public const double RelativeEpsilon = 1e-12;

        public static double[,] Clone(double[,] matrix)
        {
            return (double[,])matrix.Clone();
        }

        /// <summary>Максимальный по модулю элемент матрицы.</summary>
        public static double MaxAbs(double[,] matrix)
        {
            double max = 0;
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    double v = Math.Abs(matrix[i, j]);
                    if (v > max) max = v;
                }
            return max;
        }

        /// <summary>
        /// Абсолютный порог «нуля» для матрицы: RelativeEpsilon · max|a_ij|.
        /// Для нулевой матрицы возвращает 0 (любой ведущий элемент будет считаться нулевым).
        /// </summary>
        public static double Epsilon(double[,] matrix)
        {
            return RelativeEpsilon * MaxAbs(matrix);
        }

        /// <summary>Правая часть системы A·X = −B.</summary>
        public static double[] Negate(double[] vector)
        {
            var result = new double[vector.Length];
            for (int i = 0; i < vector.Length; i++) result[i] = -vector[i];
            return result;
        }

        /// <summary>Перестановка двух строк матрицы.</summary>
        public static void SwapRows(double[,] m, int r1, int r2)
        {
            if (r1 == r2) return;
            int cols = m.GetLength(1);
            for (int j = 0; j < cols; j++)
            {
                double t = m[r1, j];
                m[r1, j] = m[r2, j];
                m[r2, j] = t;
            }
        }

        /// <summary>
        /// Индекс строки с максимальным по модулю элементом в столбце col, начиная со строки from.
        /// </summary>
        public static int FindPivotRow(double[,] m, int col, int from, int rowsCount)
        {
            int best = from;
            double bestAbs = Math.Abs(m[from, col]);
            for (int i = from + 1; i < rowsCount; i++)
            {
                double v = Math.Abs(m[i, col]);
                if (v > bestAbs)
                {
                    bestAbs = v;
                    best = i;
                }
            }
            return best;
        }

        /// <summary>
        /// Логарифм модуля и знак определителя (метод Гаусса с выбором главного элемента).
        /// det = sign · exp(logAbs). sign = 0 означает det = 0.
        /// Матрица портится, передавайте копию.
        /// </summary>
        public static void LogDeterminant(double[,] m, double eps, CancellationToken token,
            out double logAbs, out int sign)
        {
            int n = m.GetLength(0);
            logAbs = 0;
            sign = 1;

            for (int k = 0; k < n; k++)
            {
                token.ThrowIfCancellationRequested();

                int p = FindPivotRow(m, k, k, n);
                double pivot = m[p, k];
                if (Math.Abs(pivot) <= eps || pivot == 0)
                {
                    logAbs = double.NegativeInfinity;
                    sign = 0;
                    return;
                }

                if (p != k)
                {
                    SwapRows(m, p, k);
                    sign = -sign;
                }

                if (pivot < 0) sign = -sign;
                logAbs += Math.Log(Math.Abs(pivot));

                for (int i = k + 1; i < n; i++)
                {
                    double factor = m[i, k] / pivot;
                    if (factor == 0) continue;
                    for (int j = k; j < n; j++)
                        m[i, j] -= factor * m[k, j];
                }
            }
        }

        /// <summary>Максимальная невязка max_i |(A·X + B)_i|.</summary>
        public static double MaxResidual(double[,] a, double[] b, double[] x)
        {
            int n = b.Length;
            double max = 0;
            for (int i = 0; i < n; i++)
            {
                double sum = b[i];
                for (int j = 0; j < n; j++) sum += a[i, j] * x[j];
                double r = Math.Abs(sum);
                if (double.IsNaN(r)) return double.NaN;
                if (r > max) max = r;
            }
            return max;
        }
    }
}
