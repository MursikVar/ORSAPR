namespace PipeFlangePlugin.Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Inventor;

    /// <summary>
    /// Обертка над API Autodesk Inventor.
    /// </summary>
    public class InventorWrapper : IInventorWrapper
    {
        private const double MmToCm = 0.1;
        private const string ProgId = "Inventor.Application";

        private Application _application;
        private PartDocument _partDocument;
        private PartComponentDefinition _compDef;
        private PlanarSketch _sketch;
        private object _lastFeature;

        /// <inheritdoc/>
        public bool IsConnected => _application != null;

        /// <inheritdoc/>
        public void Connect()
        {
            // Inventor могли закрыть после прошлого построения, поэтому ссылка берется заново.
            _application = null;
            try
            {
                _application = (Application)Marshal.GetActiveObject(ProgId);
            }
            catch (COMException)
            {
                Start();
            }
        }

        /// <inheritdoc/>
        public void CreatePart()
        {
            Execute("Не удалось создать деталь.", () =>
            {
                const DocumentTypeEnum type = DocumentTypeEnum.kPartDocumentObject;
                string template = _application.FileManager.GetTemplateFile(type);
                _partDocument = (PartDocument)_application.Documents.Add(type, template, true);
                _compDef = _partDocument.ComponentDefinition;
            });
        }

        /// <inheritdoc/>
        public void CreateSketch()
        {
            // Рабочая плоскость 3 - это XY.
            Execute(
                "Не удалось создать эскиз.",
                () => _sketch = _compDef.Sketches.Add(_compDef.WorkPlanes[3]));
        }

        /// <inheritdoc/>
        public void DrawCircle(double x, double y, double diameter)
        {
            Execute("Не удалось построить окружность.", () =>
            {
                Point2d center = _application.TransientGeometry.CreatePoint2d(ToCm(x), ToCm(y));
                _sketch.SketchCircles.AddByCenterRadius(center, ToCm(diameter) / 2);
            });
        }

        /// <inheritdoc/>
        public void Extrude(double depth, ExtrudeMode mode)
        {
            Execute("Не удалось выполнить выдавливание.", () =>
            {
                var operation = mode == ExtrudeMode.Join
                    ? PartFeatureOperationEnum.kJoinOperation
                    : PartFeatureOperationEnum.kCutOperation;
                ExtrudeDefinition definition = CreateDefinition(operation);
                definition.SetDistanceExtent(
                    ToCm(depth),
                    PartFeatureExtentDirectionEnum.kPositiveExtentDirection);
                _lastFeature = _compDef.Features.ExtrudeFeatures.Add(definition);
            });
        }

        /// <inheritdoc/>
        public void ExtrudeThroughAll()
        {
            Execute("Не удалось вырезать отверстие.", () =>
            {
                ExtrudeDefinition definition =
                    CreateDefinition(PartFeatureOperationEnum.kCutOperation);
                definition.SetThroughAllExtent(
                    PartFeatureExtentDirectionEnum.kPositiveExtentDirection);
                _lastFeature = _compDef.Features.ExtrudeFeatures.Add(definition);
            });
        }

        /// <inheritdoc/>
        public void CreateCircularPattern(int count)
        {
            Execute("Не удалось создать круговой массив.", () =>
            {
                ObjectCollection features = _application.TransientObjects.CreateObjectCollection();
                features.Add(_lastFeature);

                // Рабочая ось 3 - это ось Z.
                _compDef.Features.CircularPatternFeatures.Add(
                    features,
                    _compDef.WorkAxes[3],
                    true,
                    count,
                    "360 deg",
                    true);
            });
        }

        private static double ToCm(double valueMm)
        {
            return valueMm * MmToCm;
        }

        private static void Execute(string message, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                throw new InventorException(message, exception);
            }
        }

        private void Start()
        {
            Execute("Не удалось запустить Autodesk Inventor.", () =>
            {
                Type type = Type.GetTypeFromProgID(ProgId, true);
                _application = (Application)Activator.CreateInstance(type);
                _application.Visible = true;
            });
        }

        private ExtrudeDefinition CreateDefinition(PartFeatureOperationEnum operation)
        {
            Profile profile = _sketch.Profiles.AddForSolid();
            return _compDef.Features.ExtrudeFeatures.CreateExtrudeDefinition(profile, operation);
        }
    }
}
