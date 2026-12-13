using System;
using System.Globalization;
using systems_of_linear_algebraic_equations.Models;

namespace systems_of_linear_algebraic_equations.Services.Validation
{
    /// <summary>
    /// Валидация пользовательского ввода (ячейки таблиц, размерность N, границы генерации).
    /// Поддерживает и точку '.', и запятую ',' как десятичный разделитель.
    /// </summary>
    public static class InputValidator
    {
        public static bool TryParseDouble(string raw, out double value, out string error)
        {
            value = 0.0;
            error = null;

            if (string.IsNullOrWhiteSpace(raw))
            {
                error = "Значение не может быть пустым.";
                return false;
            }

            string normalized = raw.Trim().Replace(',', '.');

            // Пробелы внутри числа (например, "1 4 1 45") запрещены.
            if (normalized.IndexOf(' ') >= 0 || normalized.IndexOf('\t') >= 0 || normalized.IndexOf('\u00A0') >= 0)
            {
                error = "Число не должно содержать пробелов.";
                return false;
            }

            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                error = "Ожидается число (например, -3.5 или 2,75).";
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                error = "Число выходит за допустимые пределы (NaN или ∞).";
                return false;
            }

            return true;
        }

        public static bool ValidateSize(int size, out string error)
        {
            if (size < SlaeSystem.MinSize || size > SlaeSystem.MaxSize)
            {
                error = string.Format(
                    "Размерность N должна находиться в диапазоне от {0} до {1}.",
                    SlaeSystem.MinSize, SlaeSystem.MaxSize);
                return false;
            }
            error = null;
            return true;
        }

        public static bool ValidateGenerationOptions(GenerationOptions options, out string error)
        {
            if (options == null)
            {
                error = "Не заданы параметры генерации.";
                return false;
            }

            if (!ValidateSize(options.Size, out error))
                return false;

            if (double.IsNaN(options.MinValue) || double.IsInfinity(options.MinValue) ||
                double.IsNaN(options.MaxValue) || double.IsInfinity(options.MaxValue))
            {
                error = "Границы генерации должны быть конечными числами.";
                return false;
            }

            if (options.MinValue >= options.MaxValue)
            {
                error = "Минимальное значение должно быть строго меньше максимального.";
                return false;
            }

            if (options.IntegersOnly && Math.Ceiling(options.MinValue) > Math.Floor(options.MaxValue))
            {
                error = "В заданном диапазоне нет ни одного целого числа.";
                return false;
            }

            error = null;
            return true;
        }
    }
}
