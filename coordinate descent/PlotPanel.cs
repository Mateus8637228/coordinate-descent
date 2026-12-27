using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace coordinate_descent
{
    /// <summary>
    /// Интерактивный 2D-график: тепловая карта f(x, y), линии уровня (Marching Squares),
    /// координатная сетка, траектория покоординатного спуска и отрезок золотого сечения.
    /// </summary>
    public sealed class PlotPanel : Panel
    {
        private const int MarginLeft = 58;
        private const int MarginTop = 22;
        private const int MarginBottom = 42;
        private const int MarginRight = 84;
        private const int ContourGridSize = 84;
        private const int HeatmapResolution = 220;

        private Func<double, double, double> _func;
        private double _xMin = -5.0;
        private double _xMax = 5.0;
        private double _yMin = -5.0;
        private double _yMax = 5.0;
        private OptimizationGoal _goal = OptimizationGoal.Minimize;

        private List<DescentStep> _steps = new List<DescentStep>();
        private int _visibleStepIndex = -1;

        private Bitmap _heatmapBitmap;
        private double[,] _contourGrid;
        private double _displayMin;
        private double _displayMax;
        private double _actualMin;
        private double _actualMax;
        private bool _hasValidSurface;

        private bool _showHeatmap = true;
        private bool _showContours = true;
        private bool _showGrid = true;
        private bool _showStepNumbers = false;
        private bool _showGoldenBracket = true;

        public event Action<double, double> PointClicked;
        public event Action<double, double, double> PointHovered;

        public bool ShowHeatmap
        {
            get { return _showHeatmap; }
            set { _showHeatmap = value; Invalidate(); }
        }

        public bool ShowContours
        {
            get { return _showContours; }
            set { _showContours = value; Invalidate(); }
        }

        public bool ShowGrid
        {
            get { return _showGrid; }
            set { _showGrid = value; Invalidate(); }
        }

        public bool ShowStepNumbers
        {
            get { return _showStepNumbers; }
            set { _showStepNumbers = value; Invalidate(); }
        }

        public bool ShowGoldenBracket
        {
            get { return _showGoldenBracket; }
            set { _showGoldenBracket = value; Invalidate(); }
        }

        public PlotPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(248, 250, 252);
            Cursor = Cursors.Cross;
        }

        public void SetSurface(
            Func<double, double, double> func,
            double xMin,
            double xMax,
            double yMin,
            double yMax,
            OptimizationGoal goal)
        {
            _func = func;
            _xMin = xMin;
            _xMax = xMax;
            _yMin = yMin;
            _yMax = yMax;
            _goal = goal;

            RebuildSurfaceCache();
            Invalidate();
        }

        public void SetTrajectory(List<DescentStep> steps, int visibleStepIndex)
        {
            _steps = steps ?? new List<DescentStep>();
            if (_steps.Count == 0)
            {
                _visibleStepIndex = -1;
            }
            else
            {
                _visibleStepIndex = Math.Max(0, Math.Min(visibleStepIndex, _steps.Count - 1));
            }
            Invalidate();
        }

        public void SetVisibleStep(int index)
        {
            if (_steps == null || _steps.Count == 0)
            {
                _visibleStepIndex = -1;
            }
            else
            {
                _visibleStepIndex = Math.Max(0, Math.Min(index, _steps.Count - 1));
            }
            Invalidate();
        }

        private Rectangle GetPlotRect()
        {
            int w = Math.Max(40, ClientSize.Width - MarginLeft - MarginRight);
            int h = Math.Max(40, ClientSize.Height - MarginTop - MarginBottom);
            return new Rectangle(MarginLeft, MarginTop, w, h);
        }

        private PointF WorldToScreen(double x, double y, Rectangle plot)
        {
            float sx = plot.Left + (float)((x - _xMin) / (_xMax - _xMin) * plot.Width);
            float sy = plot.Bottom - (float)((y - _yMin) / (_yMax - _yMin) * plot.Height);
            return new PointF(sx, sy);
        }

        private bool ScreenToWorld(Point pt, Rectangle plot, out double wx, out double wy)
        {
            wx = 0;
            wy = 0;
            if (!plot.Contains(pt) || plot.Width <= 0 || plot.Height <= 0)
            {
                return false;
            }
            wx = _xMin + (pt.X - plot.Left) * (_xMax - _xMin) / plot.Width;
            wy = _yMin + (plot.Bottom - pt.Y) * (_yMax - _yMin) / plot.Height;
            return true;
        }

        private void RebuildSurfaceCache()
        {
            if (_heatmapBitmap != null)
            {
                _heatmapBitmap.Dispose();
                _heatmapBitmap = null;
            }

            _hasValidSurface = false;
            _contourGrid = null;

            if (_func == null || _xMax <= _xMin || _yMax <= _yMin)
            {
                return;
            }

            // 1. Строим сетку для линий уровня и оценки диапазона значений
            int n = ContourGridSize;
            _contourGrid = new double[n + 1, n + 1];
            List<double> finiteValues = new List<double>((n + 1) * (n + 1));

            for (int iy = 0; iy <= n; iy++)
            {
                double y = _yMin + (_yMax - _yMin) * iy / n;
                for (int ix = 0; ix <= n; ix++)
                {
                    double x = _xMin + (_xMax - _xMin) * ix / n;
                    double val = SafeEval(x, y);
                    _contourGrid[ix, iy] = val;
                    if (!double.IsNaN(val) && !double.IsInfinity(val))
                    {
                        finiteValues.Add(val);
                    }
                }
            }

            if (finiteValues.Count < 4)
            {
                return;
            }

            finiteValues.Sort();
            _actualMin = finiteValues[0];
            _actualMax = finiteValues[finiteValues.Count - 1];

            // Используем 96-й перцентиль сверху (или 4-й снизу для максимума),
            // чтобы на функциях вроде Розенброка/Химмельблау рельеф в долине был хорошо виден
            int lowIdx = (int)(finiteValues.Count * 0.02);
            int highIdx = (int)(finiteValues.Count * 0.96);
            if (highIdx >= finiteValues.Count) highIdx = finiteValues.Count - 1;

            if (_goal == OptimizationGoal.Minimize)
            {
                _displayMin = _actualMin;
                _displayMax = finiteValues[highIdx];
            }
            else
            {
                _displayMin = finiteValues[lowIdx];
                _displayMax = _actualMax;
            }

            if (_displayMax - _displayMin < 1e-12)
            {
                _displayMax = _displayMin + 1.0;
            }

            // 2. Генерируем Bitmap тепловой карты через LockBits
            int bw = HeatmapResolution;
            int bh = HeatmapResolution;
            Bitmap bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb);
            BitmapData bmpData = bmp.LockBits(
                new Rectangle(0, 0, bw, bh),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);

            byte[] pixels = new byte[Math.Abs(bmpData.Stride) * bh];
            int stride = bmpData.Stride;

            for (int py = 0; py < bh; py++)
            {
                // py = 0 — верхний край (yMax), py = bh - 1 — нижний край (yMin)
                double y = _yMax - (_yMax - _yMin) * py / (bh - 1);
                int rowOffset = py * stride;

                for (int px = 0; px < bw; px++)
                {
                    double x = _xMin + (_xMax - _xMin) * px / (bw - 1);
                    double val = SafeEval(x, y);
                    Color c = ValueToColor(val);

                    int idx = rowOffset + px * 4;
                    pixels[idx] = c.B;
                    pixels[idx + 1] = c.G;
                    pixels[idx + 2] = c.R;
                    pixels[idx + 3] = 255;
                }
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, pixels.Length);
            bmp.UnlockBits(bmpData);

            _heatmapBitmap = bmp;
            _hasValidSurface = true;
        }

        private double SafeEval(double x, double y)
        {
            try
            {
                double v = _func(x, y);
                if (double.IsNaN(v) || double.IsInfinity(v)) return double.NaN;
                return v;
            }
            catch
            {
                return double.NaN;
            }
        }

        private Color ValueToColor(double val)
        {
            if (double.IsNaN(val) || double.IsInfinity(val))
            {
                return Color.FromArgb(220, 224, 230);
            }

            double norm = (val - _displayMin) / (_displayMax - _displayMin);
            norm = CoordinateDescentSolver.Clamp(norm, 0.0, 1.0);

            // Нелинейная компрессия для лучшей читаемости оврагов
            if (_goal == OptimizationGoal.Minimize)
            {
                norm = Math.Pow(norm, 0.62);
            }
            else
            {
                norm = 1.0 - Math.Pow(1.0 - norm, 0.62);
            }

            return SamplePalette(norm);
        }

        /// <summary>
        /// Контрастная палитра (тёмно-синий -> бирюзовый -> зелёный -> жёлтый -> оранжево-красный).
        /// </summary>
        private static Color SamplePalette(double t)
        {
            t = CoordinateDescentSolver.Clamp(t, 0.0, 1.0);

            Color[] stops = new Color[]
            {
                Color.FromArgb(24, 38, 102),
                Color.FromArgb(30, 108, 168),
                Color.FromArgb(46, 173, 146),
                Color.FromArgb(168, 214, 92),
                Color.FromArgb(249, 198, 66),
                Color.FromArgb(226, 88, 52)
            };

            double scaled = t * (stops.Length - 1);
            int i0 = (int)Math.Floor(scaled);
            int i1 = Math.Min(i0 + 1, stops.Length - 1);
            double frac = scaled - i0;

            int r = (int)(stops[i0].R + (stops[i1].R - stops[i0].R) * frac);
            int g = (int)(stops[i0].G + (stops[i1].G - stops[i0].G) * frac);
            int b = (int)(stops[i0].B + (stops[i1].B - stops[i0].B) * frac);
            return Color.FromArgb(r, g, b);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle plot = GetPlotRect();

            // Фон области графика
            using (SolidBrush bg = new SolidBrush(Color.White))
            {
                g.FillRectangle(bg, plot);
            }

            if (_hasValidSurface)
            {
                GraphicsState saved = g.Save();
                g.SetClip(plot);

                if (_showHeatmap && _heatmapBitmap != null)
                {
                    g.InterpolationMode = InterpolationMode.Bilinear;
                    g.DrawImage(_heatmapBitmap, plot);
                }

                if (_showContours && _contourGrid != null)
                {
                    DrawContours(g, plot);
                }

                if (_showGrid)
                {
                    DrawGrid(g, plot);
                }

                DrawGoldenBracketOverlay(g, plot);
                DrawTrajectory(g, plot);

                g.Restore(saved);
            }
            else if (_showGrid)
            {
                GraphicsState saved = g.Save();
                g.SetClip(plot);
                DrawGrid(g, plot);
                g.Restore(saved);
            }

            // Рамка графика
            using (Pen borderPen = new Pen(Color.FromArgb(100, 116, 139), 1.2f))
            {
                g.DrawRectangle(borderPen, plot);
            }

            DrawAxesLabels(g, plot);

            if (_hasValidSurface && _showHeatmap)
            {
                DrawColorBar(g, plot);
            }

            DrawLegend(g, plot);
        }

        private void DrawContours(Graphics g, Rectangle plot)
        {
            int n = ContourGridSize;
            int levelCount = 14;
            Color lineColor = _showHeatmap
                ? Color.FromArgb(115, 255, 255, 255)
                : Color.FromArgb(160, 51, 65, 85);

            using (Pen contourPen = new Pen(lineColor, 1.0f))
            {
                for (int lv = 1; lv < levelCount; lv++)
                {
                    double frac = (double)lv / levelCount;
                    double level;
                    if (_goal == OptimizationGoal.Minimize)
                    {
                        level = _displayMin + (_displayMax - _displayMin) * Math.Pow(frac, 1.7);
                    }
                    else
                    {
                        level = _displayMax - (_displayMax - _displayMin) * Math.Pow(frac, 1.7);
                    }

                    for (int iy = 0; iy < n; iy++)
                    {
                        double y0 = _yMin + (_yMax - _yMin) * iy / n;
                        double y1 = _yMin + (_yMax - _yMin) * (iy + 1) / n;

                        for (int ix = 0; ix < n; ix++)
                        {
                            double v00 = _contourGrid[ix, iy];
                            double v10 = _contourGrid[ix + 1, iy];
                            double v11 = _contourGrid[ix + 1, iy + 1];
                            double v01 = _contourGrid[ix, iy + 1];

                            if (double.IsNaN(v00) || double.IsNaN(v10) ||
                                double.IsNaN(v11) || double.IsNaN(v01))
                            {
                                continue;
                            }

                            int mask = 0;
                            if (v00 >= level) mask |= 1;
                            if (v10 >= level) mask |= 2;
                            if (v11 >= level) mask |= 4;
                            if (v01 >= level) mask |= 8;

                            if (mask == 0 || mask == 15) continue;

                            double x0 = _xMin + (_xMax - _xMin) * ix / n;
                            double x1 = _xMin + (_xMax - _xMin) * (ix + 1) / n;

                            List<PointF> pts = new List<PointF>(4);

                            // Нижнее ребро (00 - 10)
                            if (((mask & 1) != 0) != ((mask & 2) != 0))
                            {
                                double t = Interp(v00, v10, level);
                                pts.Add(WorldToScreen(x0 + t * (x1 - x0), y0, plot));
                            }
                            // Правое ребро (10 - 11)
                            if (((mask & 2) != 0) != ((mask & 4) != 0))
                            {
                                double t = Interp(v10, v11, level);
                                pts.Add(WorldToScreen(x1, y0 + t * (y1 - y0), plot));
                            }
                            // Верхнее ребро (01 - 11)
                            if (((mask & 8) != 0) != ((mask & 4) != 0))
                            {
                                double t = Interp(v01, v11, level);
                                pts.Add(WorldToScreen(x0 + t * (x1 - x0), y1, plot));
                            }
                            // Левое ребро (00 - 01)
                            if (((mask & 1) != 0) != ((mask & 8) != 0))
                            {
                                double t = Interp(v00, v01, level);
                                pts.Add(WorldToScreen(x0, y0 + t * (y1 - y0), plot));
                            }

                            if (pts.Count == 2)
                            {
                                g.DrawLine(contourPen, pts[0], pts[1]);
                            }
                            else if (pts.Count == 4)
                            {
                                g.DrawLine(contourPen, pts[0], pts[1]);
                                g.DrawLine(contourPen, pts[2], pts[3]);
                            }
                        }
                    }
                }
            }
        }

        private static double Interp(double v1, double v2, double level)
        {
            double diff = v2 - v1;
            if (Math.Abs(diff) < 1e-14) return 0.5;
            return CoordinateDescentSolver.Clamp((level - v1) / diff, 0.0, 1.0);
        }

        private void DrawGrid(Graphics g, Rectangle plot)
        {
            double stepX = ComputeNiceStep(_xMax - _xMin, 7);
            double stepY = ComputeNiceStep(_yMax - _yMin, 7);

            Color gridColor = _showHeatmap
                ? Color.FromArgb(55, 255, 255, 255)
                : Color.FromArgb(220, 226, 232);
            Color zeroAxisColor = _showHeatmap
                ? Color.FromArgb(145, 255, 255, 255)
                : Color.FromArgb(120, 130, 145);

            using (Pen gridPen = new Pen(gridColor, 1f))
            using (Pen zeroPen = new Pen(zeroAxisColor, 1.4f))
            {
                zeroPen.DashStyle = DashStyle.Dash;

                double startX = Math.Ceiling(_xMin / stepX) * stepX;
                for (double x = startX; x <= _xMax + 1e-9; x += stepX)
                {
                    PointF p1 = WorldToScreen(x, _yMin, plot);
                    PointF p2 = WorldToScreen(x, _yMax, plot);
                    g.DrawLine(Math.Abs(x) < stepX * 0.01 ? zeroPen : gridPen, p1, p2);
                }

                double startY = Math.Ceiling(_yMin / stepY) * stepY;
                for (double y = startY; y <= _yMax + 1e-9; y += stepY)
                {
                    PointF p1 = WorldToScreen(_xMin, y, plot);
                    PointF p2 = WorldToScreen(_xMax, y, plot);
                    g.DrawLine(Math.Abs(y) < stepY * 0.01 ? zeroPen : gridPen, p1, p2);
                }
            }
        }

        private void DrawAxesLabels(Graphics g, Rectangle plot)
        {
            double stepX = ComputeNiceStep(_xMax - _xMin, 7);
            double stepY = ComputeNiceStep(_yMax - _yMin, 7);

            using (Font tickFont = new Font("Segoe UI", 8.2f))
            using (Font axisFont = new Font("Segoe UI", 9.2f, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            using (Pen tickPen = new Pen(Color.FromArgb(100, 116, 139), 1f))
            using (StringFormat centerTop = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            using (StringFormat rightMid = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                double startX = Math.Ceiling(_xMin / stepX) * stepX;
                for (double x = startX; x <= _xMax + 1e-9; x += stepX)
                {
                    PointF pt = WorldToScreen(x, _yMin, plot);
                    g.DrawLine(tickPen, pt.X, plot.Bottom, pt.X, plot.Bottom + 4);
                    double cleanX = Math.Abs(x) < 1e-10 ? 0.0 : x;
                    g.DrawString(cleanX.ToString("G4"), tickFont, textBrush, pt.X, plot.Bottom + 6, centerTop);
                }

                double startY = Math.Ceiling(_yMin / stepY) * stepY;
                for (double y = startY; y <= _yMax + 1e-9; y += stepY)
                {
                    PointF pt = WorldToScreen(_xMin, y, plot);
                    g.DrawLine(tickPen, plot.Left - 4, pt.Y, plot.Left, pt.Y);
                    double cleanY = Math.Abs(y) < 1e-10 ? 0.0 : y;
                    g.DrawString(cleanY.ToString("G4"), tickFont, textBrush, plot.Left - 6, pt.Y, rightMid);
                }

                // Подписи осей X и Y
                g.DrawString("X", axisFont, textBrush, plot.Left + plot.Width / 2f, plot.Bottom + 23, centerTop);
                g.DrawString("Y", axisFont, textBrush, 12, plot.Top + plot.Height / 2f - 8);
            }
        }

        private void DrawGoldenBracketOverlay(Graphics g, Rectangle plot)
        {
            if (!_showGoldenBracket || _steps == null || _visibleStepIndex <= 0 || _visibleStepIndex >= _steps.Count)
            {
                return;
            }

            DescentStep step = _steps[_visibleStepIndex];
            if (!step.HasBracket) return;

            PointF p1, p2;
            Color accent;
            if (step.Axis == "X")
            {
                p1 = WorldToScreen(step.BracketA, step.Y, plot);
                p2 = WorldToScreen(step.BracketB, step.Y, plot);
                accent = Color.FromArgb(220, 0, 229, 255);
            }
            else if (step.Axis == "Y")
            {
                p1 = WorldToScreen(step.X, step.BracketA, plot);
                p2 = WorldToScreen(step.X, step.BracketB, plot);
                accent = Color.FromArgb(220, 255, 193, 7);
            }
            else
            {
                return;
            }

            using (Pen shadow = new Pen(Color.FromArgb(140, 15, 23, 42), 3.6f))
            using (Pen dash = new Pen(accent, 1.8f))
            {
                dash.DashStyle = DashStyle.Dash;
                g.DrawLine(shadow, p1, p2);
                g.DrawLine(dash, p1, p2);

                // Засечки на концах отрезка [a, b]
                float cap = 6f;
                if (step.Axis == "X")
                {
                    g.DrawLine(dash, p1.X, p1.Y - cap, p1.X, p1.Y + cap);
                    g.DrawLine(dash, p2.X, p2.Y - cap, p2.X, p2.Y + cap);
                }
                else
                {
                    g.DrawLine(dash, p1.X - cap, p1.Y, p1.X + cap, p1.Y);
                    g.DrawLine(dash, p2.X - cap, p2.Y, p2.X + cap, p2.Y);
                }
            }
        }

        private void DrawTrajectory(Graphics g, Rectangle plot)
        {
            if (_steps == null || _steps.Count == 0 || _visibleStepIndex < 0)
            {
                return;
            }

            int lastIdx = Math.Min(_visibleStepIndex, _steps.Count - 1);

            Color xStepColor = Color.FromArgb(0, 229, 255);     // Ярко-голубой для шага по X
            Color yStepColor = Color.FromArgb(255, 179, 0);     // Ярко-янтарный для шага по Y
            Color outlineColor = Color.FromArgb(200, 15, 23, 42);

            using (Pen shadowPen = new Pen(outlineColor, 4.2f))
            using (Pen xPen = new Pen(xStepColor, 2.3f))
            using (Pen yPen = new Pen(yStepColor, 2.3f))
            {
                shadowPen.StartCap = LineCap.Round;
                shadowPen.EndCap = LineCap.Round;
                xPen.StartCap = LineCap.Round;
                xPen.EndCap = LineCap.Round;
                yPen.StartCap = LineCap.Round;
                yPen.EndCap = LineCap.Round;

                for (int i = 1; i <= lastIdx; i++)
                {
                    DescentStep prev = _steps[i - 1];
                    DescentStep curr = _steps[i];

                    PointF p1 = WorldToScreen(prev.X, prev.Y, plot);
                    PointF p2 = WorldToScreen(curr.X, curr.Y, plot);

                    float dist = (float)Math.Sqrt((p2.X - p1.X) * (p2.X - p1.X) + (p2.Y - p1.Y) * (p2.Y - p1.Y));
                    if (dist < 0.5f) continue;

                    g.DrawLine(shadowPen, p1, p2);
                    Pen activePen = (curr.Axis == "Y") ? yPen : xPen;
                    g.DrawLine(activePen, p1, p2);

                    if (dist >= 18f)
                    {
                        DrawArrowHead(g, activePen, p1, p2);
                    }
                }
            }

            // Промежуточные точки
            using (SolidBrush dotBrush = new SolidBrush(Color.White))
            using (Pen dotBorder = new Pen(Color.FromArgb(15, 23, 42), 1.3f))
            using (Font numFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (SolidBrush numBg = new SolidBrush(Color.FromArgb(175, 15, 23, 42)))
            using (SolidBrush numFg = new SolidBrush(Color.White))
            {
                for (int i = 1; i < lastIdx; i++)
                {
                    PointF pt = WorldToScreen(_steps[i].X, _steps[i].Y, plot);
                    g.FillEllipse(dotBrush, pt.X - 3f, pt.Y - 3f, 6f, 6f);
                    g.DrawEllipse(dotBorder, pt.X - 3f, pt.Y - 3f, 6f, 6f);

                    if (_showStepNumbers && (i <= 25 || i % 5 == 0))
                    {
                        string lbl = i.ToString();
                        SizeF sz = g.MeasureString(lbl, numFont);
                        g.FillRectangle(numBg, pt.X + 4, pt.Y - sz.Height - 2, sz.Width, sz.Height);
                        g.DrawString(lbl, numFont, numFg, pt.X + 4, pt.Y - sz.Height - 2);
                    }
                }
            }

            // Стартовая точка (зелёный маркер)
            PointF startPt = WorldToScreen(_steps[0].X, _steps[0].Y, plot);
            DrawMarker(g, startPt, 6.5f, Color.FromArgb(34, 197, 94), Color.White, "Старт");

            // Текущая / конечная точка (красный маркер)
            if (lastIdx > 0)
            {
                PointF endPt = WorldToScreen(_steps[lastIdx].X, _steps[lastIdx].Y, plot);
                bool isFinal = (lastIdx == _steps.Count - 1);
                string label = isFinal
                    ? (_goal == OptimizationGoal.Minimize ? "Минимум" : "Максимум")
                    : string.Format("Шаг {0}", lastIdx);
                Color markerColor = isFinal ? Color.FromArgb(239, 68, 68) : Color.FromArgb(245, 158, 11);
                DrawMarker(g, endPt, 7.5f, markerColor, Color.White, label);

                // Кольцо подсветки вокруг текущего шага
                using (Pen ring = new Pen(Color.FromArgb(220, 255, 255, 255), 2.0f))
                {
                    g.DrawEllipse(ring, endPt.X - 11f, endPt.Y - 11f, 22f, 22f);
                }
            }
        }

        private static void DrawArrowHead(Graphics g, Pen pen, PointF p1, PointF p2)
        {
            double angle = Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
            double arrowLen = 8.0;
            double arrowAngle = 0.48;

            // Стрелка рисуется в середине отрезка, чтобы не перекрывать вершины
            PointF mid = new PointF((p1.X + p2.X) * 0.5f, (p1.Y + p2.Y) * 0.5f);

            PointF wing1 = new PointF(
                mid.X - (float)(arrowLen * Math.Cos(angle - arrowAngle)),
                mid.Y - (float)(arrowLen * Math.Sin(angle - arrowAngle)));
            PointF wing2 = new PointF(
                mid.X - (float)(arrowLen * Math.Cos(angle + arrowAngle)),
                mid.Y - (float)(arrowLen * Math.Sin(angle + arrowAngle)));

            g.DrawLine(pen, mid, wing1);
            g.DrawLine(pen, mid, wing2);
        }

        private static void DrawMarker(Graphics g, PointF pt, float radius, Color fill, Color border, string label)
        {
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 2.2f))
            {
                g.FillEllipse(shadow, pt.X - radius + 1.5f, pt.Y - radius + 1.5f, radius * 2, radius * 2);
                g.FillEllipse(b, pt.X - radius, pt.Y - radius, radius * 2, radius * 2);
                g.DrawEllipse(p, pt.X - radius, pt.Y - radius, radius * 2, radius * 2);
            }

            if (!string.IsNullOrEmpty(label))
            {
                using (Font f = new Font("Segoe UI", 8.0f, FontStyle.Bold))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(195, 15, 23, 42)))
                using (SolidBrush fg = new SolidBrush(Color.White))
                {
                    SizeF sz = g.MeasureString(label, f);
                    float tx = pt.X + radius + 4;
                    float ty = pt.Y - sz.Height * 0.5f;
                    g.FillRectangle(bg, tx - 2, ty - 1, sz.Width + 4, sz.Height + 2);
                    g.DrawString(label, f, fg, tx, ty);
                }
            }
        }

        private void DrawColorBar(Graphics g, Rectangle plot)
        {
            int barX = plot.Right + 14;
            int barW = 14;
            int barY = plot.Top;
            int barH = plot.Height;

            if (barH < 30) return;

            for (int i = 0; i < barH; i++)
            {
                double t = 1.0 - (double)i / (barH - 1);
                using (Pen p = new Pen(SamplePalette(t)))
                {
                    g.DrawLine(p, barX, barY + i, barX + barW, barY + i);
                }
            }

            using (Pen border = new Pen(Color.FromArgb(100, 116, 139), 1f))
            {
                g.DrawRectangle(border, barX, barY, barW, barH);
            }

            using (Font f = new Font("Segoe UI", 7.8f))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(51, 65, 85)))
            {
                g.DrawString("f(x,y)", f, brush, barX - 2, barY - 16);
                g.DrawString(FormatShort(_displayMax), f, brush, barX + barW + 4, barY - 4);
                g.DrawString(FormatShort((_displayMin + _displayMax) * 0.5), f, brush, barX + barW + 4, barY + barH / 2f - 6);
                g.DrawString(FormatShort(_displayMin), f, brush, barX + barW + 4, barY + barH - 10);
            }
        }

        private void DrawLegend(Graphics g, Rectangle plot)
        {
            int lx = plot.Left + 10;
            int ly = plot.Top + 10;
            int lw = 148;
            int lh = 76;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(205, 15, 23, 42)))
            using (Pen border = new Pen(Color.FromArgb(140, 255, 255, 255), 1f))
            using (Font f = new Font("Segoe UI", 8.0f))
            using (SolidBrush fg = new SolidBrush(Color.White))
            using (Pen xPen = new Pen(Color.FromArgb(0, 229, 255), 2.5f))
            using (Pen yPen = new Pen(Color.FromArgb(255, 179, 0), 2.5f))
            using (SolidBrush startBrush = new SolidBrush(Color.FromArgb(34, 197, 94)))
            using (SolidBrush endBrush = new SolidBrush(Color.FromArgb(239, 68, 68)))
            {
                g.FillRectangle(bg, lx, ly, lw, lh);
                g.DrawRectangle(border, lx, ly, lw, lh);

                g.DrawLine(xPen, lx + 8, ly + 14, lx + 26, ly + 14);
                g.DrawString("Шаг по оси X", f, fg, lx + 32, ly + 7);

                g.DrawLine(yPen, lx + 8, ly + 31, lx + 26, ly + 31);
                g.DrawString("Шаг по оси Y", f, fg, lx + 32, ly + 24);

                g.FillEllipse(startBrush, lx + 12, ly + 43, 9, 9);
                g.DrawString("Начальная точка", f, fg, lx + 32, ly + 41);

                g.FillEllipse(endBrush, lx + 12, ly + 59, 9, 9);
                g.DrawString("Найденный оптимум", f, fg, lx + 32, ly + 57);
            }
        }

        private static string FormatShort(double v)
        {
            if (Math.Abs(v) >= 10000 || (Math.Abs(v) > 0 && Math.Abs(v) < 0.01))
            {
                return v.ToString("E1");
            }
            return v.ToString("G4");
        }

        private static double ComputeNiceStep(double range, int targetTicks)
        {
            if (range <= 0 || targetTicks <= 0) return 1.0;
            double rough = range / targetTicks;
            double pow10 = Math.Pow(10.0, Math.Floor(Math.Log10(rough)));
            double frac = rough / pow10;
            double nice;
            if (frac <= 1.5) nice = 1.0;
            else if (frac <= 3.0) nice = 2.0;
            else if (frac <= 7.0) nice = 5.0;
            else nice = 10.0;
            return nice * pow10;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            Rectangle plot = GetPlotRect();
            double wx, wy;
            if (ScreenToWorld(e.Location, plot, out wx, out wy))
            {
                Action<double, double> handler = PointClicked;
                if (handler != null)
                {
                    handler(wx, wy);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Rectangle plot = GetPlotRect();
            double wx, wy;
            if (ScreenToWorld(e.Location, plot, out wx, out wy))
            {
                double val = (_func != null) ? SafeEval(wx, wy) : double.NaN;
                Action<double, double, double> handler = PointHovered;
                if (handler != null)
                {
                    handler(wx, wy, val);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _heatmapBitmap != null)
            {
                _heatmapBitmap.Dispose();
                _heatmapBitmap = null;
            }
            base.Dispose(disposing);
        }
    }
}
