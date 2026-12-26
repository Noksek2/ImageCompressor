using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageCompressor
{
    public enum IMCUIState : int
    {
        View,
        SetDefaultOption,
        SetImageOption,
        Convert,
        FinishConvert,

        Disable,
        Enable,
    }


    public enum IMCUIIndex : int
    {
        LabelPercentW,
        LabelPercentH,
        LabelImgInfo,
        LabelImagePath,

        ComboFormat,
        ComboRotate,
        ComboFlip,
        ComboStretch,


        NumscrollQuality,

        NumscrollImageW,
        NumscrollImageH,
        NumscrollRatioW,
        NumscrollRatioH,

        RadioRatio,
        RadioSize,




        TextboxPath,
        TextboxOutputFolder,
        TextboxSuffix,

        ButtonSetPath,
        ButtonSaveMode,

        ButtonClearMessage,
        ButtonProgramInfo,
        ButtonCheckUpdate,
        ButtonConvert,
        ButtonOptionOpenClose,
        ButtonAddImages,
        ButtonDeleteImages,
        ButtonBg,

        CheckboxOverwrite,
        CheckboxOutputFolder,
        CheckboxSuffix,
        CheckboxDeleteOrg,

        ListViewImages,
        PictureSample,

        GroupImageOption,
        GroupMessageOption,
        GroupPathOption,
        MaxCount,
    }
    public class IMCUIStateCheker
    {
        ImageCompressor IMC;
        IMCUIState state;
        Control[] controls;
        bool[] tempControlsEnable = new bool[(int)IMCUIIndex.MaxCount];
        int openOptionHeight;
        int closeOptionHeight;


        public IMCUIState State { get { return state; } }
        public int OpenOptionHeight { get { return openOptionHeight; } }
        public int CloseOptionHeight { get { return closeOptionHeight; } }

        public IMCUIStateCheker(ImageCompressor _IMC, Control[] _controls)
        {
            this.IMC = _IMC;
            this.controls = _controls;

            openOptionHeight = controls[(int)IMCUIIndex.ButtonConvert].Location.Y
                - controls[(int)IMCUIIndex.ListViewImages].Location.Y - 10;
            closeOptionHeight = controls[(int)IMCUIIndex.GroupPathOption].Location.Y
                - controls[(int)IMCUIIndex.ListViewImages].Location.Y - 10;

            InitControlls();
            UpdateUI(IMCUIState.SetDefaultOption);
        }
        void InitControlls()
        {
            controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
            controls[(int)IMCUIIndex.ButtonSetPath].Enabled = false;
            controls[(int)IMCUIIndex.TextboxPath].Enabled = false;
            (controls[(int)IMCUIIndex.CheckboxOutputFolder] as CheckBox).Checked = true;
            (controls[(int)IMCUIIndex.RadioSize] as RadioButton).Checked = false;
            controls[(int)IMCUIIndex.NumscrollImageH].Enabled
                = controls[(int)IMCUIIndex.NumscrollImageW].Enabled = false;

            ListView listView = controls[(int)IMCUIIndex.ListViewImages] as ListView;
            listView.FullRowSelect = true;
            listView.GridLines = true;

            controls[(int)IMCUIIndex.GroupImageOption].Show();
            controls[(int)IMCUIIndex.GroupPathOption].Show();

            (controls[(int)IMCUIIndex.ComboFormat] as ComboBox).SelectedIndex = (int)IMCFormatType.Jpg;
            ProcessUI(IMCUIIndex.RadioRatio);
        }
        void HideUIWhenCloseOption()
        {
            ListView listView = controls[(int)IMCUIIndex.ListViewImages] as ListView;
            listView.Height = openOptionHeight;

            controls[(int)IMCUIIndex.ListViewImages].Enabled = true;
            controls[(int)IMCUIIndex.ButtonOptionOpenClose].Text
                = (listView).SelectedItems.Count == 0
                ? "Default Opt" : "Option";

            controls[(int)IMCUIIndex.GroupImageOption].Hide();
            controls[(int)IMCUIIndex.GroupPathOption].Hide();

            //buttonConvert.Enabled = true;
            controls[(int)IMCUIIndex.ButtonAddImages].Enabled = true;
            controls[(int)IMCUIIndex.ButtonDeleteImages].Enabled = true;
        }
        bool SetOptionInListViewWhenCloseOption()
        {
            ListView listView = controls[(int)IMCUIIndex.ListViewImages] as ListView;
            var subitems = listView.SelectedItems[0].SubItems;
            int id = int.Parse(subitems[(int)IMCColumType.ID].Text);

            IMCConvInfoData convInfo = new IMCConvInfoData();
            IMCPathInfoData pathInfo = new IMCPathInfoData();
            IMC.MakeConvInfoDataFromControls(out convInfo);
            IMC.MakePathInfoDataFromControls(out pathInfo);

            ImageCompressor.ChangeIMCDataTable(id, convInfo, pathInfo);
            //MakeTextFromControls(out convOptText, out pathOptText);
            subitems[(int)IMCColumType.ConvOption].Text = convInfo.MakeText();
            subitems[(int)IMCColumType.PathOption].Text = pathInfo.MakeText();

           
            return true;
        }


        void ChangeUIWhenStartOption()
        {
            controls[(int)IMCUIIndex.ButtonOptionOpenClose].Text = "Save";
            //if (!IsAllowToConvert())
            //{
            //    buttonOptionOpenClose.Enabled = false;
            //}
            var listView = (controls[(int)IMCUIIndex.ListViewImages] as ListView);
            listView.Height  = this.CloseOptionHeight;
            listView.Enabled = false;

            controls[(int)IMCUIIndex.GroupImageOption].Show();
            controls[(int)IMCUIIndex.GroupPathOption].Show();
            //
            controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
            controls[(int)IMCUIIndex.ButtonAddImages].Enabled = false;
            controls[(int)IMCUIIndex.ButtonDeleteImages].Enabled = false;
            
        }
        bool SetControlsFromData(IMCConvInfoData convOpt, IMCPathInfoData pathOpt)
        {
            //0,,1,res,0,,0,0
            //Path Option
            controls[(int)IMCUIIndex.ButtonSaveMode].Text = pathOpt.isPathMode ? "Path" : "Auto";
            controls[(int)IMCUIIndex.TextboxPath].Text = pathOpt.savePath;

            //res pathOpt[3]; 
            (controls[(int)IMCUIIndex.CheckboxSuffix] as CheckBox).Checked = pathOpt.isSuffix; 
            controls[(int)IMCUIIndex.TextboxSuffix].Text = pathOpt.resSuffix;


            (controls[(int)IMCUIIndex.CheckboxOverwrite] as CheckBox).Checked = pathOpt.isOverwrite;
            (controls[(int)IMCUIIndex.CheckboxDeleteOrg] as CheckBox).Checked = pathOpt.isDeleteOrigin;
            (controls[(int)IMCUIIndex.CheckboxOutputFolder] as CheckBox).Checked 
                = pathOpt.isOutputFolder;
            controls[(int)IMCUIIndex.TextboxOutputFolder].Text = pathOpt.outputFolder;
            
            if (convOpt.isSizeMode)
            {
                (controls[(int)IMCUIIndex.RadioRatio] as RadioButton).Checked = false;
                (controls[(int)IMCUIIndex.RadioSize] as RadioButton).Checked = true;
            }
            else
            {
                (controls[(int)IMCUIIndex.RadioRatio]as RadioButton).Checked = true;
                (controls[(int)IMCUIIndex.RadioSize] as RadioButton).Checked = false;
            }

            if ((controls[(int)IMCUIIndex.RadioRatio] as RadioButton).Checked)
            {
                (controls[(int)IMCUIIndex.NumscrollRatioW] as NumericUpDown).Value = convOpt.resW;
                (controls[(int)IMCUIIndex.NumscrollRatioH] as NumericUpDown).Value = convOpt.resH;
            }
            else
            {
                (controls[(int)IMCUIIndex.NumscrollImageW] as NumericUpDown).Value = convOpt.resW;
                (controls[(int)IMCUIIndex.NumscrollImageH] as NumericUpDown).Value = convOpt.resH;
            }

            (controls[(int)IMCUIIndex.ComboFlip] as ComboBox).SelectedIndex = (int)convOpt.flipMode;
            (controls[(int)IMCUIIndex.ComboRotate] as ComboBox).SelectedIndex = (int)convOpt.rotateMode;

            (controls[(int)IMCUIIndex.ComboStretch] as ComboBox).SelectedIndex = convOpt.isStretchMode ? 1 : 0;
            (controls[(int)IMCUIIndex.ButtonBg] as Button).BackColor = convOpt.bgColor;
            int formTypeIdx = (int)convOpt.formType;
            if (formTypeIdx >= (int)IMCFormatType.EnGif)
                (controls[(int)IMCUIIndex.ComboFormat] as ComboBox).SelectedIndex = -1;
            (controls[(int)IMCUIIndex.NumscrollQuality] as NumericUpDown).Value = (int)convOpt.quality;
            return true;
        }
        void StartOption()
        {
            var listViewImages = controls[(int)IMCUIIndex.ListViewImages] as ListView;
            controls[(int)IMCUIIndex.ListViewImages].Height = CloseOptionHeight;
            controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
            var items = listViewImages.Items[listViewImages.SelectedIndices[0]].SubItems;
            int ID = int.Parse(items[0].Text);
            
            IMCImageInfoData imgInfo = ImageCompressor.imcDataTable[ID].imgInfo;
            IMCConvInfoData convInfo = ImageCompressor.imcDataTable[ID].convInfo;
            IMCPathInfoData pathInfo = ImageCompressor.imcDataTable[ID].pathInfo;
            
            if (SetControlsFromData(convInfo, pathInfo))
            {
                ChangeUIWhenStartOption();
            }
        }
        void StartDefaultOption()
        {
            controls[(int)IMCUIIndex.ListViewImages].Height = CloseOptionHeight;
            controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
            IMCConvInfoData convInfo = ImageCompressor.defaultIMCData.convInfo;
            IMCPathInfoData pathInfo = ImageCompressor.defaultIMCData.pathInfo;

            if (SetControlsFromData(convInfo, pathInfo))
            {
                ChangeUIWhenStartOption();
            }
        }

        

        //WARNING : DONT USE THIS FUNCTION WHIEL UPDATING STATE 
        public void DisableUI()
        {
            for (int i = 0; i < controls.Length; i++)
            {
                tempControlsEnable[i] = controls[i].Enabled;
                controls[i].Enabled = false;
            }
        }
        //PLEASE : USE IT AFTER DISABLE
        //WARNING : DONT USE THIS FUNCTION WHIEL UPDATING STATE 
        public void EnableUI()
        {
            for (int i = 0; i < controls.Length; i++)
            {
                controls[i].Enabled = tempControlsEnable[i];
            }
        }
        void CheckConvertAvailable()
        {
            controls[(int)IMCUIIndex.ButtonConvert].Enabled = true;
        }
        void UpdateUI(IMCUIState nextState)
        {
            // view -> imageopt/defopt/convert
            // defopt, imgopt -> view
            // Convert -> finishconvert
            // finishconvert -> view
            //
            switch (state)
            {

                case IMCUIState.View: // view -> 

                    switch (nextState)
                    {
                        case IMCUIState.SetImageOption: // view -> opt
                            {
                                StartOption();
                            }

                            break;

                        case IMCUIState.SetDefaultOption: // view -> defopt
                            {
                                StartDefaultOption();
                            }


                            break;

                        case IMCUIState.Convert:   // view -> convert
                            {
                                this.DisableUI();
                                controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
                                controls[(int)IMCUIIndex.GroupMessageOption].Enabled = false;
                            }

                            break;
                    }

                    break;
                case IMCUIState.SetImageOption:
                    switch (nextState)
                    {
                        case IMCUIState.View:
                            HideUIWhenCloseOption();
                            SetOptionInListViewWhenCloseOption();
                            CheckConvertAvailable();
                            //controls[(int)IMCUIIndex.ButtonConvert].Enabled = true;
                            break;
                    }
                    break;
                case IMCUIState.SetDefaultOption:
                    switch (nextState)
                    {
                        case IMCUIState.View:
                            HideUIWhenCloseOption();
                            IMC.MakeDefaultDataFromControls();
                            //CheckConvertAvailable();
                            break;
                    }
                    break;
                case IMCUIState.Convert:    // convert -> finconvert;
                    switch (nextState)
                    {
                        case IMCUIState.FinishConvert:

                            controls[(int)IMCUIIndex.GroupMessageOption].Enabled = true;
                            controls[(int)IMCUIIndex.ButtonConvert].Enabled = true;
                            this.EnableUI();
                            nextState = IMCUIState.View;
                            break;
                    }
                    break;
            }

            state = nextState;
            //state, nextState;
        }
        public void ProcessUI(IMCUIIndex idx)
        {
            switch (idx)
            {
                case IMCUIIndex.ButtonConvert:
                    //UpdateState(IMCUIState.Convert);
                    break;
                case IMCUIIndex.ComboFormat:
                    if (state == IMCUIState.SetDefaultOption
                        || state == IMCUIState.SetImageOption)
                    {
                        //controls[(int)IMCUIIndex.ButtonConvert].Enabled = true;
                    }
                    break;

                case IMCUIIndex.RadioSize:
                    controls[(int)IMCUIIndex.LabelPercentW].Hide();
                    controls[(int)IMCUIIndex.LabelPercentH].Hide();

                    controls[(int)IMCUIIndex.NumscrollImageW].Show();
                    controls[(int)IMCUIIndex.NumscrollImageH].Show();
                    controls[(int)IMCUIIndex.NumscrollImageH].Enabled
                        = controls[(int)IMCUIIndex.NumscrollImageW].Enabled = true;

                    controls[(int)IMCUIIndex.NumscrollRatioW].Enabled
                        = controls[(int)IMCUIIndex.NumscrollRatioH].Enabled
                        = false;

                    controls[(int)IMCUIIndex.NumscrollRatioW].Hide();
                    controls[(int)IMCUIIndex.NumscrollRatioH].Hide();
                    break;

                case IMCUIIndex.RadioRatio:
                    controls[(int)IMCUIIndex.LabelPercentW].Show();
                    controls[(int)IMCUIIndex.LabelPercentH].Show();

                    controls[(int)IMCUIIndex.NumscrollRatioW].Show();
                    controls[(int)IMCUIIndex.NumscrollRatioH].Show();
                    controls[(int)IMCUIIndex.NumscrollRatioW].Enabled
                        = controls[(int)IMCUIIndex.NumscrollRatioH].Enabled = true;

                    controls[(int)IMCUIIndex.NumscrollImageH].Enabled
                        = controls[(int)IMCUIIndex.NumscrollImageW].Enabled = false;

                    controls[(int)IMCUIIndex.NumscrollImageW].Hide();
                    controls[(int)IMCUIIndex.NumscrollImageH].Hide();
                    break;
                case IMCUIIndex.ListViewImages:
                    {
                        ListView listViewImages = controls[(int)IMCUIIndex.ListViewImages] as ListView;

                        var subItems = listViewImages.SelectedItems;
                        var Btn = controls[(int)IMCUIIndex.ButtonOptionOpenClose] as Button;
                        var pictureSample = controls[(int)IMCUIIndex.PictureSample] as PictureBox;
                        if (subItems.Count == 0)
                        {
                            Btn.Text = "Default Opt";
                        }
                        else
                        {
                            var imageInfo = subItems[0].SubItems[(int)IMCColumType.ImageInfo].Text;
                            var imagePath = subItems[0].SubItems[(int)IMCColumType.Path].Text;
                            int id = int.Parse(subItems[0].SubItems[(int)IMCColumType.ID].Text);
                            if (id != -1)
                            {
                                pictureSample.Image = listViewImages.SmallImageList.Images[$"img{id}"];
                                (controls[(int)IMCUIIndex.LabelImgInfo] as Label).Text = imageInfo;
                                (controls[(int)IMCUIIndex.LabelImagePath] as Label).Text = imagePath;
                            }
                            if (Btn.Text == "Default Opt")
                            {
                                Btn.Text = "Option";
                            }
                        }
                    }
                    break;

                case IMCUIIndex.ButtonAddImages:
                case IMCUIIndex.ButtonDeleteImages:
                    {
                        ListView listViewImages = controls[(int)IMCUIIndex.ListViewImages] as ListView;
                        if(listViewImages.Items.Count > 0)
                        {
                            controls[(int)IMCUIIndex.ButtonConvert].Enabled = true;
                        }
                        else
                        {
                            controls[(int)IMCUIIndex.ButtonConvert].Enabled = false;
                        }
                    }
                    break;
            }

        }
        public void UpdateState(IMCUIState nextState)
        {
            UpdateUI(nextState);

        }
    }
}
