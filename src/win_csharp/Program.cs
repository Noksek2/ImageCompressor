using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ImageCompressor
{
    public class FormManager : ApplicationContext
    {
        public static FormManager Inst { get; private set; }
        private Form currForm = null;

        public FormManager(Form form)
        {
            Inst = this;
            SwitchForm(form);
            //StartTest();
        }
        //#if DEBUG
        //
        //        // FormManager 클래스 안에 추가
        //        [System.Runtime.InteropServices.DllImport("user32.dll")]
        //        private static extern int GetGuiResources(IntPtr hProcess, int uiFlags);
        //
        //        private readonly System.Windows.Forms.Timer testTimer =
        //            new System.Windows.Forms.Timer { Interval = 100 };
        //        private int switchCount;
        //
        //        private void StartTest()
        //        {
        //            testTimer.Tick += (s, e) =>
        //            {
        //                SwitchForm(currForm is Form1 ? (Form)new Form2() : new Form1());
        //
        //                if (++switchCount % 50 == 0)
        //                {
        //                    using (var p = System.Diagnostics.Process.GetCurrentProcess())
        //                    {
        //                        string line =
        //                            $"{switchCount}회, 메모리 {p.PrivateMemorySize64 / 1024:N0}KB, " +
        //                            $"힙 {GC.GetTotalMemory(false) / 1024:N0}KB, " +
        //                            $"GC {GC.CollectionCount(0)}회, " +
        //                            $"GDI {GetGuiResources(p.Handle, 0)}, " +
        //                            $"USER {GetGuiResources(p.Handle, 1)}";
        //                        System.IO.File.AppendAllText("memlog.txt", line + Environment.NewLine);
        //                    }
        //                }
        //
        //                if (switchCount >= 1000) testTimer.Stop();
        //            };
        //            testTimer.Start();
        //        }
        //
        //#endif
        public void SwitchForm(Form nextForm)
        {

            nextForm.FormClosed += OnFormClosed;
            nextForm.Show();
            if (currForm != null)
            {
                currForm.FormClosed -= OnFormClosed;
                currForm.Close();
                currForm.Dispose();
            }
            currForm = nextForm;
        }
        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            ExitThread();
        }
    }
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormManager(new ImageCompressor()));
        }
    }
}
