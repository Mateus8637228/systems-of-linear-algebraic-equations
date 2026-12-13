using System;
using System.Threading;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Метод Жордана–Гаусса: приведение расширенной матрицы [A | −B] к виду [I | X]
    /// с выбором главного элемента по столбцу.
    /// </summary>
    public sealed class GaussJordanSolver : SlaeSolverBase
    {
        public override string Name
        {
            get { return "Жордан–Гаусс"; }
        }

        protected override double[] SolveCore(double[,] a, double[] rhs, double eps, CancellationToken token)
        {
            int n = rhs.Length;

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

                // Нормировка ведущей строки: ведущий элемент становится равным 1.
                double pivot = a[k, k];
                for (int j = k; j < n; j++)
                    a[k, j] /= pivot;
                rhs[k] /= pivot;

                // Обнуление столбца k во всех остальных строках (и выше, и ниже).
                for (int i = 0; i < n; i++)
                {
                    if (i == k) continue;
                    double factor = a[i, k];
                    if (factor == 0) continue;
                    for (int j = k; j < n; j++)
                        a[i, j] -= factor * a[k, j];
                    rhs[i] -= factor * rhs[k];
                }
            }

            // Слева единичная матрица, значит правая часть и есть X.
            return rhs;
        }
    }
}
