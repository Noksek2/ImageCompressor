using ImageCompressor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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
           
            // 1. UI 스레드에서 발생하는 처리되지 않은 예외 처리
            Application.ThreadException += Application_ThreadException;
            // 기본 WinForms 예외 대화상자를 띄우지 않고 위 이벤트로 넘기도록 강제 설정
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            
            // 2. UI 외의 백그라운드 스레드에서 발생하는 예외 처리
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            
            // 3. (선택) await 하지 않은 Task 내부에서 예외 발생 후 GC가 수거할 때 처리
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
            
            try
            {
                Application.Run(new FormManager(new ImageCompressor()));
            }
            catch (Exception ex)
            {
                // Application.Run 진입 전(초기화 단계)에서 발생한 예외 처리
                HandleException(ex);
            }
        }
        
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception);
        }
        
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                HandleException(ex);
            }
            // 주의: 백그라운드 스레드 예외(UnhandledException)는 로깅 후 앱이 강제 종료되는 것을 막을 수 없습니다.
        }
        
        private static void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            HandleException(e.Exception);
            e.SetObserved(); // 앱이 강제 종료되지 않도록 처리됨 표시
        }
        private static void HandleException(Exception ex)
        {
            // 여기에 로그 파일 기록이나 사용자 알림 메시지 박스 등을 구현합니다.
            Clipboard.SetText(ex.ToString());
            DialogResult res;
            using (var errBox = new ErrorBox(ex.Message))
            {
                res = errBox.ShowDialog();
            }

            if (res == DialogResult.OK)
            {
                Application.Exit();
            }
            else
            {
                
            }
        }
    }
}



// 1.WinForms 전역 예외 처리기 등록하기
// 
// Main() 메서드를 다음과 같이 구성하는 것을 권장합니다.
// csharp

// コードは注意してご使用ください。
// 
// 2. 핵심 동작 방식 요약
// 
// • Application.ThreadException: 폼의 버튼 클릭, 타이머 등 메인 UI 스레드에서 터진 예외를 잡습니다. 이 이벤트로 처리하면 프로그램이 즉시 죽지 않고 계속 실행 상태를 유지할 수 있습니다.
// • AppDomain.CurrentDomain.UnhandledException: Thread나 ThreadPool 등 백그라운드 스레드에서 터진 예외를 잡습니다. 단, 이 경우는 런타임 구조상 예외를 잡은 뒤 프로세스 종료를 막을 수 없으므로 주로 크래시 로그를 남기는 용도로 사용합니다.
// • try-catch (기존 코드): Application.Run()이 본격적으로 메시지 루프를 돌기 직전, 즉 new ImageCompressor()나 new FormManager() 생성자에서 발생하는 초기화 예외를 잡는 용도로 여전히 유효합니다.