using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using systems_of_linear_algebraic_equations.Models;
using systems_of_linear_algebraic_equations.Services.Validation;

namespace systems_of_linear_algebraic_equations.Services.Data
{
    /// <summary>
    /// Импорт и экспорт СЛАУ (A, B, X и таблица времени) в формате .xlsx через ClosedXML.
    /// Не требует установленного Microsoft Excel.
    /// </summary>
    public sealed class ExcelDataService
    {
        /// <summary>Импорт матрицы A и вектора B с первого (или указанного) листа файла .xlsx.</summary>
        public SlaeSystem Import(string filePath, string sheetName = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Не указан путь к файлу Excel.");
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл Excel не найден.", filePath);

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                return ImportFromStream(stream, sheetName);
            }
        }

        /// <summary>Импорт матрицы A и вектора B из потока .xlsx (используется также для Google Таблиц).</summary>
        public SlaeSystem ImportFromStream(Stream stream, string sheetName = null)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            using (var workbook = new XLWorkbook(stream))
            {
                IXLWorksheet sheet = ResolveWorksheet(workbook, sheetName);
                return ReadSystemFromWorksheet(sheet);
            }
        }

        /// <summary>
        /// Экспорт матрицы A, вектора B, всех рассчитанных векторов X и статистики времени
        /// на новый лист существующего или нового файла .xlsx.
        /// Возвращает имя созданного листа.
        /// </summary>
        public string Export(string filePath, SlaeSystem system, IList<SolveResult> results)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Не указан путь для сохранения файла Excel.");
            if (system == null)
                throw new ArgumentNullException(nameof(system));

            XLWorkbook workbook = File.Exists(filePath)
                ? new XLWorkbook(filePath)
                : new XLWorkbook();

            using (workbook)
            {
                string sheetName = BuildUniqueSheetName(workbook, "SLAE_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                IXLWorksheet ws = workbook.Worksheets.Add(sheetName);
                WriteExportSheet(ws, system, results ?? new List<SolveResult>());
                workbook.SaveAs(filePath);
                return sheetName;
            }
        }

        private static IXLWorksheet ResolveWorksheet(XLWorkbook workbook, string sheetName)
        {
            if (!workbook.Worksheets.Any())
                throw new InvalidOperationException("Книга Excel не содержит ни одного листа.");

            if (string.IsNullOrWhiteSpace(sheetName))
                return workbook.Worksheets.First();

            IXLWorksheet sheet;
            if (!workbook.Worksheets.TryGetWorksheet(sheetName.Trim(), out sheet))
                throw new InvalidOperationException(
                    string.Format("Лист «{0}» не найден в файле Excel.", sheetName.Trim()));
            return sheet;
        }

        private static SlaeSystem ReadSystemFromWorksheet(IXLWorksheet ws)
        {
            IXLRange used = ws.RangeUsed();
            if (used == null)
                throw new InvalidOperationException("Лист Excel пуст.");

            int firstRow = used.FirstRow().RowNumber();
            int lastRow = used.LastRow().RowNumber();
            int firstCol = used.FirstColumn().ColumnNumber();
            int lastCol = used.LastColumn().ColumnNumber();

            // Ищем начало числового блока A|B: пропускаем текстовые заголовки сверху и слева.
            int dataStartRow = firstRow;
            int dataStartCol = firstCol;

            if (IsHeaderRow(ws, dataStartRow, firstCol, lastCol))
                dataStartRow++;

            if (dataStartRow > lastRow)
                throw new InvalidOperationException("На листе не найдено числовых данных.");

            if (IsHeaderColumn(ws, dataStartCol, dataStartRow, lastRow))
                dataStartCol++;

            if (dataStartCol > lastCol)
                throw new InvalidOperationException("На листе не найдено числовых данных.");

            // Считаем количество подряд идущих непустых числовых строк (чтобы отсечь нижнюю таблицу статистики при реимпорте).
            int n = 0;
            for (int r = dataStartRow; r <= lastRow; r++)
            {
                if (IsRowEmpty(ws, r, dataStartCol, lastCol))
                    break;
                double dummy;
                if (!TryReadCellDouble(ws.Cell(r, dataStartCol), out dummy))
                    break;
                n++;
            }

            string sizeErr;
            if (!InputValidator.ValidateSize(n, out sizeErr))
            {
                throw new InvalidOperationException(
                    string.Format("Обнаружено строк данных: {0}. {1}", n, sizeErr));
            }

            int availableCols = lastCol - dataStartCol + 1;
            if (availableCols < n + 1)
            {
                throw new InvalidOperationException(
                    string.Format(
                        "Недостаточно столбцов: для матрицы {0}×{0} и вектора B требуется минимум {1} столбцов, найдено {2}.",
                        n, n + 1, availableCols));
            }

            var a = new double[n, n];
            var b = new double[n];

            for (int i = 0; i < n; i++)
            {
                int r = dataStartRow + i;
                for (int j = 0; j < n; j++)
                {
                    int c = dataStartCol + j;
                    double val;
                    if (!TryReadCellDouble(ws.Cell(r, c), out val))
                    {
                        throw new InvalidOperationException(
                            string.Format("Некорректное числовое значение в ячейке {0} (матрица A [{1}, {2}]).",
                                ws.Cell(r, c).Address.ToStringRelative(), i + 1, j + 1));
                    }
                    a[i, j] = val;
                }

                int bCol = dataStartCol + n;
                double bVal;
                if (!TryReadCellDouble(ws.Cell(r, bCol), out bVal))
                {
                    throw new InvalidOperationException(
                        string.Format("Некорректное числовое значение в ячейке {0} (вектор B [{1}]).",
                            ws.Cell(r, bCol).Address.ToStringRelative(), i + 1));
                }
                b[i] = bVal;
            }

            return new SlaeSystem(a, b);
        }

        private static bool IsHeaderRow(IXLWorksheet ws, int row, int firstCol, int lastCol)
        {
            int nonEmpty = 0;
            int numeric = 0;
            for (int c = firstCol; c <= lastCol; c++)
            {
                IXLCell cell = ws.Cell(row, c);
                if (cell.IsEmpty()) continue;
                nonEmpty++;
                double dummy;
                if (TryReadCellDouble(cell, out dummy)) numeric++;
            }
            return nonEmpty > 0 && numeric == 0;
        }

        private static bool IsHeaderColumn(IXLWorksheet ws, int col, int firstRow, int lastRow)
        {
            int nonEmpty = 0;
            int numeric = 0;
            int checkRows = Math.Min(lastRow, firstRow + 5);
            for (int r = firstRow; r <= checkRows; r++)
            {
                IXLCell cell = ws.Cell(r, col);
                if (cell.IsEmpty()) continue;
                nonEmpty++;
                double dummy;
                if (TryReadCellDouble(cell, out dummy)) numeric++;
            }
            return nonEmpty > 0 && numeric == 0;
        }

        private static bool IsRowEmpty(IXLWorksheet ws, int row, int firstCol, int lastCol)
        {
            for (int c = firstCol; c <= lastCol; c++)
            {
                if (!ws.Cell(row, c).IsEmpty())
                    return false;
            }
            return true;
        }

        private static bool TryReadCellDouble(IXLCell cell, out double value)
        {
            value = 0.0;
            if (cell == null || cell.IsEmpty()) return false;

            if (cell.DataType == XLDataType.Number)
            {
                value = cell.GetDouble();
                return !double.IsNaN(value) && !double.IsInfinity(value);
            }

            string text = cell.GetFormattedString();
            string err;
            return InputValidator.TryParseDouble(text, out value, out err);
        }

        private static void WriteExportSheet(IXLWorksheet ws, SlaeSystem system, IList<SolveResult> results)
        {
            int n = system.Size;

            // Строка 1: заголовки a1..aN, B, (пустой разделитель), X по каждому методу.
            for (int j = 0; j < n; j++)
                ws.Cell(1, j + 1).Value = "a" + (j + 1);

            int bCol = n + 1;
            ws.Cell(1, bCol).Value = "B";

            int xStartCol = n + 3;
            for (int m = 0; m < results.Count; m++)
                ws.Cell(1, xStartCol + m).Value = "X (" + results[m].MethodName + ")";

            // Стиль заголовков
            int lastHeaderCol = results.Count > 0 ? xStartCol + results.Count - 1 : bCol;
            IXLRange headerRange = ws.Range(1, 1, 1, lastHeaderCol);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;

            // Блок A, B и X
            for (int i = 0; i < n; i++)
            {
                int row = i + 2;
                for (int j = 0; j < n; j++)
                    ws.Cell(row, j + 1).Value = system.MatrixA[i, j];

                ws.Cell(row, bCol).Value = system.VectorB[i];
                ws.Cell(row, bCol).Style.Fill.BackgroundColor = XLColor.AliceBlue;

                for (int m = 0; m < results.Count; m++)
                {
                    SolveResult res = results[m];
                    IXLCell xCell = ws.Cell(row, xStartCol + m);
                    if (res.IsSuccess && res.VectorX != null && i < res.VectorX.Length)
                        xCell.Value = res.VectorX[i];
                    else
                        xCell.Value = "—";
                }
            }

            // Таблица статистики ниже с отступом в 2 пустые строки (чтобы обратный импорт легко отсек её).
            if (results.Count > 0)
            {
                int statHeaderRow = n + 4;
                ws.Cell(statHeaderRow, 1).Value = "Метод";
                ws.Cell(statHeaderRow, 2).Value = "Статус";
                ws.Cell(statHeaderRow, 3).Value = "Время (мс)";
                ws.Cell(statHeaderRow, 4).Value = "Макс. невязка |AX+B|";

                IXLRange statHeader = ws.Range(statHeaderRow, 1, statHeaderRow, 4);
                statHeader.Style.Font.Bold = true;
                statHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

                for (int m = 0; m < results.Count; m++)
                {
                    int r = statHeaderRow + 1 + m;
                    SolveResult res = results[m];
                    ws.Cell(r, 1).Value = res.MethodName;
                    ws.Cell(r, 2).Value = res.StatusText;
                    ws.Cell(r, 3).Value = Math.Round(res.Elapsed.TotalMilliseconds, 3);
                    if (res.IsSuccess)
                        ws.Cell(r, 4).Value = res.MaxResidual;
                    else
                        ws.Cell(r, 4).Value = "—";
                }
            }

            ws.Columns().AdjustToContents();
        }

        private static string BuildUniqueSheetName(XLWorkbook workbook, string baseName)
        {
            if (baseName.Length > 31) baseName = baseName.Substring(0, 31);
            string candidate = baseName;
            int suffix = 1;
            while (workbook.Worksheets.Any(w => string.Equals(w.Name, candidate, StringComparison.OrdinalIgnoreCase)))
            {
                string s = "_" + suffix++;
                candidate = baseName.Substring(0, Math.Min(baseName.Length, 31 - s.Length)) + s;
            }
            return candidate;
        }
    }
}
