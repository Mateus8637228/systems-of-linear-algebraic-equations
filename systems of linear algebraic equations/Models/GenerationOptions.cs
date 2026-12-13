namespace systems_of_linear_algebraic_equations.Models
{
    /// <summary>
    /// Параметры случайной генерации матрицы A и вектора B.
    /// </summary>
    public sealed class GenerationOptions
    {
        public int Size { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public bool IntegersOnly { get; set; }
    }
}
