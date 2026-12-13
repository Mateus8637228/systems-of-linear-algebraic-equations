using System;
using System.IO;
using System.Windows.Forms;

namespace systems_of_linear_algebraic_equations.Forms
{
    /// <summary>
    /// Диалоговое окно параметров импорта/экспорта Google Таблиц.
    /// </summary>
    public partial class GoogleSheetsDialog : Form
    {
        private readonly bool _isExport;

        public string SpreadsheetUrlOrId { get { return txtUrl.Text.Trim(); } }
        public string SheetName { get { return txtSheet.Text.Trim(); } }
        public string CredentialsPath { get { return txtCredentials.Text.Trim(); } }

        public GoogleSheetsDialog(bool isExport, string lastUrl = "", string lastCredentialsPath = "")
        {
            InitializeComponent();
            _isExport = isExport;

            txtUrl.Text = lastUrl ?? string.Empty;
            txtCredentials.Text = lastCredentialsPath ?? string.Empty;

            if (isExport)
            {
                Text = "Экспорт в Google Таблицы (новый лист)";
                lblSheet.Text = "Имя нового листа (если пусто — создастся автоматически):";
                lblCredentials.Text = "Файл credentials.json (обязателен для экспорта):";
                lblHint.Text = "Экспорт создаёт новый лист через Google Sheets API v4 (OAuth2).";
                btnOk.Text = "Экспорт";
            }
            else
            {
                Text = "Импорт из Google Таблиц";
                lblSheet.Text = "Имя листа (необязательно, по умолчанию первый лист):";
                lblCredentials.Text = "Файл credentials.json (необязателен для публичных таблиц):";
                lblHint.Text = "Если credentials.json не указан, таблица скачивается по публичной ссылке.";
                btnOk.Text = "Импорт";
            }

            // Если рядом с приложением уже лежит credentials.json — подставим его автоматически.
            if (string.IsNullOrWhiteSpace(txtCredentials.Text))
            {
                string defaultCred = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "credentials.json");
                if (File.Exists(defaultCred))
                    txtCredentials.Text = defaultCred;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите файл credentials.json";
                ofd.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                    txtCredentials.Text = ofd.FileName;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrl.Text))
            {
                MessageBox.Show(this, "Укажите ссылку или ID Google Таблицы.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrl.Focus();
                return;
            }

            if (_isExport && string.IsNullOrWhiteSpace(txtCredentials.Text))
            {
                MessageBox.Show(this,
                    "Для экспорта на новый лист необходимо указать файл credentials.json (OAuth2).",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCredentials.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
