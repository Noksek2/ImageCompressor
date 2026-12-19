using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ImageCompressor
{
    public partial class InfoForm : Form
    {
        public InfoForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label1.Text = "I'm Devpolar. Thank you for using the tool.\r\n"
                + "Always receive bug reports.\r\n"
                + "If possible, please let me know on the Issues tab at \r\n"
                + "https://github.com/Noksek2/ImageCompressor/issues/5 and I could solve it quickly.\r\n\r\n"
                + "Unfortunately, I do not accept requests for functional improvement, \r\n"
                + "but I will consider it when there are more users.\r\n";
            label1.Text += "Thanks a lot. May Programmer be blessed.";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Clipboard.SetText("https://github.com/Noksek2/ImageCompressor/issues/5");

            // 사용자에게 복사 완료 알림 (선택 사항)
            labelShow.Text = "Github Link Copied!";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            using(var errBox = new ErrorBox("UNFUNNY BGM PLAYAER TEST!!", "I dont know"))
            {
                errBox.ShowDialog();
            }
            this.Show();   
        }
    }
}
