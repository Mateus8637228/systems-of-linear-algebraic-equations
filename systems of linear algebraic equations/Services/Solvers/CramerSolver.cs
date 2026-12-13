using System;
using System.Threading;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Метод Крамера: x_i = det(A_i) / det(A), где A_i — матрица A, в которой
    /// i-й столбец заменён правой частью (−B).
    /// Определители считаются методом Гаусса (O(N³)), а не разложением по строке (O(N!)).
    /// Чтобы избежать переполнения/исчезновения порядка при N до 50, используется
    /// представление det = sign · exp(logAbs), и x_i = sign_i·sign_A·exp(logAbs_i − logAbs_A).
    /// </summary>
    public sealed class CramerSolver : SlaeSolverBase
    {
        public override string Name
        {
            get { return "Крамер"; }
        }

        protected override double[] SolveCore(double[,] a, double[] rhs, double eps, CancellationToken token)
        {
            int n = rhs.Length;

            double logA;
            int signA;
            MatrixMathHelper.LogDeterminant(MatrixMathHelper.Clone(a), eps, token, out logA, out signA);
            if (signA == 0)
                throw new SingularMatrixException();

            var x = new double[n];
            var ai = new double[n, n];

            for (int col = 0; col < n; col++)
            {
                token.ThrowIfCancellationRequested();

                // A_i: копия A с заменой столбца col на правую часть.
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        ai[i, j] = j == col ? rhs[i] : a[i, j];

                double logI;
                int signI;
                // Для A_i порог не нужен: малый det(A_i) просто даёт малый x_i,
                // нулём считаем только точный ноль ведущего элемента.
                MatrixMathHelper.LogDeterminant(ai, 0.0, token, out logI, out signI);

                x[col] = signI == 0 ? 0.0 : signI * signA * Math.Exp(logI - logA);
            }
            return x;
        }
    }
}
