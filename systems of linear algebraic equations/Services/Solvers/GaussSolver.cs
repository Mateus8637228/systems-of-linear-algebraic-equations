using System;
using System.Threading;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Метод Гаусса: прямой ход с выбором главного элемента по столбцу и обратный ход.
    /// </summary>
    public sealed class GaussSolver : SlaeSolverBase
    {
        public override string Name
        {
            get { return "Гаусс"; }
        }

        protected override double[] SolveCore(double[,] a, double[] rhs, double eps, CancellationToken token)
        {
            int n = rhs.Length;

            // Прямой ход: приведение к верхнетреугольному виду.
            for (int k = 0; k < n; k++)
            {
                token.ThrowIfCancellationRequested();

                int p = MatrixMathHelper.FindPivotRow(a, k, k, n);
                if (Math.Abs(a[p, k]) <= eps || a[p, k] == 0)
                    throw new SingularMatrixException();

                if (p != k)
                {
                    MatrixMathHelper.SwapRows(a, p, k);
                    double t = rhs[p]; rhs[p] = rhs[k]; rhs[k] = t;
                }

                double pivot = a[k, k];
                for (int i = k + 1; i < n; i++)
                {
                    double factor = a[i, k] / pivot;
                    if (factor == 0) continue;
                    a[i, k] = 0;
                    for (int j = k + 1; j < n; j++)
                        a[i, j] -= factor * a[k, j];
                    rhs[i] -= factor * rhs[k];
                }
            }

            // Обратный ход.
            var x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                token.ThrowIfCancellationRequested();

                double sum = rhs[i];
                for (int j = i + 1; j < n; j++)
                    sum -= a[i, j] * x[j];
                x[i] = sum / a[i, i];
            }
            return x;
        }
    }
}
