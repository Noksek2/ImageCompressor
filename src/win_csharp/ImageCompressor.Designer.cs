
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
            comboBox1 = new System.Windows.Forms.ComboBox();
            labelFormat = new System.Windows.Forms.Label();
            numericScroll = new System.Windows.Forms.NumericUpDown();
            labelQuality = new System.Windows.Forms.Label();
            groupBoxImageOption = new System.Windows.Forms.GroupBox();
            comboRotation = new System.Windows.Forms.ComboBox();
            comboFlip = new System.Windows.Forms.ComboBox();
            labelFlip = new System.Windows.Forms.Label();
            labelRotation = new System.Windows.Forms.Label();
            textBoxConvMessage = new System.Windows.Forms.TextBox();
            buttonClearMessage = new System.Windows.Forms.Button();
            buttonProgramInfo = new System.Windows.Forms.Button();
            buttonSetPath = new System.Windows.Forms.Button();
            textBoxPath = new System.Windows.Forms.TextBox();
            checkboxOutputFolder = new System.Windows.Forms.CheckBox();
            groupBoxPathOption = new System.Windows.Forms.GroupBox();
            checkBoxOverwrite = new System.Windows.Forms.CheckBox();
            checkboxSuffix = new System.Windows.Forms.CheckBox();
            textBox_outputfolder = new System.Windows.Forms.TextBox();
            textBox_suffix = new System.Windows.Forms.TextBox();
            checkBoxDelorg = new System.Windows.Forms.CheckBox();
            labelSaveMode = new System.Windows.Forms.Label();
            buttonSaveMode = new System.Windows.Forms.Button();
            radioMsgshow = new System.Windows.Forms.RadioButton();
            radioMsgerror = new System.Windows.Forms.RadioButton();
            radioMsgnone = new System.Windows.Forms.RadioButton();
            groupBoxMessageOption = new System.Windows.Forms.GroupBox();
            buttonSaveMsg = new System.Windows.Forms.Button();
            buttonCopyMsg = new System.Windows.Forms.Button();
            numericWidth = new System.Windows.Forms.NumericUpDown();
            groupBoxImageSize = new System.Windows.Forms.GroupBox();
            label12 = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            numericRatioH = new System.Windows.Forms.NumericUpDown();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            numericRatioW = new System.Windows.Forms.NumericUpDown();
            radioRatio = new System.Windows.Forms.RadioButton();
            radioSize = new System.Windows.Forms.RadioButton();
            label5 = new System.Windows.Forms.Label();
            numericHeight = new System.Windows.Forms.NumericUpDown();
            label4 = new System.Windows.Forms.Label();
            comboStretch = new System.Windows.Forms.ComboBox();
            labelStretch = new System.Windows.Forms.Label();
            groupBoxStretchOption = new System.Windows.Forms.GroupBox();
            buttonBg = new System.Windows.Forms.Button();
            labelBGColor = new System.Windows.Forms.Label();
            colorDialog1 = new System.Windows.Forms.ColorDialog();
            buttonCheckUpdate = new System.Windows.Forms.Button();
            progressBarConv = new System.Windows.Forms.ProgressBar();
            labelProgress = new System.Windows.Forms.Label();
            buttonExText = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numericScroll).BeginInit();
            groupBoxImageOption.SuspendLayout();
            groupBoxPathOption.SuspendLayout();
            groupBoxMessageOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericWidth).BeginInit();
            groupBoxImageSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericRatioH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRatioW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericHeight).BeginInit();
            groupBoxStretchOption.SuspendLayout();
            SuspendLayout();
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new System.Drawing.Point(16, 457);
            buttonConvert.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new System.Drawing.Size(762, 52);
            buttonConvert.TabIndex = 0;
            buttonConvert.Text = "Open && Convert";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "to PNG", "to JPG", "to BMP", "to WebP" });
            comboBox1.Location = new System.Drawing.Point(86, 33);
            comboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(171, 33);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelFormat
            // 
            labelFormat.AutoSize = true;
            labelFormat.Location = new System.Drawing.Point(11, 38);
            labelFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelFormat.Name = "labelFormat";
            labelFormat.Size = new System.Drawing.Size(69, 25);
            labelFormat.TabIndex = 3;
            labelFormat.Text = "Format";
            // 
            // numericScroll
            // 
            numericScroll.Location = new System.Drawing.Point(341, 33);
            numericScroll.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numericScroll.Maximum = new decimal(new int[] { 98, 0, 0, 0 });
            numericScroll.Minimum = new decimal(new int[] { 55, 0, 0, 0 });
            numericScroll.Name = "numericScroll";
            numericScroll.Size = new System.Drawing.Size(87, 31);
            numericScroll.TabIndex = 5;
            numericScroll.Value = new decimal(new int[] { 85, 0, 0, 0 });
            numericScroll.ValueChanged += numericScroll_ValueChanged;
            // 
            // labelQuality
            // 
            labelQuality.AutoSize = true;
            labelQuality.Location = new System.Drawing.Point(267, 38);
            labelQuality.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelQuality.Name = "labelQuality";
            labelQuality.Size = new System.Drawing.Size(68, 25);
            labelQuality.TabIndex = 6;
            labelQuality.Text = "Quality";
            // 
            // groupBoxImageOption
            // 
            groupBoxImageOption.Controls.Add(comboRotation);
            groupBoxImageOption.Controls.Add(comboFlip);
            groupBoxImageOption.Controls.Add(labelFlip);
            groupBoxImageOption.Controls.Add(labelRotation);
            groupBoxImageOption.Controls.Add(labelQuality);
            groupBoxImageOption.Controls.Add(labelFormat);
            groupBoxImageOption.Controls.Add(comboBox1);
            groupBoxImageOption.Controls.Add(numericScroll);
            groupBoxImageOption.Location = new System.Drawing.Point(16, 20);
            groupBoxImageOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxImageOption.Name = "groupBoxImageOption";
            groupBoxImageOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxImageOption.Size = new System.Drawing.Size(454, 132);
            groupBoxImageOption.TabIndex = 8;
            groupBoxImageOption.TabStop = false;
            groupBoxImageOption.Text = "Image Option";
            // 
            // comboRotation
            // 
            comboRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboRotation.FormattingEnabled = true;
            comboRotation.Items.AddRange(new object[] { "0 deg", "90 deg", "180 deg ", "270(-90) deg" });
            comboRotation.Location = new System.Drawing.Point(86, 80);
            comboRotation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboRotation.Name = "comboRotation";
            comboRotation.Size = new System.Drawing.Size(171, 33);
            comboRotation.TabIndex = 23;
            comboRotation.SelectedIndexChanged += comboRotation_SelectedIndexChanged;
            // 
            // comboFlip
            // 
            comboFlip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboFlip.FormattingEnabled = true;
            comboFlip.Items.AddRange(new object[] { "none", "X flip", "Y flip" });
            comboFlip.Location = new System.Drawing.Point(323, 80);
            comboFlip.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboFlip.Name = "comboFlip";
            comboFlip.Size = new System.Drawing.Size(105, 33);
            comboFlip.TabIndex = 24;
            // 
            // labelFlip
            // 
            labelFlip.AutoSize = true;
            labelFlip.Location = new System.Drawing.Point(277, 85);
            labelFlip.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelFlip.Name = "labelFlip";
            labelFlip.Size = new System.Drawing.Size(40, 25);
            labelFlip.TabIndex = 25;
            labelFlip.Text = "Flip";
            // 
            // labelRotation
            // 
            labelRotation.AutoSize = true;
            labelRotation.Location = new System.Drawing.Point(7, 85);
            labelRotation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelRotation.Name = "labelRotation";
            labelRotation.Size = new System.Drawing.Size(80, 25);
            labelRotation.TabIndex = 24;
            labelRotation.Text = "Rotation";
            // 
            // textBoxConvMessage
            // 
            textBoxConvMessage.AcceptsReturn = true;
            textBoxConvMessage.Location = new System.Drawing.Point(11, 614);
            textBoxConvMessage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxConvMessage.Multiline = true;
            textBoxConvMessage.Name = "textBoxConvMessage";
            textBoxConvMessage.ReadOnly = true;
            textBoxConvMessage.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            textBoxConvMessage.Size = new System.Drawing.Size(765, 182);
            textBoxConvMessage.TabIndex = 9;
            // 
            // buttonClearMessage
            // 
            buttonClearMessage.BackColor = System.Drawing.SystemColors.Control;
            buttonClearMessage.Location = new System.Drawing.Point(654, 39);
            buttonClearMessage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonClearMessage.Name = "buttonClearMessage";
            buttonClearMessage.Size = new System.Drawing.Size(100, 36);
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
            buttonProgramInfo.Location = new System.Drawing.Point(11, 840);
            buttonProgramInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonProgramInfo.Name = "buttonProgramInfo";
            buttonProgramInfo.Size = new System.Drawing.Size(145, 36);
            buttonProgramInfo.TabIndex = 11;
            buttonProgramInfo.Text = "Program Info";
            buttonProgramInfo.UseVisualStyleBackColor = false;
            buttonProgramInfo.Click += button3_Click;
            // 
            // buttonSetPath
            // 
            buttonSetPath.Location = new System.Drawing.Point(638, 35);
            buttonSetPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonSetPath.Name = "buttonSetPath";
            buttonSetPath.Size = new System.Drawing.Size(108, 38);
            buttonSetPath.TabIndex = 12;
            buttonSetPath.Text = "Set path";
            buttonSetPath.UseVisualStyleBackColor = true;
            buttonSetPath.Click += button4_Click;
            // 
            // textBoxPath
            // 
            textBoxPath.Location = new System.Drawing.Point(226, 39);
            textBoxPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxPath.Name = "textBoxPath";
            textBoxPath.ReadOnly = true;
            textBoxPath.Size = new System.Drawing.Size(404, 31);
            textBoxPath.TabIndex = 14;
            // 
            // checkboxOutputFolder
            // 
            checkboxOutputFolder.AutoSize = true;
            checkboxOutputFolder.Location = new System.Drawing.Point(15, 87);
            checkboxOutputFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkboxOutputFolder.Name = "checkboxOutputFolder";
            checkboxOutputFolder.Size = new System.Drawing.Size(149, 29);
            checkboxOutputFolder.TabIndex = 7;
            checkboxOutputFolder.Text = "Output folder";
            checkboxOutputFolder.UseVisualStyleBackColor = true;
            checkboxOutputFolder.CheckedChanged += checkBoxFolder_CheckedChanged;
            // 
            // groupBoxPathOption
            // 
            groupBoxPathOption.Controls.Add(checkBoxOverwrite);
            groupBoxPathOption.Controls.Add(checkboxSuffix);
            groupBoxPathOption.Controls.Add(textBox_outputfolder);
            groupBoxPathOption.Controls.Add(textBox_suffix);
            groupBoxPathOption.Controls.Add(checkBoxDelorg);
            groupBoxPathOption.Controls.Add(labelSaveMode);
            groupBoxPathOption.Controls.Add(buttonSaveMode);
            groupBoxPathOption.Controls.Add(textBoxPath);
            groupBoxPathOption.Controls.Add(checkboxOutputFolder);
            groupBoxPathOption.Controls.Add(buttonSetPath);
            groupBoxPathOption.Location = new System.Drawing.Point(16, 275);
            groupBoxPathOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxPathOption.Name = "groupBoxPathOption";
            groupBoxPathOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxPathOption.Size = new System.Drawing.Size(761, 167);
            groupBoxPathOption.TabIndex = 15;
            groupBoxPathOption.TabStop = false;
            groupBoxPathOption.Text = "Path option";
            // 
            // checkBoxOverwrite
            // 
            checkBoxOverwrite.BackColor = System.Drawing.Color.Transparent;
            checkBoxOverwrite.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkBoxOverwrite.ForeColor = System.Drawing.Color.DarkRed;
            checkBoxOverwrite.Location = new System.Drawing.Point(536, 87);
            checkBoxOverwrite.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxOverwrite.Name = "checkBoxOverwrite";
            checkBoxOverwrite.Size = new System.Drawing.Size(208, 29);
            checkBoxOverwrite.TabIndex = 22;
            checkBoxOverwrite.Text = "Allow file overwriting";
            checkBoxOverwrite.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkBoxOverwrite.UseVisualStyleBackColor = false;
            checkBoxOverwrite.CheckedChanged += checkBoxOverwrite_CheckedChanged;
            // 
            // checkboxSuffix
            // 
            checkboxSuffix.AutoSize = true;
            checkboxSuffix.Location = new System.Drawing.Point(15, 124);
            checkboxSuffix.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            checkboxSuffix.Name = "checkboxSuffix";
            checkboxSuffix.Size = new System.Drawing.Size(203, 29);
            checkboxSuffix.TabIndex = 21;
            checkboxSuffix.Text = "Suffix of output files";
            checkboxSuffix.UseVisualStyleBackColor = true;
            checkboxSuffix.CheckedChanged += checkBox_suffix_CheckedChanged;
            // 
            // textBox_outputfolder
            // 
            textBox_outputfolder.Location = new System.Drawing.Point(223, 85);
            textBox_outputfolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBox_outputfolder.MaxLength = 10;
            textBox_outputfolder.Name = "textBox_outputfolder";
            textBox_outputfolder.Size = new System.Drawing.Size(134, 31);
            textBox_outputfolder.TabIndex = 20;
            textBox_outputfolder.Text = "res";
            // 
            // textBox_suffix
            // 
            textBox_suffix.Enabled = false;
            textBox_suffix.Location = new System.Drawing.Point(223, 121);
            textBox_suffix.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBox_suffix.MaxLength = 10;
            textBox_suffix.Name = "textBox_suffix";
            textBox_suffix.Size = new System.Drawing.Size(134, 31);
            textBox_suffix.TabIndex = 18;
            textBox_suffix.Text = "(1)";
            textBox_suffix.TextChanged += textBox2_TextChanged;
            textBox_suffix.KeyPress += textBox2_KeyPress;
            // 
            // checkBoxDelorg
            // 
            checkBoxDelorg.BackColor = System.Drawing.Color.RosyBrown;
            checkBoxDelorg.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkBoxDelorg.ForeColor = System.Drawing.Color.DarkRed;
            checkBoxDelorg.Location = new System.Drawing.Point(536, 121);
            checkBoxDelorg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxDelorg.Name = "checkBoxDelorg";
            checkBoxDelorg.Size = new System.Drawing.Size(208, 29);
            checkBoxDelorg.TabIndex = 17;
            checkBoxDelorg.Text = "Delete origin files";
            checkBoxDelorg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkBoxDelorg.UseVisualStyleBackColor = false;
            checkBoxDelorg.CheckedChanged += checkBoxDelorg_CheckedChanged;
            // 
            // labelSaveMode
            // 
            labelSaveMode.AutoSize = true;
            labelSaveMode.Location = new System.Drawing.Point(13, 40);
            labelSaveMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelSaveMode.Name = "labelSaveMode";
            labelSaveMode.Size = new System.Drawing.Size(104, 25);
            labelSaveMode.TabIndex = 16;
            labelSaveMode.Text = "Save mode";
            // 
            // buttonSaveMode
            // 
            buttonSaveMode.Location = new System.Drawing.Point(125, 35);
            buttonSaveMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonSaveMode.Name = "buttonSaveMode";
            buttonSaveMode.Size = new System.Drawing.Size(93, 38);
            buttonSaveMode.TabIndex = 15;
            buttonSaveMode.Text = "Auto";
            buttonSaveMode.UseVisualStyleBackColor = true;
            buttonSaveMode.Click += buttonSaveMode_Click;
            // 
            // radioMsgshow
            // 
            radioMsgshow.AutoSize = true;
            radioMsgshow.Checked = true;
            radioMsgshow.Location = new System.Drawing.Point(9, 36);
            radioMsgshow.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            radioMsgshow.Name = "radioMsgshow";
            radioMsgshow.Size = new System.Drawing.Size(104, 29);
            radioMsgshow.TabIndex = 17;
            radioMsgshow.TabStop = true;
            radioMsgshow.Text = "Show all";
            radioMsgshow.UseVisualStyleBackColor = true;
            // 
            // radioMsgerror
            // 
            radioMsgerror.AutoSize = true;
            radioMsgerror.Location = new System.Drawing.Point(114, 36);
            radioMsgerror.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            radioMsgerror.Name = "radioMsgerror";
            radioMsgerror.Size = new System.Drawing.Size(119, 29);
            radioMsgerror.TabIndex = 19;
            radioMsgerror.Text = "Only error";
            radioMsgerror.UseVisualStyleBackColor = true;
            // 
            // radioMsgnone
            // 
            radioMsgnone.AutoSize = true;
            radioMsgnone.Location = new System.Drawing.Point(236, 36);
            radioMsgnone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            radioMsgnone.Name = "radioMsgnone";
            radioMsgnone.Size = new System.Drawing.Size(82, 29);
            radioMsgnone.TabIndex = 20;
            radioMsgnone.Text = "None";
            radioMsgnone.UseVisualStyleBackColor = true;
            // 
            // groupBoxMessageOption
            // 
            groupBoxMessageOption.Controls.Add(buttonSaveMsg);
            groupBoxMessageOption.Controls.Add(buttonCopyMsg);
            groupBoxMessageOption.Controls.Add(radioMsgshow);
            groupBoxMessageOption.Controls.Add(radioMsgnone);
            groupBoxMessageOption.Controls.Add(radioMsgerror);
            groupBoxMessageOption.Controls.Add(buttonClearMessage);
            groupBoxMessageOption.Location = new System.Drawing.Point(16, 519);
            groupBoxMessageOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxMessageOption.Name = "groupBoxMessageOption";
            groupBoxMessageOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxMessageOption.Size = new System.Drawing.Size(762, 85);
            groupBoxMessageOption.TabIndex = 21;
            groupBoxMessageOption.TabStop = false;
            groupBoxMessageOption.Text = "Message option";
            // 
            // buttonSaveMsg
            // 
            buttonSaveMsg.BackColor = System.Drawing.SystemColors.Control;
            buttonSaveMsg.Location = new System.Drawing.Point(433, 39);
            buttonSaveMsg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonSaveMsg.Name = "buttonSaveMsg";
            buttonSaveMsg.Size = new System.Drawing.Size(107, 36);
            buttonSaveMsg.TabIndex = 32;
            buttonSaveMsg.Text = "Save log";
            buttonSaveMsg.UseVisualStyleBackColor = false;
            buttonSaveMsg.Click += buttonSaveMsg_Click;
            // 
            // buttonCopyMsg
            // 
            buttonCopyMsg.BackColor = System.Drawing.SystemColors.Control;
            buttonCopyMsg.Location = new System.Drawing.Point(548, 39);
            buttonCopyMsg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonCopyMsg.Name = "buttonCopyMsg";
            buttonCopyMsg.Size = new System.Drawing.Size(98, 36);
            buttonCopyMsg.TabIndex = 31;
            buttonCopyMsg.Text = "Copy";
            buttonCopyMsg.UseVisualStyleBackColor = false;
            buttonCopyMsg.Click += buttonCopyMsg_Click;
            // 
            // numericWidth
            // 
            numericWidth.Location = new System.Drawing.Point(181, 138);
            numericWidth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numericWidth.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericWidth.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericWidth.Name = "numericWidth";
            numericWidth.Size = new System.Drawing.Size(87, 31);
            numericWidth.TabIndex = 22;
            numericWidth.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // groupBoxImageSize
            // 
            groupBoxImageSize.Controls.Add(label12);
            groupBoxImageSize.Controls.Add(label13);
            groupBoxImageSize.Controls.Add(numericRatioH);
            groupBoxImageSize.Controls.Add(label8);
            groupBoxImageSize.Controls.Add(label9);
            groupBoxImageSize.Controls.Add(numericRatioW);
            groupBoxImageSize.Controls.Add(radioRatio);
            groupBoxImageSize.Controls.Add(radioSize);
            groupBoxImageSize.Controls.Add(label5);
            groupBoxImageSize.Controls.Add(numericHeight);
            groupBoxImageSize.Controls.Add(label4);
            groupBoxImageSize.Controls.Add(numericWidth);
            groupBoxImageSize.Location = new System.Drawing.Point(479, 20);
            groupBoxImageSize.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxImageSize.Name = "groupBoxImageSize";
            groupBoxImageSize.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxImageSize.Size = new System.Drawing.Size(299, 242);
            groupBoxImageSize.TabIndex = 22;
            groupBoxImageSize.TabStop = false;
            groupBoxImageSize.Text = "Ratio && Size Option";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new System.Drawing.Point(256, 83);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(27, 25);
            label12.TabIndex = 33;
            label12.Text = "%";
            label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new System.Drawing.Point(254, 42);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(27, 25);
            label13.TabIndex = 32;
            label13.Text = "%";
            label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numericRatioH
            // 
            numericRatioH.Location = new System.Drawing.Point(181, 78);
            numericRatioH.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numericRatioH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericRatioH.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRatioH.Name = "numericRatioH";
            numericRatioH.Size = new System.Drawing.Size(69, 31);
            numericRatioH.TabIndex = 31;
            numericRatioH.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(153, 82);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(25, 25);
            label8.TabIndex = 30;
            label8.Text = "H";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(151, 37);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(29, 25);
            label9.TabIndex = 29;
            label9.Text = "W";
            // 
            // numericRatioW
            // 
            numericRatioW.Location = new System.Drawing.Point(181, 33);
            numericRatioW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numericRatioW.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericRatioW.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRatioW.Name = "numericRatioW";
            numericRatioW.Size = new System.Drawing.Size(69, 31);
            numericRatioW.TabIndex = 28;
            numericRatioW.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // radioRatio
            // 
            radioRatio.AutoSize = true;
            radioRatio.Checked = true;
            radioRatio.Location = new System.Drawing.Point(13, 58);
            radioRatio.Name = "radioRatio";
            radioRatio.Size = new System.Drawing.Size(139, 29);
            radioRatio.TabIndex = 27;
            radioRatio.TabStop = true;
            radioRatio.Text = "Ratio (100%)";
            radioRatio.UseVisualStyleBackColor = true;
            radioRatio.CheckedChanged += radioRatio_CheckedChanged;
            // 
            // radioSize
            // 
            radioSize.AutoSize = true;
            radioSize.Location = new System.Drawing.Point(13, 163);
            radioSize.Name = "radioSize";
            radioSize.Size = new System.Drawing.Size(135, 29);
            radioSize.TabIndex = 23;
            radioSize.Text = "Custom size";
            radioSize.UseVisualStyleBackColor = true;
            radioSize.CheckedChanged += radioSize_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(154, 187);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(25, 25);
            label5.TabIndex = 26;
            label5.Text = "H";
            label5.Click += label5_Click;
            // 
            // numericHeight
            // 
            numericHeight.Location = new System.Drawing.Point(181, 183);
            numericHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numericHeight.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericHeight.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericHeight.Name = "numericHeight";
            numericHeight.Size = new System.Drawing.Size(87, 31);
            numericHeight.TabIndex = 25;
            numericHeight.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(151, 142);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(29, 25);
            label4.TabIndex = 24;
            label4.Text = "W";
            // 
            // comboStretch
            // 
            comboStretch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboStretch.FormattingEnabled = true;
            comboStretch.Items.AddRange(new object[] { "None", "StretchToFit" });
            comboStretch.Location = new System.Drawing.Point(86, 39);
            comboStretch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboStretch.Name = "comboStretch";
            comboStretch.Size = new System.Drawing.Size(171, 33);
            comboStretch.TabIndex = 26;
            comboStretch.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // labelStretch
            // 
            labelStretch.AutoSize = true;
            labelStretch.Location = new System.Drawing.Point(13, 42);
            labelStretch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelStretch.Name = "labelStretch";
            labelStretch.Size = new System.Drawing.Size(69, 25);
            labelStretch.TabIndex = 27;
            labelStretch.Text = "Stretch";
            // 
            // groupBoxStretchOption
            // 
            groupBoxStretchOption.Controls.Add(buttonBg);
            groupBoxStretchOption.Controls.Add(labelBGColor);
            groupBoxStretchOption.Controls.Add(comboStretch);
            groupBoxStretchOption.Controls.Add(labelStretch);
            groupBoxStretchOption.Location = new System.Drawing.Point(16, 165);
            groupBoxStretchOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxStretchOption.Name = "groupBoxStretchOption";
            groupBoxStretchOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupBoxStretchOption.Size = new System.Drawing.Size(454, 97);
            groupBoxStretchOption.TabIndex = 28;
            groupBoxStretchOption.TabStop = false;
            groupBoxStretchOption.Text = "Stretch Option";
            // 
            // buttonBg
            // 
            buttonBg.Location = new System.Drawing.Point(359, 35);
            buttonBg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonBg.Name = "buttonBg";
            buttonBg.Size = new System.Drawing.Size(70, 40);
            buttonBg.TabIndex = 29;
            buttonBg.UseVisualStyleBackColor = true;
            buttonBg.Click += button4_Click_1;
            // 
            // labelBGColor
            // 
            labelBGColor.AutoSize = true;
            labelBGColor.Location = new System.Drawing.Point(277, 42);
            labelBGColor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelBGColor.Name = "labelBGColor";
            labelBGColor.Size = new System.Drawing.Size(79, 25);
            labelBGColor.TabIndex = 28;
            labelBGColor.Text = "BGColor";
            // 
            // buttonCheckUpdate
            // 
            buttonCheckUpdate.BackColor = System.Drawing.Color.DarkSeaGreen;
            buttonCheckUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            buttonCheckUpdate.ForeColor = System.Drawing.SystemColors.ControlText;
            buttonCheckUpdate.Location = new System.Drawing.Point(166, 840);
            buttonCheckUpdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonCheckUpdate.Name = "buttonCheckUpdate";
            buttonCheckUpdate.Size = new System.Drawing.Size(150, 36);
            buttonCheckUpdate.TabIndex = 29;
            buttonCheckUpdate.Text = "Check Update";
            buttonCheckUpdate.UseVisualStyleBackColor = false;
            buttonCheckUpdate.Click += buttonCheckUpdate_Click;
            // 
            // progressBarConv
            // 
            progressBarConv.Location = new System.Drawing.Point(323, 843);
            progressBarConv.Name = "progressBarConv";
            progressBarConv.Size = new System.Drawing.Size(455, 32);
            progressBarConv.TabIndex = 30;
            // 
            // labelProgress
            // 
            labelProgress.Location = new System.Drawing.Point(13, 801);
            labelProgress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelProgress.Name = "labelProgress";
            labelProgress.Size = new System.Drawing.Size(763, 34);
            labelProgress.TabIndex = 23;
            labelProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonExText
            // 
            buttonExText.Enabled = false;
            buttonExText.Location = new System.Drawing.Point(803, 811);
            buttonExText.Name = "buttonExText";
            buttonExText.Size = new System.Drawing.Size(145, 34);
            buttonExText.TabIndex = 31;
            buttonExText.Text = "exceptiontest";
            buttonExText.UseVisualStyleBackColor = true;
            buttonExText.Click += buttonExText_Click;
            // 
            // ImageCompressor
            // 
            AllowDrop = true;
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(791, 887);
            Controls.Add(buttonExText);
            Controls.Add(labelProgress);
            Controls.Add(progressBarConv);
            Controls.Add(buttonCheckUpdate);
            Controls.Add(groupBoxStretchOption);
            Controls.Add(groupBoxImageSize);
            Controls.Add(groupBoxMessageOption);
            Controls.Add(groupBoxPathOption);
            Controls.Add(buttonProgramInfo);
            Controls.Add(textBoxConvMessage);
            Controls.Add(buttonConvert);
            Controls.Add(groupBoxImageOption);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "ImageCompressor";
            Text = "ImageCompressor 0.2.4 (update 261219, by devpolar)";
            Load += ImageConvert_Load;
            DragDrop += ImageConvert_DragDrop;
            DragEnter += ImageConvert_DragEnter;
            ((System.ComponentModel.ISupportInitialize)numericScroll).EndInit();
            groupBoxImageOption.ResumeLayout(false);
            groupBoxImageOption.PerformLayout();
            groupBoxPathOption.ResumeLayout(false);
            groupBoxPathOption.PerformLayout();
            groupBoxMessageOption.ResumeLayout(false);
            groupBoxMessageOption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericWidth).EndInit();
            groupBoxImageSize.ResumeLayout(false);
            groupBoxImageSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericRatioH).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRatioW).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericHeight).EndInit();
            groupBoxStretchOption.ResumeLayout(false);
            groupBoxStretchOption.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonConvert;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label labelFormat;
        private System.Windows.Forms.NumericUpDown numericScroll;
        private System.Windows.Forms.Label labelQuality;
        private System.Windows.Forms.GroupBox groupBoxImageOption;
        private System.Windows.Forms.TextBox textBoxConvMessage;
        private System.Windows.Forms.Button buttonClearMessage;
        private System.Windows.Forms.Button buttonProgramInfo;
        private System.Windows.Forms.Button buttonSetPath;
        private System.Windows.Forms.TextBox textBoxPath;
        private System.Windows.Forms.CheckBox checkboxOutputFolder;
        private System.Windows.Forms.GroupBox groupBoxPathOption;
        private System.Windows.Forms.Label labelSaveMode;
        private System.Windows.Forms.Button buttonSaveMode;
        private System.Windows.Forms.RadioButton radioMsgshow;
        private System.Windows.Forms.RadioButton radioMsgerror;
        private System.Windows.Forms.RadioButton radioMsgnone;
        private System.Windows.Forms.GroupBox groupBoxMessageOption;
        private System.Windows.Forms.NumericUpDown numericWidth;
        private System.Windows.Forms.GroupBox groupBoxImageSize;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericHeight;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericRatioW;
        private System.Windows.Forms.RadioButton radioRatio;
        private System.Windows.Forms.RadioButton radioSize;
        private System.Windows.Forms.CheckBox checkBoxDelorg;
		private System.Windows.Forms.Label labelRotation;
		private System.Windows.Forms.ComboBox comboRotation;
		private System.Windows.Forms.ComboBox comboFlip;
		private System.Windows.Forms.Label labelFlip;
		private System.Windows.Forms.TextBox textBox_suffix;
		private System.Windows.Forms.TextBox textBox_outputfolder;
		private System.Windows.Forms.CheckBox checkboxSuffix;
        private System.Windows.Forms.CheckBox checkBoxOverwrite;
        private System.Windows.Forms.NumericUpDown numericRatioH;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboStretch;
        private System.Windows.Forms.Label labelStretch;
        private System.Windows.Forms.GroupBox groupBoxStretchOption;
        private System.Windows.Forms.Button buttonBg;
        private System.Windows.Forms.Label labelBGColor;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button buttonCheckUpdate;
        private System.Windows.Forms.ProgressBar progressBarConv;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Button buttonCopyMsg;
        private System.Windows.Forms.Button buttonSaveMsg;
        private System.Windows.Forms.Button buttonExText;
    }
}

