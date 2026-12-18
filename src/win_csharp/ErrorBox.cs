using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageCompressor
{
    public partial class ErrorBox : Form
    {
        MCIPlayer mci = new MCIPlayer();
        public ErrorBox(string ex)
        {
            InitializeComponent();
            labelExMsg.Text = ex;

            mci.Open("E:\\Code\\git\\ImageCompressor\\src\\win_csharp\\Resources\\sad.mp3");
            mci.Play(true);
        }

        private void ErrorBox_Load(object sender, EventArgs e)
        {
            labelMsg.Text = $"O NO!!!!\r\nPanic occured at {DateTime.Now:yyyy/MM/dd/HH:mm:ss} in this Program.\r\nWhat should we do??";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            mci.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            mci.Close();
        }

        private void buttonReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send! Just Joking");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            var dlg = new OpenFileDialog();
            dlg.Filter = "Music files(*.mp3, *.wav, *.mid)|*.mp3;*.wav;*.mid";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    mci.Open(dlg.FileName);
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
                mci.Play();
            }
        }
    }
    public class MCIPlayer : IDisposable {

        private readonly string _alias = "bgm_" + Guid.NewGuid().ToString("N");
        private bool _isOpen;
        public void Dispose() => Close();

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(
           string command,
           StringBuilder? returnString,
           int returnSize,
           IntPtr hwndCallback);

        public void Open(string filePath)
        {
            Close();
            int err = mciSendString($"open \"{filePath}\" type mpegvideo alias {_alias}", null, 0, IntPtr.Zero);
            if (err != 0) throw new InvalidOperationException($"MCI open failed: {err}");
            _isOpen = true;
        }

        public void Play(bool repeat = false)
        {
            if (!_isOpen) return;
            string cmd = repeat ? $"play {_alias} repeat" : $"play {_alias}";
            mciSendString(cmd, null, 0, IntPtr.Zero);
        }

        public void Pause() => mciSendString($"pause {_alias}", null, 0, IntPtr.Zero);
        public void Resume() => mciSendString($"resume {_alias}", null, 0, IntPtr.Zero);

        public void Close()
        {
            if (!_isOpen) return;
            mciSendString($"close {_alias}", null, 0, IntPtr.Zero);
            _isOpen = false;
        }
    }
}
