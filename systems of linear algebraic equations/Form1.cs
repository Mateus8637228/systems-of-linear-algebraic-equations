using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using systems_of_linear_algebraic_equations.Forms;
using systems_of_linear_algebraic_equations.Models;
using systems_of_linear_algebraic_equations.Services.Data;
using systems_of_linear_algebraic_equations.Services.Solvers;
using systems_of_linear_algebraic_equations.Services.Validation;

namespace systems_of_linear_algebraic_equations
{
    public partial class Form1 : Form
    {
        private readonly ISlaeSolver _gaussSolver = new GaussSolver();
        private readonly ISlaeSolver _gaussJordanSolver = new GaussJordanSolver();
        private readonly ISlaeSolver _cramerSolver = new CramerSolver();

        private readonly RandomGeneratorService _generator = new RandomGeneratorService();
        private readonly ExcelDataService _excelService = new ExcelDataService();
        private readonly GoogleSheetsDataService _googleService;

        private readonly List<SolveResult> _lastResults = new List<SolveResult>();
        private CancellationTokenSource _cts;
        private bool _isBusy;
        private bool _suppressSizeEvent;
        private string _numberFormat = "F6";

        private string _lastGoogleUrl = string.Empty;
        private string _lastCredentialsPath = string.Empty;

        public Form1()
        {
            InitializeComponent();
            _googleService = new GoogleSheetsDataService(_excelService);

            GridService.EnableDoubleBuffering(dgvInput);
            GridService.EnableDoubleBuffering(dgvVectorX);
            GridService.EnableDoubleBuffering(dgvBenchmark);

            GridService.ResizeInputGrid(dgvInput, (int)numSize.Value);
        }

        #region События таблицы и параметров

        private void numSize_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressSizeEvent) return;
            GridService.ResizeInputGrid(dgvInput, (int)numSize.Value);
            ClearResults();
            SetStatus("Размерность изменена на " + numSize.Value + "×" + numSize.Value + ".");
        }

        private void dgvInput_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            GridService.ValidateCell(dgvInput, e.RowIndex, e.ColumnIndex);
        }

        private void dgvInput_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox tb = e.Control as TextBox;
            if (tb != null)
            {
                tb.KeyPress -= DgvInputTextBox_KeyPress;
                tb.KeyPress += DgvInputTextBox_KeyPress;
            }
        }

        /// <summary>
        /// Не позволяет вводить с клавиатуры буквы, пробелы и недопустимые символы в ячейки матрицы A и вектора B.
        /// Разрешены: цифры, управляющие клавиши (Backspace, Ctrl+C/V/X/A), одна точка или запятая,
        /// знак '-' / '+' в начале или сразу после 'e'/'E', и один символ 'e'/'E' после цифры.
        /// </summary>
        private void DgvInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            TextBox tb = sender as TextBox;
            string current = tb != null ? tb.Text : string.Empty;
            int selStart = tb != null ? tb.SelectionStart : current.Length;
            int selLen = tb != null ? tb.SelectionLength : 0;

            // Текст, который останется после замены выделенного фрагмента
            string remaining = current.Remove(selStart, selLen);
            char ch = e.KeyChar;

            if (ch == '.' || ch == ',')
            {
                // Разделитель допустим один раз и только до 'e'/'E'
                int expIndex = remaining.IndexOfAny(new[] { 'e', 'E' });
                bool alreadyHasSep = remaining.IndexOf('.') >= 0 || remaining.IndexOf(',') >= 0;
                if (alreadyHasSep || (expIndex >= 0 && selStart > expIndex))
                    e.Handled = true;
                return;
            }

            if (ch == '-' || ch == '+')
            {
                // Знак допустим только в самом начале или сразу после 'e'/'E'
                bool atStart = selStart == 0 && !(remaining.Length > 0 && (remaining[0] == '-' || remaining[0] == '+'));
                bool afterExp = selStart > 0 && selStart <= current.Length &&
                                (current[selStart - 1] == 'e' || current[selStart - 1] == 'E');
                if (!atStart && !afterExp)
                    e.Handled = true;
                return;
            }

            if (ch == 'e' || ch == 'E')
            {
                // Экспонента допустима один раз и только если слева уже есть цифра
                bool alreadyHasExp = remaining.IndexOfAny(new[] { 'e', 'E' }) >= 0;
                bool hasDigitBefore = false;
                for (int i = 0; i < selStart && i < current.Length; i++)
                {
                    if (char.IsDigit(current[i])) { hasDigitBefore = true; break; }
                }
                if (alreadyHasExp || !hasDigitBefore)
                    e.Handled = true;
                return;
            }

            // Все остальные символы (буквы, пробелы, спецсимволы) блокируются
            e.Handled = true;
        }

        private void dgvInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V && !_isBusy)
            {
                GridService.PasteFromClipboard(dgvInput);
                e.Handled = true;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }

        #endregion

        #region Меню «Данные»

        private void mnuGenerate_Click(object sender, EventArgs e)
        {
            var options = new GenerationOptions
            {
                Size = (int)numSize.Value,
                MinValue = (double)numMin.Value,
                MaxValue = (double)numMax.Value,
                IntegersOnly = chkIntegersOnly.Checked
            };

            string err;
            if (!InputValidator.ValidateGenerationOptions(options, out err))
            {
                MessageBox.Show(this, err, "Ошибка параметров генерации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SlaeSystem system = _generator.Generate(options);
            GridService.PopulateInputGrid(dgvInput, system);
            ClearResults();
            SetStatus(string.Format("Сгенерирована система {0}×{0} в диапазоне [{1}; {2}].",
                options.Size, options.MinValue, options.MaxValue));
        }

        private void mnuClear_Click(object sender, EventArgs e)
        {
            GridService.ClearInputGrid(dgvInput);
            ClearResults();
            SetStatus("Таблицы очищены.");
        }

        #endregion

        #region Меню «Расчёт»

        private async void mnuSolveGauss_Click(object sender, EventArgs e)
        {
            await RunSolversAsync(new[] { _gaussSolver });
        }

        private async void mnuSolveGaussJordan_Click(object sender, EventArgs e)
        {
            await RunSolversAsync(new[] { _gaussJordanSolver });
        }

        private async void mnuSolveCramer_Click(object sender, EventArgs e)
        {
            await RunSolversAsync(new[] { _cramerSolver });
        }

        private async void mnuSolveAll_Click(object sender, EventArgs e)
        {
            await RunSolversAsync(new[] { _gaussSolver, _gaussJordanSolver, _cramerSolver });
        }

        private void mnuStop_Click(object sender, EventArgs e)
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                SetStatus("Остановка расчёта…");
                _cts.Cancel();
            }
        }

        private async Task RunSolversAsync(IList<ISlaeSolver> solvers)
        {
            if (_isBusy) return;

            dgvInput.EndEdit();

            SlaeSystem system;
            string error;
            if (!GridService.TryReadSystem(dgvInput, out system, out error))
            {
                MessageBox.Show(this, error, "Некорректные входные данные",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus("Обнаружены ошибки во входных данных.");
                return;
            }

            List<string> methodNames = solvers.Select(s => s.Name).ToList();
            GridService.PrepareResultGrid(dgvVectorX, system.Size, methodNames);
            GridService.PrepareBenchmarkGrid(dgvBenchmark, methodNames);

            _lastResults.Clear();
            var orderedResults = new SolveResult[solvers.Count];

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            SetBusy(true, "Выполняется расчёт…");

            try
            {
                var taskMap = new Dictionary<Task<SolveResult>, int>();
                for (int i = 0; i < solvers.Count; i++)
                {
                    Task<SolveResult> task = solvers[i].SolveAsync(system, token);
                    taskMap[task] = i;
                }

                int completed = 0;
                while (taskMap.Count > 0)
                {
                    Task<SolveResult> finished = await Task.WhenAny(taskMap.Keys);
                    int index = taskMap[finished];
                    taskMap.Remove(finished);

                    SolveResult res = await finished;
                    orderedResults[index] = res;
                    completed++;

                    GridService.SetResultColumn(dgvVectorX, index, res, _numberFormat);
                    GridService.UpdateBenchmarkRow(dgvBenchmark, index, res);
                    SetStatus(string.Format("Завершено методов: {0} из {1} ({2}).",
                        completed, solvers.Count, res.MethodName));
                }

                for (int i = 0; i < orderedResults.Length; i++)
                {
                    if (orderedResults[i] != null)
                        _lastResults.Add(orderedResults[i]);
                }

                SolveResult firstError = _lastResults.FirstOrDefault(r => r.Status == SolveStatus.Error);
                bool anyCancelled = _lastResults.Any(r => r.Status == SolveStatus.Cancelled);

                if (anyCancelled)
                {
                    SetStatus("Расчёт остановлен пользователем.");
                }
                else if (firstError != null)
                {
                    SetStatus("Расчёт завершён с ошибкой: " + firstError.ErrorMessage);
                    MessageBox.Show(this,
                        "Не удалось найти единственное решение: " + firstError.ErrorMessage,
                        "Результат расчёта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    SetStatus("Расчёт успешно завершён.");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Ошибка расчёта: " + ex.Message);
                MessageBox.Show(this, "Ошибка при выполнении расчёта:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }
                SetBusy(false, null);
            }
        }

        #endregion

        #region Меню «Файл» (Excel и Google Таблицы)

        private async void mnuImportExcel_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Импорт СЛАУ из Excel";
                ofd.Filter = "Книга Excel (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
                if (ofd.ShowDialog(this) != DialogResult.OK)
                    return;

                string path = ofd.FileName;
                SetBusy(true, "Загрузка данных из Excel…");
                try
                {
                    SlaeSystem system = await Task.Run(() => _excelService.Import(path));
                    ApplyImportedSystem(system);
                    SetStatus("Импортировано из Excel: размерность " + system.Size + "×" + system.Size + ".");
                }
                catch (Exception ex)
                {
                    SetStatus("Ошибка импорта из Excel.");
                    MessageBox.Show(this, "Не удалось загрузить данные из Excel:\n" + ex.Message,
                        "Ошибка импорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false, null);
                }
            }
        }

        private async void mnuExportExcel_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            dgvInput.EndEdit();
            SlaeSystem system;
            string error;
            if (!GridService.TryReadSystem(dgvInput, out system, out error))
            {
                MessageBox.Show(this, error, "Некорректные данные для экспорта",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Экспорт в Excel (новый лист)";
                sfd.Filter = "Книга Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "SLAE_Result.xlsx";
                sfd.OverwritePrompt = false;
                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                string path = sfd.FileName;
                var resultsCopy = new List<SolveResult>(_lastResults);

                SetBusy(true, "Экспорт данных в Excel…");
                try
                {
                    string sheetName = await Task.Run(() => _excelService.Export(path, system, resultsCopy));
                    SetStatus("Экспорт в Excel завершён (лист «" + sheetName + "»).");
                    MessageBox.Show(this,
                        string.Format("Данные успешно экспортированы в файл:\n{0}\n\nСоздан новый лист: «{1}».",
                            path, sheetName),
                        "Экспорт в Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    SetStatus("Ошибка экспорта в Excel.");
                    MessageBox.Show(this, "Не удалось экспортировать в Excel:\n" + ex.Message,
                        "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false, null);
                }
            }
        }

        private async void mnuImportGoogle_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            using (var dlg = new GoogleSheetsDialog(false, _lastGoogleUrl, _lastCredentialsPath))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                _lastGoogleUrl = dlg.SpreadsheetUrlOrId;
                _lastCredentialsPath = dlg.CredentialsPath;

                _cts = new CancellationTokenSource();
                SetBusy(true, "Загрузка данных из Google Таблиц…");
                try
                {
                    SlaeSystem system = await _googleService.ImportAsync(
                        dlg.SpreadsheetUrlOrId,
                        dlg.SheetName,
                        dlg.CredentialsPath,
                        _cts.Token);

                    ApplyImportedSystem(system);
                    SetStatus("Импортировано из Google Таблиц: размерность " + system.Size + "×" + system.Size + ".");
                }
                catch (OperationCanceledException)
                {
                    SetStatus("Импорт из Google Таблиц отменён.");
                }
                catch (Exception ex)
                {
                    SetStatus("Ошибка импорта из Google Таблиц.");
                    MessageBox.Show(this, "Не удалось загрузить данные из Google Таблиц:\n" + ex.Message,
                        "Ошибка импорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (_cts != null) { _cts.Dispose(); _cts = null; }
                    SetBusy(false, null);
                }
            }
        }

        private async void mnuExportGoogle_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            dgvInput.EndEdit();
            SlaeSystem system;
            string error;
            if (!GridService.TryReadSystem(dgvInput, out system, out error))
            {
                MessageBox.Show(this, error, "Некорректные данные для экспорта",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new GoogleSheetsDialog(true, _lastGoogleUrl, _lastCredentialsPath))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                _lastGoogleUrl = dlg.SpreadsheetUrlOrId;
                _lastCredentialsPath = dlg.CredentialsPath;
                var resultsCopy = new List<SolveResult>(_lastResults);

                _cts = new CancellationTokenSource();
                SetBusy(true, "Экспорт в Google Таблицы…");
                try
                {
                    string sheetName = await _googleService.ExportAsync(
                        dlg.SpreadsheetUrlOrId,
                        dlg.SheetName,
                        dlg.CredentialsPath,
                        system,
                        resultsCopy,
                        _cts.Token);

                    SetStatus("Экспорт в Google Таблицы завершён (лист «" + sheetName + "»).");
                    MessageBox.Show(this,
                        string.Format("Данные успешно экспортированы в Google Таблицу на новый лист «{0}».", sheetName),
                        "Экспорт в Google Таблицы", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (OperationCanceledException)
                {
                    SetStatus("Экспорт в Google Таблицы отменён.");
                }
                catch (Exception ex)
                {
                    SetStatus("Ошибка экспорта в Google Таблицы.");
                    MessageBox.Show(this, "Не удалось экспортировать в Google Таблицы:\n" + ex.Message,
                        "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (_cts != null) { _cts.Dispose(); _cts = null; }
                    SetBusy(false, null);
                }
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Меню «Вид»

        private void mnuFormatF6_Click(object sender, EventArgs e)
        {
            ApplyNumberFormat("F6");
        }

        private void mnuFormatG10_Click(object sender, EventArgs e)
        {
            ApplyNumberFormat("G10");
        }

        private void ApplyNumberFormat(string format)
        {
            _numberFormat = format;
            mnuFormatF6.Checked = format == "F6";
            mnuFormatG10.Checked = format == "G10";

            for (int i = 0; i < _lastResults.Count && i < dgvVectorX.ColumnCount; i++)
                GridService.SetResultColumn(dgvVectorX, i, _lastResults[i], _numberFormat);
        }

        #endregion

        #region Вспомогательные методы UI

        private void ApplyImportedSystem(SlaeSystem system)
        {
            _suppressSizeEvent = true;
            try
            {
                numSize.Value = system.Size;
            }
            finally
            {
                _suppressSizeEvent = false;
            }

            GridService.PopulateInputGrid(dgvInput, system);
            ClearResults();
        }

        private void ClearResults()
        {
            _lastResults.Clear();
            dgvVectorX.Rows.Clear();
            dgvVectorX.Columns.Clear();
            dgvBenchmark.Rows.Clear();
        }

        private void SetBusy(bool busy, string statusText)
        {
            _isBusy = busy;
            prgStatus.Visible = busy;
            if (!string.IsNullOrEmpty(statusText))
                lblStatus.Text = statusText;

            mnuFile.Enabled = !busy;
            mnuData.Enabled = !busy;
            mnuSolveGauss.Enabled = !busy;
            mnuSolveGaussJordan.Enabled = !busy;
            mnuSolveCramer.Enabled = !busy;
            mnuSolveAll.Enabled = !busy;
            mnuStop.Enabled = busy && _cts != null;

            numSize.Enabled = !busy;
            numMin.Enabled = !busy;
            numMax.Enabled = !busy;
            chkIntegersOnly.Enabled = !busy;
            dgvInput.ReadOnly = busy;
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }

        #endregion
    }
}
