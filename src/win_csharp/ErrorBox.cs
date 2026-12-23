using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ImageCompressor
{
    public partial class ErrorBox : Form
    {
        bool isDrag = false;
        bool isReplay = false;
        bool isPlay = false;
        MCIPlayer mci = new MCIPlayer();
        Point dragPoint;
        public ErrorBox(string ex)
        {
            InitializeComponent();
            labelExMsg.Text = ex;

            labelMsg.Text = $"O NO!!!!\r\nPanic occured at {DateTime.Now:yyyy/MM/dd/HH:mm:ss} in this Program.\r\nWhat should we do??";
        }
        public ErrorBox(string title, string msg)
        {
            InitializeComponent();
            label1.Text = title;
            buttonReport.Hide();
            labelExMsg.Text = msg;
            labelMsg.Text = $"UNFUNNY BGM PLAYER! at {DateTime.Now:yyyy/MM/dd/HH:mm:ss} \r\n you cannot set volume in midifile, and cannot use some bgm. \r\nit's not my fault, just MCI is pOOp. ";
            this.BackColor = Color.Cornsilk;
        }
        ~ErrorBox()
        {
        }
        private void ErrorBox_Load(object sender, EventArgs e)
        {
            buttonReplay.BackColor = Color.White;
            pictureBox1.MouseMove += ErrorBox_MouseMove;
            pictureBox1.MouseUp += ErrorBox_MouseUp;
            pictureBox1.MouseDown += ErrorBox_MouseDown;

            labelExMsg.MouseMove += ErrorBox_MouseMove;
            labelExMsg.MouseUp += ErrorBox_MouseUp;
            labelExMsg.MouseDown += ErrorBox_MouseDown;

            labelMsg.MouseMove += ErrorBox_MouseMove;
            labelMsg.MouseUp += ErrorBox_MouseUp;
            labelMsg.MouseDown += ErrorBox_MouseDown;

            label1.MouseMove += ErrorBox_MouseMove;
            label1.MouseUp += ErrorBox_MouseUp;
            label1.MouseDown += ErrorBox_MouseDown;

            labelTime.MouseMove += ErrorBox_MouseMove;
            labelTime.MouseUp += ErrorBox_MouseUp;
            labelTime.MouseDown += ErrorBox_MouseDown;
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
        void playBgm(string path)
        {
            timer1.Stop();
            try
            {
                mci.Open(path);
                labelExMsg.Text = path + " time : " + mci.totalPlayTime + "sec";
                trackBar1.Value = 0;
                trackBar1.Maximum = (int)mci.totalPlayTime;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            timer1.Start();
            mci.Play(isReplay);

            isPlay = true;
            ChangeButtonPlayText();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Music files(*.mp3, *.wav, *.mid)|*.mp3;*.wav;*.mid";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                playBgm(dlg.FileName);
            }
        }

        private void ErrorBox_DragEnter(object sender, DragEventArgs e)
        {

            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ?
                DragDropEffects.All : DragDropEffects.None;
        }

        private void ErrorBox_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (files.Length > 0)
            {
                playBgm(files[0]);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            long time = mci.GetCurrTime();
            trackBar1.Value = (int)(time);
            labelTime.Text = $"{time / 60:00}:{time % 60:00} / {mci.totalPlayTime / 60:00}:{mci.totalPlayTime % 60:00}";
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (mci._isOpen)
            {
                mci.SetTime(trackBar1.Value, isReplay);
                int time = trackBar1.Value;
                labelTime.Text = $"{time / 60:00}:{time % 60:00} / {mci.totalPlayTime / 60:00}:{mci.totalPlayTime % 60:00}";
            }
        }

        private void ErrorBox_MouseDown(object sender, MouseEventArgs e)
        {
            isDrag = true;
            dragPoint = e.Location;
        }

        private void ErrorBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrag)
                this.Location = new Point(Location.X + (e.X - dragPoint.X), Location.Y + (e.Y - dragPoint.Y));
        }

        private void ErrorBox_MouseUp(object sender, MouseEventArgs e)
        {
            isDrag = false;
        }

        private void ErrorBox_FormClosed(object sender, FormClosedEventArgs e)
        {

            mci.Close();
        }
        private void Pause_Click(object sender, EventArgs e)
        {
            mci.Pause();
        }
        void ChangeButtonPlayText()
        {
            if (isPlay)
            {
                buttonPlay.Text = "❚❚";
            }
            else
            {
                buttonPlay.Text = "▶";
            }
        }
        private void buttonPlay_Click(object sender, EventArgs e)
        {
            
            if (isPlay) 
            {
                mci.Pause();
                isPlay = false;
                
            }
            else
            {
                mci.Resume();
                isPlay = true;
            }
            ChangeButtonPlayText();
        }

        private void buttonReplay_Click(object sender, EventArgs e)
        {
            if (isReplay)
            {
                buttonReplay.BackColor = Color.White;
            }
            else
            {
                buttonReplay.BackColor = Color.Gray;
            }

            isReplay = !isReplay;
            mci.Play(isReplay);
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            labelVolume.Text = $"{trackBarVolume.Value * 10}";
            mci.SetVolume(trackBarVolume.Value * 100);
        }
    }
    public class MCIPlayer : IDisposable {

        private readonly string _alias = "bgm_" + Guid.NewGuid().ToString("N");
        public bool _isOpen = false;
        public void Dispose() => Close();
        private long _totalPlayTimeMs;
        public long totalPlayTime
        {
            get
            {
                return _totalPlayTimeMs / 1000;
            }
        }
        StringBuilder posBuf = new StringBuilder(128);

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(
           string command,
           StringBuilder? returnString,
           int returnSize,
           IntPtr hwndCallback);
        public MCIPlayer()
        {
            mciSendString("set myMedia time format milliseconds", null, 0, IntPtr.Zero);
        }
        public bool isOpen { get { return _isOpen; } }
        public void Open(string filePath)
        {
            Close();
            int err = mciSendString($"open \"{filePath}\" type mpegvideo alias {_alias}", null, 0, IntPtr.Zero);
            if (err != 0) throw new InvalidOperationException($"MCI open failed: {err}");

            
            mciSendString($"status {_alias} length", posBuf, posBuf.Capacity, IntPtr.Zero);
            if (!long.TryParse(posBuf.ToString(), out _totalPlayTimeMs))
            {
                _totalPlayTimeMs = 1;
            }
            else
            {
                _isOpen = true;
            }
        }
        public long GetCurrTime()
        {
            if (!_isOpen) return 0;
            long currtime;
            mciSendString($"status {_alias} position", posBuf, posBuf.Capacity, IntPtr.Zero);
            if (!long.TryParse(posBuf.ToString(), out currtime))
            {
                return 0;
            }
            return currtime / 1000;
        }
        //Time is second
        public void SetTime(int time, bool isReplay)
        {
            if (!_isOpen) return;
            mciSendString($"seek {_alias} to {time * 1000}", null, 0, IntPtr.Zero);
            if(isReplay) 
                mciSendString($"play {_alias} repeat", null, 0, IntPtr.Zero);
            else
                mciSendString($"play {_alias}", null, 0, IntPtr.Zero);
        }
        public void Play(bool repeat = false)
        {
            if (!_isOpen) return;
            string cmd = repeat ? $"play {_alias} repeat" : $"play {_alias}";
            mciSendString(cmd, null, 0, IntPtr.Zero);
        }
        // Volume is 0 to 1000
        public void SetVolume(int vol)
        {
            if (this._isOpen)
                mciSendString($"setaudio {_alias} volume to {vol}", null, 0, IntPtr.Zero);
        }
        public void Pause()
        {
            if (this._isOpen)
                mciSendString($"pause {_alias}", null, 0, IntPtr.Zero);
        }
        public void Resume()
        {
            if (this._isOpen)
                mciSendString($"resume {_alias}", null, 0, IntPtr.Zero);
        }

        public void Close()
        {
            if (!this._isOpen) return;
            mciSendString($"close {_alias}", null, 0, IntPtr.Zero);
            _isOpen = false;
        }
    }
}
