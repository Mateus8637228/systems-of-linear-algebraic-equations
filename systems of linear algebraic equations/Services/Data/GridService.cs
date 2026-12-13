using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using systems_of_linear_algebraic_equations.Models;
using systems_of_linear_algebraic_equations.Services.Validation;

namespace systems_of_linear_algebraic_equations.Services.Data
{
    /// <summary>
    /// Работа с DataGridView: построение сетки A|B, сохранение значений при изменении N,
    /// парсинг и подсветка ошибок, вставка из буфера обмена (Ctrl+V), вывод результатов.
    /// </summary>
    public static class GridService
    {
        public static readonly Color VectorBBackColor = Color.AliceBlue;
        public static readonly Color ErrorBackColor = Color.MistyRose;

        /// <summary>Включает DoubleBuffered для плавной прокрутки при N = 50.</summary>
        public static void EnableDoubleBuffering(DataGridView grid)
        {
            if (grid == null) return;
            PropertyInfo prop = typeof(DataGridView).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null)
                prop.SetValue(grid, true, null);
        }

        /// <summary>
        /// Перестраивает таблицу ввода под размерность N (столбцы a1..aN и B),
        /// сохраняя ранее введённые значения в пересекающейся области.
        /// </summary>
        public static void ResizeInputGrid(DataGridView grid, int newSize)
        {
            int oldRows = grid.RowCount;
            int oldN = grid.ColumnCount > 0 ? grid.ColumnCount - 1 : 0;

            string[,] savedA = null;
            string[] savedB = null;
            if (oldRows > 0 && oldN > 0)
            {
                savedA = new string[oldRows, oldN];
                savedB = new string[oldRows];
                for (int i = 0; i < oldRows; i++)
                {
                    for (int j = 0; j < oldN; j++)
                        savedA[i, j] = Convert.ToString(grid.Rows[i].Cells[j].Value);
                    savedB[i] = Convert.ToString(grid.Rows[i].Cells[oldN].Value);
                }
            }

            grid.SuspendLayout();
            try
            {
                grid.Rows.Clear();
                grid.Columns.Clear();

                for (int j = 0; j < newSize; j++)
                {
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = "colA" + (j + 1),
                        HeaderText = "a" + (j + 1),
                        Width = 68,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    };
                    if (j == newSize - 1)
                        col.DividerWidth = 3;
                    grid.Columns.Add(col);
                }

                var colB = new DataGridViewTextBoxColumn
                {
                    Name = "colB",
                    HeaderText = "B",
                    Width = 76,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                colB.DefaultCellStyle.BackColor = VectorBBackColor;
                grid.Columns.Add(colB);

                grid.RowCount = newSize;
                for (int i = 0; i < newSize; i++)
                {
                    grid.Rows[i].HeaderCell.Value = (i + 1).ToString(CultureInfo.InvariantCulture);
                    for (int j = 0; j < newSize; j++)
                    {
                        if (savedA != null && i < oldRows && j < oldN)
                            grid.Rows[i].Cells[j].Value = savedA[i, j];
                        else
                            grid.Rows[i].Cells[j].Value = "0";
                    }

                    if (savedB != null && i < oldRows)
                        grid.Rows[i].Cells[newSize].Value = savedB[i];
                    else
                        grid.Rows[i].Cells[newSize].Value = "0";
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        /// <summary>Заполняет таблицу ввода из объекта SlaeSystem.</summary>
        public static void PopulateInputGrid(DataGridView grid, SlaeSystem system)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));

            int n = system.Size;
            grid.SuspendLayout();
            try
            {
                if (grid.RowCount != n || grid.ColumnCount != n + 1)
                    ResizeInputGrid(grid, n);

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        DataGridViewCell cell = grid.Rows[i].Cells[j];
                        cell.Value = system.MatrixA[i, j].ToString("G15", CultureInfo.CurrentCulture);
                        ClearCellError(cell, false);
                    }

                    DataGridViewCell bCell = grid.Rows[i].Cells[n];
                    bCell.Value = system.VectorB[i].ToString("G15", CultureInfo.CurrentCulture);
                    ClearCellError(bCell, true);
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        /// <summary>Очищает все ячейки таблицы ввода.</summary>
        public static void ClearInputGrid(DataGridView grid)
        {
            int n = grid.RowCount;
            int lastCol = grid.ColumnCount - 1;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= lastCol; j++)
                {
                    DataGridViewCell cell = grid.Rows[i].Cells[j];
                    cell.Value = string.Empty;
                    ClearCellError(cell, j == lastCol);
                }
            }
        }

        /// <summary>Валидирует одну ячейку таблицы ввода и обновляет её подсветку.</summary>
        public static bool ValidateCell(DataGridView grid, int rowIndex, int colIndex)
        {
            if (rowIndex < 0 || colIndex < 0 || rowIndex >= grid.RowCount || colIndex >= grid.ColumnCount)
                return true;

            DataGridViewCell cell = grid.Rows[rowIndex].Cells[colIndex];
            bool isB = colIndex == grid.ColumnCount - 1;
            string raw = Convert.ToString(cell.Value);

            double parsed;
            string error;
            if (InputValidator.TryParseDouble(raw, out parsed, out error))
            {
                ClearCellError(cell, isB);
                return true;
            }

            SetCellError(cell, error);
            return false;
        }

        /// <summary>
        /// Считывает систему из таблицы ввода, подсвечивая все некорректные ячейки.
        /// Возвращает true при успехе, иначе false и описание первой ошибки.
        /// </summary>
        public static bool TryReadSystem(DataGridView grid, out SlaeSystem system, out string firstError)
        {
            system = null;
            firstError = null;

            int n = grid.RowCount;
            if (grid.ColumnCount != n + 1)
            {
                firstError = "Некорректная структура таблицы входных данных.";
                return false;
            }

            string sizeError;
            if (!InputValidator.ValidateSize(n, out sizeError))
            {
                firstError = sizeError;
                return false;
            }

            var a = new double[n, n];
            var b = new double[n];
            bool hasErrors = false;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    DataGridViewCell cell = grid.Rows[i].Cells[j];
                    double val;
                    string err;
                    if (!InputValidator.TryParseDouble(Convert.ToString(cell.Value), out val, out err))
                    {
                        SetCellError(cell, err);
                        if (!hasErrors)
                        {
                            firstError = string.Format(
                                "Некорректное значение в матрице A [строка {0}, столбец {1}]: {2}",
                                i + 1, j + 1, err);
                            hasErrors = true;
                        }
                    }
                    else
                    {
                        ClearCellError(cell, false);
                        a[i, j] = val;
                    }
                }

                DataGridViewCell bCell = grid.Rows[i].Cells[n];
                double bVal;
                string bErr;
                if (!InputValidator.TryParseDouble(Convert.ToString(bCell.Value), out bVal, out bErr))
                {
                    SetCellError(bCell, bErr);
                    if (!hasErrors)
                    {
                        firstError = string.Format(
                            "Некорректное значение в векторе B [строка {0}]: {1}",
                            i + 1, bErr);
                        hasErrors = true;
                    }
                }
                else
                {
                    ClearCellError(bCell, true);
                    b[i] = bVal;
                }
            }

            if (hasErrors)
                return false;

            system = new SlaeSystem(a, b);
            return true;
        }

        /// <summary>
        /// Вставляет табличные данные из буфера обмена (разделители: табуляция, точка с запятой, пробел),
        /// начиная с текущей выделенной ячейки.
        /// </summary>
        public static void PasteFromClipboard(DataGridView grid)
        {
            if (grid == null || !Clipboard.ContainsText()) return;
            string text = Clipboard.GetText();
            if (string.IsNullOrEmpty(text)) return;

            int startRow = grid.CurrentCell != null ? grid.CurrentCell.RowIndex : 0;
            int startCol = grid.CurrentCell != null ? grid.CurrentCell.ColumnIndex : 0;

            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            int lineCount = lines.Length;
            while (lineCount > 0 && string.IsNullOrWhiteSpace(lines[lineCount - 1]))
                lineCount--;

            for (int r = 0; r < lineCount; r++)
            {
                int targetRow = startRow + r;
                if (targetRow >= grid.RowCount) break;

                string[] parts = lines[r].Split(new[] { '\t', ';' }, StringSplitOptions.None);
                for (int c = 0; c < parts.Length; c++)
                {
                    int targetCol = startCol + c;
                    if (targetCol >= grid.ColumnCount) break;

                    grid.Rows[targetRow].Cells[targetCol].Value = parts[c].Trim();
                    ValidateCell(grid, targetRow, targetCol);
                }
            }
        }

        /// <summary>
        /// Инициализирует таблицу вектора X под размерность N и выбранные методы.
        /// </summary>
        public static void PrepareResultGrid(DataGridView grid, int size, IList<string> methodNames)
        {
            grid.SuspendLayout();
            try
            {
                grid.Rows.Clear();
                grid.Columns.Clear();

                for (int i = 0; i < methodNames.Count; i++)
                {
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = "colX_" + i,
                        HeaderText = methodNames[i],
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                        MinimumWidth = 95,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        ReadOnly = true
                    };
                    grid.Columns.Add(col);
                }

                grid.RowCount = size;
                for (int i = 0; i < size; i++)
                {
                    grid.Rows[i].HeaderCell.Value = "x" + (i + 1);
                    for (int j = 0; j < methodNames.Count; j++)
                        grid.Rows[i].Cells[j].Value = "…";
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        /// <summary>Заполняет столбец одного метода в таблице вектора X.</summary>
        public static void SetResultColumn(DataGridView grid, int colIndex, SolveResult result, string numberFormat)
        {
            if (colIndex < 0 || colIndex >= grid.ColumnCount) return;

            for (int i = 0; i < grid.RowCount; i++)
            {
                DataGridViewCell cell = grid.Rows[i].Cells[colIndex];
                if (result.IsSuccess && result.VectorX != null && i < result.VectorX.Length)
                {
                    double v = result.VectorX[i];
                    cell.Value = v.ToString(numberFormat, CultureInfo.CurrentCulture);
                    cell.ToolTipText = v.ToString("G17", CultureInfo.CurrentCulture);
                    cell.Style.BackColor = grid.DefaultCellStyle.BackColor;
                }
                else
                {
                    cell.Value = "—";
                    cell.ToolTipText = result.StatusText;
                    cell.Style.BackColor = result.Status == SolveStatus.Error
                        ? ErrorBackColor
                        : grid.DefaultCellStyle.BackColor;
                }
            }
        }

        /// <summary>Инициализирует таблицу статистики (время и невязка) для выбранных методов.</summary>
        public static void PrepareBenchmarkGrid(DataGridView grid, IList<string> methodNames)
        {
            grid.SuspendLayout();
            try
            {
                grid.Rows.Clear();
                if (grid.Columns.Count == 0)
                {
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "colMethod",
                        HeaderText = "Метод",
                        Width = 115,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        ReadOnly = true
                    });
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "colStatus",
                        HeaderText = "Статус",
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                        MinimumWidth = 110,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        ReadOnly = true
                    });
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "colTime",
                        HeaderText = "Время (мс)",
                        Width = 88,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        ReadOnly = true
                    });
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "colResidual",
                        HeaderText = "Макс. невязка",
                        Width = 105,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        ReadOnly = true
                    });
                }

                for (int i = 0; i < methodNames.Count; i++)
                {
                    grid.Rows.Add(methodNames[i], "Выполняется…", "—", "—");
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }

        /// <summary>Обновляет строку статистики для завершившегося метода.</summary>
        public static void UpdateBenchmarkRow(DataGridView grid, int rowIndex, SolveResult result)
        {
            if (rowIndex < 0 || rowIndex >= grid.RowCount) return;

            DataGridViewRow row = grid.Rows[rowIndex];
            row.Cells[0].Value = result.MethodName;
            row.Cells[1].Value = result.StatusText;
            row.Cells[2].Value = result.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.CurrentCulture);
            row.Cells[3].Value = result.IsSuccess
                ? result.MaxResidual.ToString("E2", CultureInfo.CurrentCulture)
                : "—";

            row.DefaultCellStyle.BackColor = result.Status == SolveStatus.Error
                ? ErrorBackColor
                : grid.DefaultCellStyle.BackColor;
        }

        private static void SetCellError(DataGridViewCell cell, string error)
        {
            cell.Style.BackColor = ErrorBackColor;
            cell.ErrorText = error;
        }

        private static void ClearCellError(DataGridViewCell cell, bool isB)
        {
            cell.Style.BackColor = isB ? VectorBBackColor : Color.Empty;
            cell.ErrorText = string.Empty;
        }
    }
}
