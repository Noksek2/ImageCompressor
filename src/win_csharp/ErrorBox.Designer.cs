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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ErrorBox));
            label1 = new System.Windows.Forms.Label();
            labelMsg = new System.Windows.Forms.Label();
            labelExMsg = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            button1 = new System.Windows.Forms.Button();
            buttonReport = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            labelMsg.Location = new System.Drawing.Point(201, 60);
            labelMsg.Name = "labelMsg";
            labelMsg.Size = new System.Drawing.Size(388, 119);
            labelMsg.TabIndex = 2;
            // 
            // labelExMsg
            // 
            labelExMsg.AutoSize = true;
            labelExMsg.Location = new System.Drawing.Point(12, 196);
            labelExMsg.Name = "labelExMsg";
            labelExMsg.Size = new System.Drawing.Size(34, 25);
            labelExMsg.TabIndex = 3;
            labelExMsg.Text = "err";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(12, 60);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(183, 119);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.RosyBrown;
            button1.Location = new System.Drawing.Point(388, 227);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(112, 47);
            button1.TabIndex = 5;
            button1.Text = "EXIT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // buttonReport
            // 
            buttonReport.BackColor = System.Drawing.SystemColors.ActiveCaption;
            buttonReport.Location = new System.Drawing.Point(270, 227);
            buttonReport.Name = "buttonReport";
            buttonReport.Size = new System.Drawing.Size(112, 47);
            buttonReport.TabIndex = 6;
            buttonReport.Text = "REPORT";
            buttonReport.UseVisualStyleBackColor = false;
            buttonReport.Click += buttonReport_Click;
            // 
            // button2
            // 
            button2.BackColor = System.Drawing.Color.Honeydew;
            button2.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            button2.Location = new System.Drawing.Point(506, 227);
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
            button3.Location = new System.Drawing.Point(123, 227);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(141, 47);
            button3.TabIndex = 8;
            button3.Text = "just play bgm";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // ErrorBox
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            BackColor = System.Drawing.Color.FromArgb(255, 192, 192);
            ClientSize = new System.Drawing.Size(607, 286);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(buttonReport);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(labelExMsg);
            Controls.Add(labelMsg);
            Controls.Add(label1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ErrorBox";
            ShowIcon = false;
            Text = "ErrorBox";
            Load += ErrorBox_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
    }
}