using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace ImageCompressor
{
    //Format means extension.
    public enum IMCFormatType : int
    {
        Png = 0,
        Jpg = 1,
        Bmp = 2,
        Webp = 3,
        Tiff = 4,

        EnGif = 5,
        EnIcon = 6,
        EnWmf = 7,
        EnEmf = 8,
        Invalid = 9,
    }

    public enum IMCColumType : int
    {
        ID = 0,
        Path = 1,
        ImageInfo = 2,
        ConvOption = 3,
        PathOption = 4,
        Res = 5,
    };
    public enum IMCFlipType : int { 
        None = 0,
        XFlip = 1,
        YFlip = 2,
    }
    public enum IMCRotateType : int { 
        None = 0,
        Rotate90Deg = 1,
        Rotate180Deg = 2,
        Rotate270Deg = 3,
    }
    //"0, "


    public enum IMCMessagePrintType
    {
        All = 2,
        ErrorOnly = 1,
        None = 0,
    }
    public struct IMCImageInfoData
    {
        public int bmpID;
        public int bmpW;
        public int bmpH;
        public string bmpPath;
        public IMCFormatType formType;
        public string MakeText()
        {
            return $"{bmpW}x{bmpH} {formType}";
        }

        static public IMCImageInfoData New(string path, int ID, int W, int H, IMCFormatType formType)
        {
            IMCImageInfoData infoData = new IMCImageInfoData() {
                bmpW = W,
                bmpH = H,
                formType = formType,
                bmpID = ID,
                bmpPath = path
            };
            return infoData;
        }
    }
    public struct IMCConvInfoData
    {
        public bool isSizeMode;
        public int resW;
        public int resH;
        public bool isStretchMode;
        public Color bgColor;
        public int rotateMode;
        public int flipMode;
        public IMCFormatType formType;
        public int quality;
        public string MakeText()
        {
            return $"{resW}{(!isSizeMode ? ':' : 'x')}{resH},stretch:{(!isStretchMode ? 0 : 1)},col:({bgColor.R},{bgColor.G},{bgColor.B}),flip:{flipMode},rot:{rotateMode},ext:{formType},q:{quality}";
        }
    }
    //"0,100,100,0,0,0,0,0,0,1,90";
    public struct IMCPathInfoData
    {
        public bool isPathMode;
        public bool isOutputFolder;
        public bool isSuffix;
        public bool isOverwrite;
        public bool isDeleteOrigin;
        public string savePath;
        public string outputFolder;
        public string resSuffix;
        public string MakeText()
        {
            return $"{(!isPathMode?"Auto":"Path")}:{savePath},{(isOutputFolder?outputFolder:"-")},"
                + $"{(isSuffix ? resSuffix: "-")},over:{(!isOverwrite ? 0 : 1)},del:{(!isDeleteOrigin? 0 : 1)}";
        }
    }

    public struct IMCData 
    {
        public IMCImageInfoData imgInfo;
        public IMCConvInfoData convInfo;
        public IMCPathInfoData pathInfo;

    }



    //Decoder -> 
    //Encoder -> 
    public static class IMCImageFormatChecker {

        public static readonly ImageCodecInfo[] encoderList;
        //formatStringList
        public static readonly string[] formatStrings = { "png", "jpeg", "bmp", "webp", "tiff" };

        public static readonly Dictionary<string, IMCFormatType> formatDict 
            = new Dictionary<string, IMCFormatType>{
            { "webp", IMCFormatType.Webp},
            { "png", IMCFormatType.Png},
            { "jpg", IMCFormatType.Jpg},
            { "jpeg", IMCFormatType.Jpg},
            { "jpe", IMCFormatType.Jpg},
            { "jfif", IMCFormatType.Jpg},
            { "bmp", IMCFormatType.Bmp},
            { "tiff", IMCFormatType.Tiff},
            { "tif", IMCFormatType.Tiff},
            { "gif", IMCFormatType.EnGif},
        };

        static IMCImageFormatChecker()
        {
            encoderList = GetAllEncoderInfoToList();
        }
        private static ImageCodecInfo[] GetAllEncoderInfoToList()
        {
            var allEncodes = ImageCodecInfo.GetImageEncoders();
            ImageCodecInfo[] infos = new ImageCodecInfo[formatStrings.Length];
            for (int i = 0; i < IMCImageFormatChecker.formatStrings.Length; i++)
            {
                foreach (var enc in allEncodes)
                {
                    if (enc.MimeType == "image/" + IMCImageFormatChecker.formatStrings[i])
                    {
                        infos[i] = enc;
                        break;
                    }

                }
            }
            return infos;
        }

        public static IMCFormatType GetDecoderFormatType(string format)
        {
            return formatDict.GetValueOrDefault(format, IMCFormatType.Invalid);
        }
        public static IMCFormatType GetEncoderFormatType(string format)
        {
            IMCFormatType type = formatDict.GetValueOrDefault(format, IMCFormatType.Invalid);
            if((int)type >= (int)IMCFormatType.EnGif)
            {
                return IMCFormatType.Invalid;
            }
            return type;
        }
        public static bool IsEncoderValid(string format)
        {
            return IMCImageFormatChecker.GetEncoderFormatType(format) 
                != IMCFormatType.Invalid;
        }
        public static bool IsDecoderValid(string format)
        {
            return IMCImageFormatChecker.GetDecoderFormatType(format)
                != IMCFormatType.Invalid;
        }
        public static EncoderParameters GetEncodeParameter(long qualityValue)
        {
            var encodeParas = new EncoderParameters(1);
            var encode = System.Drawing.Imaging.Encoder.Quality;
            var para = new EncoderParameter(encode, qualityValue);
            encodeParas.Param[0] = para;
            return encodeParas;
        }

        public static string GetFormatString(IMCFormatType formType)
        {
            return formatStrings[(int)formType];
        }
    }

    enum ImageConverterResult : int 
    {
        Sucess,
        Fail
    }


    class IMCImageConverter
    {
        public static void SwapRGBChannel(Bitmap bmp)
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
        public static Bitmap GetBitmapFrom(string path, out IMCFormatType form)
        {
            int extIdx = path.LastIndexOf('.');
            if (extIdx < 0)
            {
                form = IMCFormatType.Invalid;
                return null;
            }
            string ext = path.Substring(extIdx + 1);
            if (ext == ".webp")
            {
                Bitmap bmp = WebP.DecodeWebPToBitmap(path);
                SwapRGBChannel(bmp);
                form = IMCFormatType.Invalid;
                return bmp;
            }
            else
            {
                form = IMCImageFormatChecker.GetDecoderFormatType(ext);
                if (form == IMCFormatType.Invalid)
                {
                    return null;
                }
                Bitmap bmp = new Bitmap(path);
                return bmp;
            }
        }

        public static Bitmap ResizeBitmap(Bitmap original, int newWidth, int newHeight)
        {
            Bitmap resized = new Bitmap(newWidth, newHeight, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, newWidth, newHeight);
            }
            original.Dispose();
            return resized;
        }

        static int[] rotateFlipMap ={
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
        public static RotateFlipType GetBitmapRotateFlipType(IMCRotateType rot, IMCFlipType flip)
        {

            return (RotateFlipType)rotateFlipMap[(int)rot * 3 + (int)flip];
        }

        public static Bitmap CreateLetterBoxBitmap(Bitmap srcBmp, int resW, int resH, Color bgColor)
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

        public static bool SetFromPathInfo(IMCData data, string fileFullPath, out string newPath, out string newFullPath)
        {
            int idxFileName = fileFullPath.LastIndexOf('\\') + 1;
            string fileName = fileFullPath.Substring(idxFileName);
            string orgPath = fileFullPath.Substring(0, idxFileName - 1);
            string newFileName = fileName.Substring(0, fileName.LastIndexOf('.'));
            if (data.pathInfo.isSuffix)
            {
                newFileName += data.pathInfo.resSuffix;
            }
            newFileName += '.' + IMCImageFormatChecker.GetFormatString(data.convInfo.formType);

            if (data.pathInfo.isPathMode)
            {
                newPath = data.pathInfo.savePath;

            }
            else
            {
                newPath = orgPath + data.pathInfo.outputFolder;
            }

            if (data.pathInfo.isOutputFolder)
            {
                newPath += data.pathInfo.outputFolder + '\\';
            }
            newFullPath = newPath + newFileName;
            return true;
        }




        static void ConvertImage_Save(IMCFormatType convType, Bitmap bmp, string newfile, int quality)
        {

            //ResType == Webp
            if (convType == IMCFormatType.Webp)
            {
                WebP.SaveLossy(bmp, newfile, quality);
            }
            //Else ResType
            else
            {
                var encodeParas = IMCImageFormatChecker.GetEncodeParameter((long)quality);
                var info = IMCImageFormatChecker.encoderList[(int)convType];

                bmp.Save(newfile, info, encodeParas);
            }
            bmp.Dispose();
        }
        static void ConvertImage_GetSize(IMCData data, out int width, out int height)
        {
            if (data.convInfo.isSizeMode)
            {
                width = (int)(data.convInfo.resW * (float)data.imgInfo.bmpW / 100.0);
                height = (int)(data.convInfo.resH * (float)data.imgInfo.bmpH / 100.0);
            }
            else
            {
                width = data.convInfo.resW;
                height = data.convInfo.resH;
            }
        }

        // Size가 먼저고 Rotate가 뒤임. 속으면 안됨.

        public static void ConvertImage(int ID, IMCData data, string filePath, string resImgPath)
        {
            // adjust : (flip <-> Rotate) -> stretch
            int resWidth = 0, resHeight = 0;

            IMCFormatType convType = data.convInfo.formType;
            //bool isRotationFirst = checkRotateFirst.Checked;
            bool isStretchMode = data.convInfo.isStretchMode;
            IMCFlipType flipType = (IMCFlipType)data.convInfo.flipMode;
            IMCRotateType rotateType = (IMCRotateType)data.convInfo.rotateMode;
            //IF FILE IS WEBP

            using (IMCBitmap ibmp = new IMCBitmap(filePath))
            {
                ibmp.RotateFlip(rotateType, flipType);

                ConvertImage_GetSize(data, out resWidth, out resHeight);

                if (isStretchMode)
                {
                    ibmp.Stretch(resWidth, resHeight, data.convInfo.bgColor);
                }
                else
                {
                    ibmp.Resize(resWidth, resHeight);
                }
                //last function => rotate??

                if (data.pathInfo.isDeleteOrigin) // del 체크 -> 지움
                {
                    System.IO.File.Delete(filePath);
                }

                ConvertImage_Save(convType, ibmp.Data, resImgPath, data.convInfo.quality);
            }
        }

    }
    public class IMCBitmap : IDisposable
    {
        IMCFormatType formType;
        Bitmap bmp;
        public IMCFormatType FormatType { get { return formType; } }
        public Bitmap Data { get { return bmp; } }
        public int Width { get { return bmp.Width; } }
        public int Height { get { return bmp.Height; } }
        public IMCBitmap(string path) {
            bmp = IMCImageConverter.GetBitmapFrom(path, out formType);
        }
        protected virtual void Dispose(bool dis)
        {
            if (dis)
            {
                if(bmp != null)
                {
                    bmp.Dispose();
                }
            }
        }
        public void Dispose()
        {
            Dispose(true);
        }

        public void RotateFlip(IMCRotateType rot, IMCFlipType flip)
        {
            RotateFlipType rfType= IMCImageConverter.GetBitmapRotateFlipType(rot, flip);
            if (rfType != RotateFlipType.RotateNoneFlipNone)
            {
                bmp.RotateFlip(rfType);
            }
        }
        public void Stretch(int newW, int newH, Color color)
        {
            if (newW == this.Width && newH == this.Height)
            {
                
            }
            else
            {
                Bitmap newBmp = IMCImageConverter.CreateLetterBoxBitmap(bmp, newW, newH, color);
                bmp.Dispose();
                bmp = newBmp;
            }
        }
        public void Resize(int newW, int newH)
        {
            if (newW == this.Width && newH == this.Height)
            {

            }
            else {
                Bitmap newBmp = new Bitmap(bmp, new Size(newW, newH));
                bmp.Dispose();
                bmp = newBmp;
            }
            /*using (var g = Graphics.FromImage(bmp))
                   {
                       g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                       g.DrawImage(img, 0, 0, width, height); // 리사이징하여 그리기
                   }*/
            // --- 수정 끝 ---
        }
    }
    
}
