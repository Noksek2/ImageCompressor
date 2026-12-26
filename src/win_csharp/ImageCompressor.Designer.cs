
namespace ImageCompressor
{
    partial class ImageCompressor
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonConvert = new System.Windows.Forms.Button();
            comboImageFormat = new System.Windows.Forms.ComboBox();
            labelFormat = new System.Windows.Forms.Label();
            numscrollQuality = new System.Windows.Forms.NumericUpDown();
            labelQuality = new System.Windows.Forms.Label();
            groupRotateFlip = new System.Windows.Forms.GroupBox();
            comboRotation = new System.Windows.Forms.ComboBox();
            comboFlip = new System.Windows.Forms.ComboBox();
            labelFlip = new System.Windows.Forms.Label();
            labelRotation = new System.Windows.Forms.Label();
            groupBox1 = new System.Windows.Forms.GroupBox();
            textboxConvMessage = new System.Windows.Forms.TextBox();
            buttonClearMessage = new System.Windows.Forms.Button();
            buttonProgramInfo = new System.Windows.Forms.Button();
            buttonSetPath = new System.Windows.Forms.Button();
            textboxPath = new System.Windows.Forms.TextBox();
            checkboxOutputFolder = new System.Windows.Forms.CheckBox();
            groupPathOption = new System.Windows.Forms.GroupBox();
            checkboxOverwrite = new System.Windows.Forms.CheckBox();
            checkboxSuffix = new System.Windows.Forms.CheckBox();
            textboxOutputFolder = new System.Windows.Forms.TextBox();
            textboxSuffix = new System.Windows.Forms.TextBox();
            checkboxDeleteOrg = new System.Windows.Forms.CheckBox();
            labelSaveMode = new System.Windows.Forms.Label();
            buttonSaveMode = new System.Windows.Forms.Button();
            radioMsgshow = new System.Windows.Forms.RadioButton();
            radioMsgerror = new System.Windows.Forms.RadioButton();
            radioMsgnone = new System.Windows.Forms.RadioButton();
            groupMessageOption = new System.Windows.Forms.GroupBox();
            buttonSaveMsg = new System.Windows.Forms.Button();
            buttonCopyMsg = new System.Windows.Forms.Button();
            numscrollImageW = new System.Windows.Forms.NumericUpDown();
            groupRatioSize = new System.Windows.Forms.GroupBox();
            labelPercentH = new System.Windows.Forms.Label();
            labelPercentW = new System.Windows.Forms.Label();
            numscrollRatioH = new System.Windows.Forms.NumericUpDown();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            numscrollRatioW = new System.Windows.Forms.NumericUpDown();
            radioRatio = new System.Windows.Forms.RadioButton();
            radioSize = new System.Windows.Forms.RadioButton();
            numscrollImageH = new System.Windows.Forms.NumericUpDown();
            comboStretch = new System.Windows.Forms.ComboBox();
            labelStretch = new System.Windows.Forms.Label();
            groupStretchOption = new System.Windows.Forms.GroupBox();
            buttonBg = new System.Windows.Forms.Button();
            labelBGColor = new System.Windows.Forms.Label();
            colorDialog1 = new System.Windows.Forms.ColorDialog();
            buttonCheckUpdate = new System.Windows.Forms.Button();
            progbarConv = new System.Windows.Forms.ProgressBar();
            labelProgress = new System.Windows.Forms.Label();
            buttonExText = new System.Windows.Forms.Button();
            buttonOptionSwitch = new System.Windows.Forms.Button();
            groupImageOption = new System.Windows.Forms.GroupBox();
            listViewImages = new System.Windows.Forms.ListView();
            columnID = new System.Windows.Forms.ColumnHeader();
            columnPath = new System.Windows.Forms.ColumnHeader();
            columnImageInfo = new System.Windows.Forms.ColumnHeader();
            columnConvOption = new System.Windows.Forms.ColumnHeader();
            columnPathOption = new System.Windows.Forms.ColumnHeader();
            columnRes = new System.Windows.Forms.ColumnHeader();
            buttonOptionOpenClose = new System.Windows.Forms.Button();
            buttonDeleteImages = new System.Windows.Forms.Button();
            buttonAddImages = new System.Windows.Forms.Button();
            labelDebugMsg = new System.Windows.Forms.Label();
            buttonSetDefault = new System.Windows.Forms.Button();
            labelImgInfo = new System.Windows.Forms.Label();
            pictureSample = new System.Windows.Forms.PictureBox();
            labelImagePath = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)numscrollQuality).BeginInit();
            groupRotateFlip.SuspendLayout();
            groupBox1.SuspendLayout();
            groupPathOption.SuspendLayout();
            groupMessageOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollImageW).BeginInit();
            groupRatioSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numscrollImageH).BeginInit();
            groupStretchOption.SuspendLayout();
            groupImageOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureSample).BeginInit();
            SuspendLayout();
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new System.Drawing.Point(13, 502);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new System.Drawing.Size(533, 32);
            buttonConvert.TabIndex = 0;
            buttonConvert.Text = "Convert!";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // comboImageFormat
            // 
            comboImageFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboImageFormat.FormattingEnabled = true;
            comboImageFormat.Items.AddRange(new object[] { "to PNG", "to JPG", "to BMP", "to WEBP", "to TIFF" });
            comboImageFormat.Location = new System.Drawing.Point(56, 21);
            comboImageFormat.Name = "comboImageFormat";
            comboImageFormat.Size = new System.Drawing.Size(91, 23);
            comboImageFormat.TabIndex = 2;
            // 
            // labelFormat
            // 
            labelFormat.AutoSize = true;
            labelFormat.Location = new System.Drawing.Point(4, 24);
            labelFormat.Name = "labelFormat";
            labelFormat.Size = new System.Drawing.Size(45, 15);
            labelFormat.TabIndex = 3;
            labelFormat.Text = "Format";
            // 
            // numscrollQuality
            // 
            numscrollQuality.Location = new System.Drawing.Point(211, 22);
            numscrollQuality.Maximum = new decimal(new int[] { 98, 0, 0, 0 });
            numscrollQuality.Minimum = new decimal(new int[] { 55, 0, 0, 0 });
            numscrollQuality.Name = "numscrollQuality";
            numscrollQuality.Size = new System.Drawing.Size(47, 23);
            numscrollQuality.TabIndex = 5;
            numscrollQuality.Value = new decimal(new int[] { 85, 0, 0, 0 });
            numscrollQuality.ValueChanged += numericScroll_ValueChanged;
            // 
            // labelQuality
            // 
            labelQuality.AutoSize = true;
            labelQuality.Location = new System.Drawing.Point(158, 23);
            labelQuality.Name = "labelQuality";
            labelQuality.Size = new System.Drawing.Size(45, 15);
            labelQuality.TabIndex = 6;
            labelQuality.Text = "Quality";
            // 
            // groupRotateFlip
            // 
            groupRotateFlip.Controls.Add(comboRotation);
            groupRotateFlip.Controls.Add(comboFlip);
            groupRotateFlip.Controls.Add(labelFlip);
            groupRotateFlip.Controls.Add(labelRotation);
            groupRotateFlip.Location = new System.Drawing.Point(298, 17);
            groupRotateFlip.Name = "groupRotateFlip";
            groupRotateFlip.Size = new System.Drawing.Size(231, 69);
            groupRotateFlip.TabIndex = 8;
            groupRotateFlip.TabStop = false;
            groupRotateFlip.Text = "RotateFlip";
            // 
            // comboRotation
            // 
            comboRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboRotation.FormattingEnabled = true;
            comboRotation.Items.AddRange(new object[] { "0 deg", "90 deg", "180 deg ", "270(-90) deg" });
            comboRotation.Location = new System.Drawing.Point(70, 41);
            comboRotation.Name = "comboRotation";
            comboRotation.Size = new System.Drawing.Size(87, 23);
            comboRotation.TabIndex = 23;
            comboRotation.SelectedIndexChanged += comboRotation_SelectedIndexChanged;
            // 
            // comboFlip
            // 
            comboFlip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboFlip.FormattingEnabled = true;
            comboFlip.Items.AddRange(new object[] { "none", "X flip", "Y flip" });
            comboFlip.Location = new System.Drawing.Point(70, 18);
            comboFlip.Name = "comboFlip";
            comboFlip.Size = new System.Drawing.Size(75, 23);
            comboFlip.TabIndex = 24;
            // 
            // labelFlip
            // 
            labelFlip.AutoSize = true;
            labelFlip.Location = new System.Drawing.Point(8, 21);
            labelFlip.Name = "labelFlip";
            labelFlip.Size = new System.Drawing.Size(26, 15);
            labelFlip.TabIndex = 25;
            labelFlip.Text = "Flip";
            // 
            // labelRotation
            // 
            labelRotation.AutoSize = true;
            labelRotation.Location = new System.Drawing.Point(8, 43);
            labelRotation.Name = "labelRotation";
            labelRotation.Size = new System.Drawing.Size(52, 15);
            labelRotation.TabIndex = 24;
            labelRotation.Text = "Rotation";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelFormat);
            groupBox1.Controls.Add(numscrollQuality);
            groupBox1.Controls.Add(comboImageFormat);
            groupBox1.Controls.Add(labelQuality);
            groupBox1.Location = new System.Drawing.Point(261, 92);
            groupBox1.Margin = new System.Windows.Forms.Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(2);
            groupBox1.Size = new System.Drawing.Size(265, 53);
            groupBox1.TabIndex = 35;
            groupBox1.TabStop = false;
            groupBox1.Text = "Option4. FormatQuality";
            // 
            // textboxConvMessage
            // 
            textboxConvMessage.AcceptsReturn = true;
            textboxConvMessage.Location = new System.Drawing.Point(12, 597);
            textboxConvMessage.Multiline = true;
            textboxConvMessage.Name = "textboxConvMessage";
            textboxConvMessage.ReadOnly = true;
            textboxConvMessage.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            textboxConvMessage.Size = new System.Drawing.Size(532, 87);
            textboxConvMessage.TabIndex = 9;
            textboxConvMessage.TextChanged += textboxConvMessage_TextChanged;
            // 
            // buttonClearMessage
            // 
            buttonClearMessage.BackColor = System.Drawing.SystemColors.Control;
            buttonClearMessage.Location = new System.Drawing.Point(458, 23);
            buttonClearMessage.Name = "buttonClearMessage";
            buttonClearMessage.Size = new System.Drawing.Size(70, 22);
            buttonClearMessage.TabIndex = 10;
            buttonClearMessage.Text = "Clear";
            buttonClearMessage.UseVisualStyleBackColor = false;
            buttonClearMessage.Click += button2_Click;
            // 
            // buttonProgramInfo
            // 
            buttonProgramInfo.BackColor = System.Drawing.Color.Silver;
            buttonProgramInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            buttonProgramInfo.ForeColor = System.Drawing.SystemColors.ControlText;
            buttonProgramInfo.Location = new System.Drawing.Point(12, 709);
            buttonProgramInfo.Name = "buttonProgramInfo";
            buttonProgramInfo.Size = new System.Drawing.Size(98, 22);
            buttonProgramInfo.TabIndex = 11;
            buttonProgramInfo.Text = "Program Info";
            buttonProgramInfo.UseVisualStyleBackColor = false;
            buttonProgramInfo.Click += button3_Click;
            // 
            // buttonSetPath
            // 
            buttonSetPath.Location = new System.Drawing.Point(447, 21);
            buttonSetPath.Name = "buttonSetPath";
            buttonSetPath.Size = new System.Drawing.Size(76, 23);
            buttonSetPath.TabIndex = 12;
            buttonSetPath.Text = "Set path";
            buttonSetPath.UseVisualStyleBackColor = true;
            buttonSetPath.Click += button4_Click;
            // 
            // textboxPath
            // 
            textboxPath.Location = new System.Drawing.Point(158, 23);
            textboxPath.Name = "textboxPath";
            textboxPath.ReadOnly = true;
            textboxPath.Size = new System.Drawing.Size(284, 23);
            textboxPath.TabIndex = 14;
            // 
            // checkboxOutputFolder
            // 
            checkboxOutputFolder.AutoSize = true;
            checkboxOutputFolder.Location = new System.Drawing.Point(10, 53);
            checkboxOutputFolder.Name = "checkboxOutputFolder";
            checkboxOutputFolder.Size = new System.Drawing.Size(99, 19);
            checkboxOutputFolder.TabIndex = 7;
            checkboxOutputFolder.Text = "Output folder";
            checkboxOutputFolder.UseVisualStyleBackColor = true;
            checkboxOutputFolder.CheckedChanged += checkBoxFolder_CheckedChanged;
            // 
            // groupPathOption
            // 
            groupPathOption.Controls.Add(checkboxOverwrite);
            groupPathOption.Controls.Add(checkboxSuffix);
            groupPathOption.Controls.Add(textboxOutputFolder);
            groupPathOption.Controls.Add(textboxSuffix);
            groupPathOption.Controls.Add(checkboxDeleteOrg);
            groupPathOption.Controls.Add(labelSaveMode);
            groupPathOption.Controls.Add(buttonSaveMode);
            groupPathOption.Controls.Add(textboxPath);
            groupPathOption.Controls.Add(checkboxOutputFolder);
            groupPathOption.Controls.Add(buttonSetPath);
            groupPathOption.Location = new System.Drawing.Point(14, 230);
            groupPathOption.Name = "groupPathOption";
            groupPathOption.Size = new System.Drawing.Size(533, 105);
            groupPathOption.TabIndex = 15;
            groupPathOption.TabStop = false;
            groupPathOption.Text = "Path Option";
            // 
            // checkboxOverwrite
            // 
            checkboxOverwrite.BackColor = System.Drawing.Color.Transparent;
            checkboxOverwrite.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxOverwrite.ForeColor = System.Drawing.Color.DarkRed;
            checkboxOverwrite.Location = new System.Drawing.Point(375, 53);
            checkboxOverwrite.Name = "checkboxOverwrite";
            checkboxOverwrite.Size = new System.Drawing.Size(146, 17);
            checkboxOverwrite.TabIndex = 22;
            checkboxOverwrite.Text = "Allow file overwriting";
            checkboxOverwrite.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxOverwrite.UseVisualStyleBackColor = false;
            checkboxOverwrite.CheckedChanged += checkBoxOverwrite_CheckedChanged;
            // 
            // checkboxSuffix
            // 
            checkboxSuffix.AutoSize = true;
            checkboxSuffix.Location = new System.Drawing.Point(10, 77);
            checkboxSuffix.Margin = new System.Windows.Forms.Padding(1);
            checkboxSuffix.Name = "checkboxSuffix";
            checkboxSuffix.Size = new System.Drawing.Size(137, 19);
            checkboxSuffix.TabIndex = 21;
            checkboxSuffix.Text = "Suffix of output files";
            checkboxSuffix.UseVisualStyleBackColor = true;
            checkboxSuffix.CheckedChanged += checkBox_suffix_CheckedChanged;
            // 
            // textboxOutputFolder
            // 
            textboxOutputFolder.Location = new System.Drawing.Point(156, 52);
            textboxOutputFolder.MaxLength = 10;
            textboxOutputFolder.Name = "textboxOutputFolder";
            textboxOutputFolder.Size = new System.Drawing.Size(95, 23);
            textboxOutputFolder.TabIndex = 20;
            textboxOutputFolder.Text = "res";
            // 
            // textboxSuffix
            // 
            textboxSuffix.Enabled = false;
            textboxSuffix.Location = new System.Drawing.Point(156, 76);
            textboxSuffix.MaxLength = 10;
            textboxSuffix.Name = "textboxSuffix";
            textboxSuffix.Size = new System.Drawing.Size(95, 23);
            textboxSuffix.TabIndex = 18;
            textboxSuffix.Text = "(1)";
            textboxSuffix.TextChanged += textBox2_TextChanged;
            textboxSuffix.KeyPress += textBox2_KeyPress;
            // 
            // checkboxDeleteOrg
            // 
            checkboxDeleteOrg.BackColor = System.Drawing.Color.RosyBrown;
            checkboxDeleteOrg.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxDeleteOrg.ForeColor = System.Drawing.Color.DarkRed;
            checkboxDeleteOrg.Location = new System.Drawing.Point(375, 76);
            checkboxDeleteOrg.Name = "checkboxDeleteOrg";
            checkboxDeleteOrg.Size = new System.Drawing.Size(146, 17);
            checkboxDeleteOrg.TabIndex = 17;
            checkboxDeleteOrg.Text = "Delete origin files";
            checkboxDeleteOrg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxDeleteOrg.UseVisualStyleBackColor = false;
            checkboxDeleteOrg.CheckedChanged += checkBoxDelorg_CheckedChanged;
            // 
            // labelSaveMode
            // 
            labelSaveMode.AutoSize = true;
            labelSaveMode.Location = new System.Drawing.Point(9, 24);
            labelSaveMode.Name = "labelSaveMode";
            labelSaveMode.Size = new System.Drawing.Size(67, 15);
            labelSaveMode.TabIndex = 16;
            labelSaveMode.Text = "Save mode";
            // 
            // buttonSaveMode
            // 
            buttonSaveMode.Location = new System.Drawing.Point(88, 21);
            buttonSaveMode.Name = "buttonSaveMode";
            buttonSaveMode.Size = new System.Drawing.Size(65, 23);
            buttonSaveMode.TabIndex = 15;
            buttonSaveMode.Text = "Auto";
            buttonSaveMode.UseVisualStyleBackColor = true;
            buttonSaveMode.Click += buttonSaveMode_Click;
            // 
            // radioMsgshow
            // 
            radioMsgshow.AutoSize = true;
            radioMsgshow.Checked = true;
            radioMsgshow.Location = new System.Drawing.Point(6, 22);
            radioMsgshow.Name = "radioMsgshow";
            radioMsgshow.Size = new System.Drawing.Size(71, 19);
            radioMsgshow.TabIndex = 17;
            radioMsgshow.TabStop = true;
            radioMsgshow.Text = "Show all";
            radioMsgshow.UseVisualStyleBackColor = true;
            // 
            // radioMsgerror
            // 
            radioMsgerror.AutoSize = true;
            radioMsgerror.Location = new System.Drawing.Point(80, 22);
            radioMsgerror.Name = "radioMsgerror";
            radioMsgerror.Size = new System.Drawing.Size(79, 19);
            radioMsgerror.TabIndex = 19;
            radioMsgerror.Text = "Only error";
            radioMsgerror.UseVisualStyleBackColor = true;
            // 
            // radioMsgnone
            // 
            radioMsgnone.AutoSize = true;
            radioMsgnone.Location = new System.Drawing.Point(165, 22);
            radioMsgnone.Name = "radioMsgnone";
            radioMsgnone.Size = new System.Drawing.Size(54, 19);
            radioMsgnone.TabIndex = 20;
            radioMsgnone.Text = "None";
            radioMsgnone.UseVisualStyleBackColor = true;
            // 
            // groupMessageOption
            // 
            groupMessageOption.Controls.Add(buttonSaveMsg);
            groupMessageOption.Controls.Add(buttonCopyMsg);
            groupMessageOption.Controls.Add(radioMsgshow);
            groupMessageOption.Controls.Add(radioMsgnone);
            groupMessageOption.Controls.Add(radioMsgerror);
            groupMessageOption.Controls.Add(buttonClearMessage);
            groupMessageOption.Location = new System.Drawing.Point(13, 540);
            groupMessageOption.Name = "groupMessageOption";
            groupMessageOption.Size = new System.Drawing.Size(531, 51);
            groupMessageOption.TabIndex = 21;
            groupMessageOption.TabStop = false;
            groupMessageOption.Text = "Message option";
            // 
            // buttonSaveMsg
            // 
            buttonSaveMsg.BackColor = System.Drawing.SystemColors.Control;
            buttonSaveMsg.Location = new System.Drawing.Point(303, 23);
            buttonSaveMsg.Name = "buttonSaveMsg";
            buttonSaveMsg.Size = new System.Drawing.Size(75, 22);
            buttonSaveMsg.TabIndex = 32;
            buttonSaveMsg.Text = "Save log";
            buttonSaveMsg.UseVisualStyleBackColor = false;
            buttonSaveMsg.Click += buttonSaveMsg_Click;
            // 
            // buttonCopyMsg
            // 
            buttonCopyMsg.BackColor = System.Drawing.SystemColors.Control;
            buttonCopyMsg.Location = new System.Drawing.Point(384, 23);
            buttonCopyMsg.Name = "buttonCopyMsg";
            buttonCopyMsg.Size = new System.Drawing.Size(69, 22);
            buttonCopyMsg.TabIndex = 31;
            buttonCopyMsg.Text = "Copy";
            buttonCopyMsg.UseVisualStyleBackColor = false;
            buttonCopyMsg.Click += buttonCopyMsg_Click;
            // 
            // numscrollImageW
            // 
            numscrollImageW.Location = new System.Drawing.Point(148, 18);
            numscrollImageW.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numscrollImageW.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numscrollImageW.Name = "numscrollImageW";
            numscrollImageW.Size = new System.Drawing.Size(61, 23);
            numscrollImageW.TabIndex = 22;
            numscrollImageW.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // groupRatioSize
            // 
            groupRatioSize.Controls.Add(labelPercentH);
            groupRatioSize.Controls.Add(labelPercentW);
            groupRatioSize.Controls.Add(numscrollRatioH);
            groupRatioSize.Controls.Add(label8);
            groupRatioSize.Controls.Add(label9);
            groupRatioSize.Controls.Add(numscrollRatioW);
            groupRatioSize.Controls.Add(radioRatio);
            groupRatioSize.Controls.Add(radioSize);
            groupRatioSize.Controls.Add(numscrollImageH);
            groupRatioSize.Controls.Add(numscrollImageW);
            groupRatioSize.Location = new System.Drawing.Point(6, 17);
            groupRatioSize.Name = "groupRatioSize";
            groupRatioSize.Size = new System.Drawing.Size(231, 69);
            groupRatioSize.TabIndex = 22;
            groupRatioSize.TabStop = false;
            groupRatioSize.Text = "RatioSize";
            // 
            // labelPercentH
            // 
            labelPercentH.AutoSize = true;
            labelPercentH.Location = new System.Drawing.Point(200, 41);
            labelPercentH.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            labelPercentH.Name = "labelPercentH";
            labelPercentH.Size = new System.Drawing.Size(17, 15);
            labelPercentH.TabIndex = 33;
            labelPercentH.Text = "%";
            labelPercentH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPercentW
            // 
            labelPercentW.AutoSize = true;
            labelPercentW.Location = new System.Drawing.Point(200, 20);
            labelPercentW.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            labelPercentW.Name = "labelPercentW";
            labelPercentW.Size = new System.Drawing.Size(17, 15);
            labelPercentW.TabIndex = 32;
            labelPercentW.Text = "%";
            labelPercentW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numscrollRatioH
            // 
            numscrollRatioH.Location = new System.Drawing.Point(148, 41);
            numscrollRatioH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numscrollRatioH.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numscrollRatioH.Name = "numscrollRatioH";
            numscrollRatioH.Size = new System.Drawing.Size(48, 23);
            numscrollRatioH.TabIndex = 31;
            numscrollRatioH.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(126, 41);
            label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(16, 15);
            label8.TabIndex = 30;
            label8.Text = "H";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(126, 21);
            label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(18, 15);
            label9.TabIndex = 29;
            label9.Text = "W";
            // 
            // numscrollRatioW
            // 
            numscrollRatioW.Location = new System.Drawing.Point(148, 18);
            numscrollRatioW.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numscrollRatioW.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numscrollRatioW.Name = "numscrollRatioW";
            numscrollRatioW.Size = new System.Drawing.Size(48, 23);
            numscrollRatioW.TabIndex = 28;
            numscrollRatioW.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // radioRatio
            // 
            radioRatio.AutoSize = true;
            radioRatio.Checked = true;
            radioRatio.Location = new System.Drawing.Point(6, 19);
            radioRatio.Margin = new System.Windows.Forms.Padding(2);
            radioRatio.Name = "radioRatio";
            radioRatio.Size = new System.Drawing.Size(95, 19);
            radioRatio.TabIndex = 27;
            radioRatio.TabStop = true;
            radioRatio.Text = "Ratio (100%)";
            radioRatio.UseVisualStyleBackColor = true;
            radioRatio.CheckedChanged += radioRatio_CheckedChanged;
            // 
            // radioSize
            // 
            radioSize.AutoSize = true;
            radioSize.Location = new System.Drawing.Point(5, 42);
            radioSize.Margin = new System.Windows.Forms.Padding(2);
            radioSize.Name = "radioSize";
            radioSize.Size = new System.Drawing.Size(91, 19);
            radioSize.TabIndex = 23;
            radioSize.Text = "Custom size";
            radioSize.UseVisualStyleBackColor = true;
            radioSize.CheckedChanged += radioSize_CheckedChanged;
            // 
            // numscrollImageH
            // 
            numscrollImageH.Location = new System.Drawing.Point(148, 41);
            numscrollImageH.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numscrollImageH.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numscrollImageH.Name = "numscrollImageH";
            numscrollImageH.Size = new System.Drawing.Size(61, 23);
            numscrollImageH.TabIndex = 25;
            numscrollImageH.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // comboStretch
            // 
            comboStretch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboStretch.FormattingEnabled = true;
            comboStretch.Items.AddRange(new object[] { "None", "Stretch" });
            comboStretch.Location = new System.Drawing.Point(59, 22);
            comboStretch.Name = "comboStretch";
            comboStretch.Size = new System.Drawing.Size(86, 23);
            comboStretch.TabIndex = 26;
            comboStretch.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // labelStretch
            // 
            labelStretch.AutoSize = true;
            labelStretch.Location = new System.Drawing.Point(8, 23);
            labelStretch.Name = "labelStretch";
            labelStretch.Size = new System.Drawing.Size(45, 15);
            labelStretch.TabIndex = 27;
            labelStretch.Text = "Stretch";
            // 
            // groupStretchOption
            // 
            groupStretchOption.Controls.Add(buttonBg);
            groupStretchOption.Controls.Add(labelBGColor);
            groupStretchOption.Controls.Add(comboStretch);
            groupStretchOption.Controls.Add(labelStretch);
            groupStretchOption.Location = new System.Drawing.Point(6, 92);
            groupStretchOption.Name = "groupStretchOption";
            groupStretchOption.Size = new System.Drawing.Size(251, 53);
            groupStretchOption.TabIndex = 28;
            groupStretchOption.TabStop = false;
            groupStretchOption.Text = "Option3. StretchBGColor";
            // 
            // buttonBg
            // 
            buttonBg.Location = new System.Drawing.Point(205, 16);
            buttonBg.Name = "buttonBg";
            buttonBg.Size = new System.Drawing.Size(32, 28);
            buttonBg.TabIndex = 29;
            buttonBg.UseVisualStyleBackColor = true;
            buttonBg.Click += button4_Click_1;
            // 
            // labelBGColor
            // 
            labelBGColor.AutoSize = true;
            labelBGColor.Location = new System.Drawing.Point(148, 23);
            labelBGColor.Name = "labelBGColor";
            labelBGColor.Size = new System.Drawing.Size(51, 15);
            labelBGColor.TabIndex = 28;
            labelBGColor.Text = "BGColor";
            // 
            // buttonCheckUpdate
            // 
            buttonCheckUpdate.BackColor = System.Drawing.Color.DarkSeaGreen;
            buttonCheckUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            buttonCheckUpdate.ForeColor = System.Drawing.SystemColors.ControlText;
            buttonCheckUpdate.Location = new System.Drawing.Point(117, 709);
            buttonCheckUpdate.Name = "buttonCheckUpdate";
            buttonCheckUpdate.Size = new System.Drawing.Size(105, 22);
            buttonCheckUpdate.TabIndex = 29;
            buttonCheckUpdate.Text = "Check Update";
            buttonCheckUpdate.UseVisualStyleBackColor = false;
            buttonCheckUpdate.Click += buttonCheckUpdate_Click;
            // 
            // progbarConv
            // 
            progbarConv.Location = new System.Drawing.Point(226, 711);
            progbarConv.Margin = new System.Windows.Forms.Padding(2);
            progbarConv.Name = "progbarConv";
            progbarConv.Size = new System.Drawing.Size(318, 19);
            progbarConv.TabIndex = 30;
            // 
            // labelProgress
            // 
            labelProgress.Location = new System.Drawing.Point(13, 686);
            labelProgress.Name = "labelProgress";
            labelProgress.Size = new System.Drawing.Size(530, 20);
            labelProgress.TabIndex = 23;
            labelProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonExText
            // 
            buttonExText.Enabled = false;
            buttonExText.Location = new System.Drawing.Point(562, 487);
            buttonExText.Margin = new System.Windows.Forms.Padding(2);
            buttonExText.Name = "buttonExText";
            buttonExText.Size = new System.Drawing.Size(102, 20);
            buttonExText.TabIndex = 31;
            buttonExText.Text = "exceptiontest";
            buttonExText.UseVisualStyleBackColor = true;
            buttonExText.Click += buttonExText_Click;
            // 
            // buttonOptionSwitch
            // 
            buttonOptionSwitch.Location = new System.Drawing.Point(252, 46);
            buttonOptionSwitch.Margin = new System.Windows.Forms.Padding(2);
            buttonOptionSwitch.Name = "buttonOptionSwitch";
            buttonOptionSwitch.Size = new System.Drawing.Size(32, 25);
            buttonOptionSwitch.TabIndex = 36;
            buttonOptionSwitch.Text = "↔";
            buttonOptionSwitch.UseVisualStyleBackColor = true;
            buttonOptionSwitch.Click += buttonOptionSwitch_Click;
            // 
            // groupImageOption
            // 
            groupImageOption.Controls.Add(groupStretchOption);
            groupImageOption.Controls.Add(groupRatioSize);
            groupImageOption.Controls.Add(groupRotateFlip);
            groupImageOption.Controls.Add(buttonOptionSwitch);
            groupImageOption.Controls.Add(groupBox1);
            groupImageOption.Location = new System.Drawing.Point(14, 340);
            groupImageOption.Margin = new System.Windows.Forms.Padding(2);
            groupImageOption.Name = "groupImageOption";
            groupImageOption.Padding = new System.Windows.Forms.Padding(2);
            groupImageOption.Size = new System.Drawing.Size(533, 155);
            groupImageOption.TabIndex = 23;
            groupImageOption.TabStop = false;
            groupImageOption.Text = "Image Option";
            // 
            // listViewImages
            // 
            listViewImages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnID, columnPath, columnImageInfo, columnConvOption, columnPathOption, columnRes });
            listViewImages.Location = new System.Drawing.Point(13, 58);
            listViewImages.Margin = new System.Windows.Forms.Padding(2);
            listViewImages.Name = "listViewImages";
            listViewImages.Size = new System.Drawing.Size(534, 167);
            listViewImages.TabIndex = 32;
            listViewImages.UseCompatibleStateImageBehavior = false;
            listViewImages.View = System.Windows.Forms.View.Details;
            listViewImages.SelectedIndexChanged += listViewImages_SelectedIndexChanged;
            // 
            // columnID
            // 
            columnID.Text = "ID";
            // 
            // columnPath
            // 
            columnPath.Text = "Path";
            columnPath.Width = 250;
            // 
            // columnImageInfo
            // 
            columnImageInfo.Text = "Image";
            columnImageInfo.Width = 150;
            // 
            // columnConvOption
            // 
            columnConvOption.Text = "ConvOption";
            columnConvOption.Width = 150;
            // 
            // columnPathOption
            // 
            columnPathOption.Text = "PathOption";
            columnPathOption.Width = 200;
            // 
            // columnRes
            // 
            columnRes.Text = "Res";
            // 
            // buttonOptionOpenClose
            // 
            buttonOptionOpenClose.Location = new System.Drawing.Point(462, 30);
            buttonOptionOpenClose.Margin = new System.Windows.Forms.Padding(2);
            buttonOptionOpenClose.Name = "buttonOptionOpenClose";
            buttonOptionOpenClose.Size = new System.Drawing.Size(86, 22);
            buttonOptionOpenClose.TabIndex = 33;
            buttonOptionOpenClose.Text = "Option";
            buttonOptionOpenClose.UseVisualStyleBackColor = true;
            buttonOptionOpenClose.Click += buttonOptionOpenClose_Click;
            // 
            // buttonDeleteImages
            // 
            buttonDeleteImages.BackColor = System.Drawing.Color.RosyBrown;
            buttonDeleteImages.Location = new System.Drawing.Point(85, 31);
            buttonDeleteImages.Margin = new System.Windows.Forms.Padding(2);
            buttonDeleteImages.Name = "buttonDeleteImages";
            buttonDeleteImages.Size = new System.Drawing.Size(77, 20);
            buttonDeleteImages.TabIndex = 34;
            buttonDeleteImages.Text = "Delete";
            buttonDeleteImages.UseVisualStyleBackColor = false;
            buttonDeleteImages.Click += buttonDeleteImages_Click;
            // 
            // buttonAddImages
            // 
            buttonAddImages.Location = new System.Drawing.Point(12, 31);
            buttonAddImages.Margin = new System.Windows.Forms.Padding(2);
            buttonAddImages.Name = "buttonAddImages";
            buttonAddImages.Size = new System.Drawing.Size(65, 20);
            buttonAddImages.TabIndex = 35;
            buttonAddImages.Text = "Add";
            buttonAddImages.UseVisualStyleBackColor = true;
            buttonAddImages.Click += buttonAddImages_Click;
            // 
            // labelDebugMsg
            // 
            labelDebugMsg.Font = new System.Drawing.Font("맑은 고딕", 7F);
            labelDebugMsg.Location = new System.Drawing.Point(11, 734);
            labelDebugMsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            labelDebugMsg.Name = "labelDebugMsg";
            labelDebugMsg.Size = new System.Drawing.Size(535, 31);
            labelDebugMsg.TabIndex = 37;
            labelDebugMsg.Text = "label1";
            // 
            // buttonSetDefault
            // 
            buttonSetDefault.Location = new System.Drawing.Point(376, 31);
            buttonSetDefault.Margin = new System.Windows.Forms.Padding(2);
            buttonSetDefault.Name = "buttonSetDefault";
            buttonSetDefault.Size = new System.Drawing.Size(81, 22);
            buttonSetDefault.TabIndex = 38;
            buttonSetDefault.Text = "Set Default";
            buttonSetDefault.UseVisualStyleBackColor = true;
            buttonSetDefault.Click += buttonSetDefault_Click;
            // 
            // labelImgInfo
            // 
            labelImgInfo.Font = new System.Drawing.Font("맑은 고딕", 8F);
            labelImgInfo.Location = new System.Drawing.Point(45, 9);
            labelImgInfo.Name = "labelImgInfo";
            labelImgInfo.Size = new System.Drawing.Size(116, 18);
            labelImgInfo.TabIndex = 39;
            labelImgInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureSample
            // 
            pictureSample.Location = new System.Drawing.Point(16, 6);
            pictureSample.Name = "pictureSample";
            pictureSample.Size = new System.Drawing.Size(24, 24);
            pictureSample.TabIndex = 23;
            pictureSample.TabStop = false;
            // 
            // labelImagePath
            // 
            labelImagePath.Location = new System.Drawing.Point(165, 7);
            labelImagePath.Name = "labelImagePath";
            labelImagePath.Size = new System.Drawing.Size(383, 23);
            labelImagePath.TabIndex = 40;
            labelImagePath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ImageCompressor
            // 
            AllowDrop = true;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(557, 761);
            Controls.Add(labelImagePath);
            Controls.Add(pictureSample);
            Controls.Add(labelImgInfo);
            Controls.Add(buttonSetDefault);
            Controls.Add(labelDebugMsg);
            Controls.Add(buttonAddImages);
            Controls.Add(buttonDeleteImages);
            Controls.Add(buttonOptionOpenClose);
            Controls.Add(listViewImages);
            Controls.Add(buttonConvert);
            Controls.Add(groupImageOption);
            Controls.Add(buttonExText);
            Controls.Add(labelProgress);
            Controls.Add(progbarConv);
            Controls.Add(buttonCheckUpdate);
            Controls.Add(groupMessageOption);
            Controls.Add(groupPathOption);
            Controls.Add(buttonProgramInfo);
            Controls.Add(textboxConvMessage);
            MaximizeBox = false;
            Name = "ImageCompressor";
            Text = "ImageCompressor 0.3.0 (update 261231, by devpolar)";
            Load += ImageConvert_Load;
            DragDrop += ImageConvert_DragDrop;
            DragEnter += ImageConvert_DragEnter;
            ((System.ComponentModel.ISupportInitialize)numscrollQuality).EndInit();
            groupRotateFlip.ResumeLayout(false);
            groupRotateFlip.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupPathOption.ResumeLayout(false);
            groupPathOption.PerformLayout();
            groupMessageOption.ResumeLayout(false);
            groupMessageOption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollImageW).EndInit();
            groupRatioSize.ResumeLayout(false);
            groupRatioSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioH).EndInit();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioW).EndInit();
            ((System.ComponentModel.ISupportInitialize)numscrollImageH).EndInit();
            groupStretchOption.ResumeLayout(false);
            groupStretchOption.PerformLayout();
            groupImageOption.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureSample).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonConvert;
        private System.Windows.Forms.ComboBox comboImageFormat;
        private System.Windows.Forms.Label labelFormat;
        private System.Windows.Forms.NumericUpDown numscrollQuality;
        private System.Windows.Forms.Label labelQuality;
        private System.Windows.Forms.GroupBox groupRotateFlip;
        private System.Windows.Forms.TextBox textboxConvMessage;
        private System.Windows.Forms.Button buttonClearMessage;
        private System.Windows.Forms.Button buttonProgramInfo;
        private System.Windows.Forms.Button buttonSetPath;
        private System.Windows.Forms.TextBox textboxPath;
        private System.Windows.Forms.CheckBox checkboxOutputFolder;
        private System.Windows.Forms.GroupBox groupPathOption;
        private System.Windows.Forms.Label labelSaveMode;
        private System.Windows.Forms.Button buttonSaveMode;
        private System.Windows.Forms.RadioButton radioMsgshow;
        private System.Windows.Forms.RadioButton radioMsgerror;
        private System.Windows.Forms.RadioButton radioMsgnone;
        private System.Windows.Forms.GroupBox groupMessageOption;
        private System.Windows.Forms.NumericUpDown numscrollImageW;
        private System.Windows.Forms.GroupBox groupRatioSize;
        private System.Windows.Forms.NumericUpDown numscrollImageH;
        private System.Windows.Forms.NumericUpDown numscrollRatioW;
        private System.Windows.Forms.RadioButton radioRatio;
        private System.Windows.Forms.RadioButton radioSize;
        private System.Windows.Forms.CheckBox checkboxDeleteOrg;
		private System.Windows.Forms.Label labelRotation;
		private System.Windows.Forms.ComboBox comboRotation;
		private System.Windows.Forms.ComboBox comboFlip;
		private System.Windows.Forms.Label labelFlip;
		private System.Windows.Forms.TextBox textboxSuffix;
		private System.Windows.Forms.TextBox textboxOutputFolder;
		private System.Windows.Forms.CheckBox checkboxSuffix;
        private System.Windows.Forms.CheckBox checkboxOverwrite;
        private System.Windows.Forms.NumericUpDown numscrollRatioH;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboStretch;
        private System.Windows.Forms.Label labelStretch;
        private System.Windows.Forms.GroupBox groupStretchOption;
        private System.Windows.Forms.Button buttonBg;
        private System.Windows.Forms.Label labelBGColor;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label labelPercentW;
        private System.Windows.Forms.Button buttonCheckUpdate;
        private System.Windows.Forms.ProgressBar progbarConv;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Button buttonCopyMsg;
        private System.Windows.Forms.Button buttonSaveMsg;
        private System.Windows.Forms.Button buttonExText;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonOptionSwitch;
        private System.Windows.Forms.Label labelPercentH;
        private System.Windows.Forms.GroupBox groupImageOption;
        private System.Windows.Forms.ListView listViewImages;
        private System.Windows.Forms.ColumnHeader columnPath;
        private System.Windows.Forms.ColumnHeader columnImageInfo;
        private System.Windows.Forms.ColumnHeader columnConvOption;
        private System.Windows.Forms.ColumnHeader columnPathOption;
        private System.Windows.Forms.Button buttonOptionOpenClose;
        private System.Windows.Forms.Button buttonDeleteImages;
        private System.Windows.Forms.Button buttonAddImages;
        private System.Windows.Forms.ColumnHeader columnRes;
        private System.Windows.Forms.Label labelDebugMsg;
        private System.Windows.Forms.Button buttonSetDefault;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.Label labelImgInfo;
        private System.Windows.Forms.PictureBox pictureSample;
        private System.Windows.Forms.Label labelImagePath;
    }
}

