using System;

namespace systems_of_linear_algebraic_equations.Models
{
    /// <summary>
    /// Матрица системы вырождена (det A = 0): единственного решения нет.
    /// </summary>
    public class SingularMatrixException : Exception
    {
        public SingularMatrixException()
            : base("матрица вырождена (det A = 0), система не имеет единственного решения")
        {
        }

        public SingularMatrixException(string message) : base(message)
        {
        }
    }
}
