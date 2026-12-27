using System;
using System.Drawing;
using System.Windows.Forms;

namespace coordinate_descent
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuExportCsv;
        private ToolStripMenuItem menuExportTxt;
        private ToolStripSeparator menuFileSep;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuPresets;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuOpenTheory;
        private ToolStripMenuItem menuSyntaxHint;
        private ToolStripMenuItem menuAbout;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblHoverCoords;
        private ToolStripStatusLabel lblStatusText;

        private Panel pnlSidebar;
        private GroupBox grpFunction;
        private Label lblPreset;
        private ComboBox cmbPreset;
        private Label lblFormula;
        private TextBox txtFormula;
        private Label lblFormulaHint;
        private Label lblGoal;
        private ComboBox cmbGoal;
        private Label lblMethod;
        private ComboBox cmbMethod;

        private GroupBox grpParams;
        private Label lblStartPoint;
        private Label lblX0;
        private TextBox txtX0;
        private Label lblY0;
        private TextBox txtY0;
        private Label lblClickHint;
        private Label lblEpsilon;
        private TextBox txtEpsilon;
        private Label lblInitialStep;
        private TextBox txtInitialStep;
        private Label lblMaxIter;
        private NumericUpDown numMaxIter;
        private Label lblBoundsX;
        private TextBox txtXMin;
        private Label lblDashX;
        private TextBox txtXMax;
        private Label lblBoundsY;
        private TextBox txtYMin;
        private Label lblDashY;
        private TextBox txtYMax;

        private Panel pnlButtons;
        private Button btnCalculate;
        private Button btnAnimate;
        private Button btnReset;

        private GroupBox grpSummary;
        private Label lblResPoint;
        private Label lblResF;
        private Label lblResStats;
        private Label lblResStop;

        private TabControl tabMain;
        private TabPage tabPlot;
        private TabPage tabTable;
        private TabPage tabHelp;

        private Panel pnlPlotToolbar;
        private CheckBox chkHeatmap;
        private CheckBox chkContours;
        private CheckBox chkGrid;
        private CheckBox chkStepNumbers;
        private CheckBox chkGoldenBracket;
        private Button btnFirst;
        private Button btnPrev;
        private Button btnNext;
        private Button btnLast;
        private TrackBar trkStep;
        private Label lblStepCounter;
        private Label lblSpeed;
        private ComboBox cmbSpeed;
        private PlotPanel plotPanel;

        private SplitContainer splitTableChart;
        private Panel pnlTableActions;
        private Button btnExportCsv;
        private Button btnExportTxt;
        private Label lblTableHint;
        private DataGridView dgvSteps;
        private ConvergenceChartPanel convergenceChart;

        private RichTextBox rtbHelp;
        private Timer animTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.animTimer = new System.Windows.Forms.Timer(this.components);

            this.menuStrip = new MenuStrip();
            this.menuFile = new ToolStripMenuItem("Файл");
            this.menuExportCsv = new ToolStripMenuItem("Экспорт таблицы в CSV...");
            this.menuExportTxt = new ToolStripMenuItem("Экспорт отчёта в TXT...");
            this.menuFileSep = new ToolStripSeparator();
            this.menuExit = new ToolStripMenuItem("Выход");
            this.menuPresets = new ToolStripMenuItem("Примеры");
            this.menuHelp = new ToolStripMenuItem("Справка");
            this.menuOpenTheory = new ToolStripMenuItem("Теория и алгоритм метода");
            this.menuSyntaxHint = new ToolStripMenuItem("Синтаксис формул");
            this.menuAbout = new ToolStripMenuItem("О программе");

            this.statusStrip = new StatusStrip();
            this.lblHoverCoords = new ToolStripStatusLabel();
            this.lblStatusText = new ToolStripStatusLabel();

            this.pnlSidebar = new Panel();
            this.grpFunction = new GroupBox();
            this.lblPreset = new Label();
            this.cmbPreset = new ComboBox();
            this.lblFormula = new Label();
            this.txtFormula = new TextBox();
            this.lblFormulaHint = new Label();
            this.lblGoal = new Label();
            this.cmbGoal = new ComboBox();
            this.lblMethod = new Label();
            this.cmbMethod = new ComboBox();

            this.grpParams = new GroupBox();
            this.lblStartPoint = new Label();
            this.lblX0 = new Label();
            this.txtX0 = new TextBox();
            this.lblY0 = new Label();
            this.txtY0 = new TextBox();
            this.lblClickHint = new Label();
            this.lblEpsilon = new Label();
            this.txtEpsilon = new TextBox();
            this.lblInitialStep = new Label();
            this.txtInitialStep = new TextBox();
            this.lblMaxIter = new Label();
            this.numMaxIter = new NumericUpDown();
            this.lblBoundsX = new Label();
            this.txtXMin = new TextBox();
            this.lblDashX = new Label();
            this.txtXMax = new TextBox();
            this.lblBoundsY = new Label();
            this.txtYMin = new TextBox();
            this.lblDashY = new Label();
            this.txtYMax = new TextBox();

            this.pnlButtons = new Panel();
            this.btnCalculate = new Button();
            this.btnAnimate = new Button();
            this.btnReset = new Button();

            this.grpSummary = new GroupBox();
            this.lblResPoint = new Label();
            this.lblResF = new Label();
            this.lblResStats = new Label();
            this.lblResStop = new Label();

            this.tabMain = new TabControl();
            this.tabPlot = new TabPage();
            this.tabTable = new TabPage();
            this.tabHelp = new TabPage();

            this.pnlPlotToolbar = new Panel();
            this.chkHeatmap = new CheckBox();
            this.chkContours = new CheckBox();
            this.chkGrid = new CheckBox();
            this.chkStepNumbers = new CheckBox();
            this.chkGoldenBracket = new CheckBox();
            this.btnFirst = new Button();
            this.btnPrev = new Button();
            this.btnNext = new Button();
            this.btnLast = new Button();
            this.trkStep = new TrackBar();
            this.lblStepCounter = new Label();
            this.lblSpeed = new Label();
            this.cmbSpeed = new ComboBox();
            this.plotPanel = new PlotPanel();

            this.splitTableChart = new SplitContainer();
            this.pnlTableActions = new Panel();
            this.btnExportCsv = new Button();
            this.btnExportTxt = new Button();
            this.lblTableHint = new Label();
            this.dgvSteps = new DataGridView();
            this.convergenceChart = new ConvergenceChartPanel();

            this.rtbHelp = new RichTextBox();

            ((System.ComponentModel.ISupportInitialize)(this.numMaxIter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitTableChart)).BeginInit();
            this.SuspendLayout();

            // 
            // Form1
            // 
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1240, 770);
            this.MinimumSize = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            this.Text = "Метод покоординатного спуска (2D) — Гаусс–Зейдель и золотое сечение";
            this.BackColor = Color.FromArgb(241, 245, 249);

            // 
            // menuStrip
            // 
            this.menuFile.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.menuExportCsv,
                this.menuExportTxt,
                this.menuFileSep,
                this.menuExit
            });
            this.menuHelp.DropDownItems.AddRange(new ToolStripItem[]
            {
                this.menuOpenTheory,
                this.menuSyntaxHint,
                this.menuAbout
            });
            this.menuStrip.Items.AddRange(new ToolStripItem[]
            {
                this.menuFile,
                this.menuPresets,
                this.menuHelp
            });
            this.menuStrip.Dock = DockStyle.Top;
            this.MainMenuStrip = this.menuStrip;

            // 
            // statusStrip
            // 
            this.lblHoverCoords.AutoSize = false;
            this.lblHoverCoords.Width = 340;
            this.lblHoverCoords.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHoverCoords.Text = "Наведите курсор на 2D-график...";

            this.lblStatusText.Spring = true;
            this.lblStatusText.TextAlign = ContentAlignment.MiddleRight;
            this.lblStatusText.Text = "Готово к расчёту";

            this.statusStrip.Items.AddRange(new ToolStripItem[]
            {
                this.lblHoverCoords,
                this.lblStatusText
            });
            this.statusStrip.Dock = DockStyle.Bottom;

            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 355;
            this.pnlSidebar.AutoScroll = true;
            this.pnlSidebar.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlSidebar.Padding = new Padding(10);

            // --- grpFunction ---
            this.grpFunction.Text = "Целевая функция и метод";
            this.grpFunction.Location = new Point(10, 10);
            this.grpFunction.Size = new Size(318, 214);
            this.grpFunction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            Font regFont = new Font("Segoe UI", 9F, FontStyle.Regular);
            Font smallHintFont = new Font("Segoe UI", 8F, FontStyle.Italic);

            this.lblPreset.Text = "Готовый пример:";
            this.lblPreset.Font = regFont;
            this.lblPreset.Location = new Point(12, 24);
            this.lblPreset.AutoSize = true;

            this.cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPreset.Font = regFont;
            this.cmbPreset.Location = new Point(12, 43);
            this.cmbPreset.Size = new Size(294, 24);

            this.lblFormula.Text = "Формула f(x, y):";
            this.lblFormula.Font = regFont;
            this.lblFormula.Location = new Point(12, 74);
            this.lblFormula.AutoSize = true;

            this.txtFormula.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            this.txtFormula.Location = new Point(12, 93);
            this.txtFormula.Size = new Size(294, 24);

            this.lblFormulaHint.Text = "Поддержка: +, -, *, /, ^, sin, cos, exp, ln, sqrt, abs, pi, e";
            this.lblFormulaHint.Font = smallHintFont;
            this.lblFormulaHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblFormulaHint.Location = new Point(12, 119);
            this.lblFormulaHint.AutoSize = true;

            this.lblGoal.Text = "Цель:";
            this.lblGoal.Font = regFont;
            this.lblGoal.Location = new Point(12, 144);
            this.lblGoal.AutoSize = true;

            this.cmbGoal.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGoal.Font = regFont;
            this.cmbGoal.Location = new Point(62, 141);
            this.cmbGoal.Size = new Size(244, 24);
            this.cmbGoal.Items.AddRange(new object[] { "Минимум f(x, y)", "Максимум f(x, y)" });
            this.cmbGoal.SelectedIndex = 0;

            this.lblMethod.Text = "Поиск:";
            this.lblMethod.Font = regFont;
            this.lblMethod.Location = new Point(12, 177);
            this.lblMethod.AutoSize = true;

            this.cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMethod.Font = regFont;
            this.cmbMethod.Location = new Point(62, 174);
            this.cmbMethod.Size = new Size(244, 24);
            this.cmbMethod.Items.AddRange(new object[]
            {
                "Гаусс–Зейдель (золотое сечение)",
                "Адаптивный шаг (дробление шага)"
            });
            this.cmbMethod.SelectedIndex = 0;

            this.grpFunction.Controls.AddRange(new Control[]
            {
                this.lblPreset, this.cmbPreset,
                this.lblFormula, this.txtFormula, this.lblFormulaHint,
                this.lblGoal, this.cmbGoal,
                this.lblMethod, this.cmbMethod
            });

            // --- grpParams ---
            this.grpParams.Text = "Параметры расчёта и область";
            this.grpParams.Location = new Point(10, 232);
            this.grpParams.Size = new Size(318, 224);
            this.grpParams.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblStartPoint.Text = "Начальная точка:";
            this.lblStartPoint.Font = regFont;
            this.lblStartPoint.Location = new Point(12, 25);
            this.lblStartPoint.AutoSize = true;

            this.lblX0.Text = "x₀ =";
            this.lblX0.Font = regFont;
            this.lblX0.Location = new Point(12, 49);
            this.lblX0.AutoSize = true;

            this.txtX0.Font = regFont;
            this.txtX0.Location = new Point(44, 46);
            this.txtX0.Size = new Size(105, 23);

            this.lblY0.Text = "y₀ =";
            this.lblY0.Font = regFont;
            this.lblY0.Location = new Point(166, 49);
            this.lblY0.AutoSize = true;

            this.txtY0.Font = regFont;
            this.txtY0.Location = new Point(198, 46);
            this.txtY0.Size = new Size(108, 23);

            this.lblClickHint.Text = "Совет: клик по 2D-графику задаёт точку (x₀, y₀)";
            this.lblClickHint.Font = smallHintFont;
            this.lblClickHint.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblClickHint.Location = new Point(12, 72);
            this.lblClickHint.AutoSize = true;

            this.lblEpsilon.Text = "Точность ε:";
            this.lblEpsilon.Font = regFont;
            this.lblEpsilon.Location = new Point(12, 98);
            this.lblEpsilon.AutoSize = true;

            this.txtEpsilon.Font = regFont;
            this.txtEpsilon.Location = new Point(112, 95);
            this.txtEpsilon.Size = new Size(76, 23);
            this.txtEpsilon.Text = "0.001";

            this.lblInitialStep.Text = "Шаг h:";
            this.lblInitialStep.Font = regFont;
            this.lblInitialStep.Location = new Point(196, 98);
            this.lblInitialStep.AutoSize = true;

            this.txtInitialStep.Font = regFont;
            this.txtInitialStep.Location = new Point(244, 95);
            this.txtInitialStep.Size = new Size(62, 23);
            this.txtInitialStep.Text = "0.5";

            this.lblMaxIter.Text = "Макс. итераций:";
            this.lblMaxIter.Font = regFont;
            this.lblMaxIter.Location = new Point(12, 129);
            this.lblMaxIter.AutoSize = true;

            this.numMaxIter.Font = regFont;
            this.numMaxIter.Location = new Point(132, 126);
            this.numMaxIter.Size = new Size(174, 23);
            this.numMaxIter.Minimum = 1;
            this.numMaxIter.Maximum = 5000;
            this.numMaxIter.Value = 200;

            this.lblBoundsX.Text = "Область X:";
            this.lblBoundsX.Font = regFont;
            this.lblBoundsX.Location = new Point(12, 162);
            this.lblBoundsX.AutoSize = true;

            this.txtXMin.Font = regFont;
            this.txtXMin.Location = new Point(92, 159);
            this.txtXMin.Size = new Size(92, 23);

            this.lblDashX.Text = "до";
            this.lblDashX.Font = regFont;
            this.lblDashX.Location = new Point(190, 162);
            this.lblDashX.AutoSize = true;

            this.txtXMax.Font = regFont;
            this.txtXMax.Location = new Point(214, 159);
            this.txtXMax.Size = new Size(92, 23);

            this.lblBoundsY.Text = "Область Y:";
            this.lblBoundsY.Font = regFont;
            this.lblBoundsY.Location = new Point(12, 192);
            this.lblBoundsY.AutoSize = true;

            this.txtYMin.Font = regFont;
            this.txtYMin.Location = new Point(92, 189);
            this.txtYMin.Size = new Size(92, 23);

            this.lblDashY.Text = "до";
            this.lblDashY.Font = regFont;
            this.lblDashY.Location = new Point(190, 192);
            this.lblDashY.AutoSize = true;

            this.txtYMax.Font = regFont;
            this.txtYMax.Location = new Point(214, 189);
            this.txtYMax.Size = new Size(92, 23);

            this.grpParams.Controls.AddRange(new Control[]
            {
                this.lblStartPoint, this.lblX0, this.txtX0, this.lblY0, this.txtY0, this.lblClickHint,
                this.lblEpsilon, this.txtEpsilon, this.lblInitialStep, this.txtInitialStep,
                this.lblMaxIter, this.numMaxIter,
                this.lblBoundsX, this.txtXMin, this.lblDashX, this.txtXMax,
                this.lblBoundsY, this.txtYMin, this.lblDashY, this.txtYMax
            });

            // --- pnlButtons ---
            this.pnlButtons.Location = new Point(10, 464);
            this.pnlButtons.Size = new Size(318, 42);

            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.Location = new Point(0, 2);
            this.btnCalculate.Size = new Size(124, 36);
            this.btnCalculate.BackColor = Color.FromArgb(37, 99, 235);
            this.btnCalculate.ForeColor = Color.White;
            this.btnCalculate.FlatStyle = FlatStyle.Flat;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnCalculate.Cursor = Cursors.Hand;

            this.btnAnimate.Text = "Анимация";
            this.btnAnimate.Location = new Point(130, 2);
            this.btnAnimate.Size = new Size(106, 36);
            this.btnAnimate.BackColor = Color.FromArgb(15, 118, 110);
            this.btnAnimate.ForeColor = Color.White;
            this.btnAnimate.FlatStyle = FlatStyle.Flat;
            this.btnAnimate.FlatAppearance.BorderSize = 0;
            this.btnAnimate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAnimate.Cursor = Cursors.Hand;

            this.btnReset.Text = "Сброс";
            this.btnReset.Location = new Point(242, 2);
            this.btnReset.Size = new Size(76, 36);
            this.btnReset.BackColor = Color.FromArgb(226, 232, 240);
            this.btnReset.ForeColor = Color.FromArgb(30, 41, 59);
            this.btnReset.FlatStyle = FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.Font = regFont;
            this.btnReset.Cursor = Cursors.Hand;

            this.pnlButtons.Controls.AddRange(new Control[]
            {
                this.btnCalculate, this.btnAnimate, this.btnReset
            });

            // --- grpSummary ---
            this.grpSummary.Text = "Результат оптимизации";
            this.grpSummary.Location = new Point(10, 514);
            this.grpSummary.Size = new Size(318, 178);
            this.grpSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblResPoint.Text = "Точка (x*, y*): —";
            this.lblResPoint.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.lblResPoint.ForeColor = Color.FromArgb(30, 64, 175);
            this.lblResPoint.Location = new Point(12, 26);
            this.lblResPoint.Size = new Size(294, 22);

            this.lblResF.Text = "Значение f(x*, y*): —";
            this.lblResF.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
            this.lblResF.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblResF.Location = new Point(12, 52);
            this.lblResF.Size = new Size(294, 22);

            this.lblResStats.Text = "Итераций: —  |  Вычислений f: —";
            this.lblResStats.Font = regFont;
            this.lblResStats.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblResStats.Location = new Point(12, 80);
            this.lblResStats.Size = new Size(294, 22);

            this.lblResStop.Text = "Статус: нажмите «Рассчитать».";
            this.lblResStop.Font = regFont;
            this.lblResStop.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblResStop.Location = new Point(12, 106);
            this.lblResStop.Size = new Size(294, 62);

            this.grpSummary.Controls.AddRange(new Control[]
            {
                this.lblResPoint, this.lblResF, this.lblResStats, this.lblResStop
            });

            this.pnlSidebar.Controls.AddRange(new Control[]
            {
                this.grpFunction, this.grpParams, this.pnlButtons, this.grpSummary
            });

            // 
            // tabMain
            // 
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Padding = new Point(12, 6);

            // --- Tab 1: 2D Визуализация ---
            this.tabPlot.Text = "2D Визуализация";
            this.tabPlot.BackColor = Color.White;

            this.pnlPlotToolbar.Dock = DockStyle.Top;
            this.pnlPlotToolbar.Height = 74;
            this.pnlPlotToolbar.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlPlotToolbar.Padding = new Padding(8, 4, 8, 4);

            this.chkHeatmap.Text = "Тепловая карта";
            this.chkHeatmap.Checked = true;
            this.chkHeatmap.AutoSize = true;
            this.chkHeatmap.Location = new Point(10, 8);

            this.chkContours.Text = "Линии уровня";
            this.chkContours.Checked = true;
            this.chkContours.AutoSize = true;
            this.chkContours.Location = new Point(132, 8);

            this.chkGrid.Text = "Сетка";
            this.chkGrid.Checked = true;
            this.chkGrid.AutoSize = true;
            this.chkGrid.Location = new Point(248, 8);

            this.chkStepNumbers.Text = "Номера шагов";
            this.chkStepNumbers.Checked = false;
            this.chkStepNumbers.AutoSize = true;
            this.chkStepNumbers.Location = new Point(316, 8);

            this.chkGoldenBracket.Text = "Отрезок золотого сечения";
            this.chkGoldenBracket.Checked = true;
            this.chkGoldenBracket.AutoSize = true;
            this.chkGoldenBracket.Location = new Point(436, 8);

            this.btnFirst.Text = "|<";
            this.btnFirst.Location = new Point(10, 38);
            this.btnFirst.Size = new Size(34, 26);

            this.btnPrev.Text = "<";
            this.btnPrev.Location = new Point(48, 38);
            this.btnPrev.Size = new Size(34, 26);

            this.btnNext.Text = ">";
            this.btnNext.Location = new Point(86, 38);
            this.btnNext.Size = new Size(34, 26);

            this.btnLast.Text = ">|";
            this.btnLast.Location = new Point(124, 38);
            this.btnLast.Size = new Size(34, 26);

            this.trkStep.Location = new Point(168, 36);
            this.trkStep.Size = new Size(300, 32);
            this.trkStep.TickStyle = TickStyle.None;
            this.trkStep.Minimum = 0;
            this.trkStep.Maximum = 0;

            this.lblStepCounter.Text = "Шаг: 0 / 0";
            this.lblStepCounter.Location = new Point(478, 43);
            this.lblStepCounter.AutoSize = true;
            this.lblStepCounter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblSpeed.Text = "Скорость:";
            this.lblSpeed.Location = new Point(588, 43);
            this.lblSpeed.AutoSize = true;

            this.cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSpeed.Location = new Point(656, 39);
            this.cmbSpeed.Size = new Size(105, 24);
            this.cmbSpeed.Items.AddRange(new object[] { "Медленно", "Средне", "Быстро" });
            this.cmbSpeed.SelectedIndex = 1;

            this.pnlPlotToolbar.Controls.AddRange(new Control[]
            {
                this.chkHeatmap, this.chkContours, this.chkGrid, this.chkStepNumbers, this.chkGoldenBracket,
                this.btnFirst, this.btnPrev, this.btnNext, this.btnLast,
                this.trkStep, this.lblStepCounter, this.lblSpeed, this.cmbSpeed
            });

            this.plotPanel.Dock = DockStyle.Fill;

            this.tabPlot.Controls.Add(this.plotPanel);
            this.tabPlot.Controls.Add(this.pnlPlotToolbar);

            // --- Tab 2: Таблица итераций и сходимость ---
            this.tabTable.Text = "Таблица итераций и сходимость";
            this.tabTable.BackColor = Color.White;

            this.splitTableChart.Dock = DockStyle.Fill;
            this.splitTableChart.Orientation = Orientation.Horizontal;
            this.splitTableChart.SplitterDistance = 370;

            this.pnlTableActions.Dock = DockStyle.Top;
            this.pnlTableActions.Height = 38;
            this.pnlTableActions.BackColor = Color.FromArgb(248, 250, 252);

            this.btnExportCsv.Text = "Экспорт в CSV";
            this.btnExportCsv.Location = new Point(10, 6);
            this.btnExportCsv.Size = new Size(125, 26);

            this.btnExportTxt.Text = "Экспорт отчёта TXT";
            this.btnExportTxt.Location = new Point(142, 6);
            this.btnExportTxt.Size = new Size(145, 26);

            this.lblTableHint.Text = "Кликните по строке таблицы, чтобы подсветить этот шаг на графиках";
            this.lblTableHint.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblTableHint.Location = new Point(304, 11);
            this.lblTableHint.AutoSize = true;

            this.pnlTableActions.Controls.AddRange(new Control[]
            {
                this.btnExportCsv, this.btnExportTxt, this.lblTableHint
            });

            this.dgvSteps.Dock = DockStyle.Fill;
            this.dgvSteps.ReadOnly = true;
            this.dgvSteps.AllowUserToAddRows = false;
            this.dgvSteps.AllowUserToDeleteRows = false;
            this.dgvSteps.RowHeadersVisible = false;
            this.dgvSteps.MultiSelect = false;
            this.dgvSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSteps.BackgroundColor = Color.White;
            this.dgvSteps.BorderStyle = BorderStyle.None;

            this.splitTableChart.Panel1.Controls.Add(this.dgvSteps);
            this.splitTableChart.Panel1.Controls.Add(this.pnlTableActions);

            this.convergenceChart.Dock = DockStyle.Fill;
            this.splitTableChart.Panel2.Controls.Add(this.convergenceChart);

            this.tabTable.Controls.Add(this.splitTableChart);

            // --- Tab 3: Справка о методе ---
            this.tabHelp.Text = "Справка о методе";
            this.tabHelp.BackColor = Color.White;

            this.rtbHelp.Dock = DockStyle.Fill;
            this.rtbHelp.ReadOnly = true;
            this.rtbHelp.BorderStyle = BorderStyle.None;
            this.rtbHelp.BackColor = Color.White;
            this.rtbHelp.Margin = new Padding(12);

            this.tabHelp.Controls.Add(this.rtbHelp);

            this.tabMain.TabPages.AddRange(new TabPage[]
            {
                this.tabPlot, this.tabTable, this.tabHelp
            });

            // 
            // Порядок добавления важен для Dock!
            // 
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);

            this.animTimer.Interval = 220;

            ((System.ComponentModel.ISupportInitialize)(this.numMaxIter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSteps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitTableChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
