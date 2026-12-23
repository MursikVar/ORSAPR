namespace PipeFlangePlugin.Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>Набор параметров фланца, вычисляемые величины и зависимые диапазоны.</summary>
    public class Parameters
    {
        /// <summary>Количество крепежных отверстий.</summary>
        public const int HoleCount = 10;

        /// <summary>Минимальная перемычка, мм.</summary>
        public const double MinBridge = 2;

        private readonly Dictionary<ParameterType, Parameter> _parameters;

        private readonly Dictionary<ParameterType, string> _errors =
            new Dictionary<ParameterType, string>();

        /// <summary>Создает параметры со значениями по умолчанию.</summary>
        public Parameters()
        {
            _parameters = new Dictionary<ParameterType, Parameter>
            {
                { ParameterType.InnerDiameter, new Parameter("d", 15, 100, 50) },
                { ParameterType.WallThickness, new Parameter("A1", 2, 10, 5) },
                { ParameterType.FlangeDiameter, new Parameter("D", 60, 250, 150) },
                { ParameterType.TotalLength, new Parameter("L", 30, 50, 40) },
                { ParameterType.DiskThickness, new Parameter("M", 5, 40, 15) },
                { ParameterType.BoltHoleDiameter, new Parameter("d1", 5, 20, 10) },
            };
            UpdateDependentLimits();
        }

        /// <summary>Сообщения последней проверки по параметрам.</summary>
        public IReadOnlyDictionary<ParameterType, string> Errors => _errors;

        /// <summary>Возвращает параметр по типу.</summary>
        public Parameter this[ParameterType type] => _parameters[type];

        /// <summary>Возвращает значение параметра.</summary>
        public double GetValue(ParameterType type) => _parameters[type].Value;

        /// <summary>Задает значение и пересчитывает зависимые диапазоны.</summary>
        public void SetValue(ParameterType type, double value)
        {
            _parameters[type].Value = value;
            UpdateDependentLimits();
        }

        /// <summary>Расчетная величина D1, мм.</summary>
        public double PipeOuterDiameter =>
            GetValue(ParameterType.InnerDiameter) + 2 * GetValue(ParameterType.WallThickness);

        /// <summary>Расчетная величина Dc, мм.</summary>
        public double BoltCircleDiameter =>
            (GetValue(ParameterType.FlangeDiameter) + PipeOuterDiameter) / 2;

        /// <summary>Угловой шаг отверстий a, градусы.</summary>
        public double AngularStep => 360.0 / HoleCount;

        /// <summary>Расчетная величина A, мм.</summary>
        public double RingWidth =>
            (GetValue(ParameterType.FlangeDiameter) - PipeOuterDiameter) / 2;

        /// <summary>Расчетная величина L1, мм.</summary>
        public double PipeLength =>
            GetValue(ParameterType.TotalLength) - GetValue(ParameterType.DiskThickness);

        /// <summary>Нижняя граница D из условий допустимости отверстий.</summary>
        public double MinFlangeDiameter
        {
            get
            {
                double d1 = GetValue(ParameterType.BoltHoleDiameter);
                double sin = Math.Sin(Math.PI / HoleCount);
                double byPipe = PipeOuterDiameter + 2 * d1 + 4 * MinBridge;
                double byNeighbours = 2 * (d1 + MinBridge) / sin - PipeOuterDiameter;
                return Math.Max(60, Math.Max(byPipe, byNeighbours));
            }
        }

        /// <summary>
        /// Выполняет все проверки.
        /// </summary>
        /// <returns>Результат проверки.</returns>
        public ValidationResult Validate()
        {
            var result = new ValidationResult();
            result.Add(CheckPipeLessFlange());
            result.Add(CheckDiskLessLength());
            result.Add(CheckHolesNotCrossPipe());
            result.Add(CheckHolesInsideFlange());
            result.Add(CheckHolesNotCrossEachOther());
            UpdateErrors(result);
            return result;
        }

        private ValidationError CheckPipeLessFlange()
        {
            if (PipeOuterDiameter < GetValue(ParameterType.FlangeDiameter))
            {
                return null;
            }

            return new ValidationError(
                "Внешний диаметр патрубка должен быть меньше диаметра фланца D.",
                ParameterType.FlangeDiameter,
                ParameterType.InnerDiameter,
                ParameterType.WallThickness);
        }

        private ValidationError CheckDiskLessLength()
        {
            if (GetValue(ParameterType.DiskThickness)
                < GetValue(ParameterType.TotalLength))
            {
                return null;
            }

            return new ValidationError("Толщина диска M должна быть меньше длины L.",
                ParameterType.DiskThickness, ParameterType.TotalLength);
        }

        private ValidationError CheckHolesNotCrossPipe()
        {
            double d1 = GetValue(ParameterType.BoltHoleDiameter);
            if (BoltCircleDiameter - d1
                >= PipeOuterDiameter + 2 * MinBridge)
            {
                return null;
            }

            return new ValidationError(
                $"Крепёжные отверстия пересекают патрубок "
                    + $"(D не менее {Math.Ceiling(MinFlangeDiameter)} мм).",
                ParameterType.FlangeDiameter, ParameterType.BoltHoleDiameter);
        }

        private ValidationError CheckHolesInsideFlange()
        {
            double d1 = GetValue(ParameterType.BoltHoleDiameter);
            double diameter = GetValue(ParameterType.FlangeDiameter);
            if (BoltCircleDiameter + d1 <= diameter - 2 * MinBridge)
            {
                return null;
            }

            return new ValidationError(
                $"Крепёжные отверстия выходят за край фланца "
                    + $"(D не менее {Math.Ceiling(MinFlangeDiameter)} мм).",
                ParameterType.FlangeDiameter, ParameterType.BoltHoleDiameter);
        }

        private ValidationError CheckHolesNotCrossEachOther()
        {
            double d1 = GetValue(ParameterType.BoltHoleDiameter);
            double chord = BoltCircleDiameter * Math.Sin(Math.PI / HoleCount);
            if (chord >= d1 + MinBridge)
            {
                return null;
            }

            return new ValidationError(
                "Соседние крепёжные отверстия пересекаются или расположены слишком близко.",
                ParameterType.FlangeDiameter, ParameterType.BoltHoleDiameter);
        }

        /// <summary>Пересчитывает диапазоны зависимых параметров (M и L, D).</summary>
        private void UpdateDependentLimits()
        {
            double m = GetValue(ParameterType.DiskThickness);
            double l = GetValue(ParameterType.TotalLength);

            // M < L
            if (l <= 40)
            {
                this[ParameterType.DiskThickness].SetLimits(5, false, l, true);
            }
            else
            {
                this[ParameterType.DiskThickness].SetLimits(5, false, 40, false);
            }

            // L > M
            if (m >= 30)
            {
                this[ParameterType.TotalLength].SetLimits(m, true, 50, false);
            }
            else
            {
                this[ParameterType.TotalLength].SetLimits(30, false, 50, false);
            }

            // D не меньше расчётной нижней границы
            this[ParameterType.FlangeDiameter]
                .SetLimits(Math.Ceiling(MinFlangeDiameter), false, 250, false);
        }

        private void UpdateErrors(ValidationResult result)
        {
            _errors.Clear();
            foreach (ValidationError error in result.Errors)
            {
                foreach (ParameterType type in error.Parameters)
                {
                    _errors[type] = _errors.TryGetValue(type, out string message)
                        ? message + Environment.NewLine + error.Message
                        : error.Message;
                }
            }
        }
    }
}
