namespace PipeFlangePlugin.Model
{
    using System.Collections.Generic;

    /// <summary>
    /// Результат проверки параметров.
    /// </summary>
    public class ValidationResult
    {
        private readonly List<ValidationError> _errors = new List<ValidationError>();

        /// <summary>Список ошибок.</summary>
        public IReadOnlyList<ValidationError> Errors => _errors;

        /// <summary>Признак отсутствия ошибок.</summary>
        public bool IsValid => _errors.Count == 0;

        /// <summary>
        /// Добавляет ошибку, пустое значение пропускается.
        /// </summary>
        /// <param name="error">Ошибка.</param>
        public void Add(ValidationError error)
        {
            if (error != null)
            {
                _errors.Add(error);
            }
        }
    }
}
