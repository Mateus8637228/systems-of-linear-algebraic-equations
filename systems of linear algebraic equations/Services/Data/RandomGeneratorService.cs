using System;
using systems_of_linear_algebraic_equations.Models;
using systems_of_linear_algebraic_equations.Services.Validation;

namespace systems_of_linear_algebraic_equations.Services.Data
{
    /// <summary>
    /// Генератор случайных коэффициентов матрицы A и вектора B.
    /// </summary>
    public sealed class RandomGeneratorService
    {
        private readonly Random _random;

        public RandomGeneratorService()
        {
            _random = new Random();
        }

        public RandomGeneratorService(int seed)
        {
            _random = new Random(seed);
        }

        public SlaeSystem Generate(GenerationOptions options)
        {
            string error;
            if (!InputValidator.ValidateGenerationOptions(options, out error))
                throw new ArgumentException(error);

            int n = options.Size;
            var matrixA = new double[n, n];
            var vectorB = new double[n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    matrixA[i, j] = NextValue(options);

                vectorB[i] = NextValue(options);
            }

            return new SlaeSystem(matrixA, vectorB);
        }

        private double NextValue(GenerationOptions options)
        {
            if (options.IntegersOnly)
            {
                int minInt = (int)Math.Ceiling(options.MinValue);
                int maxInt = (int)Math.Floor(options.MaxValue);
                if (maxInt < int.MaxValue)
                    return _random.Next(minInt, maxInt + 1);
                return _random.Next(minInt, maxInt);
            }

            double val = options.MinValue + _random.NextDouble() * (options.MaxValue - options.MinValue);
            return Math.Round(val, 2);
        }
    }
}
