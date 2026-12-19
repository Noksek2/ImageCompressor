namespace ImageCompressor
{
    partial class ErrorBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ErrorBox));
            label1 = new System.Windows.Forms.Label();
            labelMsg = new System.Windows.Forms.Label();
            labelExMsg = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            button1 = new System.Windows.Forms.Button();
            buttonReport = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            labelTime = new System.Windows.Forms.Label();
            timer1 = new System.Windows.Forms.Timer(components);
            trackBar1 = new System.Windows.Forms.TrackBar();
            buttonPlay = new System.Windows.Forms.Button();
            buttonPause = new System.Windows.Forms.Button();
            buttonReplay = new System.Windows.Forms.Button();
            trackBarVolume = new System.Windows.Forms.TrackBar();
            labelVolume = new System.Windows.Forms.Label();
            groupBox1 = new System.Windows.Forms.GroupBox();
            label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Consolas", 15F);
            label1.Location = new System.Drawing.Point(12, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(399, 36);
            label1.TabIndex = 1;
            label1.Text = "OOPS!! PROGRAM PANIC! ;(";
            // 
            // labelMsg
            // 
            labelMsg.Font = new System.Drawing.Font("맑은 고딕", 10F);
            labelMsg.Location = new System.Drawing.Point(201, 74);
            labelMsg.Name = "labelMsg";
            labelMsg.Size = new System.Drawing.Size(454, 126);
            labelMsg.TabIndex = 2;
            // 
            // labelExMsg
            // 
            labelExMsg.AutoSize = true;
            labelExMsg.Location = new System.Drawing.Point(12, 203);
            labelExMsg.Name = "labelExMsg";
            labelExMsg.Size = new System.Drawing.Size(34, 25);
            labelExMsg.TabIndex = 3;
            labelExMsg.Text = "err";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(12, 74);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(183, 126);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.RosyBrown;
            button1.Location = new System.Drawing.Point(566, 9);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(89, 47);
            button1.TabIndex = 5;
            button1.Text = "EXIT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // buttonReport
            // 
            buttonReport.BackColor = System.Drawing.SystemColors.ActiveCaption;
            buttonReport.Location = new System.Drawing.Point(443, 9);
            buttonReport.Name = "buttonReport";
            buttonReport.Size = new System.Drawing.Size(112, 47);
            buttonReport.TabIndex = 6;
            buttonReport.Text = "REPORT";
            buttonReport.UseVisualStyleBackColor = false;
            buttonReport.Click += buttonReport_Click;
            // 
            // button2
            // 
            button2.BackColor = System.Drawing.Color.HotPink;
            button2.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            button2.Location = new System.Drawing.Point(548, 30);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(89, 47);
            button2.TabIndex = 7;
            button2.Text = "IDK";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = System.Drawing.Color.Honeydew;
            button3.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold);
            button3.Location = new System.Drawing.Point(401, 30);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(141, 47);
            button3.TabIndex = 8;
            button3.Text = "just play bgm";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Location = new System.Drawing.Point(20, 81);
            labelTime.Name = "labelTime";
            labelTime.Size = new System.Drawing.Size(128, 24);
            labelTime.TabIndex = 9;
            labelTime.Text = "00:00 / 00:00";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // trackBar1
            // 
            trackBar1.Location = new System.Drawing.Point(152, 68);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new System.Drawing.Size(485, 69);
            trackBar1.TabIndex = 10;
            trackBar1.TickStyle = System.Windows.Forms.TickStyle.Both;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // buttonPlay
            // 
            buttonPlay.Font = new System.Drawing.Font("Consolas", 9F);
            buttonPlay.Location = new System.Drawing.Point(62, 30);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new System.Drawing.Size(40, 40);
            buttonPlay.TabIndex = 11;
            buttonPlay.Text = "▶";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonPause
            // 
            buttonPause.Font = new System.Drawing.Font("Consolas", 9F);
            buttonPause.Location = new System.Drawing.Point(18, 30);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new System.Drawing.Size(40, 40);
            buttonPause.TabIndex = 12;
            buttonPause.Text = "❚❚";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += Pause_Click;
            // 
            // buttonReplay
            // 
            buttonReplay.Font = new System.Drawing.Font("Consolas", 9F);
            buttonReplay.Location = new System.Drawing.Point(107, 30);
            buttonReplay.Name = "buttonReplay";
            buttonReplay.Size = new System.Drawing.Size(40, 40);
            buttonReplay.TabIndex = 13;
            buttonReplay.Text = "↺";
            buttonReplay.UseVisualStyleBackColor = true;
            buttonReplay.Click += buttonReplay_Click;
            // 
            // trackBarVolume
            // 
            trackBarVolume.Location = new System.Drawing.Point(221, 38);
            trackBarVolume.Name = "trackBarVolume";
            trackBarVolume.Size = new System.Drawing.Size(122, 69);
            trackBarVolume.TabIndex = 14;
            trackBarVolume.Value = 10;
            trackBarVolume.Scroll += trackBarVolume_Scroll;
            // 
            // labelVolume
            // 
            labelVolume.AutoSize = true;
            labelVolume.Location = new System.Drawing.Point(346, 40);
            labelVolume.Name = "labelVolume";
            labelVolume.Size = new System.Drawing.Size(33, 24);
            labelVolume.TabIndex = 15;
            labelVolume.Text = "vol";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(trackBar1);
            groupBox1.Controls.Add(buttonPause);
            groupBox1.Controls.Add(labelVolume);
            groupBox1.Controls.Add(trackBarVolume);
            groupBox1.Controls.Add(buttonReplay);
            groupBox1.Controls.Add(buttonPlay);
            groupBox1.Controls.Add(labelTime);
            groupBox1.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            groupBox1.Location = new System.Drawing.Point(12, 234);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(643, 132);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "NOOkk BGM Player";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(153, 39);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(66, 24);
            label2.TabIndex = 16;
            label2.Text = "volume";
            // 
            // ErrorBox
            // 
            AllowDrop = true;
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            BackColor = System.Drawing.Color.FromArgb(255, 192, 192);
            ClientSize = new System.Drawing.Size(674, 376);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(labelExMsg);
            Controls.Add(labelMsg);
            Controls.Add(buttonReport);
            Controls.Add(label1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ErrorBox";
            ShowIcon = false;
            Text = "ErrorBox";
            FormClosed += ErrorBox_FormClosed;
            Load += ErrorBox_Load;
            DragDrop += ErrorBox_DragDrop;
            DragEnter += ErrorBox_DragEnter;
            MouseDown += ErrorBox_MouseDown;
            MouseMove += ErrorBox_MouseMove;
            MouseUp += ErrorBox_MouseUp;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelMsg;
        private System.Windows.Forms.Label labelExMsg;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonReport;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Button buttonReplay;
        private System.Windows.Forms.TrackBar trackBarVolume;
        private System.Windows.Forms.Label labelVolume;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
    }
}