using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Google.Apis.Util.Store;
using systems_of_linear_algebraic_equations.Models;
using systems_of_linear_algebraic_equations.Services.Validation;

namespace systems_of_linear_algebraic_equations.Services.Data
{
    /// <summary>
    /// Импорт и экспорт СЛАУ в Google Таблицы.
    /// Импорт: по публичной ссылке (через export?format=xlsx + ClosedXML) либо через Google Sheets API v4 (OAuth2).
    /// Экспорт на новый лист: через Google Sheets API v4 (требуется credentials.json).
    /// </summary>
    public sealed class GoogleSheetsDataService
    {
        private const string ApplicationName = "SLAE Solver Lab6";
        private static readonly string[] Scopes = { SheetsService.Scope.Spreadsheets };
        private static readonly HttpClient SharedHttpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        private readonly ExcelDataService _excelService;

        public GoogleSheetsDataService(ExcelDataService excelService)
        {
            _excelService = excelService ?? throw new ArgumentNullException(nameof(excelService));
        }

        /// <summary>Извлекает SpreadsheetId из полной ссылки или возвращает переданный ID.</summary>
        public static string ExtractSpreadsheetId(string urlOrId)
        {
            if (string.IsNullOrWhiteSpace(urlOrId))
                throw new ArgumentException("Укажите ссылку или идентификатор Google Таблицы.");

            string trimmed = urlOrId.Trim();
            Match match = Regex.Match(trimmed, @"/spreadsheets/d/([a-zA-Z0-9\-_]+)");
            if (match.Success)
                return match.Groups[1].Value;

            if (Regex.IsMatch(trimmed, @"^[a-zA-Z0-9\-_]{15,}$"))
                return trimmed;

            throw new ArgumentException(
                "Не удалось распознать идентификатор Google Таблицы. Вставьте полную ссылку вида https://docs.google.com/spreadsheets/d/... или ID таблицы.");
        }

        /// <summary>Извлекает gid листа из ссылки, если он указан.</summary>
        public static string ExtractGid(string urlOrId)
        {
            if (string.IsNullOrWhiteSpace(urlOrId)) return null;
            Match match = Regex.Match(urlOrId, @"[#&?]gid=(\d+)");
            return match.Success ? match.Groups[1].Value : null;
        }

        /// <summary>
        /// Импорт СЛАУ из Google Таблицы.
        /// Если credentialsPath не указан — загружает публичную таблицу по ссылке без авторизации.
        /// </summary>
        public async Task<SlaeSystem> ImportAsync(
            string urlOrId,
            string sheetName,
            string credentialsPath,
            CancellationToken cancellationToken)
        {
            string spreadsheetId = ExtractSpreadsheetId(urlOrId);

            if (string.IsNullOrWhiteSpace(credentialsPath))
            {
                string gid = ExtractGid(urlOrId);
                return await ImportPublicAsync(spreadsheetId, gid, sheetName, cancellationToken).ConfigureAwait(false);
            }

            return await ImportViaApiAsync(spreadsheetId, sheetName, credentialsPath, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Экспорт матрицы A, вектора B, векторов X и статистики на новый лист Google Таблицы.
        /// Требует файл credentials.json (OAuth 2.0 Client ID для Desktop App).
        /// </summary>
        public async Task<string> ExportAsync(
            string urlOrId,
            string desiredSheetName,
            string credentialsPath,
            SlaeSystem system,
            IList<SolveResult> results,
            CancellationToken cancellationToken)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));

            string spreadsheetId = ExtractSpreadsheetId(urlOrId);
            ValidateCredentialsFile(credentialsPath);

            using (SheetsService service = await CreateSheetsServiceAsync(credentialsPath, cancellationToken).ConfigureAwait(false))
            {
                string sheetTitle = string.IsNullOrWhiteSpace(desiredSheetName)
                    ? "SLAE_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
                    : desiredSheetName.Trim();

                // 1. Создаём новый лист в книге
                var addSheetRequest = new BatchUpdateSpreadsheetRequest
                {
                    Requests = new List<Request>
                    {
                        new Request
                        {
                            AddSheet = new AddSheetRequest
                            {
                                Properties = new SheetProperties { Title = sheetTitle }
                            }
                        }
                    }
                };

                await service.Spreadsheets.BatchUpdate(addSheetRequest, spreadsheetId)
                    .ExecuteAsync(cancellationToken)
                    .ConfigureAwait(false);

                // 2. Формируем матрицу значений для записи
                IList<IList<object>> values = BuildExportValues(system, results ?? new List<SolveResult>());
                var body = new ValueRange { Values = values };
                string range = string.Format("'{0}'!A1", sheetTitle.Replace("'", "''"));

                SpreadsheetsResource.ValuesResource.UpdateRequest updateReq =
                    service.Spreadsheets.Values.Update(body, spreadsheetId, range);
                updateReq.ValueInputOption =
                    SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

                await updateReq.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                return sheetTitle;
            }
        }

        private async Task<SlaeSystem> ImportPublicAsync(
            string spreadsheetId,
            string gid,
            string sheetName,
            CancellationToken cancellationToken)
        {
            string url = string.Format("https://docs.google.com/spreadsheets/d/{0}/export?format=xlsx", spreadsheetId);
            if (!string.IsNullOrEmpty(gid))
                url += "&gid=" + gid;

            using (HttpResponseMessage response = await SharedHttpClient.GetAsync(url, cancellationToken).ConfigureAwait(false))
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        string.Format(
                            "Не удалось скачать Google Таблицу (HTTP {0}). Убедитесь, что доступ открыт по ссылке («Все, у кого есть ссылка — Читатель»), либо укажите credentials.json.",
                            (int)response.StatusCode));
                }

                byte[] bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                using (var ms = new MemoryStream(bytes))
                {
                    return _excelService.ImportFromStream(ms, sheetName);
                }
            }
        }

        private async Task<SlaeSystem> ImportViaApiAsync(
            string spreadsheetId,
            string sheetName,
            string credentialsPath,
            CancellationToken cancellationToken)
        {
            ValidateCredentialsFile(credentialsPath);

            using (SheetsService service = await CreateSheetsServiceAsync(credentialsPath, cancellationToken).ConfigureAwait(false))
            {
                string targetSheet = sheetName;
                if (string.IsNullOrWhiteSpace(targetSheet))
                {
                    Spreadsheet meta = await service.Spreadsheets.Get(spreadsheetId)
                        .ExecuteAsync(cancellationToken)
                        .ConfigureAwait(false);
                    Sheet first = meta.Sheets != null ? meta.Sheets.FirstOrDefault() : null;
                    if (first == null || first.Properties == null)
                        throw new InvalidOperationException("Google Таблица не содержит листов.");
                    targetSheet = first.Properties.Title;
                }

                string range = string.Format("'{0}'!A1:AZ60", targetSheet.Replace("'", "''"));
                ValueRange response = await service.Spreadsheets.Values.Get(spreadsheetId, range)
                    .ExecuteAsync(cancellationToken)
                    .ConfigureAwait(false);

                return ParseValueRange(response);
            }
        }

        private static SlaeSystem ParseValueRange(ValueRange range)
        {
            if (range == null || range.Values == null || range.Values.Count == 0)
                throw new InvalidOperationException("Лист Google Таблицы пуст.");

            IList<IList<object>> rows = range.Values;
            int startRow = 0;

            // Пропускаем текстовый заголовок в первой строке, если он есть.
            if (IsHeaderRow(rows[0]))
                startRow = 1;

            if (startRow >= rows.Count)
                throw new InvalidOperationException("На листе Google Таблицы не найдено числовых данных.");

            // Проверяем, не является ли первый столбец текстовыми заголовками строк.
            int startCol = 0;
            if (rows[startRow].Count > 0)
            {
                double dummy;
                string err;
                if (!InputValidator.TryParseDouble(Convert.ToString(rows[startRow][0]), out dummy, out err))
                    startCol = 1;
            }

            // Определяем размерность N по подряд идущим числовым строкам.
            int n = 0;
            for (int r = startRow; r < rows.Count; r++)
            {
                if (rows[r] == null || rows[r].Count <= startCol)
                    break;
                double dummy;
                string err;
                if (!InputValidator.TryParseDouble(Convert.ToString(rows[r][startCol]), out dummy, out err))
                    break;
                n++;
            }

            string sizeErr;
            if (!InputValidator.ValidateSize(n, out sizeErr))
                throw new InvalidOperationException(string.Format("Найдено строк данных: {0}. {1}", n, sizeErr));

            var a = new double[n, n];
            var b = new double[n];

            for (int i = 0; i < n; i++)
            {
                IList<object> row = rows[startRow + i];
                if (row.Count < startCol + n + 1)
                {
                    throw new InvalidOperationException(
                        string.Format("В строке {0} недостаточно столбцов (ожидается {1}).",
                            startRow + i + 1, startCol + n + 1));
                }

                for (int j = 0; j < n; j++)
                {
                    double val;
                    string err;
                    if (!InputValidator.TryParseDouble(Convert.ToString(row[startCol + j]), out val, out err))
                        throw new InvalidOperationException(
                            string.Format("Некорректное число в матрице A [{0}, {1}]: {2}", i + 1, j + 1, err));
                    a[i, j] = val;
                }

                double bVal;
                string bErr;
                if (!InputValidator.TryParseDouble(Convert.ToString(row[startCol + n]), out bVal, out bErr))
                    throw new InvalidOperationException(
                        string.Format("Некорректное число в векторе B [{0}]: {1}", i + 1, bErr));
                b[i] = bVal;
            }

            return new SlaeSystem(a, b);
        }

        private static bool IsHeaderRow(IList<object> row)
        {
            if (row == null || row.Count == 0) return false;
            int nonEmpty = 0;
            int numeric = 0;
            for (int i = 0; i < row.Count; i++)
            {
                string s = Convert.ToString(row[i]);
                if (string.IsNullOrWhiteSpace(s)) continue;
                nonEmpty++;
                double dummy;
                string err;
                if (InputValidator.TryParseDouble(s, out dummy, out err)) numeric++;
            }
            return nonEmpty > 0 && numeric == 0;
        }

        private static IList<IList<object>> BuildExportValues(SlaeSystem system, IList<SolveResult> results)
        {
            int n = system.Size;
            var rows = new List<IList<object>>();

            // Заголовок
            var header = new List<object>();
            for (int j = 0; j < n; j++) header.Add("a" + (j + 1));
            header.Add("B");
            if (results.Count > 0)
            {
                header.Add(string.Empty);
                for (int m = 0; m < results.Count; m++)
                    header.Add("X (" + results[m].MethodName + ")");
            }
            rows.Add(header);

            // Строки A, B, X
            for (int i = 0; i < n; i++)
            {
                var line = new List<object>();
                for (int j = 0; j < n; j++) line.Add(system.MatrixA[i, j]);
                line.Add(system.VectorB[i]);
                if (results.Count > 0)
                {
                    line.Add(string.Empty);
                    for (int m = 0; m < results.Count; m++)
                    {
                        SolveResult res = results[m];
                        if (res.IsSuccess && res.VectorX != null && i < res.VectorX.Length)
                            line.Add(res.VectorX[i]);
                        else
                            line.Add("—");
                    }
                }
                rows.Add(line);
            }

            // Статистика ниже с отступом
            if (results.Count > 0)
            {
                rows.Add(new List<object>());
                rows.Add(new List<object> { "Метод", "Статус", "Время (мс)", "Макс. невязка |AX+B|" });
                for (int m = 0; m < results.Count; m++)
                {
                    SolveResult res = results[m];
                    rows.Add(new List<object>
                    {
                        res.MethodName,
                        res.StatusText,
                        Math.Round(res.Elapsed.TotalMilliseconds, 3),
                        res.IsSuccess ? (object)res.MaxResidual.ToString("E3", CultureInfo.InvariantCulture) : "—"
                    });
                }
            }

            return rows;
        }

        private static void ValidateCredentialsFile(string credentialsPath)
        {
            if (string.IsNullOrWhiteSpace(credentialsPath) || !File.Exists(credentialsPath))
            {
                throw new FileNotFoundException(
                    "Для работы через Google Sheets API (в том числе для экспорта на новый лист) необходим файл credentials.json.\n\n" +
                    "Как получить credentials.json:\n" +
                    "1. Откройте Google Cloud Console и включите Google Sheets API.\n" +
                    "2. В разделе «Учётные данные» создайте OAuth 2.0 Client ID типа «Приложение для ПК» (Desktop app).\n" +
                    "3. Скачайте JSON-файл и укажите путь к нему в диалоге Google Таблиц.",
                    credentialsPath);
            }
        }

        private static async Task<SheetsService> CreateSheetsServiceAsync(
            string credentialsPath,
            CancellationToken cancellationToken)
        {
            string tokenDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SlaeSolverLab6",
                "GoogleToken");

            UserCredential credential;
            using (var stream = new FileStream(credentialsPath, FileMode.Open, FileAccess.Read))
            {
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    Scopes,
                    "user",
                    cancellationToken,
                    new FileDataStore(tokenDir, true)).ConfigureAwait(false);
            }

            return new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName
            });
        }
    }
}
