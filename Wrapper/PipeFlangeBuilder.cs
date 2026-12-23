namespace PipeFlangePlugin.Wrapper
{
    using System;
    using System.Linq;
    using PipeFlangePlugin.Model;

    /// <summary>
    /// Строитель модели трубного фланца с патрубком.
    /// </summary>
    public class PipeFlangeBuilder
    {
        private readonly IInventorWrapper _wrapper;

        /// <summary>
        /// Создает строитель для Autodesk Inventor.
        /// </summary>
        public PipeFlangeBuilder()
            : this(new InventorWrapper())
        {
        }

        /// <summary>
        /// Создает строитель с заданной оберткой.
        /// </summary>
        /// <param name="wrapper">Обертка САПР.</param>
        public PipeFlangeBuilder(IInventorWrapper wrapper)
        {
            _wrapper = wrapper ?? throw new ArgumentNullException(nameof(wrapper));
        }

        /// <summary>
        /// Строит деталь.
        /// </summary>
        /// <param name="parameters">Параметры детали.</param>
        /// <exception cref="ArgumentException">Параметры не согласованы.</exception>
        public void Build(Parameters parameters)
        {
            ValidationResult result = parameters.Validate();
            if (!result.IsValid)
            {
                string message = string.Join(
                    Environment.NewLine,
                    result.Errors.Select(error => error.Message));
                throw new ArgumentException(message, nameof(parameters));
            }

            _wrapper.Connect();
            _wrapper.CreatePart();
            BuildDisk(parameters);
            BuildPipe(parameters);
            BuildBore(parameters);
            BuildBoltHole(parameters);
        }

        private void BuildDisk(Parameters parameters)
        {
            DrawSketch(0, parameters.GetValue(ParameterType.FlangeDiameter));
            _wrapper.Extrude(parameters.GetValue(ParameterType.DiskThickness), ExtrudeMode.Join);
        }

        private void BuildPipe(Parameters parameters)
        {
            DrawSketch(0, parameters.PipeOuterDiameter);
            _wrapper.Extrude(parameters.GetValue(ParameterType.TotalLength), ExtrudeMode.Join);
        }

        private void BuildBore(Parameters parameters)
        {
            DrawSketch(0, parameters.GetValue(ParameterType.InnerDiameter));
            _wrapper.ExtrudeThroughAll();
        }

        private void BuildBoltHole(Parameters parameters)
        {
            DrawSketch(
                parameters.BoltCircleDiameter / 2,
                parameters.GetValue(ParameterType.BoltHoleDiameter));
            _wrapper.Extrude(parameters.GetValue(ParameterType.DiskThickness), ExtrudeMode.Cut);
            _wrapper.CreateCircularPattern(Parameters.HoleCount);
        }

        private void DrawSketch(double x, double diameter)
        {
            _wrapper.CreateSketch();
            _wrapper.DrawCircle(x, 0, diameter);
        }
    }
}
