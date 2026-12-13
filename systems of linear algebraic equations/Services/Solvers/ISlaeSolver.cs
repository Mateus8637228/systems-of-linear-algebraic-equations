using System.Threading;
using System.Threading.Tasks;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Solvers
{
    /// <summary>
    /// Общий интерфейс методов решения СЛАУ A·X + B = 0.
    /// </summary>
    public interface ISlaeSolver
    {
        string Name { get; }

        Task<SolveResult> SolveAsync(SlaeSystem system, CancellationToken cancellationToken);
    }
}
