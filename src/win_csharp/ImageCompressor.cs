// ImageCompressor v0.3.0 update 261224
// https://github.com/Noksek2/ImageCompressor
// MIT License (I don't care License but please help me)


using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
//using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using System.Xml.Schema;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ImageCompressor
{


    enum ImageInfoType : int
    {
        ImageId = 0,
        ImageW = 1,
        ImageH = 2,
        ImageFormType = 3,
    };
    enum ConvOptionType : int
    {
       IsRatio,
       NumWidth,
       NumHeight,
       FlipMode,
       RotationMode,
       StretchMode,
       BGColorR,
        BGColorG,
        BGColorB,
       FormatMode,
       NumQuality
    };
    enum PathOptionType : int
    {
        SaveMode = 0,
        SavePathText = 1,
        IsOutputFolder = 2,
        OutputFolderName = 3,
        IsSuffix = 4,
        SuffixName = 5,
        IsOverwrite = 6,
        IsDeleteOrigin = 7,
    };
    
    public partial class ImageCompressor : Form
    {
        private readonly System.Windows.Forms.Timer _memoryTimer = new System.Windows.Forms.Timer();
        long procTime = 0L;
        public static Dictionary<int, IMCData> imcDataTable = new Dictionary<int, IMCData>();

        public static IMCData defaultIMCData = new IMCData();

        Dictionary<string, int> pathIDTable = new Dictionary<string, int>();
        IMCUIStateCheker uiStateChecker;
        public static string defaultPathInfoText;
        public static string defaultConvInfoText;
        int failedOptionCount = 0;
        int bitmapIDCount = 0;

        //Controls will be disabled when convert starts, or error, etc.
        //So I needs control list.

        static public Dictionary<string, IMCData> Fuck = new Dictionary<string, IMCData>();
        static public void ChangeIMCDataTable(int ID, IMCConvInfoData conv, IMCPathInfoData path)
        {
            IMCData data;
            ImageCompressor.imcDataTable.TryGetValue(ID, out data);
            data.convInfo = conv;
            data.pathInfo = path;
        }

        
        bool isRotateFlipFirst = false;

        ImageList thumbImages = new ImageList
        {
            ImageSize = new Size(24, 24),
            ColorDepth = ColorDepth.Depth32Bit
        };
        public ImageCompressor()
        {
            InitializeComponent();
        }
        private void ImageConvert_Load(object sender, EventArgs e)
        {
            comboStretch.SelectedIndex = 0;
            comboRotation.SelectedIndex = 0;
            comboFlip.SelectedIndex = 0;
            buttonBg.BackColor = Color.White;
            listViewImages.SmallImageList = thumbImages;
            //add controls to unable/show
            InitOptions();
            InitActControlls();
            InitToolTip();
            InitClock();
            
        }
        void InitOptions()
        {
            IMCPathInfoData defaultPathInfo = new IMCPathInfoData()
            {
                isOutputFolder = true,
                isSuffix = false,
                isOverwrite = false,
                isDeleteOrigin = false,
                isPathMode = false,
                outputFolder = "res",
                savePath = "",
                resSuffix = "",
            };
            IMCConvInfoData defaultConvInfo = new IMCConvInfoData()
            {
                flipMode = 0,
                rotateMode = 0,
                isStretchMode = false,
                bgColor = Color.FromArgb(0, 0, 0),
                isSizeMode = false,
                resW = 100,
                resH = 100,
                formType = IMCFormatType.Jpg,
                quality = 90,
            };
            defaultIMCData.pathInfo = defaultPathInfo;
            defaultIMCData.convInfo = defaultConvInfo;
            defaultPathInfoText = defaultPathInfo.MakeText();
            defaultConvInfoText = defaultConvInfo.MakeText();
        }
        private readonly string _msg = new string(' ', 512);   // 전용 버퍼
        private void UpdateMemoryLabel()
        {
            //UpdateDebug(workingSetMb, gcMb);
            //unsafe
            //{
            //    fixed(char*p = labelDebugMsgStr)
            //    {
            //        
            //    }
            //}

            //(update 261225, by devpolar)
            procTime += 1L;
            using (var proc = Process.GetCurrentProcess())
            {
                double workingSetMb = proc.WorkingSet64 / (1024.0 * 1024.0);
                double heapMb = GC.GetTotalMemory(false) / (1024.0 * 1024.0);

                this.labelDebugMsg.Text = $"Time:{procTime / 60:00}:{procTime % 60:00} | Memory:{workingSetMb:F1}MB, (Heap: {heapMb:F1} MB), defConvOptText {defaultConvInfoText}, defPathOptText {defaultPathInfoText}";
                Debug.WriteLine(this.labelDebugMsg.Text);


                if (procTime % 15L == 0L && heapMb >= 8)
                {
                    GCManager.CheckMemory();
                }
            }

            //Debug.WriteLine($"Time:{procTime / 60:00}:{procTime % 60:00} | defConvOptText {this.defaultConvOptText}, defPathOptText {this.defaultPathOptText}");
        }


        //private unsafe void UpdateDebug(double workingSetMb, double gcMb)
        //{
        //    fixed (char* buf = _msg)
        //    fixed (char* conv = defaultConvOptText)
        //    fixed (char* path = defaultPathOptText)
        //    {
        //        int n = C._snwprintf(buf, (IntPtr)(_msg.Length - 1),
        //            "Memory:%.1fMB, (GC: %.1f MB), defConvOptText %s, defPathOptText %s",
        //            __arglist(workingSetMb, gcMb, (IntPtr)conv, (IntPtr)path));
        //
        //        if (n < 0) n = _msg.Length - 1;                  // 넘치면 잘린 상태로 사용
        //        for (int i = n; i < _msg.Length; i++) buf[i] = ' ';  // 남은 칸 정리
        //    }
        //
        //    labelDebugMsg.Text = _msg;
        //    labelDebugMsg.Invalidate();
        //}
        void InitClock()
        {
            _memoryTimer.Interval = 1000; // 1초마다 갱신
            _memoryTimer.Tick += (_, __) => UpdateMemoryLabel();
            _memoryTimer.Start();
        }
       
        void InitActControlls()
        {
            Control[] actControls = new Control[(int)IMCUIIndex.MaxCount];

            actControls[(int)IMCUIIndex.LabelPercentW] = labelPercentW;
            actControls[(int)IMCUIIndex.LabelPercentH] = labelPercentH;
            actControls[(int)IMCUIIndex.LabelImgInfo] = labelImgInfo;
            actControls[(int)IMCUIIndex.LabelImagePath] = labelImagePath;


            actControls[(int)IMCUIIndex.ComboFormat] = comboImageFormat;
            actControls[(int)IMCUIIndex.ComboRotate] = comboRotation;
            actControls[(int)IMCUIIndex.ComboFlip] = comboFlip;
            actControls[(int)IMCUIIndex.ComboStretch] = comboStretch;
            

            actControls[(int)IMCUIIndex.NumscrollQuality] = numscrollQuality;
            
            actControls[(int)IMCUIIndex.NumscrollImageW] = numscrollImageW;
            actControls[(int)IMCUIIndex.NumscrollImageH] = numscrollImageH;
            actControls[(int)IMCUIIndex.NumscrollRatioW] = numscrollRatioW;
            actControls[(int)IMCUIIndex.NumscrollRatioH] = numscrollRatioH;


            actControls[(int)IMCUIIndex.RadioRatio] = radioRatio;
            actControls[(int)IMCUIIndex.RadioSize] = radioSize;

            actControls[(int)IMCUIIndex.TextboxPath] = textboxPath;
            actControls[(int)IMCUIIndex.TextboxOutputFolder] = textboxOutputFolder;
            actControls[(int)IMCUIIndex.TextboxSuffix] = textboxSuffix;


            actControls[(int)IMCUIIndex.ButtonSetPath] = buttonSetPath;
            actControls[(int)IMCUIIndex.ButtonSaveMode] = buttonSaveMode;

            actControls[(int)IMCUIIndex.ButtonClearMessage] = buttonClearMessage;
            actControls[(int)IMCUIIndex.ButtonProgramInfo] = buttonProgramInfo;
            actControls[(int)IMCUIIndex.ButtonCheckUpdate] = buttonCheckUpdate;
            actControls[(int)IMCUIIndex.ButtonConvert] = buttonConvert;
            actControls[(int)IMCUIIndex.ButtonOptionOpenClose] = buttonOptionOpenClose;
            actControls[(int)IMCUIIndex.ButtonAddImages] = buttonAddImages;
            actControls[(int)IMCUIIndex.ButtonDeleteImages] = buttonDeleteImages;

            actControls[(int)IMCUIIndex.ButtonBg] = buttonBg;

            actControls[(int)IMCUIIndex.CheckboxOverwrite] = checkboxOverwrite;
            actControls[(int)IMCUIIndex.CheckboxOutputFolder] = checkboxOutputFolder;
            actControls[(int)IMCUIIndex.CheckboxSuffix] = checkboxSuffix;
            actControls[(int)IMCUIIndex.CheckboxDeleteOrg] = checkboxDeleteOrg;

            actControls[(int)IMCUIIndex.ListViewImages] = listViewImages;
            actControls[(int)IMCUIIndex.PictureSample] = pictureSample;

            actControls[(int)IMCUIIndex.GroupImageOption] = groupImageOption;
            actControls[(int)IMCUIIndex.GroupMessageOption] = groupMessageOption;
            actControls[(int)IMCUIIndex.GroupPathOption] = groupPathOption;

            uiStateChecker = new IMCUIStateCheker(this, actControls);
            uiStateChecker.UpdateState(IMCUIState.SetDefaultOption);

        }
        void InitToolTip()
        {
            var toolTip = new System.Windows.Forms.ToolTip
            {
                ToolTipTitle = "Info",
                InitialDelay = 500,   // 마우스를 올린 후 나타나기까지 대기 시간 (ms)
                AutoPopDelay = 3000,  // 표시 유지 시간 (ms)
                ReshowDelay = 200,    // 다른 컨트롤로 이동 시 다시 나타나는 시간 (ms)
                IsBalloon = true      // 말풍선 모양 사용 여부
            };

            //2. 저장 경로 옵션 (Save & Path Options)
            //
            //• path option: Configure output save path
            //• save mode: Choose where to save converted files
            //	• auto: Save relative to each source image's folder
            //	• path: Save all files to a single specified folder
            //• output folder: Name of the folder created for converted images (valid characters only). In Auto mode, this folder is created inside each image's original directory.
            //	• 더 짧게 쓸 때: Output folder name (alphanumeric/identifier format only). Created inside each source folder when using Auto mode.
            //• suffix: Text added to the end of converted filenames (예: image → image_converted)
            //
            //3. 알림 메시지 옵션 (Message Options)
            //
            //• message option: Set notification level
            //	• show all: Show all messages (both success and errors)
            //	• only error: Show error messages only
            //	• none: Do not show any messages (또는 Disable notifications)

            toolTip.SetToolTip(labelFormat, "Set Result Format (.png, .jpeg, .bmp, .webp, .ico).");

            toolTip.SetToolTip(labelRotation, "Set Rotation(0, 90, 180, 270 deg) of Image");
            toolTip.SetToolTip(labelQuality, "Set Quality(55~98) of Image - for jpeg.\r\n85~92 Recommended.");
            toolTip.SetToolTip(labelFlip, "Set Flip Mode(None, X, Y)");
            toolTip.SetToolTip(comboFlip, "Set Flip Mode(None, X, Y)");

            toolTip.SetToolTip(groupRatioSize, "Image Size Option");

            //toolTip.SetToolTip(labelStretch, "Set Fill Mode\r\nNone: Keep original size \r\n• Fill: Stretch(Fill) to fit target size");
            toolTip.SetToolTip(labelBGColor, "Fill Background color for empty margins");
            toolTip.SetToolTip(buttonBg, "Fill Background color for empty margins");
            toolTip.SetToolTip(radioRatio, "Set aspect ratio (original ratio = 100%)");
            toolTip.SetToolTip(radioSize, "Set custom pixel size (width x height)");

            toolTip.SetToolTip(groupPathOption, "Configure option of save/output path");
            toolTip.SetToolTip(labelSaveMode, "Choose a mode where to save converted image files");
            toolTip.SetToolTip(buttonSaveMode, "Auto : Save relative to each source image's folder\r\npath: Save all files to a single specified folder");

            toolTip.SetToolTip(checkboxOutputFolder, "Output folder name (alphanumeric/identifier format only). \r\nCreated inside each source folder when using Auto mode.");
            toolTip.SetToolTip(checkboxSuffix, "Text added to the end of converted filenames (ex: image -> image_copy)");

            toolTip.SetToolTip(groupMessageOption, "Set Message Option\r\n"
             + "show all: Show all messages (both success and errors)\r\n"
             + "only error: Show error messages only\r\n"
             + "none: Disable messages\r\n");

            //toolTip.SetToolTip(checkRotateFirst, "Apply Rotation first, then Flip\r\n");

        }

        bool ProcConvertImage(int ID, IMCData data, out string resMsg) //, string path, string newfile, string orgext)
        {
            var fileFullPath = data.imgInfo.bmpPath;
            string newPath;
            string newFullPath;

            IMCImageConverter.SetFromPathInfo(data, fileFullPath, out newPath, out newFullPath);

            if (!Directory.Exists(newPath))
            {
                try { Directory.CreateDirectory(newPath); }
                catch (Exception ex)
                {
                    resMsg = ($"Failed to create directory \"{newPath}\"!! \r\n");
                    return false;
                }
            }

            else if (!data.pathInfo.isOverwrite)
            {
                if (System.IO.File.Exists(newFullPath))
                {
                    resMsg = ($"The file name is duplicated!! \r\n");
                    return false;
                }
            }

            SetLabelProgress($" Converting ... \r\n");
            try
            {

                IMCImageConverter.ConvertImage(ID, imcDataTable[ID], fileFullPath, newFullPath);
                //img.Save(path + newfile,System.Drawing.Imaging.ImageFormat.Jpeg);

            }
            catch (Exception ex)
            {
                //label1.Text += "!! Failed to open \"" + file + "\"!!\n";
                if (radioMsgshow.Checked || radioMsgerror.Checked)
                {
                    resMsg = ($"Failed to save | msg : \"({ex.Message})\"\r\n");
                }
                else
                {
                    resMsg = string.Empty;
                }
                return false;
            }
            resMsg = ($" Success! \r\n");
            return true;
        }
        void StartConvertImages() //변환할 파일들, Drop 여부
        {
            uiStateChecker.UpdateState(IMCUIState.Convert);
            ProcessProgressBar(0);
            int total = imcDataTable.Count;
            if (total == 0) //Well never 
            {
                AppendAndSetMessage("[Error] No Files :(\r\n");
                uiStateChecker.UpdateState(IMCUIState.FinishConvert);
                return;
            }

            int suc = 0, fai = 0; //success count, failed count
            int nowCnt = 0;
            //if (buttonSaveMode.Text != "Auto")
            //    AppendTextMsg("[Log] Located in \"" + textboxPath.Text + "\"\r\n");


            foreach (var imcDataPair in imcDataTable)
            {
                nowCnt = suc + fai;
                ProcessProgressBar((int)((float)(nowCnt) / (float)total * 100.0f));
                AppendTextMsg($"[{nowCnt}/{total}]\"{imcDataPair.Value.imgInfo.bmpPath}\" : ");
                string resMsg;
                if (ProcConvertImage(imcDataPair.Key, imcDataPair.Value, out resMsg))
                {
                    suc += 1;
                }
                else
                {
                    fai -= 1;
                }
                AppendAndSetMessage(resMsg);
            }
            ProcessProgressBar(0);
            SetLabelProgress("Converting Finished!");
            AppendTextMsg($"[Result] Success:{suc} Failed:{fai} Total:{total} \r\n\r\n");

            uiStateChecker.UpdateState(IMCUIState.FinishConvert);
        }


        //SwapRGBChannel For WEBP (ARGB <-> RGBA)
        bool IsAllowToConvert()
        {
            //1. Check if Button1=ConvertButton is Enabled
            //2. Auto Mode -> Path text != null
            //3. output textBox should be [a-zA-Z0-9]+

            if (!buttonConvert.Enabled)
            {
                textboxConvMessage.Text = "[Error] Invalid Error, Maybe You should check Image Format options. or I dont know. \r\n";
                return false;
            }

            if (buttonSaveMode.Text != "Auto")
            {
                //no Automode(=Path Mode), no path
                if (textboxPath.Text == "")
                {
                    textboxConvMessage.Text = "[Error] Set the path to save the images\r\n"; return false;
                }
            }
            if (checkboxOutputFolder.Checked)
            {
                //match output path regex
                if (!Regex.IsMatch(textboxOutputFolder.Text, @"[_a-zA-Z0-9]+$"))
                {
                    textboxConvMessage.Text = $"[Error] Invalid output folder name:\"{textboxOutputFolder.Text}\" Pattern : [_a-zA-Z0-9]+\r\n"; return false;
                }
            }
            return true;
        }
        bool OpenImagesFromDialog(out string[] fileNames)
        {
            fileNames = null;
            var dlg = new OpenFileDialog();
            dlg.Multiselect = true;
            dlg.Filter = "All Image Files(*.jpg,*.jpeg,*.bmp,*.png,*.webp,*.ico)" +
                "|*.jpg;*.jpeg;*.png;*.bmp;*.webp;*.ico" +
                "|jpg files(*.jpg, *.jpeg)|*.jpg;*.jpeg" +
                "|png files(*.png)|*.png" +
                "|bmp files(*.bmp)|*.bmp" +
                "|webp files(*.webp)|*.webp" +
                "|ico files(*.ico)|*.ico";

            if (dlg.ShowDialog() != DialogResult.OK)
                return false;

            fileNames = dlg.FileNames;
            return true;
        }

        void AppendTextMsg(string s)
        {
            Action e = () =>
            {
                textboxConvMessage.AppendText(s);
                textboxConvMessage.SelectionStart = textboxConvMessage.Text.Length;
                textboxConvMessage.ScrollToCaret();
            };
            if (textboxConvMessage.InvokeRequired)
            {
                textboxConvMessage.Invoke(new MethodInvoker(e));
            }
            else
            {
                e();
            }
        }
        void SetLabelProgress(string s)
        {
            Action el = () =>
            {
                labelProgress.Text = s;
            };
            if (labelProgress.InvokeRequired)
            {
                labelProgress.Invoke(el);
            }
            else el();
        }
        void AppendAndSetMessage(string s)
        {
            AppendTextMsg(s);
            SetLabelProgress(s);
        }
        void ProcessProgressBar(int data)
        {
            Action e = () =>
            {
                progbarConv.Value = data;
            };
            if (progbarConv.InvokeRequired)
                progbarConv.Invoke(new MethodInvoker(e));
            else e();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            var newform = new InfoForm();
            newform.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textboxConvMessage.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var folddlg = new FolderBrowserDialog();
            if (folddlg.ShowDialog() == DialogResult.OK)
            {
                textboxPath.Text = folddlg.SelectedPath;
                var c = textboxPath.Text[textboxPath.Text.Length - 1];
                if (c != '\\' || c != '/') textboxPath.Text += '\\';
            }
        }

        private void buttonSaveMode_Click(object sender, EventArgs e)
        {
            if (buttonSaveMode.Text == "Auto") buttonSaveMode.Text = "Path";
            else buttonSaveMode.Text = "Auto";

            if (buttonSaveMode.Text == "Auto")
            {
                buttonSetPath.Enabled = false;
                textboxPath.Enabled = false;
                //checkBoxFolder.Checked = true;
                //checkBoxFolder.Enabled = false;
            }
            else
            {
                buttonSetPath.Enabled = true;
                textboxPath.Enabled = true;
                //checkBoxFolder.Checked = true;
                //checkBoxFolder.Enabled = true;
            }
        }

        private void ConvertImagesAsync()
        {
            Task.Run(
                    () =>
                    {
                        try
                        {
                            StartConvertImages();
                        }
                        catch (Exception ex)
                        {
                            this.Invoke(
                                (MethodInvoker)(() => { StartConvertImages(); })
                            );
                        }
                    }
                );

        }

        private void ImageConvert_DragEnter(object sender, DragEventArgs e)
        {
            if (uiStateChecker.State == IMCUIState.View)
            {
                e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ?
                DragDropEffects.All : DragDropEffects.None;
            }
        }
        private void ImageConvert_DragDrop(object sender, DragEventArgs e)
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (uiStateChecker.State == IMCUIState.View)
            {
                foreach (var path in paths)
                {
                    AppendImageInListView(path);
                }

                uiStateChecker.ProcessUI(IMCUIIndex.ButtonAddImages);
            }


            //if (IsAllowToConvert())
            //{
            //    //ConvertImages(files, true);
            //    ConvertImagesAsync(files, true);
            //}
        }

        private void radioRatio_CheckedChanged(object sender, EventArgs e)
        {
            uiStateChecker.ProcessUI(IMCUIIndex.RadioRatio);
            
        }

        private void radioSize_CheckedChanged(object sender, EventArgs e)
        {
            uiStateChecker.ProcessUI(IMCUIIndex.RadioSize);
        }

        private void numericScroll_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        //only identifier
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!('A' <= e.KeyChar && e.KeyChar <= 'Z') && !('a' <= e.KeyChar && e.KeyChar <= 'z')
                && !('0' <= e.KeyChar && e.KeyChar <= '9') && e.KeyChar != 8 && e.KeyChar != '_'
                ) e.Handled = true;
        }

        private void checkBoxFolder_CheckedChanged(object sender, EventArgs e)
        {
            textboxOutputFolder.Enabled = checkboxOutputFolder.Checked;
        }

        private void checkBoxDelorg_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxDeleteOrg.Checked)
                if (MessageBox.Show("Warning! Your files will be erased. Is it okay?", "Caution", MessageBoxButtons.YesNo)
                    == DialogResult.No)
                    checkboxDeleteOrg.Checked = false;
        }

        private void checkBox_suffix_CheckedChanged(object sender, EventArgs e)
        {
            textboxSuffix.Enabled = checkboxSuffix.Checked;
        }

        private void checkBoxOverwrite_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxOverwrite.Checked)
                if (MessageBox.Show("Warning! Your files will be erased. Is it okay?", "Caution", MessageBoxButtons.YesNo)
                    == DialogResult.No)
                    checkboxOverwrite.Checked = false;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //Set Bgcolor in Scratch mode
        private void button4_Click_1(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                buttonBg.BackColor = colorDialog1.Color;
            }
        }

        private void comboRotation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //when private repo,
        //_httpClient.DefaultRequestHeaders.Authorization = 
        //new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "YOUR_GITHUB_TOKEN");
        private void buttonCheckUpdate_Click(object sender, EventArgs e)
        {
            StartUpdateCheck();
            
        }
        public async void StartUpdateCheck()
        {
            uiStateChecker.DisableUI();
            try
            {
                await UpdateChecker.CheckLatestTagFromRepo("Noksek2", "ImageCompressor", "0.3.0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update Check Failed: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            uiStateChecker.EnableUI();
            this.buttonCheckUpdate.Enabled = false;
        }
        public class UpdateChecker
        {

            private static readonly HttpClient client = new HttpClient();

            public static async Task<string> GetLatestTagFromRepo(string owner, string repo)
            {
                // GitHub API should use User-Agent header, or 403 Forbidden returned. : (
                client.DefaultRequestHeaders.UserAgent.ParseAdd("MyCSharpApp-UpdateChecker");

                string url = $"https://github.com/{owner}/{repo}/releases/latest";
                //read header;
                using HttpResponseMessage response
                    = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                Uri? resultUri = response.RequestMessage?.RequestUri;
                if (resultUri != null)
                {
                    string path = resultUri.AbsolutePath;
                    string resTag = path.Substring(path.LastIndexOf('/') + 1);
                    return resTag;
                }
                return string.Empty;
            }
            public static async Task CheckLatestTagFromRepo(string owner, string repo, string tag)
            {
                var latestTagText = await UpdateChecker.GetLatestTagFromRepo(owner, repo);

                Version latestVersion = new Version(latestTagText.TrimStart('v', 'V'));
                Version currentVersion = new Version(tag);

                //CheckForUpdateAsync
                if (latestVersion > currentVersion)
                {
                    MessageBox.Show($"New Update Available! {currentVersion} -> {latestVersion}");
                    //Console.WriteLine($"Download Page: {releaseUrl}");
                }
                else if (latestVersion < currentVersion)
                {
                    Console.WriteLine($"New Update Available! ({currentVersion} -> {latestVersion})");
                    MessageBox.Show($"Test mode, Repo Not Updated Yet curr:v({tag}), late:v({latestVersion})");
                }
                else
                {
                    MessageBox.Show($"It's Already updated. v{tag}");
                }
            }
        }

        private void buttonCopyMsg_Click(object sender, EventArgs e)
        {
            if (textboxConvMessage.Text.Length > 0)
                Clipboard.SetText(textboxConvMessage.Text);
        }

        private void buttonSaveMsg_Click(object sender, EventArgs e)
        {
            if (textboxConvMessage.Text.Length == 0)
                return;

            var dlg = new SaveFileDialog();
            dlg.DefaultExt = "txt";
            dlg.AddExtension = true;
            dlg.Filter = "Text File (*.txt)|*.txt";
            dlg.FileName = $"Log{DateTime.Now:yyyyMMddHHmmss}.txt";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.File.WriteAllText(dlg.FileName, textboxConvMessage.Text, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Something wrong with saving Log File \"{dlg.FileName}\"!\r\nMessage : {ex.Message}");
                }
            }
        }

        private void buttonExText_Click(object sender, EventArgs e)
        {
            System.IO.File.WriteAllText("e:/wehaha/shit.txt", string.Empty);
            //throw new Exception("Shit");
        }


        private void buttonOptionSwitch_Click(object sender, EventArgs e)
        {
            Point bufPoint = groupRotateFlip.Location;
            groupRotateFlip.Location = groupRatioSize.Location;
            groupRatioSize.Location = bufPoint;

            isRotateFlipFirst = (groupRotateFlip.Location.X < groupRatioSize.Location.X);
        }


        public void MakeTextFromControls(out string convOptText, out string pathOptText)
        {
            //RatioSize{0:ratio/1:custom, W, H} 
            if (radioSize.Checked)
            {
                convOptText = $"1,{numscrollImageW.Value},{numscrollImageH.Value},";
            }
            else
            {
                convOptText = $"0,{numscrollRatioW.Value},{numscrollRatioH.Value},";
            }
            //RotateFlip{none:0/x:1/y:2, 0:0deg/1:90deg/2:180deg/3:270deg}
            //
            convOptText += $"{comboFlip.SelectedIndex},{comboRotation.SelectedIndex},"
                + $"{comboStretch.SelectedIndex},"
                + $"{buttonBg.BackColor.R},{buttonBg.BackColor.G},{buttonBg.BackColor.B},"
                + $"{comboImageFormat.SelectedIndex},{numscrollQuality.Value}";
            //PathOption{0:Auto/1:Path, }
            pathOptText = $"{(buttonSaveMode.Text == "Auto" ? 0 : 1)},"
                + $"{(buttonSaveMode.Text == "Auto" ? "" : textboxPath.Text)},"
                + $"{(checkboxOutputFolder.Checked ? 1 : 0)},{textboxOutputFolder.Text},"
                + $"{(checkboxSuffix.Checked ? 1 : 0)},{textboxSuffix.Text},"
                + $"{(checkboxOverwrite.Checked ? 1 : 0)},{(checkboxDeleteOrg.Checked ? 1 : 0)}"
                ;
        }

        public void MakeDefaultDataFromControls()
        {
            MakeConvInfoDataFromControls(out defaultIMCData.convInfo);
            MakePathInfoDataFromControls(out defaultIMCData.pathInfo);

            defaultPathInfoText = defaultIMCData.pathInfo.MakeText();
            defaultConvInfoText = defaultIMCData.convInfo.MakeText();
        }
        public void MakeConvInfoDataFromControls(out IMCConvInfoData conv)
        {
            //RatioSize{0:ratio/1:custom, W, H} 
            if (radioSize.Checked)
            {

                conv.isSizeMode = true;
                conv.resW = (int)numscrollImageW.Value;
                conv.resH = (int)numscrollImageH.Value;
            }
            else
            {

                conv.isSizeMode = false;
                conv.resW = (int)numscrollRatioW.Value;
                conv.resH = (int)numscrollRatioH.Value;
            }
            //RotateFlip{none:0/x:1/y:2, 0:0deg/1:90deg/2:180deg/3:270deg}
            //
            conv.flipMode = comboFlip.SelectedIndex;
            conv.rotateMode = comboRotation.SelectedIndex;
            conv.isStretchMode = comboStretch.SelectedIndex == 0 ? false : true;
            conv.bgColor = buttonBg.BackColor;

            conv.formType = (IMCFormatType)comboImageFormat.SelectedIndex;
            conv.quality = (int)numscrollQuality.Value;
        }
        public void MakePathInfoDataFromControls(out IMCPathInfoData path)
        {
            //PathOption{0:Auto/1:Path, }
            path.isPathMode = buttonSaveMode.Text == "Auto";
            path.isOutputFolder = checkboxOutputFolder.Checked;
            path.isSuffix = checkboxSuffix.Checked;
            path.isOverwrite = checkboxOverwrite.Checked;
            path.isDeleteOrigin = checkboxDeleteOrg.Checked;
            path.resSuffix = textboxSuffix.Text;
            path.outputFolder = textboxOutputFolder.Text;
            path.savePath = textboxPath.Text;

        }
        IMCData MakeIMCDataFrom(string path, int ID, int W, int H, IMCFormatType formType)
        {
            IMCData data = new IMCData();
            data.imgInfo = IMCImageInfoData.New(path, ID, W, H, formType);
            MakePathInfoDataFromControls(out data.pathInfo);
            MakeConvInfoDataFromControls(out data.convInfo);
            return data;
        }
        bool AppendOptionInListView()
        {
            var subitems = listViewImages.SelectedItems[0].SubItems;
            int id = int.Parse(subitems[(int)IMCColumType.ID].Text);

            //MakeTextFromControls(out convOptText, out pathOptText);
            subitems[(int)IMCColumType.ConvOption].Text = imcDataTable[id].convInfo.MakeText();
            subitems[(int)IMCColumType.PathOption].Text = imcDataTable[id].pathInfo.MakeText();
            return true;
        }
        bool AppendImageInListView(string path)
        {
            int ID = pathIDTable.GetValueOrDefault(path, -1);
            if (ID != -1)
            {
                return false;
            }
            string ext = path.Substring(path.LastIndexOf('.') + 1);

            IMCFormatType formType = IMCImageFormatChecker.GetDecoderFormatType(ext);
            if (formType == IMCFormatType.Invalid)
            {
                return false;
            }
            try
            {
                using (Bitmap bmp = new Bitmap(path))
                {
                    using (Bitmap thumb = new Bitmap(32, 32))
                    {

                        using (var g = Graphics.FromImage(thumb))
                        {
                            g.DrawImage(bmp, 0, 0, 32, 32);
                        }

                        thumbImages.Images.Add("img" + bitmapIDCount, thumb);

                    }
                    //MakeIMCDataFrom(path, bmp.Width, bmp.Height, imgType);
                    IMCImageInfoData imgInfo = IMCImageInfoData.New(path, bitmapIDCount, bmp.Width, bmp.Height, formType);

                    listViewImages.Items.Add(
                        new ListViewItem(
                            new string[] {
                                $"{bitmapIDCount}",
                                path,
                                imgInfo.MakeText(),
                                defaultConvInfoText,
                                defaultPathInfoText,
                            },
                            $"img{bitmapIDCount}"
                        )
                    );

                    imcDataTable.Add(bitmapIDCount, new IMCData { imgInfo = imgInfo, convInfo = defaultIMCData.convInfo, pathInfo = defaultIMCData.pathInfo });
                    pathIDTable.Add(path, bitmapIDCount);
                    bitmapIDCount += 1;


                }
            }

            catch (Exception ex)
            {
                return false;
            }




            return true;
        }


        private void buttonOptionOpenClose_Click(object sender, EventArgs e)
        {
            if (uiStateChecker.State == IMCUIState.View)
            {
                int listSelectedCount = listViewImages.SelectedItems.Count;
                if (listSelectedCount == 1)
                {
                    uiStateChecker.UpdateState(IMCUIState.SetImageOption);

                    failedOptionCount = 0;
                    labelProgress.Text = "";
                }
                else if(listSelectedCount == 0)
                {
                    uiStateChecker.UpdateState(IMCUIState.SetDefaultOption);
                    
                    failedOptionCount = 0;
                    labelProgress.Text = "";
                }
                else
                {
                    labelProgress.Text = "To set option, Select ONE LINE in the List.(" + failedOptionCount + ")";
                    failedOptionCount += 1;
                }
            }
            else if (uiStateChecker.State == IMCUIState.SetDefaultOption) 
            {
                uiStateChecker.UpdateState(IMCUIState.View);
            }
            else if (uiStateChecker.State == IMCUIState.SetImageOption)
            {
                uiStateChecker.UpdateState(IMCUIState.View);
            }
            return; 
            //if (listViewImages.SelectedItems.Count == 1)
            //{
            //
            //    //Current : Setting Option -> Close Option
            //    if (listViewImages.Height < uiStateChecker.OpenOptionHeight)
            //    {
            //        HideUIWhenCloseOption();
            //        AppendOptionInListView();
            //    }
            //    //Current : No Setting -> Open Option
            //    else
            //    {
            //        StartOption();
            //    }
            //    failedOptionCount = 0;
            //    labelProgress.Text = "";
            //}
            //else if (listViewImages.SelectedItems.Count == 0)
            //{
            //    //default option -> view
            //    if (listViewImages.Height < uiStateChecker.OpenOptionHeight)
            //    {
            //        HideUIWhenCloseOption();
            //        MakeDefaultDataFromControls();
            //    }
            //    else
            //    {
            //        StartDefaultOption();
            //    }
            //    
            //}
            //else
            //{
            //
            //    
            //}
        }
        private void buttonAddImages_Click(object sender, EventArgs e)
        {
            string[] paths;
            bool isEnable = false;
            if (OpenImagesFromDialog(out paths))
            {
                foreach (var path in paths)
                {
                    if (AppendImageInListView(path))
                    {
                        isEnable = true;
                    }
                }
                if (isEnable)
                {
                    uiStateChecker.ProcessUI(IMCUIIndex.ButtonAddImages);
                }
            }


            //AppendImageInListView();
        }

        private void buttonDeleteImages_Click(object sender, EventArgs e)
        {
            for (int i = listViewImages.SelectedItems.Count - 1; i >= 0; i--)
            {
                var subitems = listViewImages.SelectedItems[i].SubItems;
                int id = int.Parse(subitems[(int)IMCColumType.ID].Text);
                pathIDTable.Remove(subitems[(int)IMCColumType.Path].Text);

                listViewImages.Items.Remove(listViewImages.SelectedItems[i]);
            }
            uiStateChecker.ProcessUI(IMCUIIndex.ButtonDeleteImages);
        }

        private void listViewImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            uiStateChecker.ProcessUI(IMCUIIndex.ListViewImages);
        }

        private void buttonSetDefault_Click(object sender, EventArgs e)
        {
            if (listViewImages.Enabled)
            {
                for (int i = 0; i < listViewImages.SelectedItems.Count; i++)
                {
                    var items = listViewImages.SelectedItems[i].SubItems;
                    items[(int)IMCColumType.ConvOption].Text = defaultConvInfoText;
                    items[(int)IMCColumType.PathOption].Text = defaultPathInfoText;
                }
            }
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            ConvertImagesAsync();
            //if (!OpenImagesFromDialog(out fileNames)) return;

        }

        private void textboxConvMessage_TextChanged(object sender, EventArgs e)
        {

        }
    }


}
//ImageInfo ID,W,H,Type(0:PNG 1:JPG...)
//ImageOption {R/C,100,100,0} {0/1/2, 0/1/2/3/4} {0/1, 255,255,255} {0/1/2/3/4, 95}
//SaveOption {A/P,0,1,res,0,(1),0,0}



//using System;
//using System.Diagnostics;
//using System.Windows.Forms;
//
//public partial class MainForm : Form
//{
//    private readonly Timer _memoryTimer = new Timer();
//
//    public MainForm()
//    {
//        InitializeComponent();
//
//        _memoryTimer.Interval = 1000; // 1초마다 갱신
//        _memoryTimer.Tick += (_, __) => UpdateMemoryLabel();
//        _memoryTimer.Start();
//
//        UpdateMemoryLabel();
//    }
//
//    private void UpdateMemoryLabel()
//    {
//        using var proc = Process.GetCurrentProcess();
//        double workingSetMb = proc.WorkingSet64 / (1024.0 * 1024.0);
//        double gcMb = GC.GetTotalMemory(false) / (1024.0 * 1024.0);
//
//        lblMemory.Text = $"앱 메모리: {workingSetMb:F1} MB (GC: {gcMb:F1} MB)";
//    }
//}