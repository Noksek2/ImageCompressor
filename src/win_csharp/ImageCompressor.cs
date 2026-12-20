// ImageCompressor v0.2.4 update 261224
// https://github.com/Noksek2/ImageCompressor
// MIT License (I don't care License but please help me)


using System;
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
//using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ImageCompressor
{

    enum IMCColumType : int
    {
        Res = 0,
        Path = 1,
        ImageInfo = 2,
        ConvOption = 3,
        PathOption = 4
    };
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



        //formatStringList
        static readonly string[] formatStrings = { "png", "jpeg", "bmp", "webp" };
        static readonly Dictionary<string, IMCImageFormatType> formatDict = new Dictionary<string, IMCImageFormatType>{
            { "webp", IMCImageFormatType.ToWebp},
            { "png", IMCImageFormatType.ToPng},
            { "jpg", IMCImageFormatType.ToJpg},
            { "jpeg", IMCImageFormatType.ToJpg},
            { "bmp", IMCImageFormatType.ToBmp},
        };
        static readonly ImageCodecInfo[] encoderList = GetAllEncoderInfoToList();

        int failedOptionCount = 0;
        int bitmapIDCount = 0;
        Dictionary<int, Bitmap> bitmapTable = new Dictionary<int, Bitmap>();
        //Controls will be disabled when convert starts, or error, etc.
        //So I needs control list.
        List<Control> actControls;

        UpdateChecker updateChecker;
        string defaultConvOptText = "0,100,100,0,0,0,0,0,0,1,90";

        string defaultPathOptText = "0,,1,res,0,,0,0";
        bool isRotateFlipFirst = false;
        ImageList thumbImages = new ImageList
        {
            ImageSize = new Size(32, 32),
            ColorDepth = ColorDepth.Depth32Bit
        };
        public ImageCompressor()
        {
            InitializeComponent();
            InitControlls();
            //add controls to unable/show
            InitActControlls();
            InitToolTip();
            InitClock();
            StartDefaultOption();
            listViewImages.SmallImageList = thumbImages;
        }
        private void UpdateMemoryLabel()
        {
            using var proc = Process.GetCurrentProcess();
            double workingSetMb = proc.WorkingSet64 / (1024.0 * 1024.0);
            double gcMb = GC.GetTotalMemory(false) / (1024.0 * 1024.0);

            //(update 261225, by devpolar)
            this.labelDebugMsg.Text = $"Memory:{workingSetMb:F1}MB, (GC: {gcMb:F1} MB), "
                + $"defConvOptText {this.defaultConvOptText}, defPathOptText {this.defaultPathOptText}";
        }
        void InitClock()
        {
            _memoryTimer.Interval = 1000; // 1초마다 갱신
            _memoryTimer.Tick += (_, __) => UpdateMemoryLabel();
            _memoryTimer.Start();
        }
        void InitControlls()
        {
            buttonConvert.Enabled = false;
            buttonSetPath.Enabled = false;
            textboxPath.Enabled = false;
            checkboxOutputFolder.Checked = true;

            radioSize.Checked = false;
            numscrollHeight.Enabled = numscrollWidth.Enabled = false;


            listViewImages.FullRowSelect = true;
            listViewImages.GridLines = true;
            listViewImages.Height = 550;
            groupImageOption.Show();
            groupPathOption.Show();

            radioRatio_CheckedChanged(null, null);
        }
        void InitActControlls()
        {
            actControls =
            [
                groupRotateFlip,
                groupPathOption,
                groupMessageOption,
                groupRatioSize,
                groupStretchOption,
                buttonClearMessage,
                buttonProgramInfo,
                buttonCheckUpdate,
                buttonConvert
            ];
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


        void GetFilenameAndPath(out string orgpath, out string newpath, out string filename, string file)
        {

            int pidx = file.LastIndexOf('\\') + 1;

            //Same as
            //for (int i = file.Length - 1; i >= 0; i--)
            //{
            //    if (file[i] == '\\') { pidx = i + 1; break; }
            //}


            orgpath = file.Substring(0, pidx);
            if (buttonSaveMode.Text == "Auto")
                newpath = orgpath;
            else newpath = textboxPath.Text;
            if (checkboxOutputFolder.Checked)
                newpath += textBoxOutputFolder.Text + "\\";
            filename = file.Substring(pidx);
        }
        //orgfile -> filename.ext
        bool GetFilenameExceptFormat(out string filename, out string ext, string orgfile)
        {
            int idx = orgfile.LastIndexOf('.');
            if (idx == -1)
            {
                filename = string.Empty;
                ext = string.Empty;
                return false;
            }
            //for (int i = orgfile.Length - 1; i >= 0; i--)
            //{
            //    if (orgfile[i] == '.') { idx = i; break; }
            //}
            filename = orgfile.Substring(0, idx);
            ext = orgfile.Substring(idx);
            return true;
        }
        void ConvertImage_Save(IMCImageFormatType convType, Bitmap bmp, string newfile)
        {

            //ResType == Webp
            if (convType == IMCImageFormatType.ToWebp)
            {
                WebP.SaveLossy(bmp, newfile, (int)numscrollQuality.Value);
            }
            //Else ResType
            else
            {
                var encodeParas = new EncoderParameters(1);
                var encode = System.Drawing.Imaging.Encoder.Quality;
                var para = new EncoderParameter(encode, (long)numscrollQuality.Value);
                encodeParas.Param[0] = para;

                var info = encoderList[(int)convType];

                bmp.Save(newfile, info, encodeParas);
            }
            bmp.Dispose();
        }
        void ConvertImage_GetSize(Image img, out int width, out int height)
        {
            if (radioRatio.Checked)
            {
                width = (int)(numscrollRatioW.Value * (decimal)img.Width / (decimal)100.0);
                height = (int)(numscrollRatioH.Value * (decimal)img.Height / (decimal)100.0);
            }
            else
            {
                width = (int)numscrollWidth.Value;
                height = (int)numscrollHeight.Value;
            }
        }

        // Size가 먼저고 Rotate가 뒤임. 속으면 안됨.
        void ConvertImage(string path, string newfile, string orgext)
        {
            // adjust : (flip <-> Rotate) -> stretch
            int width = 0, height = 0;
            Bitmap bmp = null;
            IMCImageFormatType convType = (IMCImageFormatType)comboImageFormat.SelectedIndex;
            //bool isRotationFirst = checkRotateFirst.Checked;
            bool isStretchMode = (comboStretch.SelectedIndex == 1);
            RotateFlipType flipType = GetBitmapRotateFlipType(comboRotation.SelectedIndex);
            //IF FILE IS WEBP
            if (String.Compare(orgext, ".webp") == 0)
            {
                bmp = WebP.DecodeWebPToBitmap(path);
                SwapRGBChannel(bmp);

                if (flipType != RotateFlipType.RotateNoneFlipNone)
                {
                    bmp.RotateFlip(flipType);
                }
                ConvertImage_GetSize(bmp, out width, out height);
                if (bmp.Width != width || bmp.Height != height)
                {
                    if (isStretchMode)
                    {
                        Bitmap letterbox = CreateLetterBoxBitmap(bmp, width, height, buttonBg.BackColor);
                        bmp.Dispose();
                        bmp = letterbox;
                    }
                    else
                    {
                        bmp = WebP.ResizeBitmap(bmp, width, height);
                    }
                }
            }
            //IF FILE IS NOT WEBP
            else
            {
                //x/y res: src = 0.1 : 0.3 = 1/10 : 3/10 -> x에 맞추자.
                // 0.3 : 0.1 -> y에 맞추자.
                using (Image img = Image.FromFile(path))
                {
                    Bitmap tbmp = new Bitmap(img);
                    if (flipType != RotateFlipType.RotateNoneFlipNone)
                    {
                        tbmp.RotateFlip(flipType);
                    }
                    ConvertImage_GetSize(tbmp, out width, out height);

                    //var originalFormat = img.PixelFormat;
                    //var targetFormat = (originalFormat == PixelFormat.Format32bppArgb ||
                    //                    originalFormat == PixelFormat.Format64bppArgb ||
                    //                    originalFormat == PixelFormat.Format32bppPArgb)
                    //    ? PixelFormat.Format32bppArgb
                    //    : PixelFormat.Format24bppRgb;


                    if (tbmp.Width != width || tbmp.Height != height)
                    {
                        if (isStretchMode)
                        {
                            bmp = CreateLetterBoxBitmap(tbmp, width, height, buttonBg.BackColor);
                        }
                        else
                        {
                            bmp = new Bitmap(img, new Size(width, height));
                        }
                        tbmp.Dispose();
                    }
                    else
                    {
                        bmp = tbmp;
                    }
                    /*using (var g = Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(img, 0, 0, width, height); // 리사이징하여 그리기
                    }*/
                    // --- 수정 끝 ---
                }
            }

            //last function => rotate??

            if (checkboxDelorg.Checked) // del 체크 -> 지움
            {
                System.IO.File.Delete(path);
            }

            ConvertImage_Save(convType, bmp, newfile);
        }


        private static ImageCodecInfo[] GetAllEncoderInfoToList()
        {
            var allEncodes = ImageCodecInfo.GetImageEncoders();
            ImageCodecInfo[] infos = new ImageCodecInfo[formatStrings.Length];
            for (int i = 0; i < ImageCompressor.formatStrings.Length; i++)
            {
                foreach (var enc in allEncodes)
                {
                    if (enc.MimeType == "image/" + ImageCompressor.formatStrings[i])
                    {
                        infos[i] = enc;
                        break;
                    }

                }
            }
            return infos;
        }
        //SwapRGBChannel For WEBP (ARGB <-> RGBA)
        void SwapRGBChannel(Bitmap bmp)
        {
            // 픽셀 포맷 확인 (주로 24bppRgb, 32bppArgb에서 발생)
            if (bmp.PixelFormat != PixelFormat.Format24bppRgb &&
                bmp.PixelFormat != PixelFormat.Format32bppArgb)
            {
                // 다른 포맷은 일단 보류 (혹은 예외 처리)
                // 8bpp Indexed 등은 팔레트를 수정해야 함
                return;
            }

            int bytesPerPixel = Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
            if (bytesPerPixel < 3) return; // 24비트 미만은 R,G,B가 다 없음

            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, bmp.PixelFormat);

            IntPtr ptr = bmpData.Scan0;
            int byteCount = Math.Abs(bmpData.Stride) * bmp.Height;
            byte[] pixels = new byte[byteCount];
            System.Runtime.InteropServices.Marshal.Copy(ptr, pixels, 0, byteCount);

            // 픽셀 순회 (B-G-R -> R-G-B)
            for (int i = 0; i < byteCount; i += bytesPerPixel)
            {
                byte temp = pixels[i];     // Blue
                pixels[i] = pixels[i + 2]; // Red
                pixels[i + 2] = temp;      // Blue
                                           // (i + 1)은 Green이므로 건드리지 않음
                                           // (i + 3)은 Alpha이므로 건드리지 않음
            }

            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, ptr, byteCount);
            bmp.UnlockBits(bmpData);
        }
        RotateFlipType GetBitmapRotateFlipType(int idx)
        {
            int[] map ={
				// 0,4,6,
				(int)RotateFlipType.RotateNoneFlipNone,
                (int)RotateFlipType.RotateNoneFlipX,
                (int)RotateFlipType.RotateNoneFlipY,
				
				//2,6,4,
                (int)RotateFlipType.Rotate90FlipNone,
                (int)RotateFlipType.Rotate90FlipX,
                (int)RotateFlipType.Rotate90FlipY,
				
                //1,5,7,
				(int)RotateFlipType.Rotate180FlipNone,
                (int)RotateFlipType.Rotate180FlipX,
                (int)RotateFlipType.Rotate180FlipY,

                //3,7,5
				(int)RotateFlipType.Rotate270FlipNone,
                (int)RotateFlipType.Rotate270FlipX,
                (int)RotateFlipType.Rotate270FlipY,
            };
            return (RotateFlipType)map[comboRotation.SelectedIndex * 3 + comboFlip.SelectedIndex];
        }
        Bitmap CreateLetterBoxBitmap(Bitmap srcBmp, int resW, int resH, Color bgColor)
        {
            Bitmap resBmp = new Bitmap(resW, resH, srcBmp.PixelFormat);
            using (Graphics g = Graphics.FromImage(resBmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.Clear(bgColor);

                float ratioX = (float)resW / srcBmp.Width;
                float ratioY = (float)resH / srcBmp.Height;

                float ratio = Math.Min(ratioX, ratioY);

                // 5. 새 크기 계산
                int newW = (int)(srcBmp.Width * ratio);
                int newH = (int)(srcBmp.Height * ratio);

                // 6. 중앙 배치를 위한 시작 좌표(X, Y) 계산
                int posX = (resW - newW) / 2;
                int posY = (resH - newH) / 2;

                // 7. 여백이 있는 도화지 중앙에 원본 이미지 그리기
                g.DrawImage(srcBmp, posX, posY, newW, newH);
            }
            return resBmp;
        }
        private void Convert()
        {
            var convInfo = new IMCConvInfo();

            var szopt = new IMCSizeRatioOption();

            szopt.isRatioMode = radioRatio.Checked;
            if (szopt.isRatioMode)
            {
                szopt.wRatio = (float)numscrollRatioW.Value;
                szopt.hRatio = (float)numscrollRatioH.Value;
            }
            else
            {
                szopt.width = (int)numscrollWidth.Value;
                szopt.height = (int)numscrollHeight.Value;
            }
            convInfo.sizeRatioOption = szopt;

            var imgopt = new IMCImageOption();
            //imgopt.ext = ;
            imgopt.quality = (int)numscrollQuality.Value;

            var imgConv = new ImageConverter(convInfo);
        }
        bool GetNewFileName(string file, out string orgpath, out string newpath, out string newfile, out string ext)
        {
            string orgfile;
            GetFilenameAndPath(out orgpath, out newpath, out orgfile, file);
            if (!GetFilenameExceptFormat(out newfile, out ext, orgfile))
            {
                return false;
            }
            if (checkboxSuffix.Checked)
                newfile += textBoxSuffix.Text;
            newfile += '.';
            newfile += formatStrings[comboImageFormat.SelectedIndex];
            return true;
        }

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
                if (!Regex.IsMatch(textBoxOutputFolder.Text, @"[_a-zA-Z0-9]+$"))
                {
                    textboxConvMessage.Text = $"[Error] Invalid output folder name:\"{textBoxOutputFolder.Text}\" Pattern : [_a-zA-Z0-9]+\r\n"; return false;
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
        bool CheckImgFormat(string ext)
        {
            foreach (var fmt in formatStrings)
            {
                if (String.Compare(ext, "." + fmt) == 0)
                {
                    return true;
                }
            }
            if (String.Compare(ext, ".jpg") == 0)
            {
                return true;
            }
            return false;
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
        void StartConvertImages(string[] fileNames, bool isDrop = false) //변환할 파일들, Drop 여부
        {
            EnableControls(false); // Unable Controls
            ProcessProgressBar(0);
            int total = fileNames.Length;
            if (total == 0) //Well never 
            {
                AppendAndSetMessage("[Error] No Files :(\r\n");
                EnableControls(true); // Unable Controls
            }

            string orgpath, newpath, newfile, ext; //origin file path, new path, ext
            int suc = 0, fai = 0; //success count, failed count

            if (buttonSaveMode.Text != "Auto")
                AppendTextMsg("[Log] Located in \"" + textboxPath.Text + "\"\r\n");


            foreach (var file_ in fileNames)
            {
                int nowCnt = suc + fai + 1;
                ProcessProgressBar((int)((float)(nowCnt) / (float)total * 100.0f));
                string file = file_.ToLower();
                string firstMsg = $"[{nowCnt}/{total}]\"{file}\" : ";
                if (!GetNewFileName(file, out orgpath, out newpath, out newfile, out ext))
                {
                    AppendAndSetMessage($"{firstMsg}Invalid File Name!!\r\n");
                    continue;
                }

                if (isDrop)
                {
                    if (!CheckImgFormat(ext))
                    {
                        AppendAndSetMessage($"{firstMsg}File not supported !!\r\n");
                        fai++;
                        continue;
                    }
                }

                if (Directory.Exists(newpath) == false)
                {
                    try { Directory.CreateDirectory(newpath); }
                    catch (Exception ex)
                    {
                        AppendAndSetMessage($"{firstMsg}Failed to create directory \"{newpath}\"!! \r\n");
                        fai++;
                        continue;
                    }
                }
                else if (checkboxOverwrite.Checked == false)
                {
                    if (System.IO.File.Exists(newpath + newfile))
                    {
                        AppendAndSetMessage($"{firstMsg}The file name is duplicated!! \r\n");
                        fai++;
                        continue;
                    }
                }
                //if (radioMsgshow.Checked)
                SetLabelProgress($"{firstMsg} Converting ... \r\n");
                try
                {
                    ConvertImage(file, newpath + newfile, ext);
                    //img.Save(path + newfile,System.Drawing.Imaging.ImageFormat.Jpeg);
                    AppendTextMsg($"{firstMsg} Success! \r\n");
                    suc += 1;
                }
                catch (Exception ex)
                {
                    //label1.Text += "!! Failed to open \"" + file + "\"!!\n";
                    if (radioMsgshow.Checked || radioMsgerror.Checked)
                        AppendAndSetMessage($"{firstMsg}Failed to save | msg : \"({ex.Message})\"\r\n");
                    fai += 1;
                }
            }
            ProcessProgressBar(0);
            SetLabelProgress("Converting Finished!");
            AppendTextMsg($"[Result] Success:{suc} Failed:{fai} Total:{total} \r\n\r\n");

            EnableControls(true); // Unable Controls
        }

        void EnableControls(bool flag = true) //컨트롤 활성화 여부 (flag)
        {
            for (int i = 0; i < actControls.Count; i++)
            {
                actControls[i].Enabled = flag;
            }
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

        private void ConvertImagesAsync(string[] files, bool isDrop = true)
        {
            Task.Run(
                    () =>
                    {
                        try
                        {
                            StartConvertImages(files, isDrop);
                        }
                        catch (Exception ex)
                        {
                            this.Invoke(
                                (MethodInvoker)(() => { StartConvertImages(files, isDrop); })
                            );
                        }
                    }
                );

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (IsAllowToConvert())
            {
                string[] fileNames;
                if (!OpenImagesFromDialog(out fileNames)) return;
                ConvertImagesAsync(fileNames);
            }
        }

        private void ImageConvert_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ?
                DragDropEffects.All : DragDropEffects.None;
        }
        private void ImageConvert_DragDrop(object sender, DragEventArgs e)
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (listViewImages.Enabled)
            {
                foreach (var path in paths)
                {
                    AppendImageInListView(path);
                }
            }


            //if (IsAllowToConvert())
            //{
            //    //ConvertImages(files, true);
            //    ConvertImagesAsync(files, true);
            //}
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void ImageConvert_Load(object sender, EventArgs e)
        {
            comboStretch.SelectedIndex = 0;
            comboRotation.SelectedIndex = 0;
            comboFlip.SelectedIndex = 0;
            buttonBg.BackColor = Color.White;
        }

        private void radioRatio_CheckedChanged(object sender, EventArgs e)
        {
            labelPercentW.Show();
            labelPercentH.Show();
            numscrollRatioW.Show();
            numscrollRatioH.Show();
            numscrollRatioW.Enabled = numscrollRatioH.Enabled = true;
            numscrollHeight.Enabled = numscrollWidth.Enabled = false;
            numscrollWidth.Hide();
            numscrollHeight.Hide();
        }

        private void radioSize_CheckedChanged(object sender, EventArgs e)
        {
            labelPercentW.Hide();
            labelPercentH.Hide();
            numscrollWidth.Show();
            numscrollHeight.Show();
            numscrollHeight.Enabled = numscrollWidth.Enabled = true;
            numscrollRatioW.Enabled = numscrollRatioH.Enabled = false;
            numscrollRatioW.Hide();
            numscrollRatioH.Hide();
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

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
            textBoxOutputFolder.Enabled = checkboxOutputFolder.Checked;
        }

        private void checkBoxDelorg_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxDelorg.Checked)
                if (MessageBox.Show("Warning! Your files will be erased. Is it okay?", "Caution", MessageBoxButtons.YesNo)
                    == DialogResult.No)
                    checkboxDelorg.Checked = false;
        }

        private void checkBox_suffix_CheckedChanged(object sender, EventArgs e)
        {
            textBoxSuffix.Enabled = checkboxSuffix.Checked;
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
            EnableControls(false);
            try
            {
                await UpdateChecker.CheckLatestTagFromRepo("Noksek2", "ImageCompressor", "0.2.4");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update Check Failed: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            EnableControls(true);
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

        private void checkRotateFirst_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboImageFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonConvert.Enabled = true;
        }

        private void buttonOptionSwitch_Click(object sender, EventArgs e)
        {
            Point bufPoint = groupRotateFlip.Location;
            groupRotateFlip.Location = groupRatioSize.Location;
            groupRatioSize.Location = bufPoint;

            isRotateFlipFirst = (groupRotateFlip.Location.X < groupRatioSize.Location.X);
        }
        void ChangeUIWhenStartOption()
        {
            buttonOptionOpenClose.Text = "Save";
            listViewImages.Height = 110;
            groupImageOption.Show();
            groupPathOption.Show();

            buttonConvert.Enabled = false;
            buttonAddImages.Enabled = false;
            buttonDeleteImages.Enabled = false;
            listViewImages.Enabled = false;
        }
        bool SetControlsFromText(string[] imgInfo, string[] convOpt, string[] pathOpt)
        {

            //0,,1,res,0,,0,0
            //Path Option
            buttonSaveMode.Text = pathOpt[(int)PathOptionType.SaveMode] == "0" ? "Auto" : "Path";
            textboxPath.Text = pathOpt[(int)PathOptionType.SavePathText];
            checkboxOutputFolder.Checked = pathOpt[(int)PathOptionType.IsOutputFolder] == "1";
            textBoxOutputFolder.Text = pathOpt[(int)PathOptionType.OutputFolderName];
            //res pathOpt[3]; 
            checkboxSuffix.Checked = pathOpt[(int)PathOptionType.IsSuffix] == "1";
            textBoxSuffix.Text = pathOpt[(int)PathOptionType.SuffixName];
            checkboxOverwrite.Checked = pathOpt[(int)PathOptionType.IsOverwrite] == "1";
            checkboxDelorg.Checked = pathOpt[(int)PathOptionType.IsDeleteOrigin] == "1";


            if (convOpt[(int)ConvOptionType.IsRatio] == "1") {
                radioRatio.Checked = false;
                radioSize.Checked = true;
            }
            else
            {
                radioRatio.Checked = true;
                radioSize.Checked = false;
            }
                int numW = int.Parse(convOpt[(int)ConvOptionType.NumWidth]);
            int numH= int.Parse(convOpt[(int)ConvOptionType.NumHeight]);

            if (radioRatio.Checked)
            {
                numscrollRatioW.Value = numW;
                numscrollRatioH.Value = numH;
            }
            else
            {
                numscrollWidth.Value = numW;
                numscrollHeight.Value = numH;
            }
            
            comboFlip.SelectedIndex = int.Parse(convOpt[(int)ConvOptionType.FlipMode]);
            comboRotation.SelectedIndex = int.Parse(convOpt[(int)ConvOptionType.RotationMode]);

            comboStretch.SelectedIndex = int.Parse(convOpt[(int)ConvOptionType.StretchMode]);
            buttonBg.BackColor = Color.FromArgb(255,
                int.Parse(convOpt[(int)ConvOptionType.BGColorR]),
                int.Parse(convOpt[(int)ConvOptionType.BGColorG]),
                int.Parse(convOpt[(int)ConvOptionType.BGColorB]));

            comboImageFormat.SelectedIndex = int.Parse(convOpt[(int)ConvOptionType.FormatMode]);
            numscrollQuality.Value= int.Parse(convOpt[(int)ConvOptionType.NumQuality]);
            //
            return true;
        }
        void StartOption()
        {

            var items = listViewImages.Items[listViewImages.SelectedIndices[0]].SubItems;
            string[] imgInfo = items[2].Text.Split(',');
            string[] convOpt = items[3].Text.Split(',');
            string[] pathOpt = items[4].Text.Split(',');

            if (SetControlsFromText(imgInfo, convOpt, pathOpt))
            {
                ChangeUIWhenStartOption();
            }
        }
        void StartDefaultOption()
        {
            if (SetControlsFromText(null, defaultConvOptText.Split(','), defaultPathOptText.Split(',')))
            {
                ChangeUIWhenStartOption();
            }
        }
        void MakeTextFromControls(out string convOptText, out string pathOptText)
        {
            //RatioSize{0:ratio/1:custom, W, H} 
            if (radioSize.Checked)
            {
                convOptText = $"1,{numscrollWidth.Value},{numscrollHeight.Value},";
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
                + $"{(checkboxOutputFolder.Checked ? 1 : 0)},{textBoxOutputFolder.Text},"
                + $"{(checkboxSuffix.Checked ? 1 : 0)},{textBoxSuffix.Text},"
                + $"{(checkboxOverwrite.Checked ? 1 : 0)},{(checkboxDelorg.Checked ? 1 : 0)}"
                ;

        }
        void HideUIWhenClostOption()
        {
            listViewImages.Enabled = true;
            buttonOptionOpenClose.Text = listViewImages.SelectedItems.Count == 0 ? "Default Opt" : "Option";
            listViewImages.Height = 550;
            groupImageOption.Hide();
            groupPathOption.Hide();

            //buttonConvert.Enabled = true;
            buttonAddImages.Enabled = true;
            buttonDeleteImages.Enabled = true;
        }
        bool AppendOptionInListView()
        {

            var subitems = listViewImages.SelectedItems[0].SubItems;

            string convOptText;
            string pathOptText;
            MakeTextFromControls(out convOptText, out pathOptText);
            subitems[3].Text = convOptText;
            subitems[4].Text = pathOptText;
            return true;
        }
        bool AppendImageInListView(string path)
        {
            string ext = path.Substring(path.LastIndexOf('.') + 1);

            if (!CheckImgFormat("." + ext))
            {
                return false;
            }
            Bitmap bmp;
            try
            {
                bmp = new Bitmap(path);

               
            }
            catch (Exception ex)
            {
                return false;
            }

            bitmapTable.Add(bitmapIDCount, bmp);

            using (Bitmap thumb = new Bitmap(32, 32))
            {


                using (var g = Graphics.FromImage(thumb))
                {
                    g.DrawImage(bmp, 0, 0, 32, 32);
                }

                thumbImages.Images.Add("img" + bitmapIDCount, thumb);

            }

            IMCImageFormatType imgType = formatDict[ext];
            listViewImages.Items.Add(
                new ListViewItem(
                    new string[] {
                        $"-",
                        path,
                        $"{bitmapIDCount},{bmp.Width},{bmp.Height},{(int)imgType}",
                        defaultConvOptText,
                        defaultPathOptText,
                    },
                    $"img{bitmapIDCount}"
                )
            );

            
            bitmapIDCount += 1;


            return true;
        }


        private void buttonOptionOpenClose_Click(object sender, EventArgs e)
        {
            if (listViewImages.SelectedItems.Count == 1)
            {
                //Current : Setting Option -> Close Option
                if (listViewImages.Height < 500)
                {
                    HideUIWhenClostOption();
                    AppendOptionInListView();
                }
                //Current : No Setting -> Open Option
                else
                {
                    StartOption();
                }
                failedOptionCount = 0;
                labelProgress.Text = "";
            }
            else if (listViewImages.SelectedItems.Count == 0)
            {
                //default option;
                if (listViewImages.Height < 500)
                {
                    HideUIWhenClostOption();
                    MakeTextFromControls(out defaultConvOptText, out defaultPathOptText);
                }
                else
                {
                    StartDefaultOption();
                }
                failedOptionCount = 0;
                labelProgress.Text = "";
            }
            else
            {

                labelProgress.Text = "To set option, Select ONE LINE in the List.(" + failedOptionCount + ")";
                failedOptionCount += 1;
            }
        }
        void ParseItemFromListView(int selIdx, out string[] imageInfo, out string[] convOpt, out string[] pathOpt)
        {
            var sub = listViewImages.Items[selIdx].SubItems;
            imageInfo = sub[2].Text.Split(',');
            convOpt = sub[3].Text.Split(',');
            pathOpt = sub[4].Text.Split(',');
        }
        private void buttonAddImages_Click(object sender, EventArgs e)
        {
            string[] paths;
            if (OpenImagesFromDialog(out paths))
            {
                foreach (var path in paths)
                {
                    if (AppendImageInListView(path))
                    {

                    }
                }
            }
            //AppendImageInListView();
        }

        private void buttonDeleteImages_Click(object sender, EventArgs e)
        {
            for (int i = listViewImages.SelectedItems.Count - 1; i >= 0; i--)
            {
                var sel = listViewImages.SelectedItems[i];
                string[] imginfos = sel.SubItems[2].Text.Split(',');
                int id = int.Parse(imginfos[0]);
                bitmapTable[id].Dispose();
                bitmapTable.Remove(id);
                listViewImages.Items.Remove(sel);
            }
        }

        private void listViewImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewImages.SelectedItems.Count == 0)
            {
                buttonOptionOpenClose.Text = "Default Opt";
            }
            else if (buttonOptionOpenClose.Text == "Default Opt")
            {
                buttonOptionOpenClose.Text = "Option";
            }
        }

        private void buttonSetDefault_Click(object sender, EventArgs e)
        {
            if (listViewImages.Enabled)
            {
                for (int i = 0; i < listViewImages.SelectedItems.Count; i++)
                {
                    var items = listViewImages.SelectedItems[i].SubItems;
                    items[(int)IMCColumType.ConvOption].Text = defaultConvOptText;
                    items[(int)IMCColumType.PathOption].Text = defaultPathOptText;
                }
            }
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