using System;
using System.Drawing;
using System.Windows.Forms;

namespace coordinate_descent
{
    /// <summary>
    /// Формирует краткую и наглядную справку о двумерном методе покоординатного спуска.
    /// </summary>
    public static class HelpContentBuilder
    {
        public static void PopulateHelp(RichTextBox rtb)
        {
            if (rtb == null) return;

            rtb.Clear();
            rtb.BackColor = Color.White;

            Font h1 = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            Font h2 = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            Font body = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Font mono = new Font("Consolas", 9.4f, FontStyle.Regular);

            Color primary = Color.FromArgb(30, 64, 175);
            Color accent = Color.FromArgb(15, 118, 110);
            Color dark = Color.FromArgb(30, 41, 59);

            try
            {
                Append(rtb, "Метод покоординатного спуска (2D)\n\n", h1, primary);

                Append(rtb, "1. Суть метода\n", h2, primary);
                Append(rtb,
                    "Метод ищет минимум или максимум функции f(x, y) без вычисления производных. " +
                    "На каждой итерации двумерная задача сводится к двум одномерным:\n" +
                    "  • фиксируем y = y_k и ищем оптимум по X:  x_{k+1} = argmin f(x, y_k);\n" +
                    "  • фиксируем x = x_{k+1} и ищем оптимум по Y:  y_{k+1} = argmin f(x_{k+1}, y).\n\n",
                    body, dark);

                Append(rtb, "2. Одномерный поиск (метод золотого сечения)\n", h2, primary);
                Append(rtb,
                    "На каждом шаге по выбранной оси отрезок [a, b] сжимается с коэффициентом φ = (√5 − 1)/2 ≈ 0.618:\n",
                    body, dark);
                Append(rtb,
                    "  x1 = b − φ·(b − a),   x2 = a + φ·(b − a)\n" +
                    "  если f(x1) < f(x2) → b = x2,  иначе → a = x1\n\n",
                    mono, accent);
                Append(rtb,
                    "В режиме «Адаптивный шаг» вместо золотого сечения выполняются пробные шаги ±h по осям; " +
                    "если улучшения нет, шаг дробится: h ← h / 2.\n" +
                    "Останов: смещение ||Δx|| < ε и |Δf| < ε (или h < ε).\n\n",
                    body, dark);

                Append(rtb, "3. Пример расчёта\n", h2, primary);
                Append(rtb,
                    "  f(x, y) = (x − 2)² + (y + 1)²,   старт: (0; 0),  f(0; 0) = 5\n" +
                    "  Шаг 1 (по X, y = 0):  min (x − 2)² + 1  →  x = 2,  точка (2; 0),   f = 1\n" +
                    "  Шаг 2 (по Y, x = 2):  min 0 + (y + 1)²  →  y = −1, точка (2; −1),  f = 0 (минимум)\n\n",
                    mono, dark);

                Append(rtb, "4. Как читать 2D-график (фон и линии уровня)\n", h2, primary);
                Append(rtb,
                    "  • Цветной фон (тепловая карта) — «вид сверху» на 3D-поверхность f(x, y): тёмно-синий цвет обозначает " +
                    "самые малые значения (дно впадины/минимум), зелёный и жёлтый — средние, оранжево-красный — наибольшие.\n" +
                    "  • Линии уровня соединяют точки с одинаковым значением f(x, y) = const (как горизонтали на карте высот).\n" +
                    "  • Тепловую карту можно отключить галочкой над графиком, оставив только линии уровня.\n\n",
                    body, dark);

                Append(rtb, "5. Управление и ввод формул\n", h2, primary);
                Append(rtb,
                    "  • Клик по 2D-графику задаёт новую начальную точку (x₀, y₀).\n" +
                    "  • Операции: +, -, *, /, ^  |  Константы: pi, e  |  Дробь через точку (0.5).\n" +
                    "  • Функции: sin, cos, tan/tg, exp, ln, log10, sqrt, abs, pow(a, b).\n",
                    body, dark);

                rtb.SelectionStart = 0;
                rtb.ScrollToCaret();
            }
            finally
            {
                h1.Dispose();
                h2.Dispose();
                body.Dispose();
                mono.Dispose();
            }
        }

        private static void Append(RichTextBox rtb, string text, Font font, Color color)
        {
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionFont = font;
            rtb.SelectionColor = color;
            rtb.AppendText(text);
        }
    }
}
