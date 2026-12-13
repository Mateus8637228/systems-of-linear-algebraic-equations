using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Базовый класс методов: асинхронный запуск в фоновом потоке, замер времени
    /// (только чистые вычисления), расчёт невязки и обработка ошибок.
    /// Наследники реализуют только математику в <see cref="SolveCore"/>.
    /// </summary>
    public abstract class SlaeSolverBase : ISlaeSolver
    {
        public abstract string Name { get; }

        /// <summary>
        /// Решает систему A·X = rhs (rhs = −B). Массивы уже являются копиями и могут изменяться.
        /// </summary>
        protected abstract double[] SolveCore(double[,] a, double[] rhs, double eps, CancellationToken token);

        public Task<SolveResult> SolveAsync(SlaeSystem system, CancellationToken cancellationToken)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));

            // Копию делаем до старта, чтобы последующие изменения в UI не влияли на расчёт.
            SlaeSystem copy = system.Clone();

            return Task.Run(() => Solve(copy, cancellationToken));
        }

        /// <summary>Синхронное решение (используется внутри фоновой задачи).</summary>
        public SolveResult Solve(SlaeSystem system, CancellationToken token)
        {
            var result = new SolveResult { MethodName = Name };
            var stopwatch = new Stopwatch();
            try
            {
                double[,] a = MatrixMathHelper.Clone(system.MatrixA);
                double[] rhs = MatrixMathHelper.Negate(system.VectorB);
                double eps = MatrixMathHelper.Epsilon(a);

                stopwatch.Start();
                double[] x = SolveCore(a, rhs, eps, token);
                stopwatch.Stop();

                for (int i = 0; i < x.Length; i++)
                {
                    if (double.IsNaN(x[i]) || double.IsInfinity(x[i]))
                        throw new SingularMatrixException(
                            "получено нечисловое значение (NaN/∞): матрица вырождена или плохо обусловлена");
                }

                result.VectorX = x;
                result.MaxResidual = MatrixMathHelper.MaxResidual(system.MatrixA, system.VectorB, x);
                result.Status = SolveStatus.Success;
            }
            catch (OperationCanceledException)
            {
                result.Status = SolveStatus.Cancelled;
                result.ErrorMessage = "расчёт остановлен пользователем";
            }
            catch (SingularMatrixException ex)
            {
                result.Status = SolveStatus.Error;
                result.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                result.Status = SolveStatus.Error;
                result.ErrorMessage = ex.Message;
            }
            finally
            {
                if (stopwatch.IsRunning) stopwatch.Stop();
                result.Elapsed = stopwatch.Elapsed;
            }
            return result;
        }
    }
}
