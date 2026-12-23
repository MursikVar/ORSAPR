namespace PipeFlangePlugin.Model
{
    /// <summary>
    /// Типы параметров, задаваемых пользователем.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>Внутренний диаметр патрубка d.</summary>
        InnerDiameter,

        /// <summary>Толщина стенки патрубка A1.</summary>
        WallThickness,

        /// <summary>Внешний диаметр фланца D.</summary>
        FlangeDiameter,

        /// <summary>Общая длина детали L.</summary>
        TotalLength,

        /// <summary>Толщина диска фланца M.</summary>
        DiskThickness,

        /// <summary>Диаметр крепежного отверстия d1.</summary>
        BoltHoleDiameter,
    }
}
