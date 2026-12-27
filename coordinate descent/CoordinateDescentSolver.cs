using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace coordinate_descent
{
    public enum OptimizationGoal
    {
        Minimize,
        Maximize
    }

    public enum CoordinateSearchMethod
    {
        /// <summary>
        /// Циклический покоординатный спуск (метод Гаусса–Зейделя)
        /// с одномерной оптимизацией методом золотого сечения.
        /// </summary>
        GoldenSection,

        /// <summary>
        /// Покоординатный спуск с адаптивным дискретным шагом и его дроблением.
        /// </summary>
        AdaptiveStep
    }

    public sealed class SolverParameters
    {
        public Func<double, double, double> Function { get; set; }
        public string Expression { get; set; }
        public OptimizationGoal Goal { get; set; }
        public CoordinateSearchMethod Method { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double Epsilon { get; set; }
        public double InitialStep { get; set; }
        public int MaxIterations { get; set; }
        public double XMin { get; set; }
        public double XMax { get; set; }
        public double YMin { get; set; }
        public double YMax { get; set; }
    }

    public sealed class DescentStep
    {
        public int StepIndex { get; set; }
        public int Iteration { get; set; }
        public string Axis { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double FValue { get; set; }
        public double DeltaF { get; set; }
        public double Distance { get; set; }
        public double CurrentStepSize { get; set; }
        public bool HasBracket { get; set; }
        public double BracketA { get; set; }
        public double BracketB { get; set; }
        public int OneDimIterations { get; set; }
        public string Note { get; set; }
    }

    public sealed class SolverResult
    {
        public List<DescentStep> Steps { get; set; }
        public double OptimalX { get; set; }
        public double OptimalY { get; set; }
        public double OptimalF { get; set; }
        public int Iterations { get; set; }
        public int FunctionEvaluations { get; set; }
        public bool Converged { get; set; }
        public string StopReason { get; set; }
        public double ElapsedMs { get; set; }
    }

    public sealed class PresetFunction
    {
        public string Name { get; set; }
        public string Expression { get; set; }
        public OptimizationGoal Goal { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double XMin { get; set; }
        public double XMax { get; set; }
        public double YMin { get; set; }
        public double YMax { get; set; }
        public double Epsilon { get; set; }
        public double InitialStep { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>
    /// Реализация двумерного метода покоординатного спуска (Гаусса–Зейделя и с адаптивным шагом).
    /// </summary>
    public static class CoordinateDescentSolver
    {
        private static readonly double GoldenRatio = (Math.Sqrt(5.0) - 1.0) / 2.0; // ~0.6180339887

        public static List<PresetFunction> GetPresets()
        {
            return new List<PresetFunction>
            {
                new PresetFunction
                {
                    Name = "Эллиптический овраг (повёрнутый)",
                    Expression = "2*(x - 1)^2 + 4*(y + 1.5)^2 + 2.5*x*y - 3*x + 2*y",
                    Goal = OptimizationGoal.Minimize,
                    X0 = -3.5,
                    Y0 = 3.0,
                    XMin = -5.0,
                    XMax = 5.0,
                    YMin = -5.0,
                    YMax = 5.0,
                    Epsilon = 0.001,
                    InitialStep = 0.5,
                    Description = "Классическая квадратичная функция с косыми линиями уровня — наглядно показывает зигзагообразную траекторию спуска."
                },
                new PresetFunction
                {
                    Name = "Квадратичный параболоид (простой)",
                    Expression = "(x - 2)^2 + 2*(y + 1)^2 + 3",
                    Goal = OptimizationGoal.Minimize,
                    X0 = -3.0,
                    Y0 = 3.5,
                    XMin = -5.0,
                    XMax = 6.0,
                    YMin = -5.0,
                    YMax = 5.0,
                    Epsilon = 0.001,
                    InitialStep = 0.5,
                    Description = "Линии уровня выровнены по осям — метод золотого сечения находит минимум ровно за 1 цикл (2 шага)!"
                },
                new PresetFunction
                {
                    Name = "Функция Розенброка (банановая)",
                    Expression = "(1 - x)^2 + 10*(y - x^2)^2",
                    Goal = OptimizationGoal.Minimize,
                    X0 = -1.5,
                    Y0 = 2.0,
                    XMin = -2.5,
                    XMax = 2.5,
                    YMin = -1.0,
                    YMax = 3.5,
                    Epsilon = 0.001,
                    InitialStep = 0.25,
                    Description = "Известный тест с изогнутым узким оврагом; глобальный минимум в точке (1; 1), f = 0."
                },
                new PresetFunction
                {
                    Name = "Функция Химмельблау (4 минимума)",
                    Expression = "(x^2 + y - 11)^2 + (x + y^2 - 7)^2",
                    Goal = OptimizationGoal.Minimize,
                    X0 = -0.5,
                    Y0 = 0.5,
                    XMin = -5.0,
                    XMax = 5.0,
                    YMin = -5.0,
                    YMax = 5.0,
                    Epsilon = 0.001,
                    InitialStep = 0.5,
                    Description = "Многоэкстремальная функция с 4 локальными минимумами (f = 0). Результат зависит от начальной точки!"
                },
                new PresetFunction
                {
                    Name = "Волновая поверхность (sin + cos)",
                    Expression = "sin(x) + cos(y) + 0.15*(x^2 + y^2)",
                    Goal = OptimizationGoal.Minimize,
                    X0 = 2.5,
                    Y0 = 2.5,
                    XMin = -5.0,
                    XMax = 5.0,
                    YMin = -5.0,
                    YMax = 5.0,
                    Epsilon = 0.001,
                    InitialStep = 0.5,
                    Description = "Тригонометрическая функция с несколькими локальными впадинами."
                },
                new PresetFunction
                {
                    Name = "Гауссов колокол (максимум)",
                    Expression = "5*exp(-((x - 1)^2 + (y - 0.5)^2)/4) - 0.1*x*y",
                    Goal = OptimizationGoal.Maximize,
                    X0 = -2.5,
                    Y0 = -2.0,
                    XMin = -4.0,
                    XMax = 5.0,
                    YMin = -4.0,
                    YMax = 4.0,
                    Epsilon = 0.001,
                    InitialStep = 0.5,
                    Description = "Пример поиска максимума функции двух переменных."
                }
            };
        }

        public static SolverResult Solve(SolverParameters p)
        {
            ValidateParameters(p);

            Stopwatch sw = Stopwatch.StartNew();
            int evalCount = 0;
            double sign = (p.Goal == OptimizationGoal.Minimize) ? 1.0 : -1.0;

            // Целевая функция для внутренней минимизации (для максимума меняем знак)
            Func<double, double, double> objective = (x, y) =>
            {
                evalCount++;
                double val = p.Function(x, y);
                if (double.IsNaN(val) || double.IsInfinity(val))
                {
                    return double.PositiveInfinity;
                }
                return sign * val;
            };

            double xCurr = Clamp(p.X0, p.XMin, p.XMax);
            double yCurr = Clamp(p.Y0, p.YMin, p.YMax);
            double objCurr = objective(xCurr, yCurr);

            if (double.IsInfinity(objCurr))
            {
                throw new InvalidOperationException(
                    "Функция не определена (NaN или бесконечность) в начальной точке (x₀, y₀).");
            }

            List<DescentStep> steps = new List<DescentStep>();
            steps.Add(new DescentStep
            {
                StepIndex = 0,
                Iteration = 0,
                Axis = "Старт",
                X = xCurr,
                Y = yCurr,
                FValue = sign * objCurr,
                DeltaF = 0.0,
                Distance = 0.0,
                CurrentStepSize = p.InitialStep,
                Note = "Начальная точка"
            });

            SolverResult result;
            if (p.Method == CoordinateSearchMethod.GoldenSection)
            {
                result = SolveGoldenSection(p, objective, sign, steps, xCurr, yCurr, objCurr, () => evalCount);
            }
            else
            {
                result = SolveAdaptiveStep(p, objective, sign, steps, xCurr, yCurr, objCurr, () => evalCount);
            }

            sw.Stop();
            result.ElapsedMs = sw.Elapsed.TotalMilliseconds;
            result.FunctionEvaluations = evalCount;
            return result;
        }

        private static SolverResult SolveGoldenSection(
            SolverParameters p,
            Func<double, double, double> objective,
            double sign,
            List<DescentStep> steps,
            double xCurr,
            double yCurr,
            double objCurr,
            Func<int> getEvalCount)
        {
            double tol1D = Math.Max(p.Epsilon * 0.1, 1e-12);
            double bracketStepX = Math.Max((p.XMax - p.XMin) * 0.05, p.Epsilon * 10.0);
            double bracketStepY = Math.Max((p.YMax - p.YMin) * 0.05, p.Epsilon * 10.0);

            bool converged = false;
            string stopReason = "Достигнуто максимальное число итераций.";
            int iter = 0;

            for (iter = 1; iter <= p.MaxIterations; iter++)
            {
                double xPrevIter = xCurr;
                double yPrevIter = yCurr;
                double objPrevIter = objCurr;

                // --- Шаг 1: Одномерная оптимизация вдоль оси X (y фиксировано) ---
                double bracketAX, bracketBX;
                int gsItersX;
                double xNew = Optimize1D(
                    t => objective(t, yCurr),
                    xCurr,
                    p.XMin,
                    p.XMax,
                    bracketStepX,
                    tol1D,
                    out bracketAX,
                    out bracketBX,
                    out gsItersX);

                double objAfterX = objective(xNew, yCurr);
                if (objAfterX > objCurr)
                {
                    xNew = xCurr;
                    objAfterX = objCurr;
                }

                double dx = Math.Abs(xNew - xCurr);
                double dfX = sign * (objAfterX - objCurr);
                xCurr = xNew;
                objCurr = objAfterX;

                steps.Add(new DescentStep
                {
                    StepIndex = steps.Count,
                    Iteration = iter,
                    Axis = "X",
                    X = xCurr,
                    Y = yCurr,
                    FValue = sign * objCurr,
                    DeltaF = dfX,
                    Distance = dx,
                    CurrentStepSize = dx,
                    HasBracket = true,
                    BracketA = bracketAX,
                    BracketB = bracketBX,
                    OneDimIterations = gsItersX,
                    Note = string.Format("Золотое сечение на [{0:F2}; {1:F2}] ({2} итер.)", bracketAX, bracketBX, gsItersX)
                });

                // --- Шаг 2: Одномерная оптимизация вдоль оси Y (x фиксировано) ---
                double bracketAY, bracketBY;
                int gsItersY;
                double yNew = Optimize1D(
                    t => objective(xCurr, t),
                    yCurr,
                    p.YMin,
                    p.YMax,
                    bracketStepY,
                    tol1D,
                    out bracketAY,
                    out bracketBY,
                    out gsItersY);

                double objAfterY = objective(xCurr, yNew);
                if (objAfterY > objCurr)
                {
                    yNew = yCurr;
                    objAfterY = objCurr;
                }

                double dy = Math.Abs(yNew - yCurr);
                double dfY = sign * (objAfterY - objCurr);
                yCurr = yNew;
                objCurr = objAfterY;

                steps.Add(new DescentStep
                {
                    StepIndex = steps.Count,
                    Iteration = iter,
                    Axis = "Y",
                    X = xCurr,
                    Y = yCurr,
                    FValue = sign * objCurr,
                    DeltaF = dfY,
                    Distance = dy,
                    CurrentStepSize = dy,
                    HasBracket = true,
                    BracketA = bracketAY,
                    BracketB = bracketBY,
                    OneDimIterations = gsItersY,
                    Note = string.Format("Золотое сечение на [{0:F2}; {1:F2}] ({2} итер.)", bracketAY, bracketBY, gsItersY)
                });

                // Проверка критериев останова после полного цикла (X и Y)
                double totalDist = Math.Sqrt(
                    (xCurr - xPrevIter) * (xCurr - xPrevIter) +
                    (yCurr - yPrevIter) * (yCurr - yPrevIter));
                double totalDf = Math.Abs(objCurr - objPrevIter);

                if (totalDist < p.Epsilon && totalDf < p.Epsilon)
                {
                    converged = true;
                    stopReason = string.Format(
                        "Достигнута заданная точность ε = {0:G4} (||Δx|| < ε и |Δf| < ε).", p.Epsilon);
                    break;
                }
                if (totalDist < p.Epsilon * 0.5)
                {
                    converged = true;
                    stopReason = string.Format(
                        "Смещение точки стало меньше ε/2 (||Δx|| = {0:E2}).", totalDist);
                    break;
                }
            }

            if (!converged)
            {
                iter = p.MaxIterations;
            }

            return new SolverResult
            {
                Steps = steps,
                OptimalX = xCurr,
                OptimalY = yCurr,
                OptimalF = sign * objCurr,
                Iterations = iter,
                FunctionEvaluations = getEvalCount(),
                Converged = converged,
                StopReason = stopReason
            };
        }

        private static SolverResult SolveAdaptiveStep(
            SolverParameters p,
            Func<double, double, double> objective,
            double sign,
            List<DescentStep> steps,
            double xCurr,
            double yCurr,
            double objCurr,
            Func<int> getEvalCount)
        {
            double step = p.InitialStep;
            bool converged = false;
            string stopReason = "Достигнуто максимальное число итераций.";
            int iter = 0;

            for (iter = 1; iter <= p.MaxIterations; iter++)
            {
                bool improvedInCycle = false;

                // --- Поиск по оси X ---
                double xBefore = xCurr;
                double objBeforeX = objCurr;
                int dirX = 0;

                double xPlus = Clamp(xCurr + step, p.XMin, p.XMax);
                double objPlus = (xPlus != xCurr) ? objective(xPlus, yCurr) : double.PositiveInfinity;

                if (objPlus < objCurr)
                {
                    dirX = 1;
                    xCurr = xPlus;
                    objCurr = objPlus;
                }
                else
                {
                    double xMinus = Clamp(xCurr - step, p.XMin, p.XMax);
                    double objMinus = (xMinus != xCurr) ? objective(xMinus, yCurr) : double.PositiveInfinity;
                    if (objMinus < objCurr)
                    {
                        dirX = -1;
                        xCurr = xMinus;
                        objCurr = objMinus;
                    }
                }

                if (dirX != 0)
                {
                    improvedInCycle = true;
                    // Продолжаем движение в удачном направлении вдоль X, пока функция улучшается
                    int subSteps = 0;
                    while (subSteps < 50)
                    {
                        double xNext = Clamp(xCurr + dirX * step, p.XMin, p.XMax);
                        if (Math.Abs(xNext - xCurr) < 1e-15) break;
                        double objNext = objective(xNext, yCurr);
                        if (objNext < objCurr)
                        {
                            xCurr = xNext;
                            objCurr = objNext;
                            subSteps++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    steps.Add(new DescentStep
                    {
                        StepIndex = steps.Count,
                        Iteration = iter,
                        Axis = "X",
                        X = xCurr,
                        Y = yCurr,
                        FValue = sign * objCurr,
                        DeltaF = sign * (objCurr - objBeforeX),
                        Distance = Math.Abs(xCurr - xBefore),
                        CurrentStepSize = step,
                        Note = dirX > 0 ? "Спуск по +X" : "Спуск по -X"
                    });
                }

                // --- Поиск по оси Y ---
                double yBefore = yCurr;
                double objBeforeY = objCurr;
                int dirY = 0;

                double yPlus = Clamp(yCurr + step, p.YMin, p.YMax);
                double objYPlus = (yPlus != yCurr) ? objective(xCurr, yPlus) : double.PositiveInfinity;

                if (objYPlus < objCurr)
                {
                    dirY = 1;
                    yCurr = yPlus;
                    objCurr = objYPlus;
                }
                else
                {
                    double yMinus = Clamp(yCurr - step, p.YMin, p.YMax);
                    double objYMinus = (yMinus != yCurr) ? objective(xCurr, yMinus) : double.PositiveInfinity;
                    if (objYMinus < objCurr)
                    {
                        dirY = -1;
                        yCurr = yMinus;
                        objCurr = objYMinus;
                    }
                }

                if (dirY != 0)
                {
                    improvedInCycle = true;
                    int subSteps = 0;
                    while (subSteps < 50)
                    {
                        double yNext = Clamp(yCurr + dirY * step, p.YMin, p.YMax);
                        if (Math.Abs(yNext - yCurr) < 1e-15) break;
                        double objNext = objective(xCurr, yNext);
                        if (objNext < objCurr)
                        {
                            yCurr = yNext;
                            objCurr = objNext;
                            subSteps++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    steps.Add(new DescentStep
                    {
                        StepIndex = steps.Count,
                        Iteration = iter,
                        Axis = "Y",
                        X = xCurr,
                        Y = yCurr,
                        FValue = sign * objCurr,
                        DeltaF = sign * (objCurr - objBeforeY),
                        Distance = Math.Abs(yCurr - yBefore),
                        CurrentStepSize = step,
                        Note = dirY > 0 ? "Спуск по +Y" : "Спуск по -Y"
                    });
                }

                if (!improvedInCycle)
                {
                    step *= 0.5;
                    steps.Add(new DescentStep
                    {
                        StepIndex = steps.Count,
                        Iteration = iter,
                        Axis = "Шаг / 2",
                        X = xCurr,
                        Y = yCurr,
                        FValue = sign * objCurr,
                        DeltaF = 0.0,
                        Distance = 0.0,
                        CurrentStepSize = step,
                        Note = string.Format("Дробление шага: h = {0:G4}", step)
                    });

                    if (step < p.Epsilon)
                    {
                        converged = true;
                        stopReason = string.Format(
                            "Величина шага h = {0:E2} стала меньше точности ε = {1:G4}.",
                            step, p.Epsilon);
                        break;
                    }
                }
            }

            if (!converged)
            {
                iter = p.MaxIterations;
            }

            return new SolverResult
            {
                Steps = steps,
                OptimalX = xCurr,
                OptimalY = yCurr,
                OptimalF = sign * objCurr,
                Iterations = iter,
                FunctionEvaluations = getEvalCount(),
                Converged = converged,
                StopReason = stopReason
            };
        }

        /// <summary>
        /// Одномерная минимизация вдоль оси: локализация отрезка методом Свенна
        /// (с ограничением по [minBound, maxBound]) + уточнение методом золотого сечения.
        /// </summary>
        private static double Optimize1D(
            Func<double, double> f,
            double t0,
            double minBound,
            double maxBound,
            double initialStep,
            double tol,
            out double bracketA,
            out double bracketB,
            out int goldenIterations)
        {
            BracketLocalMinimum(f, t0, minBound, maxBound, initialStep, out bracketA, out bracketB);
            return GoldenSectionSearch(f, bracketA, bracketB, tol, out goldenIterations);
        }

        private static void BracketLocalMinimum(
            Func<double, double> f,
            double t0,
            double minBound,
            double maxBound,
            double h,
            out double a,
            out double b)
        {
            double f0 = f(t0);
            double tRight = Clamp(t0 + h, minBound, maxBound);
            double tLeft = Clamp(t0 - h, minBound, maxBound);
            double fRight = f(tRight);
            double fLeft = f(tLeft);

            // Если в обе стороны значение не убывает, минимум уже внутри [tLeft, tRight]
            if (fLeft >= f0 && fRight >= f0)
            {
                a = tLeft;
                b = tRight;
                return;
            }

            double dir;
            double tPrev = t0;
            double tCurr;
            double fCurr;

            if (fRight < f0 && fRight <= fLeft)
            {
                dir = 1.0;
                tCurr = tRight;
                fCurr = fRight;
            }
            else
            {
                dir = -1.0;
                tCurr = tLeft;
                fCurr = fLeft;
            }

            double step = h;
            for (int k = 0; k < 30; k++)
            {
                step *= 2.0;
                double tNext = Clamp(tCurr + dir * step, minBound, maxBound);
                double fNext = f(tNext);

                if (fNext >= fCurr || Math.Abs(tNext - tCurr) < 1e-14)
                {
                    a = Math.Min(tPrev, tNext);
                    b = Math.Max(tPrev, tNext);
                    return;
                }

                tPrev = tCurr;
                tCurr = tNext;
                fCurr = fNext;
            }

            a = minBound;
            b = maxBound;
        }

        private static double GoldenSectionSearch(
            Func<double, double> f,
            double a,
            double b,
            double tol,
            out int iterations)
        {
            iterations = 0;
            if (b - a <= tol)
            {
                return 0.5 * (a + b);
            }

            double x1 = b - GoldenRatio * (b - a);
            double x2 = a + GoldenRatio * (b - a);
            double f1 = f(x1);
            double f2 = f(x2);

            int maxSteps = 120;
            for (int i = 0; i < maxSteps && (b - a) > tol; i++)
            {
                iterations++;
                if (f1 < f2)
                {
                    b = x2;
                    x2 = x1;
                    f2 = f1;
                    x1 = b - GoldenRatio * (b - a);
                    f1 = f(x1);
                }
                else
                {
                    a = x1;
                    x1 = x2;
                    f1 = f2;
                    x2 = a + GoldenRatio * (b - a);
                    f2 = f(x2);
                }
            }

            return 0.5 * (a + b);
        }

        private static void ValidateParameters(SolverParameters p)
        {
            if (p == null) throw new ArgumentNullException("p");
            if (p.Function == null) throw new ArgumentException("Не задана целевая функция.");
            if (p.XMin >= p.XMax) throw new ArgumentException("Xmin должно быть меньше Xmax.");
            if (p.YMin >= p.YMax) throw new ArgumentException("Ymin должно быть меньше Ymax.");
            if (p.X0 < p.XMin || p.X0 > p.XMax || p.Y0 < p.YMin || p.Y0 > p.YMax)
            {
                throw new ArgumentException(string.Format(
                    "Начальная точка ({0:G6}; {1:G6}) выходит за пределы области X ∈ [{2:G6}; {3:G6}], Y ∈ [{4:G6}; {5:G6}].",
                    p.X0, p.Y0, p.XMin, p.XMax, p.YMin, p.YMax));
            }
            if (p.Epsilon <= 0 || double.IsNaN(p.Epsilon) || double.IsInfinity(p.Epsilon))
            {
                throw new ArgumentException("Точность ε должна быть положительным конечным числом.");
            }
            if (p.InitialStep <= 0 || double.IsNaN(p.InitialStep) || double.IsInfinity(p.InitialStep))
            {
                throw new ArgumentException("Начальный шаг h должен быть положительным конечным числом.");
            }
            if (p.MaxIterations < 1) throw new ArgumentException("Максимальное число итераций должно быть не меньше 1.");
        }

        public static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
