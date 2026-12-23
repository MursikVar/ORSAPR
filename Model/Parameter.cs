namespace PipeFlangePlugin.Model
{
    using System;

    /// <summary>
    /// Параметр с допустимым диапазоном значений.
    /// </summary>
    public class Parameter
    {
        private double _value;

        /// <summary>
        /// Создает параметр.
        /// </summary>
        /// <param name="name">Обозначение параметра.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="value">Значение по умолчанию.</param>
        public Parameter(string name, double min, double max, double value)
        {
            Name = name;
            MinValue = min;
            MaxValue = max;
            Value = value;
        }

        /// <summary>Обозначение параметра.</summary>
        public string Name { get; }

        /// <summary>Минимальное значение.</summary>
        public double MinValue { get; private set; }

        /// <summary>Максимальное значение.</summary>
        public double MaxValue { get; private set; }

        /// <summary>Строгое неравенство для нижней границы.</summary>
        public bool IsMinExclusive { get; private set; }

        /// <summary>Строгое неравенство для верхней границы.</summary>
        public bool IsMaxExclusive { get; private set; }

        /// <summary>Значение параметра, мм.</summary>
        public double Value
        {
            get => _value;
            set
            {
                if (!IsAllowed(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), RangeText);
                }

                _value = value;
            }
        }

        /// <summary>Текст диапазона для подсказки.</summary>
        public string RangeText => $"{Name}: от {MinValue} до {MaxValue} мм";

        /// <summary>
        /// Изменяет границы диапазона.
        /// </summary>
        /// <param name="min">Нижняя граница.</param>
        /// <param name="isMinExclusive">Нижняя граница не входит в диапазон.</param>
        /// <param name="max">Верхняя граница.</param>
        /// <param name="isMaxExclusive">Верхняя граница не входит в диапазон.</param>
        public void SetLimits(double min, bool isMinExclusive, double max, bool isMaxExclusive)
        {
            MinValue = min;
            IsMinExclusive = isMinExclusive;
            MaxValue = max;
            IsMaxExclusive = isMaxExclusive;
        }

        /// <summary>
        /// Проверяет, входит ли значение в диапазон.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <returns>True, если значение допустимо.</returns>
        public bool IsAllowed(double value)
        {
            bool isMinValid = IsMinExclusive ? value > MinValue : value >= MinValue;
            bool isMaxValid = IsMaxExclusive ? value < MaxValue : value <= MaxValue;
            return isMinValid && isMaxValid;
        }
    }
}
