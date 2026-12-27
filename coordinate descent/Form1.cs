using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace coordinate_descent
{
    public partial class Form1 : Form
    {
        private List<PresetFunction> _presets;
        private SolverResult _lastResult;
        private SolverParameters _lastParams;
        private bool _isUpdatingUi;

        public Form1()
        {
            InitializeComponent();
            InitializeDataGridColumns();
            InitializePresets();
            HelpContentBuilder.PopulateHelp(rtbHelp);
            WireEvents();

            // Загружаем первый пример и сразу выполняем расчёт
            if (_presets.Count > 0)
            {
                cmbPreset.SelectedIndex = 0;
                ApplyPreset(_presets[0]);
                RunCalculation(false);
            }
        }

        private void InitializeDataGridColumns()
        {
            dgvSteps.Columns.Clear();
            dgvSteps.Columns.Add("colStep", "Шаг");
            dgvSteps.Columns.Add("colIter", "Итер.");
            dgvSteps.Columns.Add("colAxis", "Ось");
            dgvSteps.Columns.Add("colX", "x");
            dgvSteps.Columns.Add("colY", "y");
            dgvSteps.Columns.Add("colF", "f(x, y)");
            dgvSteps.Columns.Add("colDf", "Δf");
            dgvSteps.Columns.Add("colDist", "Смещение");
            dgvSteps.Columns.Add("colNote", "Примечание (золотое сечение / шаг)");

            dgvSteps.Columns[0].FillWeight = 45;
            dgvSteps.Columns[1].FillWeight = 45;
            dgvSteps.Columns[2].FillWeight = 55;
            dgvSteps.Columns[3].FillWeight = 85;
            dgvSteps.Columns[4].FillWeight = 85;
            dgvSteps.Columns[5].FillWeight = 95;
            dgvSteps.Columns[6].FillWeight = 85;
            dgvSteps.Columns[7].FillWeight = 80;
            dgvSteps.Columns[8].FillWeight = 210;

            foreach (DataGridViewColumn col in dgvSteps.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void InitializePresets()
        {
            _presets = CoordinateDescentSolver.GetPresets();
            cmbPreset.Items.Clear();
            menuPresets.DropDownItems.Clear();

            for (int i = 0; i < _presets.Count; i++)
            {
                PresetFunction preset = _presets[i];
                cmbPreset.Items.Add(preset);

                int idx = i;
                ToolStripMenuItem item = new ToolStripMenuItem(preset.Name);
                item.Click += (s, e) =>
                {
                    cmbPreset.SelectedIndex = idx;
                };
                menuPresets.DropDownItems.Add(item);
            }
        }

        private void WireEvents()
        {
            cmbPreset.SelectedIndexChanged += (s, e) =>
            {
                if (_isUpdatingUi) return;
                PresetFunction preset = cmbPreset.SelectedItem as PresetFunction;
                if (preset != null)
                {
                    ApplyPreset(preset);
                    RunCalculation(false);
                }
            };

            cmbMethod.SelectedIndexChanged += (s, e) => UpdateMethodControlsState();

            btnCalculate.Click += (s, e) => RunCalculation(true);
            btnAnimate.Click += (s, e) => ToggleAnimation();
            btnReset.Click += (s, e) =>
            {
                StopAnimation();
                PresetFunction preset = cmbPreset.SelectedItem as PresetFunction;
                if (preset != null)
                {
                    ApplyPreset(preset);
                    RunCalculation(false);
                }
            };

            // Слои визуализации
            chkHeatmap.CheckedChanged += (s, e) => plotPanel.ShowHeatmap = chkHeatmap.Checked;
            chkContours.CheckedChanged += (s, e) => plotPanel.ShowContours = chkContours.Checked;
            chkGrid.CheckedChanged += (s, e) => plotPanel.ShowGrid = chkGrid.Checked;
            chkStepNumbers.CheckedChanged += (s, e) => plotPanel.ShowStepNumbers = chkStepNumbers.Checked;
            chkGoldenBracket.CheckedChanged += (s, e) => plotPanel.ShowGoldenBracket = chkGoldenBracket.Checked;

            // Навигация по шагам
            btnFirst.Click += (s, e) => { StopAnimation(); SetCurrentStep(0); };
            btnPrev.Click += (s, e) => { StopAnimation(); SetCurrentStep(trkStep.Value - 1); };
            btnNext.Click += (s, e) => { StopAnimation(); SetCurrentStep(trkStep.Value + 1); };
            btnLast.Click += (s, e) => { StopAnimation(); SetCurrentStep(trkStep.Maximum); };
            trkStep.Scroll += (s, e) => { StopAnimation(); SetCurrentStep(trkStep.Value); };

            cmbSpeed.SelectedIndexChanged += (s, e) => UpdateAnimationSpeed();
            animTimer.Tick += AnimTimer_Tick;

            // Интерактивность 2D-графика
            plotPanel.PointClicked += PlotPanel_PointClicked;
            plotPanel.PointHovered += PlotPanel_PointHovered;

            // Выбор строки в таблице
            dgvSteps.SelectionChanged += DgvSteps_SelectionChanged;

            // Экспорт и меню
            btnExportCsv.Click += (s, e) => ExportCsv();
            btnExportTxt.Click += (s, e) => ExportTxtReport();
            menuExportCsv.Click += (s, e) => ExportCsv();
            menuExportTxt.Click += (s, e) => ExportTxtReport();
            menuExit.Click += (s, e) => Close();

            menuOpenTheory.Click += (s, e) => tabMain.SelectedTab = tabHelp;
            menuSyntaxHint.Click += (s, e) => ShowSyntaxDialog();
            menuAbout.Click += (s, e) => ShowAboutDialog();

            // Enter в поле формулы запускает расчёт
            txtFormula.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RunCalculation(true);
                }
            };

            // Сброс красной подсветки при редактировании
            txtFormula.TextChanged += (s, e) => ResetFieldHighlight(txtFormula);

            // Строгая фильтрация ввода для всех числовых полей
            AttachNumericInputFilter(txtX0, true, false);
            AttachNumericInputFilter(txtY0, true, false);
            AttachNumericInputFilter(txtXMin, true, false);
            AttachNumericInputFilter(txtXMax, true, false);
            AttachNumericInputFilter(txtYMin, true, false);
            AttachNumericInputFilter(txtYMax, true, false);
            AttachNumericInputFilter(txtEpsilon, false, true);
            AttachNumericInputFilter(txtInitialStep, false, true);
        }

        private void AttachNumericInputFilter(TextBox tb, bool allowNegative, bool allowScientific)
        {
            tb.TextChanged += (s, e) => ResetFieldHighlight(tb);
            tb.KeyPress += (s, e) =>
            {
                char ch = e.KeyChar;

                // Разрешаем управляющие клавиши (Backspace, Ctrl+C, Ctrl+V, Ctrl+X, Ctrl+A)
                if (char.IsControl(ch))
                {
                    return;
                }

                // Цифры всегда разрешены
                if (char.IsDigit(ch))
                {
                    return;
                }

                string text = tb.Text;
                int selStart = tb.SelectionStart;
                string selected = tb.SelectedText;
                string remaining = text.Remove(selStart, selected.Length);

                // Десятичный разделитель (. или ,) — только один и не после 'e'/'E'
                if (ch == '.' || ch == ',')
                {
                    int expPos = remaining.IndexOfAny(new char[] { 'e', 'E' });
                    if (remaining.IndexOf('.') >= 0 || remaining.IndexOf(',') >= 0 ||
                        (expPos >= 0 && selStart > expPos))
                    {
                        e.Handled = true;
                    }
                    return;
                }

                // Знак минус: в начале числа (если разрешены отрицательные) или сразу после 'e'/'E'
                if (ch == '-')
                {
                    bool atStart = (selStart == 0 && allowNegative && !remaining.StartsWith("-"));
                    bool afterExp = (allowScientific && selStart > 0 &&
                                     (text[selStart - 1] == 'e' || text[selStart - 1] == 'E'));
                    if (!atStart && !afterExp)
                    {
                        e.Handled = true;
                    }
                    return;
                }

                // Экспоненциальная запись (например, 1e-4) для точности и шага
                if (allowScientific && (ch == 'e' || ch == 'E'))
                {
                    if (selStart == 0 || remaining.IndexOf('e') >= 0 || remaining.IndexOf('E') >= 0)
                    {
                        e.Handled = true;
                    }
                    return;
                }

                // Все остальные символы (пробелы, буквы, лишние знаки) блокируем
                e.Handled = true;
            };
        }

        private static void ResetFieldHighlight(TextBox tb)
        {
            if (tb.BackColor != Color.White)
            {
                tb.BackColor = Color.White;
            }
        }

        private void ClearAllHighlights()
        {
            ResetFieldHighlight(txtFormula);
            ResetFieldHighlight(txtX0);
            ResetFieldHighlight(txtY0);
            ResetFieldHighlight(txtEpsilon);
            ResetFieldHighlight(txtInitialStep);
            ResetFieldHighlight(txtXMin);
            ResetFieldHighlight(txtXMax);
            ResetFieldHighlight(txtYMin);
            ResetFieldHighlight(txtYMax);
        }

        private void ApplyPreset(PresetFunction preset)
        {
            _isUpdatingUi = true;
            try
            {
                txtFormula.Text = preset.Expression;
                cmbGoal.SelectedIndex = (preset.Goal == OptimizationGoal.Minimize) ? 0 : 1;
                txtX0.Text = FormatInputNumber(preset.X0);
                txtY0.Text = FormatInputNumber(preset.Y0);
                txtXMin.Text = FormatInputNumber(preset.XMin);
                txtXMax.Text = FormatInputNumber(preset.XMax);
                txtYMin.Text = FormatInputNumber(preset.YMin);
                txtYMax.Text = FormatInputNumber(preset.YMax);
                txtEpsilon.Text = FormatInputNumber(preset.Epsilon);
                txtInitialStep.Text = FormatInputNumber(preset.InitialStep);
                lblStatusText.Text = preset.Description;
            }
            finally
            {
                _isUpdatingUi = false;
            }

            UpdateMethodControlsState();
        }

        private void UpdateMethodControlsState()
        {
            bool isAdaptive = (cmbMethod.SelectedIndex == 1);
            txtInitialStep.Enabled = isAdaptive;
            lblInitialStep.Enabled = isAdaptive;
            chkGoldenBracket.Enabled = !isAdaptive;
        }

        private void RunCalculation(bool showErrorDialog)
        {
            StopAnimation();
            ClearAllHighlights();

            try
            {
                MathExpressionParser parser;
                try
                {
                    parser = new MathExpressionParser(txtFormula.Text);
                }
                catch
                {
                    txtFormula.BackColor = Color.FromArgb(254, 226, 226);
                    txtFormula.Focus();
                    throw;
                }

                double x0 = ParseDoubleField(txtX0, "x₀");
                double y0 = ParseDoubleField(txtY0, "y₀");
                double eps = ParseDoubleField(txtEpsilon, "точность ε");
                double step = ParseDoubleField(txtInitialStep, "начальный шаг h");
                double xMin = ParseDoubleField(txtXMin, "Xmin");
                double xMax = ParseDoubleField(txtXMax, "Xmax");
                double yMin = ParseDoubleField(txtYMin, "Ymin");
                double yMax = ParseDoubleField(txtYMax, "Ymax");

                OptimizationGoal goal = (cmbGoal.SelectedIndex == 0)
                    ? OptimizationGoal.Minimize
                    : OptimizationGoal.Maximize;

                CoordinateSearchMethod method = (cmbMethod.SelectedIndex == 0)
                    ? CoordinateSearchMethod.GoldenSection
                    : CoordinateSearchMethod.AdaptiveStep;

                SolverParameters parameters = new SolverParameters
                {
                    Function = parser.Evaluate,
                    Expression = parser.Expression,
                    Goal = goal,
                    Method = method,
                    X0 = x0,
                    Y0 = y0,
                    Epsilon = eps,
                    InitialStep = step,
                    MaxIterations = (int)numMaxIter.Value,
                    XMin = xMin,
                    XMax = xMax,
                    YMin = yMin,
                    YMax = yMax
                };

                SolverResult result = CoordinateDescentSolver.Solve(parameters);

                _lastParams = parameters;
                _lastResult = result;

                // Обновляем визуализацию
                plotPanel.SetSurface(parser.Evaluate, xMin, xMax, yMin, yMax, goal);
                int lastStepIdx = result.Steps.Count - 1;
                plotPanel.SetTrajectory(result.Steps, lastStepIdx);

                // Настраиваем ползунок
                _isUpdatingUi = true;
                try
                {
                    trkStep.Minimum = 0;
                    trkStep.Maximum = Math.Max(0, lastStepIdx);
                    trkStep.Value = Math.Max(0, lastStepIdx);
                    UpdateStepCounterLabel(lastStepIdx);
                }
                finally
                {
                    _isUpdatingUi = false;
                }

                // Заполняем таблицу и график сходимости
                PopulateStepsTable(result.Steps);
                convergenceChart.SetData(result.Steps, lastStepIdx);

                // Заполняем сводку
                lblResPoint.Text = string.Format(
                    "Точка (x*, y*): ({0:F5}; {1:F5})",
                    result.OptimalX, result.OptimalY);
                lblResF.Text = string.Format(
                    "Значение f(x*, y*): {0:G8}",
                    result.OptimalF);
                lblResStats.Text = string.Format(
                    "Итераций: {0}  |  Шагов: {1}  |  Вычислений f: {2}",
                    result.Iterations, result.Steps.Count - 1, result.FunctionEvaluations);
                lblResStop.Text = "Статус: " + result.StopReason;

                lblStatusText.Text = string.Format(
                    "Расчёт завершён за {0:F1} мс ({1})",
                    result.ElapsedMs,
                    method == CoordinateSearchMethod.GoldenSection
                        ? "Гаусс–Зейдель + золотое сечение"
                        : "адаптивный шаг");
            }
            catch (Exception ex)
            {
                lblStatusText.Text = "Ошибка расчёта: " + ex.Message;
                if (showErrorDialog)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка входных данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void PopulateStepsTable(List<DescentStep> steps)
        {
            _isUpdatingUi = true;
            try
            {
                dgvSteps.Rows.Clear();
                for (int i = 0; i < steps.Count; i++)
                {
                    DescentStep s = steps[i];
                    dgvSteps.Rows.Add(
                        s.StepIndex,
                        s.Iteration,
                        s.Axis,
                        s.X.ToString("F6"),
                        s.Y.ToString("F6"),
                        s.FValue.ToString("G8"),
                        s.DeltaF.ToString("E2"),
                        s.Distance.ToString("E2"),
                        s.Note);
                }

                if (dgvSteps.Rows.Count > 0)
                {
                    dgvSteps.Rows[dgvSteps.Rows.Count - 1].Selected = true;
                }
            }
            finally
            {
                _isUpdatingUi = false;
            }
        }

        private void SetCurrentStep(int stepIndex)
        {
            if (_lastResult == null || _lastResult.Steps.Count == 0) return;

            int clamped = Math.Max(0, Math.Min(stepIndex, _lastResult.Steps.Count - 1));
            _isUpdatingUi = true;
            try
            {
                trkStep.Value = clamped;
                UpdateStepCounterLabel(clamped);

                if (clamped < dgvSteps.Rows.Count)
                {
                    dgvSteps.ClearSelection();
                    dgvSteps.Rows[clamped].Selected = true;
                    dgvSteps.FirstDisplayedScrollingRowIndex = Math.Max(0, clamped - 3);
                }
            }
            finally
            {
                _isUpdatingUi = false;
            }

            plotPanel.SetVisibleStep(clamped);
            convergenceChart.SetSelectedStep(clamped);
        }

        private void UpdateStepCounterLabel(int current)
        {
            int total = (_lastResult != null && _lastResult.Steps.Count > 0) ? _lastResult.Steps.Count - 1 : 0;
            lblStepCounter.Text = string.Format("Шаг: {0} / {1}", current, total);
        }

        private void ToggleAnimation()
        {
            if (_lastResult == null || _lastResult.Steps.Count <= 1)
            {
                RunCalculation(true);
                if (_lastResult == null || _lastResult.Steps.Count <= 1) return;
            }

            if (animTimer.Enabled)
            {
                StopAnimation();
            }
            else
            {
                tabMain.SelectedTab = tabPlot;
                UpdateAnimationSpeed();
                if (trkStep.Value >= trkStep.Maximum)
                {
                    SetCurrentStep(0);
                }
                animTimer.Start();
                btnAnimate.Text = "Стоп";
            }
        }

        private void StopAnimation()
        {
            if (animTimer.Enabled)
            {
                animTimer.Stop();
            }
            btnAnimate.Text = "Анимация";
        }

        private void UpdateAnimationSpeed()
        {
            switch (cmbSpeed.SelectedIndex)
            {
                case 0: animTimer.Interval = 450; break;
                case 2: animTimer.Interval = 70; break;
                default: animTimer.Interval = 200; break;
            }
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (_lastResult == null || trkStep.Value >= trkStep.Maximum)
            {
                StopAnimation();
                return;
            }
            SetCurrentStep(trkStep.Value + 1);
        }

        private void PlotPanel_PointClicked(double x, double y)
        {
            StopAnimation();
            txtX0.Text = FormatInputNumber(Math.Round(x, 3));
            txtY0.Text = FormatInputNumber(Math.Round(y, 3));
            RunCalculation(false);
        }

        private void PlotPanel_PointHovered(double x, double y, double fVal)
        {
            string fText = (double.IsNaN(fVal) || double.IsInfinity(fVal)) ? "не определено" : fVal.ToString("G6");
            lblHoverCoords.Text = string.Format("x = {0:F3};  y = {1:F3};  f(x, y) = {2}", x, y, fText);
        }

        private void DgvSteps_SelectionChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUi || dgvSteps.SelectedRows.Count == 0) return;
            int idx = dgvSteps.SelectedRows[0].Index;
            StopAnimation();
            SetCurrentStep(idx);
        }

        private void ExportCsv()
        {
            if (_lastResult == null || _lastResult.Steps.Count == 0)
            {
                MessageBox.Show("Сначала выполните расчёт.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                dlg.FileName = "coordinate_descent_steps.csv";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Шаг;Итерация;Ось;x;y;f(x,y);DeltaF;Смещение;Примечание");
                foreach (DescentStep s in _lastResult.Steps)
                {
                    sb.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0};{1};{2};{3:G10};{4:G10};{5:G10};{6:E4};{7:E4};{8}",
                        s.StepIndex, s.Iteration, s.Axis, s.X, s.Y, s.FValue, s.DeltaF, s.Distance, s.Note));
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                lblStatusText.Text = "Таблица сохранена в " + Path.GetFileName(dlg.FileName);
            }
        }

        private void ExportTxtReport()
        {
            if (_lastResult == null || _lastParams == null)
            {
                MessageBox.Show("Сначала выполните расчёт.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                dlg.FileName = "coordinate_descent_report.txt";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("ОТЧЁТ: МЕТОД ПОКООРДИНАТНОГО СПУСКА (2D)");
                sb.AppendLine("============================================================");
                sb.AppendLine("Функция: f(x, y) = " + _lastParams.Expression);
                sb.AppendLine("Цель: " + (_lastParams.Goal == OptimizationGoal.Minimize ? "Минимум" : "Максимум"));
                sb.AppendLine("Метод одномерного поиска: " + (_lastParams.Method == CoordinateSearchMethod.GoldenSection
                    ? "Гаусс–Зейдель + метод золотого сечения"
                    : "Адаптивный шаг (дробление шага)"));
                sb.AppendLine(string.Format("Начальная точка: ({0:G6}; {1:G6})", _lastParams.X0, _lastParams.Y0));
                sb.AppendLine(string.Format("Область: X ∈ [{0:G6}; {1:G6}], Y ∈ [{2:G6}; {3:G6}]",
                    _lastParams.XMin, _lastParams.XMax, _lastParams.YMin, _lastParams.YMax));
                sb.AppendLine(string.Format("Точность ε: {0:G6}", _lastParams.Epsilon));
                sb.AppendLine();
                sb.AppendLine("РЕЗУЛЬТАТЫ:");
                sb.AppendLine(string.Format("  Найденная точка (x*, y*): ({0:F8}; {1:F8})", _lastResult.OptimalX, _lastResult.OptimalY));
                sb.AppendLine(string.Format("  Значение f(x*, y*):       {0:G10}", _lastResult.OptimalF));
                sb.AppendLine(string.Format("  Итераций (циклов):        {0}", _lastResult.Iterations));
                sb.AppendLine(string.Format("  Всего шагов:              {0}", _lastResult.Steps.Count - 1));
                sb.AppendLine(string.Format("  Вычислений функции:       {0}", _lastResult.FunctionEvaluations));
                sb.AppendLine("  Причина останова:         " + _lastResult.StopReason);
                sb.AppendLine();
                sb.AppendLine("ТАБЛИЦА ШАГОВ:");
                sb.AppendLine(string.Format("{0,-5} {1,-6} {2,-8} {3,-13} {4,-13} {5,-14} {6}",
                    "Шаг", "Итер", "Ось", "x", "y", "f(x,y)", "Примечание"));
                foreach (DescentStep s in _lastResult.Steps)
                {
                    sb.AppendLine(string.Format("{0,-5} {1,-6} {2,-8} {3,-13:F6} {4,-13:F6} {5,-14:G8} {6}",
                        s.StepIndex, s.Iteration, s.Axis, s.X, s.Y, s.FValue, s.Note));
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                lblStatusText.Text = "Отчёт сохранён в " + Path.GetFileName(dlg.FileName);
            }
        }

        private void ShowSyntaxDialog()
        {
            MessageBox.Show(
                "Синтаксис ввода формулы f(x, y):\n\n" +
                "• Переменные: x, y\n" +
                "• Константы: pi, e\n" +
                "• Операции: +, -, *, /, ^ (степень)\n" +
                "• Неявное умножение: 2x, 3(x+1), 2sin(x)\n" +
                "• Функции: sin, cos, tan/tg, cot/ctg, asin, acos, atan,\n" +
                "  sinh, cosh, tanh, exp, ln, log, log10, sqrt, abs, sign,\n" +
                "  pow(a, b), min(a, b), max(a, b)\n\n" +
                "Пример: (x - 2)^2 + 3*(y + 1)^2 + x*y",
                "Синтаксис формул",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowAboutDialog()
        {
            MessageBox.Show(
                "Метод покоординатного спуска (2D)\n" +
                "Windows Forms приложение (.NET Framework 4.7.2)\n\n" +
                "Реализованы:\n" +
                "• Метод Гаусса–Зейделя с одномерным поиском методом золотого сечения;\n" +
                "• Вариант с адаптивным шагом и дроблением;\n" +
                "• Парсер произвольных формул f(x, y);\n" +
                "• 2D-визуализация (тепловая карта, линии уровня, траектория, анимация);\n" +
                "• Таблица итераций, график сходимости и встроенная справка.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static double ParseDoubleField(TextBox tb, string fieldName)
        {
            string raw = (tb.Text ?? "").Trim();
            // Запрещаем пробелы внутри числа и более одного десятичного разделителя
            if (raw.Length == 0 || raw.IndexOfAny(new char[] { ' ', '\t', '\r', '\n' }) >= 0)
            {
                tb.BackColor = Color.FromArgb(254, 226, 226);
                tb.Focus();
                throw new FormatException(string.Format(
                    "Некорректное числовое значение в поле «{0}»: «{1}». Введите одно число без пробелов и букв.",
                    fieldName, raw));
            }

            string normalized = raw.Replace(',', '.');
            double val;
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out val) ||
                double.IsNaN(val) || double.IsInfinity(val))
            {
                tb.BackColor = Color.FromArgb(254, 226, 226);
                tb.Focus();
                throw new FormatException(string.Format(
                    "Некорректное числовое значение в поле «{0}»: «{1}». Введите корректное вещественное число.",
                    fieldName, raw));
            }
            return val;
        }

        private static string FormatInputNumber(double value)
        {
            return value.ToString("G", CultureInfo.InvariantCulture);
        }
    }
}
