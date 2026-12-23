namespace PipeFlangePlugin
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;
    using PipeFlangePlugin.Model;
    using PipeFlangePlugin.Wrapper;

    public partial class MainForm : Form
    {
        private readonly Parameters _parameters = new Parameters();
        private readonly Dictionary<ParameterType, TextBox> _inputs;
        private readonly Dictionary<ParameterType, Label> _hints;
        // ошибки ввода конкретных полей (не число / вне диапазона)
        private readonly Dictionary<ParameterType, string> _fieldErrors = new Dictionary<ParameterType, string>();
        private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");
        private readonly PipeFlangeBuilder _builder = new PipeFlangeBuilder();
        private bool _loading = true;

        public MainForm()
        {
            InitializeComponent();

            // Картинка добавлена в Resources проекта под именем "flange"
            using (var ms = new MemoryStream(Properties.Resources.flange))
            using (var img = Image.FromStream(ms))
            {
                pictureBoxSketch.Image = new Bitmap(img);
            }

            _inputs = new Dictionary<ParameterType, TextBox>
            {
                { ParameterType.InnerDiameter,    textBoxInnerDiameter },
                { ParameterType.WallThickness,    textBoxWallThickness },
                { ParameterType.FlangeDiameter,   textBoxFlangeDiameter },
                { ParameterType.TotalLength,      textBoxTotalLength },
                { ParameterType.DiskThickness,    textBoxDiskThickness },
                { ParameterType.BoltHoleDiameter, textBoxBoltHoleDiameter },
            };
            _hints = new Dictionary<ParameterType, Label>
            {
                { ParameterType.InnerDiameter,    labelHintInnerDiameter },
                { ParameterType.WallThickness,    labelHintWallThickness },
                { ParameterType.FlangeDiameter,   labelHintFlangeDiameter },
                { ParameterType.TotalLength,      labelHintTotalLength },
                { ParameterType.DiskThickness,    labelHintDiskThickness },
                { ParameterType.BoltHoleDiameter, labelHintBoltHoleDiameter },
            };

            foreach (var pair in _inputs)
            {
                pair.Value.Text = _parameters.GetValue(pair.Key).ToString(Ru);   // значения по умолчанию
                pair.Value.TextChanged += OnParameterTextChanged;
                errorProvider.SetIconAlignment(pair.Value, ErrorIconAlignment.MiddleLeft);
                errorProvider.SetIconPadding(pair.Value, 2);
            }

            _loading = false;
            RefreshView();
        }

        /// <summary>Изменился текст в одном из полей.</summary>
        private void OnParameterTextChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            var box = (TextBox)sender;
            ParameterType type = _inputs.First(x => x.Value == box).Key;

            string text = box.Text.Trim().Replace('.', ',');
            if (!double.TryParse(text, NumberStyles.Float, Ru, out double value))
            {
                _fieldErrors[type] = "Введите число.";
            }
            else
            {
                try
                {
                    _parameters.SetValue(type, value);
                    _fieldErrors.Remove(type);
                }
                catch (ArgumentOutOfRangeException)
                {
                    _fieldErrors[type] = "Значение вне допустимого диапазона. " + _parameters[type].RangeText + ".";
                }
            }
            RefreshView();
        }

        /// <summary>Обновляет подсказки, расчётные величины, значки ошибок и кнопку.</summary>
        private void RefreshView()
        {
            // 1. сообщения об ошибках по полям
            var messages = new Dictionary<ParameterType, List<string>>();
            foreach (var type in _inputs.Keys)
            {
                messages[type] = new List<string>();
            }

            foreach (var pair in _fieldErrors)
            {
                messages[pair.Key].Add(pair.Value);
            }

            // 2. проверки согласованности (только когда все поля - корректные числа)
            int errorCount = _fieldErrors.Count;
            if (_fieldErrors.Count == 0)
            {
                ValidationResult result = _parameters.Validate();
                foreach (var pair in _parameters.Errors)
                {
                    messages[pair.Key].Add(pair.Value);
                }

                errorCount = result.Errors.Count;
            }

            // 3. значки ошибок (текст показывается при наведении), подсветка, подсказки диапазонов
            foreach (var pair in _inputs)
            {
                bool bad = messages[pair.Key].Count > 0;
                errorProvider.SetError(pair.Value, bad ? string.Join(Environment.NewLine, messages[pair.Key].Distinct()) : "");
                pair.Value.BackColor = bad ? Color.MistyRose : SystemColors.Window;
                _hints[pair.Key].ForeColor = bad ? Color.Firebrick : Color.DimGray;
                _hints[pair.Key].Text = _parameters[pair.Key].RangeText.Substring(_parameters[pair.Key].Name.Length + 2);
            }

            // 4. расчётные параметры
            bool calcOk = _fieldErrors.Count == 0;
            labelValuePipeOuter.Text = calcOk ? $"{_parameters.PipeOuterDiameter:0.##} мм" : "—";
            labelValueBoltCircle.Text = calcOk ? $"{_parameters.BoltCircleDiameter:0.##} мм" : "—";
            labelValueRingWidth.Text = calcOk ? $"{_parameters.RingWidth:0.##} мм" : "—";
            labelValuePipeLength.Text = calcOk && _parameters.PipeLength > 0 ? $"{_parameters.PipeLength:0.##} мм" : "—";

            // 5. строка состояния и кнопка
            buttonBuild.Enabled = errorCount == 0;
            toolStripStatusLabel.ForeColor = errorCount == 0 ? Color.SeaGreen : Color.Firebrick;
            toolStripStatusLabel.Text = errorCount == 0
                ? "Значения корректны. Нажмите «Построить»."
                : "Есть ошибки в параметрах. Наведите курсор на значок ошибки рядом с полем.";
        }

        private void OnBuildButtonClick(object sender, EventArgs e)
        {
            // Кнопка доступна только при корректных данных, но проверяем ещё раз
            if (!_parameters.Validate().IsValid)
            {
                RefreshView();
                return;
            }

            Cursor = Cursors.WaitCursor;
            buttonBuild.Enabled = false;
            try
            {
                _builder.Build(_parameters);
                toolStripStatusLabel.ForeColor = Color.SeaGreen;
                toolStripStatusLabel.Text = "Модель построена.";
            }
            catch (Exception ex)   // сбой Inventor / COM - без MessageBox, в строку состояния
            {
                toolStripStatusLabel.ForeColor = Color.Firebrick;
                toolStripStatusLabel.Text = "Не удалось построить модель: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                buttonBuild.Enabled = true;
            }
        }
    }
}
