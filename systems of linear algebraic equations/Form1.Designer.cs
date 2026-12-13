namespace systems_of_linear_algebraic_equations
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuImportExcel;
        private System.Windows.Forms.ToolStripMenuItem mnuImportGoogle;
        private System.Windows.Forms.ToolStripSeparator mnuFileSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuExportExcel;
        private System.Windows.Forms.ToolStripMenuItem mnuExportGoogle;
        private System.Windows.Forms.ToolStripSeparator mnuFileSep2;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;

        private System.Windows.Forms.ToolStripMenuItem mnuData;
        private System.Windows.Forms.ToolStripMenuItem mnuGenerate;
        private System.Windows.Forms.ToolStripMenuItem mnuClear;

        private System.Windows.Forms.ToolStripMenuItem mnuSolve;
        private System.Windows.Forms.ToolStripMenuItem mnuSolveGauss;
        private System.Windows.Forms.ToolStripMenuItem mnuSolveGaussJordan;
        private System.Windows.Forms.ToolStripMenuItem mnuSolveCramer;
        private System.Windows.Forms.ToolStripSeparator mnuSolveSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuSolveAll;
        private System.Windows.Forms.ToolStripSeparator mnuSolveSep2;
        private System.Windows.Forms.ToolStripMenuItem mnuStop;

        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuFormatF6;
        private System.Windows.Forms.ToolStripMenuItem mnuFormatG10;

        private System.Windows.Forms.Panel pnlParams;
        private System.Windows.Forms.Label lblEquation;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.NumericUpDown numMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.NumericUpDown numMax;
        private System.Windows.Forms.CheckBox chkIntegersOnly;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.DataGridView dgvInput;
        private System.Windows.Forms.GroupBox grpVectorX;
        private System.Windows.Forms.DataGridView dgvVectorX;
        private System.Windows.Forms.GroupBox grpBenchmark;
        private System.Windows.Forms.DataGridView dgvBenchmark;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar prgStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExportExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuData = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGenerate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolve = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolveGauss = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolveGaussJordan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolveCramer = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolveSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSolveAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSolveSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuStop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFormatF6 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFormatG10 = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlParams = new System.Windows.Forms.Panel();
            this.lblEquation = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            this.lblMin = new System.Windows.Forms.Label();
            this.numMin = new System.Windows.Forms.NumericUpDown();
            this.lblMax = new System.Windows.Forms.Label();
            this.numMax = new System.Windows.Forms.NumericUpDown();
            this.chkIntegersOnly = new System.Windows.Forms.CheckBox();

            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.dgvInput = new System.Windows.Forms.DataGridView();
            this.grpVectorX = new System.Windows.Forms.GroupBox();
            this.dgvVectorX = new System.Windows.Forms.DataGridView();
            this.grpBenchmark = new System.Windows.Forms.GroupBox();
            this.dgvBenchmark = new System.Windows.Forms.DataGridView();

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgStatus = new System.Windows.Forms.ToolStripProgressBar();

            this.menuStrip.SuspendLayout();
            this.pnlParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).BeginInit();
            this.grpVectorX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVectorX)).BeginInit();
            this.grpBenchmark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenchmark)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuFile,
                this.mnuData,
                this.mnuSolve,
                this.mnuView
            });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1120, 24);
            this.menuStrip.TabIndex = 0;

            // Файл
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuImportExcel,
                this.mnuImportGoogle,
                this.mnuFileSep1,
                this.mnuExportExcel,
                this.mnuExportGoogle,
                this.mnuFileSep2,
                this.mnuExit
            });
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Text = "Файл";

            this.mnuImportExcel.Name = "mnuImportExcel";
            this.mnuImportExcel.Text = "Импорт из Excel (.xlsx)…";
            this.mnuImportExcel.Click += new System.EventHandler(this.mnuImportExcel_Click);

            this.mnuImportGoogle.Name = "mnuImportGoogle";
            this.mnuImportGoogle.Text = "Импорт из Google Таблиц…";
            this.mnuImportGoogle.Click += new System.EventHandler(this.mnuImportGoogle_Click);

            this.mnuExportExcel.Name = "mnuExportExcel";
            this.mnuExportExcel.Text = "Экспорт в Excel (новый лист)…";
            this.mnuExportExcel.Click += new System.EventHandler(this.mnuExportExcel_Click);

            this.mnuExportGoogle.Name = "mnuExportGoogle";
            this.mnuExportGoogle.Text = "Экспорт в Google Таблицы (новый лист)…";
            this.mnuExportGoogle.Click += new System.EventHandler(this.mnuExportGoogle_Click);

            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "Выход";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);

            // Данные
            this.mnuData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuGenerate,
                this.mnuClear
            });
            this.mnuData.Name = "mnuData";
            this.mnuData.Text = "Данные";

            this.mnuGenerate.Name = "mnuGenerate";
            this.mnuGenerate.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G;
            this.mnuGenerate.Text = "Сгенерировать случайные данные";
            this.mnuGenerate.Click += new System.EventHandler(this.mnuGenerate_Click);

            this.mnuClear.Name = "mnuClear";
            this.mnuClear.Text = "Очистить таблицы";
            this.mnuClear.Click += new System.EventHandler(this.mnuClear_Click);

            // Расчёт
            this.mnuSolve.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuSolveGauss,
                this.mnuSolveGaussJordan,
                this.mnuSolveCramer,
                this.mnuSolveSep1,
                this.mnuSolveAll,
                this.mnuSolveSep2,
                this.mnuStop
            });
            this.mnuSolve.Name = "mnuSolve";
            this.mnuSolve.Text = "Расчёт";

            this.mnuSolveGauss.Name = "mnuSolveGauss";
            this.mnuSolveGauss.Text = "Метод Гаусса";
            this.mnuSolveGauss.Click += new System.EventHandler(this.mnuSolveGauss_Click);

            this.mnuSolveGaussJordan.Name = "mnuSolveGaussJordan";
            this.mnuSolveGaussJordan.Text = "Метод Жордана–Гаусса";
            this.mnuSolveGaussJordan.Click += new System.EventHandler(this.mnuSolveGaussJordan_Click);

            this.mnuSolveCramer.Name = "mnuSolveCramer";
            this.mnuSolveCramer.Text = "Метод Крамера";
            this.mnuSolveCramer.Click += new System.EventHandler(this.mnuSolveCramer_Click);

            this.mnuSolveAll.Name = "mnuSolveAll";
            this.mnuSolveAll.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuSolveAll.Text = "Все три метода";
            this.mnuSolveAll.Click += new System.EventHandler(this.mnuSolveAll_Click);

            this.mnuStop.Enabled = false;
            this.mnuStop.Name = "mnuStop";
            this.mnuStop.ShortcutKeys = System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.F5;
            this.mnuStop.Text = "Остановить расчёт";
            this.mnuStop.Click += new System.EventHandler(this.mnuStop_Click);

            // Вид
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuFormatF6,
                this.mnuFormatG10
            });
            this.mnuView.Name = "mnuView";
            this.mnuView.Text = "Вид";

            this.mnuFormatF6.Checked = true;
            this.mnuFormatF6.Name = "mnuFormatF6";
            this.mnuFormatF6.Text = "Формат чисел: фиксированный (F6)";
            this.mnuFormatF6.Click += new System.EventHandler(this.mnuFormatF6_Click);

            this.mnuFormatG10.Name = "mnuFormatG10";
            this.mnuFormatG10.Text = "Формат чисел: общий (G10)";
            this.mnuFormatG10.Click += new System.EventHandler(this.mnuFormatG10_Click);

            // pnlParams
            this.pnlParams.BackColor = System.Drawing.SystemColors.Control;
            this.pnlParams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlParams.Controls.Add(this.chkIntegersOnly);
            this.pnlParams.Controls.Add(this.numMax);
            this.pnlParams.Controls.Add(this.lblMax);
            this.pnlParams.Controls.Add(this.numMin);
            this.pnlParams.Controls.Add(this.lblMin);
            this.pnlParams.Controls.Add(this.numSize);
            this.pnlParams.Controls.Add(this.lblSize);
            this.pnlParams.Controls.Add(this.lblEquation);
            this.pnlParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlParams.Location = new System.Drawing.Point(0, 24);
            this.pnlParams.Name = "pnlParams";
            this.pnlParams.Size = new System.Drawing.Size(1120, 42);
            this.pnlParams.TabIndex = 1;

            this.lblEquation.AutoSize = true;
            this.lblEquation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEquation.Location = new System.Drawing.Point(12, 11);
            this.lblEquation.Name = "lblEquation";
            this.lblEquation.Text = "СЛАУ: A · X + B = 0";

            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(180, 13);
            this.lblSize.Name = "lblSize";
            this.lblSize.Text = "Размерность N (2–50):";

            this.numSize.Location = new System.Drawing.Point(312, 10);
            this.numSize.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numSize.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSize.Name = "numSize";
            this.numSize.Size = new System.Drawing.Size(60, 20);
            this.numSize.TabIndex = 0;
            this.numSize.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.numSize.ValueChanged += new System.EventHandler(this.numSize_ValueChanged);

            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(400, 13);
            this.lblMin.Name = "lblMin";
            this.lblMin.Text = "Генерация Min:";

            this.numMin.DecimalPlaces = 2;
            this.numMin.Location = new System.Drawing.Point(490, 10);
            this.numMin.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numMin.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.numMin.Name = "numMin";
            this.numMin.Size = new System.Drawing.Size(80, 20);
            this.numMin.TabIndex = 1;
            this.numMin.Value = new decimal(new int[] { 10, 0, 0, -2147483648 });

            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(586, 13);
            this.lblMax.Name = "lblMax";
            this.lblMax.Text = "Max:";

            this.numMax.DecimalPlaces = 2;
            this.numMax.Location = new System.Drawing.Point(622, 10);
            this.numMax.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numMax.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.numMax.Name = "numMax";
            this.numMax.Size = new System.Drawing.Size(80, 20);
            this.numMax.TabIndex = 2;
            this.numMax.Value = new decimal(new int[] { 10, 0, 0, 0 });

            this.chkIntegersOnly.AutoSize = true;
            this.chkIntegersOnly.Location = new System.Drawing.Point(722, 12);
            this.chkIntegersOnly.Name = "chkIntegersOnly";
            this.chkIntegersOnly.TabIndex = 3;
            this.chkIntegersOnly.Text = "Целые числа";
            this.chkIntegersOnly.UseVisualStyleBackColor = true;

            // splitMain
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 66);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.grpInput);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(6, 6, 3, 6);
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(3, 6, 6, 6);
            this.splitMain.Size = new System.Drawing.Size(1120, 562);
            this.splitMain.SplitterDistance = 640;
            this.splitMain.TabIndex = 2;

            // grpInput
            this.grpInput.Controls.Add(this.dgvInput);
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(6);
            this.grpInput.Text = "Входные данные: матрица A и вектор B (поддерживается вставка Ctrl+V)";

            // dgvInput
            this.dgvInput.AllowUserToAddRows = false;
            this.dgvInput.AllowUserToDeleteRows = false;
            this.dgvInput.AllowUserToOrderColumns = false;
            this.dgvInput.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvInput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInput.Name = "dgvInput";
            this.dgvInput.RowHeadersWidth = 54;
            this.dgvInput.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInput_CellEndEdit);
            this.dgvInput.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvInput_EditingControlShowing);
            this.dgvInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvInput_KeyDown);

            // splitRight
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitRight.Panel1.Controls.Add(this.grpVectorX);
            this.splitRight.Panel2.Controls.Add(this.grpBenchmark);
            this.splitRight.Size = new System.Drawing.Size(467, 550);
            this.splitRight.SplitterDistance = 370;

            // grpVectorX
            this.grpVectorX.Controls.Add(this.dgvVectorX);
            this.grpVectorX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpVectorX.Name = "grpVectorX";
            this.grpVectorX.Padding = new System.Windows.Forms.Padding(6);
            this.grpVectorX.Text = "Результат: вектор X";

            // dgvVectorX
            this.dgvVectorX.AllowUserToAddRows = false;
            this.dgvVectorX.AllowUserToDeleteRows = false;
            this.dgvVectorX.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvVectorX.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVectorX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVectorX.Name = "dgvVectorX";
            this.dgvVectorX.ReadOnly = true;
            this.dgvVectorX.RowHeadersWidth = 54;

            // grpBenchmark
            this.grpBenchmark.Controls.Add(this.dgvBenchmark);
            this.grpBenchmark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBenchmark.Name = "grpBenchmark";
            this.grpBenchmark.Padding = new System.Windows.Forms.Padding(6);
            this.grpBenchmark.Text = "Время выполнения и точность";

            // dgvBenchmark
            this.dgvBenchmark.AllowUserToAddRows = false;
            this.dgvBenchmark.AllowUserToDeleteRows = false;
            this.dgvBenchmark.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBenchmark.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBenchmark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBenchmark.Name = "dgvBenchmark";
            this.dgvBenchmark.ReadOnly = true;
            this.dgvBenchmark.RowHeadersVisible = false;

            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatus,
                this.prgStatus
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 628);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1120, 22);

            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Готов";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.prgStatus.Name = "prgStatus";
            this.prgStatus.Size = new System.Drawing.Size(150, 16);
            this.prgStatus.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.prgStatus.Visible = false;

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 650);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlParams);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ЛР №6 — Методы решения СЛАУ (A·X + B = 0)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlParams.ResumeLayout(false);
            this.pnlParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).EndInit();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).EndInit();
            this.grpVectorX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVectorX)).EndInit();
            this.grpBenchmark.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenchmark)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
