using System;

namespace systems_of_linear_algebraic_equations.Models
{
    public enum SolveStatus
    {
        Success,
        Error,
        Cancelled
    }

    /// <summary>
    /// Результат работы одного метода решения СЛАУ.
    /// </summary>
    public sealed class SolveResult
    {
        public string MethodName { get; set; }
        public SolveStatus Status { get; set; }
        public double[] VectorX { get; set; }
        public TimeSpan Elapsed { get; set; }
        public double MaxResidual { get; set; }
        public string ErrorMessage { get; set; }

        public bool IsSuccess
        {
            get { return Status == SolveStatus.Success; }
        }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case SolveStatus.Success: return "Успешно";
                    case SolveStatus.Cancelled: return "Отменён";
                    default: return "Ошибка: " + ErrorMessage;
                }
            }
        }
    }
}
