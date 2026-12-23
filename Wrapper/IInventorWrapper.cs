namespace PipeFlangePlugin.Wrapper
{
    /// <summary>
    /// Операции САПР, нужные для построения.
    /// </summary>
    public interface IInventorWrapper
    {
        /// <summary>Признак подключения к Inventor.</summary>
        bool IsConnected { get; }

        /// <summary>Подключается к Inventor или запускает его.</summary>
        void Connect();

        /// <summary>Создает документ детали.</summary>
        void CreatePart();

        /// <summary>Создает эскиз на плоскости XY.</summary>
        void CreateSketch();

        /// <summary>Строит окружность, размеры в мм.</summary>
        void DrawCircle(double x, double y, double diameter);

        /// <summary>Выдавливает профиль эскиза на depth мм.</summary>
        void Extrude(double depth, ExtrudeMode mode);

        /// <summary>Вырезает профиль эскиза через всю деталь.</summary>
        void ExtrudeThroughAll();

        /// <summary>Круговой массив последнего элемента вокруг оси Z.</summary>
        void CreateCircularPattern(int count);
    }
}
