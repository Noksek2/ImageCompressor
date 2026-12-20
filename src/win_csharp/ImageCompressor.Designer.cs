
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
            textBoxOutputFolder = new System.Windows.Forms.TextBox();
            textBoxSuffix = new System.Windows.Forms.TextBox();
            checkboxDelorg = new System.Windows.Forms.CheckBox();
            labelSaveMode = new System.Windows.Forms.Label();
            buttonSaveMode = new System.Windows.Forms.Button();
            radioMsgshow = new System.Windows.Forms.RadioButton();
            radioMsgerror = new System.Windows.Forms.RadioButton();
            radioMsgnone = new System.Windows.Forms.RadioButton();
            groupMessageOption = new System.Windows.Forms.GroupBox();
            buttonSaveMsg = new System.Windows.Forms.Button();
            buttonCopyMsg = new System.Windows.Forms.Button();
            numscrollWidth = new System.Windows.Forms.NumericUpDown();
            groupRatioSize = new System.Windows.Forms.GroupBox();
            labelPercentH = new System.Windows.Forms.Label();
            labelPercentW = new System.Windows.Forms.Label();
            numscrollRatioH = new System.Windows.Forms.NumericUpDown();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            numscrollRatioW = new System.Windows.Forms.NumericUpDown();
            radioRatio = new System.Windows.Forms.RadioButton();
            radioSize = new System.Windows.Forms.RadioButton();
            numscrollHeight = new System.Windows.Forms.NumericUpDown();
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
            columnRes = new System.Windows.Forms.ColumnHeader();
            columnPath = new System.Windows.Forms.ColumnHeader();
            columnImageInfo = new System.Windows.Forms.ColumnHeader();
            columnConvOption = new System.Windows.Forms.ColumnHeader();
            columnPathOption = new System.Windows.Forms.ColumnHeader();
            buttonOptionOpenClose = new System.Windows.Forms.Button();
            buttonDeleteImages = new System.Windows.Forms.Button();
            buttonAddImages = new System.Windows.Forms.Button();
            labelDebugMsg = new System.Windows.Forms.Label();
            buttonSetDefault = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numscrollQuality).BeginInit();
            groupRotateFlip.SuspendLayout();
            groupBox1.SuspendLayout();
            groupPathOption.SuspendLayout();
            groupMessageOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollWidth).BeginInit();
            groupRatioSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numscrollHeight).BeginInit();
            groupStretchOption.SuspendLayout();
            groupImageOption.SuspendLayout();
            SuspendLayout();
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new System.Drawing.Point(17, 616);
            buttonConvert.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new System.Drawing.Size(761, 54);
            buttonConvert.TabIndex = 0;
            buttonConvert.Text = "Convert!";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += button1_Click;
            // 
            // comboImageFormat
            // 
            comboImageFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboImageFormat.FormattingEnabled = true;
            comboImageFormat.Items.AddRange(new object[] { "to PNG", "to JPG", "to BMP", "to WebP" });
            comboImageFormat.Location = new System.Drawing.Point(80, 35);
            comboImageFormat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboImageFormat.Name = "comboImageFormat";
            comboImageFormat.Size = new System.Drawing.Size(128, 33);
            comboImageFormat.TabIndex = 2;
            comboImageFormat.SelectedIndexChanged += comboImageFormat_SelectedIndexChanged;
            // 
            // labelFormat
            // 
            labelFormat.AutoSize = true;
            labelFormat.Location = new System.Drawing.Point(5, 40);
            labelFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelFormat.Name = "labelFormat";
            labelFormat.Size = new System.Drawing.Size(69, 25);
            labelFormat.TabIndex = 3;
            labelFormat.Text = "Format";
            // 
            // numscrollQuality
            // 
            numscrollQuality.Location = new System.Drawing.Point(302, 36);
            numscrollQuality.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numscrollQuality.Maximum = new decimal(new int[] { 98, 0, 0, 0 });
            numscrollQuality.Minimum = new decimal(new int[] { 55, 0, 0, 0 });
            numscrollQuality.Name = "numscrollQuality";
            numscrollQuality.Size = new System.Drawing.Size(67, 31);
            numscrollQuality.TabIndex = 5;
            numscrollQuality.Value = new decimal(new int[] { 85, 0, 0, 0 });
            numscrollQuality.ValueChanged += numericScroll_ValueChanged;
            // 
            // labelQuality
            // 
            labelQuality.AutoSize = true;
            labelQuality.Location = new System.Drawing.Point(226, 38);
            labelQuality.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelQuality.Name = "labelQuality";
            labelQuality.Size = new System.Drawing.Size(68, 25);
            labelQuality.TabIndex = 6;
            labelQuality.Text = "Quality";
            // 
            // groupRotateFlip
            // 
            groupRotateFlip.Controls.Add(comboRotation);
            groupRotateFlip.Controls.Add(comboFlip);
            groupRotateFlip.Controls.Add(labelFlip);
            groupRotateFlip.Controls.Add(labelRotation);
            groupRotateFlip.Location = new System.Drawing.Point(425, 28);
            groupRotateFlip.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupRotateFlip.Name = "groupRotateFlip";
            groupRotateFlip.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupRotateFlip.Size = new System.Drawing.Size(330, 115);
            groupRotateFlip.TabIndex = 8;
            groupRotateFlip.TabStop = false;
            groupRotateFlip.Text = "RotateFlip";
            // 
            // comboRotation
            // 
            comboRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboRotation.FormattingEnabled = true;
            comboRotation.Items.AddRange(new object[] { "0 deg", "90 deg", "180 deg ", "270(-90) deg" });
            comboRotation.Location = new System.Drawing.Point(100, 69);
            comboRotation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboRotation.Name = "comboRotation";
            comboRotation.Size = new System.Drawing.Size(123, 33);
            comboRotation.TabIndex = 23;
            comboRotation.SelectedIndexChanged += comboRotation_SelectedIndexChanged;
            // 
            // comboFlip
            // 
            comboFlip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboFlip.FormattingEnabled = true;
            comboFlip.Items.AddRange(new object[] { "none", "X flip", "Y flip" });
            comboFlip.Location = new System.Drawing.Point(100, 30);
            comboFlip.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboFlip.Name = "comboFlip";
            comboFlip.Size = new System.Drawing.Size(105, 33);
            comboFlip.TabIndex = 24;
            // 
            // labelFlip
            // 
            labelFlip.AutoSize = true;
            labelFlip.Location = new System.Drawing.Point(12, 35);
            labelFlip.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelFlip.Name = "labelFlip";
            labelFlip.Size = new System.Drawing.Size(40, 25);
            labelFlip.TabIndex = 25;
            labelFlip.Text = "Flip";
            // 
            // labelRotation
            // 
            labelRotation.AutoSize = true;
            labelRotation.Location = new System.Drawing.Point(12, 71);
            labelRotation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelRotation.Name = "labelRotation";
            labelRotation.Size = new System.Drawing.Size(80, 25);
            labelRotation.TabIndex = 24;
            labelRotation.Text = "Rotation";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelFormat);
            groupBox1.Controls.Add(numscrollQuality);
            groupBox1.Controls.Add(comboImageFormat);
            groupBox1.Controls.Add(labelQuality);
            groupBox1.Location = new System.Drawing.Point(373, 153);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(379, 88);
            groupBox1.TabIndex = 35;
            groupBox1.TabStop = false;
            groupBox1.Text = "Option4. FormatQuality";
            // 
            // textboxConvMessage
            // 
            textboxConvMessage.AcceptsReturn = true;
            textboxConvMessage.Location = new System.Drawing.Point(16, 775);
            textboxConvMessage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textboxConvMessage.Multiline = true;
            textboxConvMessage.Name = "textboxConvMessage";
            textboxConvMessage.ReadOnly = true;
            textboxConvMessage.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            textboxConvMessage.Size = new System.Drawing.Size(759, 143);
            textboxConvMessage.TabIndex = 9;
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
            buttonProgramInfo.Location = new System.Drawing.Point(10, 962);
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
            // textboxPath
            // 
            textboxPath.Location = new System.Drawing.Point(226, 39);
            textboxPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textboxPath.Name = "textboxPath";
            textboxPath.ReadOnly = true;
            textboxPath.Size = new System.Drawing.Size(404, 31);
            textboxPath.TabIndex = 14;
            // 
            // checkboxOutputFolder
            // 
            checkboxOutputFolder.AutoSize = true;
            checkboxOutputFolder.Location = new System.Drawing.Point(15, 89);
            checkboxOutputFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkboxOutputFolder.Name = "checkboxOutputFolder";
            checkboxOutputFolder.Size = new System.Drawing.Size(149, 29);
            checkboxOutputFolder.TabIndex = 7;
            checkboxOutputFolder.Text = "Output folder";
            checkboxOutputFolder.UseVisualStyleBackColor = true;
            checkboxOutputFolder.CheckedChanged += checkBoxFolder_CheckedChanged;
            // 
            // groupPathOption
            // 
            groupPathOption.Controls.Add(checkboxOverwrite);
            groupPathOption.Controls.Add(checkboxSuffix);
            groupPathOption.Controls.Add(textBoxOutputFolder);
            groupPathOption.Controls.Add(textBoxSuffix);
            groupPathOption.Controls.Add(checkboxDelorg);
            groupPathOption.Controls.Add(labelSaveMode);
            groupPathOption.Controls.Add(buttonSaveMode);
            groupPathOption.Controls.Add(textboxPath);
            groupPathOption.Controls.Add(checkboxOutputFolder);
            groupPathOption.Controls.Add(buttonSetPath);
            groupPathOption.Location = new System.Drawing.Point(17, 169);
            groupPathOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupPathOption.Name = "groupPathOption";
            groupPathOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupPathOption.Size = new System.Drawing.Size(761, 175);
            groupPathOption.TabIndex = 15;
            groupPathOption.TabStop = false;
            groupPathOption.Text = "Path Option";
            // 
            // checkboxOverwrite
            // 
            checkboxOverwrite.BackColor = System.Drawing.Color.Transparent;
            checkboxOverwrite.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxOverwrite.ForeColor = System.Drawing.Color.DarkRed;
            checkboxOverwrite.Location = new System.Drawing.Point(536, 89);
            checkboxOverwrite.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkboxOverwrite.Name = "checkboxOverwrite";
            checkboxOverwrite.Size = new System.Drawing.Size(208, 29);
            checkboxOverwrite.TabIndex = 22;
            checkboxOverwrite.Text = "Allow file overwriting";
            checkboxOverwrite.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxOverwrite.UseVisualStyleBackColor = false;
            checkboxOverwrite.CheckedChanged += checkBoxOverwrite_CheckedChanged;
            // 
            // checkboxSuffix
            // 
            checkboxSuffix.AutoSize = true;
            checkboxSuffix.Location = new System.Drawing.Point(15, 129);
            checkboxSuffix.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            checkboxSuffix.Name = "checkboxSuffix";
            checkboxSuffix.Size = new System.Drawing.Size(203, 29);
            checkboxSuffix.TabIndex = 21;
            checkboxSuffix.Text = "Suffix of output files";
            checkboxSuffix.UseVisualStyleBackColor = true;
            checkboxSuffix.CheckedChanged += checkBox_suffix_CheckedChanged;
            // 
            // textBoxOutputFolder
            // 
            textBoxOutputFolder.Location = new System.Drawing.Point(223, 87);
            textBoxOutputFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxOutputFolder.MaxLength = 10;
            textBoxOutputFolder.Name = "textBoxOutputFolder";
            textBoxOutputFolder.Size = new System.Drawing.Size(134, 31);
            textBoxOutputFolder.TabIndex = 20;
            textBoxOutputFolder.Text = "res";
            // 
            // textBoxSuffix
            // 
            textBoxSuffix.Enabled = false;
            textBoxSuffix.Location = new System.Drawing.Point(223, 126);
            textBoxSuffix.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxSuffix.MaxLength = 10;
            textBoxSuffix.Name = "textBoxSuffix";
            textBoxSuffix.Size = new System.Drawing.Size(134, 31);
            textBoxSuffix.TabIndex = 18;
            textBoxSuffix.Text = "(1)";
            textBoxSuffix.TextChanged += textBox2_TextChanged;
            textBoxSuffix.KeyPress += textBox2_KeyPress;
            // 
            // checkboxDelorg
            // 
            checkboxDelorg.BackColor = System.Drawing.Color.RosyBrown;
            checkboxDelorg.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxDelorg.ForeColor = System.Drawing.Color.DarkRed;
            checkboxDelorg.Location = new System.Drawing.Point(536, 126);
            checkboxDelorg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkboxDelorg.Name = "checkboxDelorg";
            checkboxDelorg.Size = new System.Drawing.Size(208, 29);
            checkboxDelorg.TabIndex = 17;
            checkboxDelorg.Text = "Delete origin files";
            checkboxDelorg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            checkboxDelorg.UseVisualStyleBackColor = false;
            checkboxDelorg.CheckedChanged += checkBoxDelorg_CheckedChanged;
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
            // groupMessageOption
            // 
            groupMessageOption.Controls.Add(buttonSaveMsg);
            groupMessageOption.Controls.Add(buttonCopyMsg);
            groupMessageOption.Controls.Add(radioMsgshow);
            groupMessageOption.Controls.Add(radioMsgnone);
            groupMessageOption.Controls.Add(radioMsgerror);
            groupMessageOption.Controls.Add(buttonClearMessage);
            groupMessageOption.Location = new System.Drawing.Point(15, 680);
            groupMessageOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupMessageOption.Name = "groupMessageOption";
            groupMessageOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupMessageOption.Size = new System.Drawing.Size(762, 85);
            groupMessageOption.TabIndex = 21;
            groupMessageOption.TabStop = false;
            groupMessageOption.Text = "Message option";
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
            // numscrollWidth
            // 
            numscrollWidth.Location = new System.Drawing.Point(212, 30);
            numscrollWidth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numscrollWidth.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numscrollWidth.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numscrollWidth.Name = "numscrollWidth";
            numscrollWidth.Size = new System.Drawing.Size(87, 31);
            numscrollWidth.TabIndex = 22;
            numscrollWidth.Value = new decimal(new int[] { 512, 0, 0, 0 });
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
            groupRatioSize.Controls.Add(numscrollHeight);
            groupRatioSize.Controls.Add(numscrollWidth);
            groupRatioSize.Location = new System.Drawing.Point(8, 28);
            groupRatioSize.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupRatioSize.Name = "groupRatioSize";
            groupRatioSize.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupRatioSize.Size = new System.Drawing.Size(330, 115);
            groupRatioSize.TabIndex = 22;
            groupRatioSize.TabStop = false;
            groupRatioSize.Text = "RatioSize";
            // 
            // labelPercentH
            // 
            labelPercentH.AutoSize = true;
            labelPercentH.Location = new System.Drawing.Point(285, 69);
            labelPercentH.Name = "labelPercentH";
            labelPercentH.Size = new System.Drawing.Size(27, 25);
            labelPercentH.TabIndex = 33;
            labelPercentH.Text = "%";
            labelPercentH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPercentW
            // 
            labelPercentW.AutoSize = true;
            labelPercentW.Location = new System.Drawing.Point(285, 33);
            labelPercentW.Name = "labelPercentW";
            labelPercentW.Size = new System.Drawing.Size(27, 25);
            labelPercentW.TabIndex = 32;
            labelPercentW.Text = "%";
            labelPercentW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numscrollRatioH
            // 
            numscrollRatioH.Location = new System.Drawing.Point(212, 68);
            numscrollRatioH.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numscrollRatioH.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numscrollRatioH.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numscrollRatioH.Name = "numscrollRatioH";
            numscrollRatioH.Size = new System.Drawing.Size(69, 31);
            numscrollRatioH.TabIndex = 31;
            numscrollRatioH.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(180, 68);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(25, 25);
            label8.TabIndex = 30;
            label8.Text = "H";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(180, 35);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(29, 25);
            label9.TabIndex = 29;
            label9.Text = "W";
            // 
            // numscrollRatioW
            // 
            numscrollRatioW.Location = new System.Drawing.Point(212, 30);
            numscrollRatioW.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numscrollRatioW.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numscrollRatioW.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numscrollRatioW.Name = "numscrollRatioW";
            numscrollRatioW.Size = new System.Drawing.Size(69, 31);
            numscrollRatioW.TabIndex = 28;
            numscrollRatioW.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // radioRatio
            // 
            radioRatio.AutoSize = true;
            radioRatio.Checked = true;
            radioRatio.Location = new System.Drawing.Point(9, 32);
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
            radioSize.Location = new System.Drawing.Point(7, 70);
            radioSize.Name = "radioSize";
            radioSize.Size = new System.Drawing.Size(135, 29);
            radioSize.TabIndex = 23;
            radioSize.Text = "Custom size";
            radioSize.UseVisualStyleBackColor = true;
            radioSize.CheckedChanged += radioSize_CheckedChanged;
            // 
            // numscrollHeight
            // 
            numscrollHeight.Location = new System.Drawing.Point(212, 69);
            numscrollHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            numscrollHeight.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numscrollHeight.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numscrollHeight.Name = "numscrollHeight";
            numscrollHeight.Size = new System.Drawing.Size(87, 31);
            numscrollHeight.TabIndex = 25;
            numscrollHeight.Value = new decimal(new int[] { 512, 0, 0, 0 });
            // 
            // comboStretch
            // 
            comboStretch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboStretch.FormattingEnabled = true;
            comboStretch.Items.AddRange(new object[] { "None", "Stretch" });
            comboStretch.Location = new System.Drawing.Point(84, 36);
            comboStretch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            comboStretch.Name = "comboStretch";
            comboStretch.Size = new System.Drawing.Size(121, 33);
            comboStretch.TabIndex = 26;
            comboStretch.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // labelStretch
            // 
            labelStretch.AutoSize = true;
            labelStretch.Location = new System.Drawing.Point(11, 39);
            labelStretch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelStretch.Name = "labelStretch";
            labelStretch.Size = new System.Drawing.Size(69, 25);
            labelStretch.TabIndex = 27;
            labelStretch.Text = "Stretch";
            // 
            // groupStretchOption
            // 
            groupStretchOption.Controls.Add(buttonBg);
            groupStretchOption.Controls.Add(labelBGColor);
            groupStretchOption.Controls.Add(comboStretch);
            groupStretchOption.Controls.Add(labelStretch);
            groupStretchOption.Location = new System.Drawing.Point(8, 153);
            groupStretchOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupStretchOption.Name = "groupStretchOption";
            groupStretchOption.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            groupStretchOption.Size = new System.Drawing.Size(358, 88);
            groupStretchOption.TabIndex = 28;
            groupStretchOption.TabStop = false;
            groupStretchOption.Text = "Option3. StretchBGColor";
            // 
            // buttonBg
            // 
            buttonBg.Location = new System.Drawing.Point(293, 26);
            buttonBg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonBg.Name = "buttonBg";
            buttonBg.Size = new System.Drawing.Size(45, 47);
            buttonBg.TabIndex = 29;
            buttonBg.UseVisualStyleBackColor = true;
            buttonBg.Click += button4_Click_1;
            // 
            // labelBGColor
            // 
            labelBGColor.AutoSize = true;
            labelBGColor.Location = new System.Drawing.Point(212, 38);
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
            buttonCheckUpdate.Location = new System.Drawing.Point(165, 962);
            buttonCheckUpdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonCheckUpdate.Name = "buttonCheckUpdate";
            buttonCheckUpdate.Size = new System.Drawing.Size(150, 36);
            buttonCheckUpdate.TabIndex = 29;
            buttonCheckUpdate.Text = "Check Update";
            buttonCheckUpdate.UseVisualStyleBackColor = false;
            buttonCheckUpdate.Click += buttonCheckUpdate_Click;
            // 
            // progbarConv
            // 
            progbarConv.Location = new System.Drawing.Point(322, 965);
            progbarConv.Name = "progbarConv";
            progbarConv.Size = new System.Drawing.Size(455, 32);
            progbarConv.TabIndex = 30;
            // 
            // labelProgress
            // 
            labelProgress.Location = new System.Drawing.Point(12, 923);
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
            // buttonOptionSwitch
            // 
            buttonOptionSwitch.Location = new System.Drawing.Point(360, 76);
            buttonOptionSwitch.Name = "buttonOptionSwitch";
            buttonOptionSwitch.Size = new System.Drawing.Size(45, 42);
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
            groupImageOption.Location = new System.Drawing.Point(17, 352);
            groupImageOption.Name = "groupImageOption";
            groupImageOption.Size = new System.Drawing.Size(762, 258);
            groupImageOption.TabIndex = 23;
            groupImageOption.TabStop = false;
            groupImageOption.Text = "Image Option";
            // 
            // listViewImages
            // 
            listViewImages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnRes, columnPath, columnImageInfo, columnConvOption, columnPathOption });
            listViewImages.Location = new System.Drawing.Point(18, 52);
            listViewImages.Name = "listViewImages";
            listViewImages.Size = new System.Drawing.Size(761, 109);
            listViewImages.TabIndex = 32;
            listViewImages.UseCompatibleStateImageBehavior = false;
            listViewImages.View = System.Windows.Forms.View.Details;
            listViewImages.SelectedIndexChanged += listViewImages_SelectedIndexChanged;
            // 
            // columnRes
            // 
            columnRes.Text = "Res";
            // 
            // columnPath
            // 
            columnPath.Text = "Path";
            columnPath.Width = 250;
            // 
            // columnImageInfo
            // 
            columnImageInfo.Text = "ImageInfo";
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
            // buttonOptionOpenClose
            // 
            buttonOptionOpenClose.Location = new System.Drawing.Point(655, 12);
            buttonOptionOpenClose.Name = "buttonOptionOpenClose";
            buttonOptionOpenClose.Size = new System.Drawing.Size(123, 34);
            buttonOptionOpenClose.TabIndex = 33;
            buttonOptionOpenClose.Text = "Option";
            buttonOptionOpenClose.UseVisualStyleBackColor = true;
            buttonOptionOpenClose.Click += buttonOptionOpenClose_Click;
            // 
            // buttonDeleteImages
            // 
            buttonDeleteImages.BackColor = System.Drawing.Color.RosyBrown;
            buttonDeleteImages.Location = new System.Drawing.Point(135, 12);
            buttonDeleteImages.Name = "buttonDeleteImages";
            buttonDeleteImages.Size = new System.Drawing.Size(110, 34);
            buttonDeleteImages.TabIndex = 34;
            buttonDeleteImages.Text = "Delete";
            buttonDeleteImages.UseVisualStyleBackColor = false;
            buttonDeleteImages.Click += buttonDeleteImages_Click;
            // 
            // buttonAddImages
            // 
            buttonAddImages.Location = new System.Drawing.Point(17, 12);
            buttonAddImages.Name = "buttonAddImages";
            buttonAddImages.Size = new System.Drawing.Size(112, 34);
            buttonAddImages.TabIndex = 35;
            buttonAddImages.Text = "Add";
            buttonAddImages.UseVisualStyleBackColor = true;
            buttonAddImages.Click += buttonAddImages_Click;
            // 
            // labelDebugMsg
            // 
            labelDebugMsg.Font = new System.Drawing.Font("맑은 고딕", 7F);
            labelDebugMsg.Location = new System.Drawing.Point(15, 1003);
            labelDebugMsg.Name = "labelDebugMsg";
            labelDebugMsg.Size = new System.Drawing.Size(764, 51);
            labelDebugMsg.TabIndex = 37;
            labelDebugMsg.Text = "label1";
            // 
            // buttonSetDefault
            // 
            buttonSetDefault.Location = new System.Drawing.Point(531, 12);
            buttonSetDefault.Name = "buttonSetDefault";
            buttonSetDefault.Size = new System.Drawing.Size(116, 34);
            buttonSetDefault.TabIndex = 38;
            buttonSetDefault.Text = "Set Default";
            buttonSetDefault.UseVisualStyleBackColor = true;
            buttonSetDefault.Click += buttonSetDefault_Click;
            // 
            // ImageCompressor
            // 
            AllowDrop = true;
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(796, 1056);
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
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "ImageCompressor";
            Text = "ImageCompressor 0.3.0 (update 261225, by devpolar)";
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
            ((System.ComponentModel.ISupportInitialize)numscrollWidth).EndInit();
            groupRatioSize.ResumeLayout(false);
            groupRatioSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioH).EndInit();
            ((System.ComponentModel.ISupportInitialize)numscrollRatioW).EndInit();
            ((System.ComponentModel.ISupportInitialize)numscrollHeight).EndInit();
            groupStretchOption.ResumeLayout(false);
            groupStretchOption.PerformLayout();
            groupImageOption.ResumeLayout(false);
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
        private System.Windows.Forms.NumericUpDown numscrollWidth;
        private System.Windows.Forms.GroupBox groupRatioSize;
        private System.Windows.Forms.NumericUpDown numscrollHeight;
        private System.Windows.Forms.NumericUpDown numscrollRatioW;
        private System.Windows.Forms.RadioButton radioRatio;
        private System.Windows.Forms.RadioButton radioSize;
        private System.Windows.Forms.CheckBox checkboxDelorg;
		private System.Windows.Forms.Label labelRotation;
		private System.Windows.Forms.ComboBox comboRotation;
		private System.Windows.Forms.ComboBox comboFlip;
		private System.Windows.Forms.Label labelFlip;
		private System.Windows.Forms.TextBox textBoxSuffix;
		private System.Windows.Forms.TextBox textBoxOutputFolder;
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
    }
}

