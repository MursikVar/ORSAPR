namespace PipeFlangePlugin.Wrapper
{
    using System;

    /// <summary>
    /// Ошибка взаимодействия с Autodesk Inventor.
    /// </summary>
    public class InventorException : Exception
    {
        /// <summary>
        /// Создает исключение.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        /// <param name="inner">Исходное исключение.</param>
        public InventorException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
