using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCompressor
{
    //Format means extension.
    public enum IMCImageFormatType : int
    {
        ToPng = 0,
        ToJpg = 1,
        ToBmp = 2,
        ToWebp = 3,
        ToIco = 4,
    }

    //Convert structure using later
    public struct IMCImageOption
    {
        public IMCImageFormatType ext;
        public int quality;
    }

    public struct IMCSizeRatioOption
    {
        public bool isRatioMode;
        //when ratio mode is false
        public int width;
        public int height;

        //when ratio mode
        public float wRatio;
        public float hRatio;
    }
    public struct IMCPathOption
    {
        bool isPathMode;
        string respath;
    }
    public enum IMCMessagePrintType
    {
        All = 2,
        ErrorOnly = 1,
        None = 0,
    }


    public struct IMCConvInfo
    {
        public IMCImageOption imgOption;
        public IMCSizeRatioOption sizeRatioOption;
        public IMCMessagePrintType convMsgType;
    };


    public class ImageConverter
    {
        IMCConvInfo convInfo;
        public ImageConverter(IMCConvInfo convInfo)
        {
            this.convInfo = convInfo;
            //Convert();
        }


    }
}
