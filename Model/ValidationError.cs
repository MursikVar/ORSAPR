namespace PipeFlangePlugin.Model
{
    using System.Collections.Generic;

    /// <summary>
    /// Ошибка проверки и параметры, которые нужно исправить.
    /// </summary>
    public class ValidationError
    {
        /// <summary>
        /// Создает описание ошибки.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        /// <param name="parameters">Затронутые параметры.</param>
        public ValidationError(string message, params ParameterType[] parameters)
        {
            Message = message;
            Parameters = parameters;
        }

        /// <summary>Текст ошибки.</summary>
        public string Message { get; }

        /// <summary>Затронутые параметры.</summary>
        public IReadOnlyList<ParameterType> Parameters { get; }
    }
}
