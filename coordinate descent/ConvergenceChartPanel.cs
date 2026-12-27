using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace coordinate_descent
{
    /// <summary>
    /// График сходимости значения целевой функции f(x_k, y_k) по шагам спуска.
    /// </summary>
    public sealed class ConvergenceChartPanel : Panel
    {
        private List<DescentStep> _steps = new List<DescentStep>();
        private int _selectedStepIndex = -1;

        public ConvergenceChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void SetData(List<DescentStep> steps, int selectedStepIndex)
        {
            _steps = steps ?? new List<DescentStep>();
            _selectedStepIndex = selectedStepIndex;
            Invalidate();
        }

        public void SetSelectedStep(int index)
        {
            _selectedStepIndex = index;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int left = 64;
            int right = 22;
            int top = 28;
            int bottom = 36;
            Rectangle rect = new Rectangle(
                left,
                top,
                Math.Max(40, ClientSize.Width - left - right),
                Math.Max(40, ClientSize.Height - top - bottom));

            using (Font titleFont = new Font("Segoe UI", 9.0f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            {
                g.DrawString("График сходимости f(x, y) по шагам", titleFont, titleBrush, left, 6);
            }

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(248, 250, 252)))
            using (Pen border = new Pen(Color.FromArgb(203, 213, 225), 1f))
            {
                g.FillRectangle(bg, rect);
                g.DrawRectangle(border, rect);
            }

            if (_steps == null || _steps.Count < 2)
            {
                using (Font f = new Font("Segoe UI", 9.0f))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(100, 116, 139)))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Выполните расчёт для построения графика сходимости", f, b, rect, sf);
                }
                return;
            }

            double minF = double.PositiveInfinity;
            double maxF = double.NegativeInfinity;
            for (int i = 0; i < _steps.Count; i++)
            {
                double v = _steps[i].FValue;
                if (double.IsNaN(v) || double.IsInfinity(v)) continue;
                if (v < minF) minF = v;
                if (v > maxF) maxF = v;
            }

            if (double.IsInfinity(minF) || double.IsInfinity(maxF))
            {
                return;
            }

            double span = maxF - minF;
            if (span < 1e-12)
            {
                span = 1.0;
                minF -= 0.5;
                maxF += 0.5;
            }
            else
            {
                minF -= span * 0.08;
                maxF += span * 0.08;
            }

            // Горизонтальная сетка
            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            using (Font tickFont = new Font("Segoe UI", 7.8f))
            using (SolidBrush tickBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            using (StringFormat rightMid = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (StringFormat centerTop = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            {
                int yTicks = 4;
                for (int i = 0; i <= yTicks; i++)
                {
                    float py = rect.Bottom - rect.Height * i / (float)yTicks;
                    double val = minF + (maxF - minF) * i / yTicks;
                    g.DrawLine(gridPen, rect.Left, py, rect.Right, py);
                    g.DrawString(val.ToString("G4"), tickFont, tickBrush, rect.Left - 6, py, rightMid);
                }

                int xTicks = Math.Min(8, _steps.Count - 1);
                for (int i = 0; i <= xTicks; i++)
                {
                    int idx = (int)Math.Round((_steps.Count - 1) * i / (double)xTicks);
                    float px = rect.Left + rect.Width * idx / (float)(_steps.Count - 1);
                    g.DrawLine(gridPen, px, rect.Top, px, rect.Bottom);
                    g.DrawString(idx.ToString(), tickFont, tickBrush, px, rect.Bottom + 4, centerTop);
                }

                g.DrawString("Номер шага", tickFont, tickBrush, rect.Left + rect.Width / 2f, rect.Bottom + 18, centerTop);
            }

            // Точки кривой
            PointF[] pts = new PointF[_steps.Count];
            for (int i = 0; i < _steps.Count; i++)
            {
                float px = rect.Left + rect.Width * i / (float)(_steps.Count - 1);
                double norm = (_steps[i].FValue - minF) / (maxF - minF);
                float py = rect.Bottom - (float)(norm * rect.Height);
                pts[i] = new PointF(px, py);
            }

            // Заливка под графиком
            using (GraphicsPath area = new GraphicsPath())
            {
                area.AddLines(pts);
                area.AddLine(pts[pts.Length - 1], new PointF(pts[pts.Length - 1].X, rect.Bottom));
                area.AddLine(new PointF(pts[pts.Length - 1].X, rect.Bottom), new PointF(pts[0].X, rect.Bottom));
                area.CloseFigure();

                using (LinearGradientBrush fill = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(65, 37, 99, 235),
                    Color.FromArgb(8, 37, 99, 235),
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(fill, area);
                }
            }

            using (Pen curvePen = new Pen(Color.FromArgb(37, 99, 235), 2.2f))
            {
                g.DrawLines(curvePen, pts);
            }

            // Подсветка выбранного шага
            if (_selectedStepIndex >= 0 && _selectedStepIndex < pts.Length)
            {
                PointF sp = pts[_selectedStepIndex];
                using (Pen vLine = new Pen(Color.FromArgb(239, 68, 68), 1.3f))
                using (SolidBrush dot = new SolidBrush(Color.FromArgb(239, 68, 68)))
                using (Pen dotBorder = new Pen(Color.White, 1.8f))
                {
                    vLine.DashStyle = DashStyle.Dash;
                    g.DrawLine(vLine, sp.X, rect.Top, sp.X, rect.Bottom);
                    g.FillEllipse(dot, sp.X - 4.5f, sp.Y - 4.5f, 9f, 9f);
                    g.DrawEllipse(dotBorder, sp.X - 4.5f, sp.Y - 4.5f, 9f, 9f);
                }
            }
        }
    }
}
