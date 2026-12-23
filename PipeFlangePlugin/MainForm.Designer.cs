using System;
using System.Drawing;
using System.Windows.Forms;

namespace PipeFlangePlugin
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox groupBoxParameters;
        private GroupBox groupBoxCalculated;
        private Label labelSymbolInnerDiameter;
        private Label labelNameInnerDiameter;
        private TextBox textBoxInnerDiameter;
        private Label labelUnitInnerDiameter;
        private Label labelHintInnerDiameter;
        private Label labelSymbolWallThickness;
        private Label labelNameWallThickness;
        private TextBox textBoxWallThickness;
        private Label labelUnitWallThickness;
        private Label labelHintWallThickness;
        private Label labelSymbolFlangeDiameter;
        private Label labelNameFlangeDiameter;
        private TextBox textBoxFlangeDiameter;
        private Label labelUnitFlangeDiameter;
        private Label labelHintFlangeDiameter;
        private Label labelSymbolTotalLength;
        private Label labelNameTotalLength;
        private TextBox textBoxTotalLength;
        private Label labelUnitTotalLength;
        private Label labelHintTotalLength;
        private Label labelSymbolDiskThickness;
        private Label labelNameDiskThickness;
        private TextBox textBoxDiskThickness;
        private Label labelUnitDiskThickness;
        private Label labelHintDiskThickness;
        private Label labelSymbolBoltHoleDiameter;
        private Label labelNameBoltHoleDiameter;
        private TextBox textBoxBoltHoleDiameter;
        private Label labelUnitBoltHoleDiameter;
        private Label labelHintBoltHoleDiameter;
        private Label labelCaptionPipeOuter;
        private Label labelValuePipeOuter;
        private Label labelCaptionBoltCircle;
        private Label labelValueBoltCircle;
        private Label labelCaptionRingWidth;
        private Label labelValueRingWidth;
        private Label labelCaptionPipeLength;
        private Label labelValuePipeLength;
        private Label labelConstants;
        private PictureBox pictureBoxSketch;
        private Button buttonBuild;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel;
        private ErrorProvider errorProvider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBoxParameters = new System.Windows.Forms.GroupBox();
            this.labelSymbolInnerDiameter = new System.Windows.Forms.Label();
            this.labelNameInnerDiameter = new System.Windows.Forms.Label();
            this.textBoxInnerDiameter = new System.Windows.Forms.TextBox();
            this.labelUnitInnerDiameter = new System.Windows.Forms.Label();
            this.labelHintInnerDiameter = new System.Windows.Forms.Label();
            this.labelSymbolWallThickness = new System.Windows.Forms.Label();
            this.labelNameWallThickness = new System.Windows.Forms.Label();
            this.textBoxWallThickness = new System.Windows.Forms.TextBox();
            this.labelUnitWallThickness = new System.Windows.Forms.Label();
            this.labelHintWallThickness = new System.Windows.Forms.Label();
            this.labelSymbolFlangeDiameter = new System.Windows.Forms.Label();
            this.labelNameFlangeDiameter = new System.Windows.Forms.Label();
            this.textBoxFlangeDiameter = new System.Windows.Forms.TextBox();
            this.labelUnitFlangeDiameter = new System.Windows.Forms.Label();
            this.labelHintFlangeDiameter = new System.Windows.Forms.Label();
            this.labelSymbolTotalLength = new System.Windows.Forms.Label();
            this.labelNameTotalLength = new System.Windows.Forms.Label();
            this.textBoxTotalLength = new System.Windows.Forms.TextBox();
            this.labelUnitTotalLength = new System.Windows.Forms.Label();
            this.labelHintTotalLength = new System.Windows.Forms.Label();
            this.labelSymbolDiskThickness = new System.Windows.Forms.Label();
            this.labelNameDiskThickness = new System.Windows.Forms.Label();
            this.textBoxDiskThickness = new System.Windows.Forms.TextBox();
            this.labelUnitDiskThickness = new System.Windows.Forms.Label();
            this.labelHintDiskThickness = new System.Windows.Forms.Label();
            this.labelSymbolBoltHoleDiameter = new System.Windows.Forms.Label();
            this.labelNameBoltHoleDiameter = new System.Windows.Forms.Label();
            this.textBoxBoltHoleDiameter = new System.Windows.Forms.TextBox();
            this.labelUnitBoltHoleDiameter = new System.Windows.Forms.Label();
            this.labelHintBoltHoleDiameter = new System.Windows.Forms.Label();
            this.groupBoxCalculated = new System.Windows.Forms.GroupBox();
            this.labelCaptionPipeOuter = new System.Windows.Forms.Label();
            this.labelValuePipeOuter = new System.Windows.Forms.Label();
            this.labelCaptionBoltCircle = new System.Windows.Forms.Label();
            this.labelValueBoltCircle = new System.Windows.Forms.Label();
            this.labelCaptionRingWidth = new System.Windows.Forms.Label();
            this.labelValueRingWidth = new System.Windows.Forms.Label();
            this.labelCaptionPipeLength = new System.Windows.Forms.Label();
            this.labelValuePipeLength = new System.Windows.Forms.Label();
            this.labelConstants = new System.Windows.Forms.Label();
            this.pictureBoxSketch = new System.Windows.Forms.PictureBox();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBoxParameters.SuspendLayout();
            this.groupBoxCalculated.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSketch)).BeginInit();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxParameters
            // 
            this.groupBoxParameters.Controls.Add(this.labelSymbolInnerDiameter);
            this.groupBoxParameters.Controls.Add(this.labelNameInnerDiameter);
            this.groupBoxParameters.Controls.Add(this.textBoxInnerDiameter);
            this.groupBoxParameters.Controls.Add(this.labelUnitInnerDiameter);
            this.groupBoxParameters.Controls.Add(this.labelHintInnerDiameter);
            this.groupBoxParameters.Controls.Add(this.labelSymbolWallThickness);
            this.groupBoxParameters.Controls.Add(this.labelNameWallThickness);
            this.groupBoxParameters.Controls.Add(this.textBoxWallThickness);
            this.groupBoxParameters.Controls.Add(this.labelUnitWallThickness);
            this.groupBoxParameters.Controls.Add(this.labelHintWallThickness);
            this.groupBoxParameters.Controls.Add(this.labelSymbolFlangeDiameter);
            this.groupBoxParameters.Controls.Add(this.labelNameFlangeDiameter);
            this.groupBoxParameters.Controls.Add(this.textBoxFlangeDiameter);
            this.groupBoxParameters.Controls.Add(this.labelUnitFlangeDiameter);
            this.groupBoxParameters.Controls.Add(this.labelHintFlangeDiameter);
            this.groupBoxParameters.Controls.Add(this.labelSymbolTotalLength);
            this.groupBoxParameters.Controls.Add(this.labelNameTotalLength);
            this.groupBoxParameters.Controls.Add(this.textBoxTotalLength);
            this.groupBoxParameters.Controls.Add(this.labelUnitTotalLength);
            this.groupBoxParameters.Controls.Add(this.labelHintTotalLength);
            this.groupBoxParameters.Controls.Add(this.labelSymbolDiskThickness);
            this.groupBoxParameters.Controls.Add(this.labelNameDiskThickness);
            this.groupBoxParameters.Controls.Add(this.textBoxDiskThickness);
            this.groupBoxParameters.Controls.Add(this.labelUnitDiskThickness);
            this.groupBoxParameters.Controls.Add(this.labelHintDiskThickness);
            this.groupBoxParameters.Controls.Add(this.labelSymbolBoltHoleDiameter);
            this.groupBoxParameters.Controls.Add(this.labelNameBoltHoleDiameter);
            this.groupBoxParameters.Controls.Add(this.textBoxBoltHoleDiameter);
            this.groupBoxParameters.Controls.Add(this.labelUnitBoltHoleDiameter);
            this.groupBoxParameters.Controls.Add(this.labelHintBoltHoleDiameter);
            this.groupBoxParameters.Location = new System.Drawing.Point(12, 12);
            this.groupBoxParameters.Name = "groupBoxParameters";
            this.groupBoxParameters.Size = new System.Drawing.Size(442, 324);
            this.groupBoxParameters.TabIndex = 0;
            this.groupBoxParameters.TabStop = false;
            this.groupBoxParameters.Text = "Параметры фланца";
            // 
            // labelSymbolInnerDiameter
            // 
            this.labelSymbolInnerDiameter.AutoSize = true;
            this.labelSymbolInnerDiameter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolInnerDiameter.Location = new System.Drawing.Point(21, 38);
            this.labelSymbolInnerDiameter.Name = "labelSymbolInnerDiameter";
            this.labelSymbolInnerDiameter.Size = new System.Drawing.Size(21, 23);
            this.labelSymbolInnerDiameter.TabIndex = 0;
            this.labelSymbolInnerDiameter.Text = "d";
            // 
            // labelNameInnerDiameter
            // 
            this.labelNameInnerDiameter.AutoSize = true;
            this.labelNameInnerDiameter.Location = new System.Drawing.Point(48, 38);
            this.labelNameInnerDiameter.Name = "labelNameInnerDiameter";
            this.labelNameInnerDiameter.Size = new System.Drawing.Size(251, 23);
            this.labelNameInnerDiameter.TabIndex = 1;
            this.labelNameInnerDiameter.Text = "Внутренний диаметр патрубка";
            // 
            // textBoxInnerDiameter
            // 
            this.textBoxInnerDiameter.Location = new System.Drawing.Point(311, 31);
            this.textBoxInnerDiameter.Name = "textBoxInnerDiameter";
            this.textBoxInnerDiameter.Size = new System.Drawing.Size(82, 30);
            this.textBoxInnerDiameter.TabIndex = 0;
            this.textBoxInnerDiameter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitInnerDiameter
            // 
            this.labelUnitInnerDiameter.AutoSize = true;
            this.labelUnitInnerDiameter.Location = new System.Drawing.Point(399, 38);
            this.labelUnitInnerDiameter.Name = "labelUnitInnerDiameter";
            this.labelUnitInnerDiameter.Size = new System.Drawing.Size(34, 23);
            this.labelUnitInnerDiameter.TabIndex = 2;
            this.labelUnitInnerDiameter.Text = "мм";
            // 
            // labelHintInnerDiameter
            // 
            this.labelHintInnerDiameter.AutoSize = true;
            this.labelHintInnerDiameter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintInnerDiameter.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintInnerDiameter.Location = new System.Drawing.Point(311, 57);
            this.labelHintInnerDiameter.Name = "labelHintInnerDiameter";
            this.labelHintInnerDiameter.Size = new System.Drawing.Size(0, 19);
            this.labelHintInnerDiameter.TabIndex = 3;
            // 
            // labelSymbolWallThickness
            // 
            this.labelSymbolWallThickness.AutoSize = true;
            this.labelSymbolWallThickness.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolWallThickness.Location = new System.Drawing.Point(13, 82);
            this.labelSymbolWallThickness.Name = "labelSymbolWallThickness";
            this.labelSymbolWallThickness.Size = new System.Drawing.Size(29, 23);
            this.labelSymbolWallThickness.TabIndex = 4;
            this.labelSymbolWallThickness.Text = "A₁";
            // 
            // labelNameWallThickness
            // 
            this.labelNameWallThickness.AutoSize = true;
            this.labelNameWallThickness.Location = new System.Drawing.Point(48, 82);
            this.labelNameWallThickness.Name = "labelNameWallThickness";
            this.labelNameWallThickness.Size = new System.Drawing.Size(214, 23);
            this.labelNameWallThickness.TabIndex = 5;
            this.labelNameWallThickness.Text = "Толщина стенки патрубка";
            // 
            // textBoxWallThickness
            // 
            this.textBoxWallThickness.Location = new System.Drawing.Point(311, 75);
            this.textBoxWallThickness.Name = "textBoxWallThickness";
            this.textBoxWallThickness.Size = new System.Drawing.Size(82, 30);
            this.textBoxWallThickness.TabIndex = 1;
            this.textBoxWallThickness.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitWallThickness
            // 
            this.labelUnitWallThickness.AutoSize = true;
            this.labelUnitWallThickness.Location = new System.Drawing.Point(399, 82);
            this.labelUnitWallThickness.Name = "labelUnitWallThickness";
            this.labelUnitWallThickness.Size = new System.Drawing.Size(34, 23);
            this.labelUnitWallThickness.TabIndex = 6;
            this.labelUnitWallThickness.Text = "мм";
            // 
            // labelHintWallThickness
            // 
            this.labelHintWallThickness.AutoSize = true;
            this.labelHintWallThickness.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintWallThickness.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintWallThickness.Location = new System.Drawing.Point(311, 100);
            this.labelHintWallThickness.Name = "labelHintWallThickness";
            this.labelHintWallThickness.Size = new System.Drawing.Size(0, 19);
            this.labelHintWallThickness.TabIndex = 7;
            // 
            // labelSymbolFlangeDiameter
            // 
            this.labelSymbolFlangeDiameter.AutoSize = true;
            this.labelSymbolFlangeDiameter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolFlangeDiameter.Location = new System.Drawing.Point(19, 128);
            this.labelSymbolFlangeDiameter.Name = "labelSymbolFlangeDiameter";
            this.labelSymbolFlangeDiameter.Size = new System.Drawing.Size(23, 23);
            this.labelSymbolFlangeDiameter.TabIndex = 8;
            this.labelSymbolFlangeDiameter.Text = "D";
            // 
            // labelNameFlangeDiameter
            // 
            this.labelNameFlangeDiameter.AutoSize = true;
            this.labelNameFlangeDiameter.Location = new System.Drawing.Point(48, 128);
            this.labelNameFlangeDiameter.Name = "labelNameFlangeDiameter";
            this.labelNameFlangeDiameter.Size = new System.Drawing.Size(218, 23);
            this.labelNameFlangeDiameter.TabIndex = 9;
            this.labelNameFlangeDiameter.Text = "Внешний диаметр фланца";
            // 
            // textBoxFlangeDiameter
            // 
            this.textBoxFlangeDiameter.Location = new System.Drawing.Point(311, 119);
            this.textBoxFlangeDiameter.Name = "textBoxFlangeDiameter";
            this.textBoxFlangeDiameter.Size = new System.Drawing.Size(82, 30);
            this.textBoxFlangeDiameter.TabIndex = 2;
            this.textBoxFlangeDiameter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitFlangeDiameter
            // 
            this.labelUnitFlangeDiameter.AutoSize = true;
            this.labelUnitFlangeDiameter.Location = new System.Drawing.Point(399, 128);
            this.labelUnitFlangeDiameter.Name = "labelUnitFlangeDiameter";
            this.labelUnitFlangeDiameter.Size = new System.Drawing.Size(34, 23);
            this.labelUnitFlangeDiameter.TabIndex = 10;
            this.labelUnitFlangeDiameter.Text = "мм";
            // 
            // labelHintFlangeDiameter
            // 
            this.labelHintFlangeDiameter.AutoSize = true;
            this.labelHintFlangeDiameter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintFlangeDiameter.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintFlangeDiameter.Location = new System.Drawing.Point(311, 144);
            this.labelHintFlangeDiameter.Name = "labelHintFlangeDiameter";
            this.labelHintFlangeDiameter.Size = new System.Drawing.Size(0, 19);
            this.labelHintFlangeDiameter.TabIndex = 11;
            // 
            // labelSymbolTotalLength
            // 
            this.labelSymbolTotalLength.AutoSize = true;
            this.labelSymbolTotalLength.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolTotalLength.Location = new System.Drawing.Point(23, 173);
            this.labelSymbolTotalLength.Name = "labelSymbolTotalLength";
            this.labelSymbolTotalLength.Size = new System.Drawing.Size(19, 23);
            this.labelSymbolTotalLength.TabIndex = 12;
            this.labelSymbolTotalLength.Text = "L";
            // 
            // labelNameTotalLength
            // 
            this.labelNameTotalLength.AutoSize = true;
            this.labelNameTotalLength.Location = new System.Drawing.Point(48, 173);
            this.labelNameTotalLength.Name = "labelNameTotalLength";
            this.labelNameTotalLength.Size = new System.Drawing.Size(175, 23);
            this.labelNameTotalLength.TabIndex = 13;
            this.labelNameTotalLength.Text = "Общая длина детали";
            // 
            // textBoxTotalLength
            // 
            this.textBoxTotalLength.Location = new System.Drawing.Point(311, 165);
            this.textBoxTotalLength.Name = "textBoxTotalLength";
            this.textBoxTotalLength.Size = new System.Drawing.Size(82, 30);
            this.textBoxTotalLength.TabIndex = 3;
            this.textBoxTotalLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitTotalLength
            // 
            this.labelUnitTotalLength.AutoSize = true;
            this.labelUnitTotalLength.Location = new System.Drawing.Point(399, 173);
            this.labelUnitTotalLength.Name = "labelUnitTotalLength";
            this.labelUnitTotalLength.Size = new System.Drawing.Size(34, 23);
            this.labelUnitTotalLength.TabIndex = 14;
            this.labelUnitTotalLength.Text = "мм";
            // 
            // labelHintTotalLength
            // 
            this.labelHintTotalLength.AutoSize = true;
            this.labelHintTotalLength.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintTotalLength.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintTotalLength.Location = new System.Drawing.Point(311, 190);
            this.labelHintTotalLength.Name = "labelHintTotalLength";
            this.labelHintTotalLength.Size = new System.Drawing.Size(0, 19);
            this.labelHintTotalLength.TabIndex = 15;
            // 
            // labelSymbolDiskThickness
            // 
            this.labelSymbolDiskThickness.AutoSize = true;
            this.labelSymbolDiskThickness.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolDiskThickness.Location = new System.Drawing.Point(16, 222);
            this.labelSymbolDiskThickness.Name = "labelSymbolDiskThickness";
            this.labelSymbolDiskThickness.Size = new System.Drawing.Size(26, 23);
            this.labelSymbolDiskThickness.TabIndex = 16;
            this.labelSymbolDiskThickness.Text = "M";
            // 
            // labelNameDiskThickness
            // 
            this.labelNameDiskThickness.AutoSize = true;
            this.labelNameDiskThickness.Location = new System.Drawing.Point(48, 222);
            this.labelNameDiskThickness.Name = "labelNameDiskThickness";
            this.labelNameDiskThickness.Size = new System.Drawing.Size(194, 23);
            this.labelNameDiskThickness.TabIndex = 17;
            this.labelNameDiskThickness.Text = "Толщина диска фланца";
            // 
            // textBoxDiskThickness
            // 
            this.textBoxDiskThickness.Location = new System.Drawing.Point(311, 215);
            this.textBoxDiskThickness.Name = "textBoxDiskThickness";
            this.textBoxDiskThickness.Size = new System.Drawing.Size(82, 30);
            this.textBoxDiskThickness.TabIndex = 4;
            this.textBoxDiskThickness.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitDiskThickness
            // 
            this.labelUnitDiskThickness.AutoSize = true;
            this.labelUnitDiskThickness.Location = new System.Drawing.Point(399, 222);
            this.labelUnitDiskThickness.Name = "labelUnitDiskThickness";
            this.labelUnitDiskThickness.Size = new System.Drawing.Size(34, 23);
            this.labelUnitDiskThickness.TabIndex = 18;
            this.labelUnitDiskThickness.Text = "мм";
            // 
            // labelHintDiskThickness
            // 
            this.labelHintDiskThickness.AutoSize = true;
            this.labelHintDiskThickness.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintDiskThickness.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintDiskThickness.Location = new System.Drawing.Point(311, 240);
            this.labelHintDiskThickness.Name = "labelHintDiskThickness";
            this.labelHintDiskThickness.Size = new System.Drawing.Size(0, 19);
            this.labelHintDiskThickness.TabIndex = 19;
            // 
            // labelSymbolBoltHoleDiameter
            // 
            this.labelSymbolBoltHoleDiameter.AutoSize = true;
            this.labelSymbolBoltHoleDiameter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelSymbolBoltHoleDiameter.Location = new System.Drawing.Point(14, 266);
            this.labelSymbolBoltHoleDiameter.Name = "labelSymbolBoltHoleDiameter";
            this.labelSymbolBoltHoleDiameter.Size = new System.Drawing.Size(28, 23);
            this.labelSymbolBoltHoleDiameter.TabIndex = 20;
            this.labelSymbolBoltHoleDiameter.Text = "d₁";
            // 
            // labelNameBoltHoleDiameter
            // 
            this.labelNameBoltHoleDiameter.AutoSize = true;
            this.labelNameBoltHoleDiameter.Location = new System.Drawing.Point(48, 267);
            this.labelNameBoltHoleDiameter.Name = "labelNameBoltHoleDiameter";
            this.labelNameBoltHoleDiameter.Size = new System.Drawing.Size(264, 23);
            this.labelNameBoltHoleDiameter.TabIndex = 21;
            this.labelNameBoltHoleDiameter.Text = "Диаметр крепёжного отверстия";
            // 
            // textBoxBoltHoleDiameter
            // 
            this.textBoxBoltHoleDiameter.Location = new System.Drawing.Point(311, 259);
            this.textBoxBoltHoleDiameter.Name = "textBoxBoltHoleDiameter";
            this.textBoxBoltHoleDiameter.Size = new System.Drawing.Size(82, 30);
            this.textBoxBoltHoleDiameter.TabIndex = 5;
            this.textBoxBoltHoleDiameter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // labelUnitBoltHoleDiameter
            // 
            this.labelUnitBoltHoleDiameter.AutoSize = true;
            this.labelUnitBoltHoleDiameter.Location = new System.Drawing.Point(399, 267);
            this.labelUnitBoltHoleDiameter.Name = "labelUnitBoltHoleDiameter";
            this.labelUnitBoltHoleDiameter.Size = new System.Drawing.Size(34, 23);
            this.labelUnitBoltHoleDiameter.TabIndex = 22;
            this.labelUnitBoltHoleDiameter.Text = "мм";
            // 
            // labelHintBoltHoleDiameter
            // 
            this.labelHintBoltHoleDiameter.AutoSize = true;
            this.labelHintBoltHoleDiameter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelHintBoltHoleDiameter.ForeColor = System.Drawing.Color.DimGray;
            this.labelHintBoltHoleDiameter.Location = new System.Drawing.Point(311, 284);
            this.labelHintBoltHoleDiameter.Name = "labelHintBoltHoleDiameter";
            this.labelHintBoltHoleDiameter.Size = new System.Drawing.Size(0, 19);
            this.labelHintBoltHoleDiameter.TabIndex = 23;
            // 
            // groupBoxCalculated
            // 
            this.groupBoxCalculated.Controls.Add(this.labelCaptionPipeOuter);
            this.groupBoxCalculated.Controls.Add(this.labelValuePipeOuter);
            this.groupBoxCalculated.Controls.Add(this.labelCaptionBoltCircle);
            this.groupBoxCalculated.Controls.Add(this.labelValueBoltCircle);
            this.groupBoxCalculated.Controls.Add(this.labelCaptionRingWidth);
            this.groupBoxCalculated.Controls.Add(this.labelValueRingWidth);
            this.groupBoxCalculated.Controls.Add(this.labelCaptionPipeLength);
            this.groupBoxCalculated.Controls.Add(this.labelValuePipeLength);
            this.groupBoxCalculated.Controls.Add(this.labelConstants);
            this.groupBoxCalculated.Location = new System.Drawing.Point(460, 192);
            this.groupBoxCalculated.Name = "groupBoxCalculated";
            this.groupBoxCalculated.Size = new System.Drawing.Size(364, 144);
            this.groupBoxCalculated.TabIndex = 1;
            this.groupBoxCalculated.TabStop = false;
            this.groupBoxCalculated.Text = "Расчётные параметры";
            // 
            // labelCaptionPipeOuter
            // 
            this.labelCaptionPipeOuter.AutoSize = true;
            this.labelCaptionPipeOuter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCaptionPipeOuter.Location = new System.Drawing.Point(14, 24);
            this.labelCaptionPipeOuter.Name = "labelCaptionPipeOuter";
            this.labelCaptionPipeOuter.Size = new System.Drawing.Size(235, 20);
            this.labelCaptionPipeOuter.TabIndex = 0;
            this.labelCaptionPipeOuter.Text = "D₁ – внешний диаметр патрубка";
            // 
            // labelValuePipeOuter
            // 
            this.labelValuePipeOuter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelValuePipeOuter.Location = new System.Drawing.Point(330, 24);
            this.labelValuePipeOuter.Name = "labelValuePipeOuter";
            this.labelValuePipeOuter.Size = new System.Drawing.Size(28, 19);
            this.labelValuePipeOuter.TabIndex = 1;
            this.labelValuePipeOuter.Text = "—";
            this.labelValuePipeOuter.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // labelCaptionBoltCircle
            // 
            this.labelCaptionBoltCircle.AutoSize = true;
            this.labelCaptionBoltCircle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCaptionBoltCircle.Location = new System.Drawing.Point(14, 46);
            this.labelCaptionBoltCircle.Name = "labelCaptionBoltCircle";
            this.labelCaptionBoltCircle.Size = new System.Drawing.Size(326, 20);
            this.labelCaptionBoltCircle.TabIndex = 2;
            this.labelCaptionBoltCircle.Text = "Dc – диаметр окружности центров отверстий";
            // 
            // labelValueBoltCircle
            // 
            this.labelValueBoltCircle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelValueBoltCircle.Location = new System.Drawing.Point(334, 46);
            this.labelValueBoltCircle.Name = "labelValueBoltCircle";
            this.labelValueBoltCircle.Size = new System.Drawing.Size(24, 19);
            this.labelValueBoltCircle.TabIndex = 3;
            this.labelValueBoltCircle.Text = "—";
            this.labelValueBoltCircle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // labelCaptionRingWidth
            // 
            this.labelCaptionRingWidth.AutoSize = true;
            this.labelCaptionRingWidth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCaptionRingWidth.Location = new System.Drawing.Point(14, 68);
            this.labelCaptionRingWidth.Name = "labelCaptionRingWidth";
            this.labelCaptionRingWidth.Size = new System.Drawing.Size(221, 20);
            this.labelCaptionRingWidth.TabIndex = 4;
            this.labelCaptionRingWidth.Text = "A – ширина кольцевого пояса";
            // 
            // labelValueRingWidth
            // 
            this.labelValueRingWidth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelValueRingWidth.Location = new System.Drawing.Point(168, 68);
            this.labelValueRingWidth.Name = "labelValueRingWidth";
            this.labelValueRingWidth.Size = new System.Drawing.Size(190, 19);
            this.labelValueRingWidth.TabIndex = 5;
            this.labelValueRingWidth.Text = "—";
            this.labelValueRingWidth.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // labelCaptionPipeLength
            // 
            this.labelCaptionPipeLength.AutoSize = true;
            this.labelCaptionPipeLength.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCaptionPipeLength.Location = new System.Drawing.Point(14, 90);
            this.labelCaptionPipeLength.Name = "labelCaptionPipeLength";
            this.labelCaptionPipeLength.Size = new System.Drawing.Size(146, 20);
            this.labelCaptionPipeLength.TabIndex = 6;
            this.labelCaptionPipeLength.Text = "L₁ – длина патрубка";
            // 
            // labelValuePipeLength
            // 
            this.labelValuePipeLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelValuePipeLength.Location = new System.Drawing.Point(168, 90);
            this.labelValuePipeLength.Name = "labelValuePipeLength";
            this.labelValuePipeLength.Size = new System.Drawing.Size(190, 19);
            this.labelValuePipeLength.TabIndex = 7;
            this.labelValuePipeLength.Text = "—";
            this.labelValuePipeLength.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // labelConstants
            // 
            this.labelConstants.AutoSize = true;
            this.labelConstants.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelConstants.ForeColor = System.Drawing.Color.Black;
            this.labelConstants.Location = new System.Drawing.Point(14, 114);
            this.labelConstants.Name = "labelConstants";
            this.labelConstants.Size = new System.Drawing.Size(313, 19);
            this.labelConstants.TabIndex = 8;
            this.labelConstants.Text = "n = 10 отверстий, шаг 36°; перемычка c = 2 мм";
            // 
            // pictureBoxSketch
            // 
            this.pictureBoxSketch.BackColor = System.Drawing.Color.White;
            this.pictureBoxSketch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxSketch.Location = new System.Drawing.Point(460, 12);
            this.pictureBoxSketch.Name = "pictureBoxSketch";
            this.pictureBoxSketch.Size = new System.Drawing.Size(364, 171);
            this.pictureBoxSketch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSketch.TabIndex = 2;
            this.pictureBoxSketch.TabStop = false;
            // 
            // buttonBuild
            // 
            this.buttonBuild.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.buttonBuild.Location = new System.Drawing.Point(576, 336);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(248, 46);
            this.buttonBuild.TabIndex = 10;
            this.buttonBuild.Text = "Построить";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.OnBuildButtonClick);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 390);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(836, 22);
            this.statusStrip.TabIndex = 11;
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(0, 16);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 412);
            this.Controls.Add(this.groupBoxParameters);
            this.Controls.Add(this.groupBoxCalculated);
            this.Controls.Add(this.pictureBoxSketch);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Трубный фланец с патрубком";
            this.groupBoxParameters.ResumeLayout(false);
            this.groupBoxParameters.PerformLayout();
            this.groupBoxCalculated.ResumeLayout(false);
            this.groupBoxCalculated.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSketch)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
