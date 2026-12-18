using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Runtime.InteropServices;

using SftTreeLib80;
using AxSftTreeLib80;
using Softelvdm.OLEConvert;

namespace Pictures
{
    /// <summary>
    /// Summary description for Form1.
    /// </summary>
    public class Form1 : System.Windows.Forms.Form
    {
        public System.Windows.Forms.MenuItem AppExit;
        public System.Windows.Forms.PictureBox PictureSmallBitmap;
        public System.Windows.Forms.PictureBox PictureLogo;
        private System.Windows.Forms.MainMenu mainMenu1;
        private System.Windows.Forms.MenuItem menuExit;
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.ImageList imageList1;
        public System.Windows.Forms.PictureBox PictureIcon;
        public System.Windows.Forms.PictureBox PictureIconSmall;
        private System.Windows.Forms.PictureBox picturePNG1;
        private System.Windows.Forms.PictureBox picturePNG2;
        private Softelvdm.OCXHelper.SftHelperComponent sftHelperComponent1;
        private AxSftTreeLib80.AxSftTree axSftTree1;
        private Timer timer1;

        private bool m_SortDirection;

        public Form1()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            this.Load += (s, e) => {
                axSftTree1.DarkMode = SftTreeLib80.SftTreeDarkModeConstants.darkSftTreeAuto;
                axSftTree1.HighContrastMode = SftTreeLib80.SftTreeHighContrastConstants.highContrastSftTreeAuto;
            };

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose( bool disposing )
        {
            if( disposing )
            {
                if (components != null) 
                {
                    components.Dispose();
                }
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.AppExit = new System.Windows.Forms.MenuItem();
            this.PictureSmallBitmap = new System.Windows.Forms.PictureBox();
            this.PictureLogo = new System.Windows.Forms.PictureBox();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.menuExit = new System.Windows.Forms.MenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.PictureIcon = new System.Windows.Forms.PictureBox();
            this.PictureIconSmall = new System.Windows.Forms.PictureBox();
            this.picturePNG1 = new System.Windows.Forms.PictureBox();
            this.picturePNG2 = new System.Windows.Forms.PictureBox();
            this.sftHelperComponent1 = new Softelvdm.OCXHelper.SftHelperComponent(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.axSftTree1 = new AxSftTreeLib80.AxSftTree();
            ((System.ComponentModel.ISupportInitialize)(this.PictureSmallBitmap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureIconSmall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePNG1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePNG2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            // 
            // AppExit
            // 
            this.AppExit.Index = -1;
            this.AppExit.Text = "E&xit";
            // 
            // PictureSmallBitmap
            // 
            this.PictureSmallBitmap.BackColor = System.Drawing.SystemColors.Control;
            this.PictureSmallBitmap.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictureSmallBitmap.Cursor = System.Windows.Forms.Cursors.Default;
            this.PictureSmallBitmap.Enabled = false;
            this.PictureSmallBitmap.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PictureSmallBitmap.ForeColor = System.Drawing.SystemColors.ControlText;
            this.PictureSmallBitmap.Image = ((System.Drawing.Image)(resources.GetObject("PictureSmallBitmap.Image")));
            this.PictureSmallBitmap.Location = new System.Drawing.Point(614, 9);
            this.PictureSmallBitmap.Name = "PictureSmallBitmap";
            this.PictureSmallBitmap.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.PictureSmallBitmap.Size = new System.Drawing.Size(50, 45);
            this.PictureSmallBitmap.TabIndex = 9;
            this.PictureSmallBitmap.TabStop = false;
            this.PictureSmallBitmap.Visible = false;
            // 
            // PictureLogo
            // 
            this.PictureLogo.BackColor = System.Drawing.SystemColors.Control;
            this.PictureLogo.Cursor = System.Windows.Forms.Cursors.Default;
            this.PictureLogo.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PictureLogo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.PictureLogo.Image = ((System.Drawing.Image)(resources.GetObject("PictureLogo.Image")));
            this.PictureLogo.Location = new System.Drawing.Point(11, 417);
            this.PictureLogo.Name = "PictureLogo";
            this.PictureLogo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.PictureLogo.Size = new System.Drawing.Size(318, 75);
            this.PictureLogo.TabIndex = 8;
            this.PictureLogo.TabStop = false;
            this.PictureLogo.Visible = false;
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuExit});
            // 
            // menuExit
            // 
            this.menuExit.Index = 0;
            this.menuExit.Text = "E&xit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.DarkGray;
            this.imageList1.Images.SetKeyName(0, "");
            this.imageList1.Images.SetKeyName(1, "");
            this.imageList1.Images.SetKeyName(2, "");
            this.imageList1.Images.SetKeyName(3, "");
            this.imageList1.Images.SetKeyName(4, "");
            this.imageList1.Images.SetKeyName(5, "");
            this.imageList1.Images.SetKeyName(6, "");
            this.imageList1.Images.SetKeyName(7, "");
            this.imageList1.Images.SetKeyName(8, "");
            this.imageList1.Images.SetKeyName(9, "");
            // 
            // PictureIcon
            // 
            this.PictureIcon.BackColor = System.Drawing.SystemColors.Control;
            this.PictureIcon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictureIcon.Cursor = System.Windows.Forms.Cursors.Default;
            this.PictureIcon.Enabled = false;
            this.PictureIcon.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PictureIcon.ForeColor = System.Drawing.SystemColors.ControlText;
            this.PictureIcon.Image = ((System.Drawing.Image)(resources.GetObject("PictureIcon.Image")));
            this.PictureIcon.Location = new System.Drawing.Point(614, 65);
            this.PictureIcon.Name = "PictureIcon";
            this.PictureIcon.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.PictureIcon.Size = new System.Drawing.Size(47, 45);
            this.PictureIcon.TabIndex = 10;
            this.PictureIcon.TabStop = false;
            this.PictureIcon.Visible = false;
            // 
            // PictureIconSmall
            // 
            this.PictureIconSmall.BackColor = System.Drawing.SystemColors.Control;
            this.PictureIconSmall.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictureIconSmall.Cursor = System.Windows.Forms.Cursors.Default;
            this.PictureIconSmall.Enabled = false;
            this.PictureIconSmall.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PictureIconSmall.ForeColor = System.Drawing.SystemColors.ControlText;
            this.PictureIconSmall.Image = ((System.Drawing.Image)(resources.GetObject("PictureIconSmall.Image")));
            this.PictureIconSmall.Location = new System.Drawing.Point(614, 120);
            this.PictureIconSmall.Name = "PictureIconSmall";
            this.PictureIconSmall.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.PictureIconSmall.Size = new System.Drawing.Size(50, 46);
            this.PictureIconSmall.TabIndex = 12;
            this.PictureIconSmall.TabStop = false;
            this.PictureIconSmall.Visible = false;
            // 
            // picturePNG1
            // 
            this.picturePNG1.Enabled = false;
            this.picturePNG1.Image = ((System.Drawing.Image)(resources.GetObject("picturePNG1.Image")));
            this.picturePNG1.Location = new System.Drawing.Point(614, 185);
            this.picturePNG1.Name = "picturePNG1";
            this.picturePNG1.Size = new System.Drawing.Size(48, 46);
            this.picturePNG1.TabIndex = 13;
            this.picturePNG1.TabStop = false;
            this.picturePNG1.Visible = false;
            // 
            // picturePNG2
            // 
            this.picturePNG2.Enabled = false;
            this.picturePNG2.Image = ((System.Drawing.Image)(resources.GetObject("picturePNG2.Image")));
            this.picturePNG2.Location = new System.Drawing.Point(614, 240);
            this.picturePNG2.Name = "picturePNG2";
            this.picturePNG2.Size = new System.Drawing.Size(58, 74);
            this.picturePNG2.TabIndex = 14;
            this.picturePNG2.TabStop = false;
            this.picturePNG2.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 300;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // axSftTree1
            // 
            this.axSftTree1.Location = new System.Drawing.Point(10, 9);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(577, 398);
            this.axSftTree1.TabIndex = 15;
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.SelectionChange += new System.EventHandler(this.axSftTree1_SelectionChange);
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(692, 489);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.picturePNG2);
            this.Controls.Add(this.picturePNG1);
            this.Controls.Add(this.PictureIconSmall);
            this.Controls.Add(this.PictureIcon);
            this.Controls.Add(this.PictureSmallBitmap);
            this.Controls.Add(this.PictureLogo);
            this.Menu = this.mainMenu1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureSmallBitmap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureIconSmall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePNG1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePNG2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() 
        {
            Application.Run(new Form1());
        }
        //--locate-marker--

        private void menuExit_Click(object sender, System.EventArgs e) {
            Application.Exit();
        }

        private void CopyImageFromCurrentItem()
        {
            int itemIndex;
            SftPictureObject img;

            itemIndex = axSftTree1.Items.Current;
            if (itemIndex < 0)
                return;

            // don't use images that are too large in the other areas
            img = axSftTree1.get_Cell(itemIndex, 0).Image;
            if (img.ActualHeight <= 20 && img.ActualWidth <= 20) {
                axSftTree1.RowColumnHeader.Image = img;
                axSftTree1.get_Header(1).Image = img;
            } else {
                axSftTree1.RowColumnHeader.Image.Clear();
                axSftTree1.get_Header(1).Image.Clear();
            }
        }

        private void ToggleImage(SftPictureObject img)
        {
            switch (img.Appearance) {
            case SftPictureImageConstants.sftImageCheckboxNo:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxYes;
                break;
            case SftPictureImageConstants.sftImageCheckboxYes:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNo;
                break;
            case SftPictureImageConstants.sftImageCheckboxUnknown:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNo;
                break;
            case SftPictureImageConstants.sftImageCheckboxNoDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxYesDisabled;
                break;
            case SftPictureImageConstants.sftImageCheckboxYesDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNoDisabled;
                break;
            case SftPictureImageConstants.sftImageCheckboxUnknownDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNoDisabled;
                break;
            case SftPictureImageConstants.sftImageRadioButtonNo:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonYes;
                break;
            case SftPictureImageConstants.sftImageRadioButtonYes:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonNo;
                break;
            case SftPictureImageConstants.sftImageRadioButtonNoDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonYesDisabled;
                break;
            case SftPictureImageConstants.sftImageRadioButtonYesDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonNoDisabled;
                break;
            case SftPictureImageConstants.sftImageUp:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageDown;
                break;
            case SftPictureImageConstants.sftImageUpDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageDownDisabled;
                break;
            case SftPictureImageConstants.sftImageDown:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageUp;
                break;
            case SftPictureImageConstants.sftImageDownDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageUpDisabled;
                break;
            case SftPictureImageConstants.sftImageSortAsc:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageSortDesc;
                break;
            case SftPictureImageConstants.sftImageSortAscDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageSortDescDisabled;
                break;
            case SftPictureImageConstants.sftImageSortDesc:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageSortAsc;
                break;
            case SftPictureImageConstants.sftImageSortDescDisabled:
                img.Appearance = SftTreeLib80.SftPictureImageConstants.sftImageSortAscDisabled;
                break;
            }
        }

        private void PropagateImage(int itemIndex, SftPictureObject img)
        {
            // don't use images that are too large in the other areas
            if (img.ActualHeight <= 20 && img.ActualWidth < 20) {
                axSftTree1.get_Item(itemIndex).Image = img;
                axSftTree1.get_Item(itemIndex).LabelImage = img;
                axSftTree1.get_Item(itemIndex).RowHeader.Image = img;
            }
        }

        private void UpdatePictures(int itemIndex, stdole.IPictureDisp iPic, SftTreeHAlignConstants align)
        {
            SftTreeCell c = axSftTree1.get_Cell(itemIndex, 0);
            c.Image.Picture = iPic;
            c.ImageHAlign = align;
            PropagateImage(itemIndex, c.Image);
        }

        private void UpdateImages(int itemIndex, Image img, SftTreeHAlignConstants align)
        {
            SftTreeCell c = axSftTree1.get_Cell(itemIndex, 0);
            c.Image.NETImageObject = img;
            c.ImageHAlign = align;
            PropagateImage(itemIndex, c.Image);
        }

        private void UpdateImageList(int itemIndex, ImageList imageListControl, int i, SftTreeHAlignConstants align)
        {
            SftTreeCell c = axSftTree1.get_Cell(itemIndex, 0);
            c.Image.SetImageListH((int) imageListControl.Handle, (short) i);
            c.ImageHAlign = align;
            PropagateImage(itemIndex, c.Image);
        }

        private void UpdateColor(int itemIndex, System.Drawing.Color clr, SftTreeHAlignConstants align)
        {
            SftTreeCell c = axSftTree1.get_Cell(itemIndex, 0);
            c.Image.SetColorSample((uint) ColorTranslator.ToOle(clr), (uint) ColorTranslator.ToOle(Color.Black));
            c.Image.Width = 12;
            c.Image.Height = 12;
            c.ImageHAlign = align;
            PropagateImage(itemIndex, c.Image);
        }

        private void AddColor(string text, Color clr)
        {
            int i;
            i = axSftTree1.Items.Add(text);
            axSftTree1.get_Item(i).Level = 2;
            UpdateColor(i, clr, SftTreeHAlignConstants.halignSftTreeRight);
        }

        private void UpdateBuiltinImage(int itemIndex, SftPictureImageConstants style, int wPix, int hPix, SftTreeHAlignConstants align)
        {
            SftTreeCell c = axSftTree1.get_Cell(itemIndex, 0);
            c.Image.Appearance = style;
            c.Image.Width = wPix;
            c.Image.Height = hPix;
            c.ImageHAlign = align;
            PropagateImage(itemIndex, c.Image);
        }

        private void AddBuiltinImage(string text, SftPictureImageConstants style, int wPix, int hPix)
        {
            int i = axSftTree1.Items.Add(text);
            axSftTree1.get_Item(i).Level = 2;
            UpdateBuiltinImage(i, style, wPix, hPix, SftTreeHAlignConstants.halignSftTreeRight);
        }

        private void ShowSortDirection(bool ascending)
        {
            if (ascending)
                axSftTree1.get_Header(0).Image.Appearance = SftPictureImageConstants.sftImageSortAsc;
            else
                axSftTree1.get_Header(0).Image.Appearance = SftPictureImageConstants.sftImageSortDesc;
            m_SortDirection = ascending;
        }

        private void SetSortDirection(bool newDirection)
        {
            ShowSortDirection(newDirection);
            if (newDirection)
                axSftTree1.Items.SortDependents(-1, 0, SftTreeSortTypeConstants.sortSftTreeAscending);
            else
                axSftTree1.Items.SortDependents(-1, 0, SftTreeSortTypeConstants.sortSftTreeDescending);
        }

        private void Form1_Load(object sender, System.EventArgs e) {
            axSftTree1.Dock = DockStyle.Fill;

            int itemIndex = axSftTree1.Items.Add("Progress Bars");
            axSftTree1.get_Cell(itemIndex, 1).Text = "SftTree/OCX supports progress bars as cell background (partial or full size).";

            int i = axSftTree1.Items.Add("Progress Bar - Full Size");
            axSftTree1.get_Item(i).Level = 1;
            axSftTree1.get_Cell(i, 0).ProgressMax = 100;  // maximum value 0-100
            axSftTree1.get_Cell(i, 0).ProgressValue = 33; // current value

            i = axSftTree1.Items.Add("Progress Bar - Partial");
            axSftTree1.get_Item(i).Level = 1;
            axSftTree1.get_Cell(i, 0).ProgressColorOrientation = SftTreeOrientationDefaultConstants.horizontalDefaultOrientationSftTree;
            axSftTree1.get_Cell(i, 0).ProgressStyle = SftTreeProgressStyleDefaultConstants.smallDefaultProgressStyleSftTree;
            axSftTree1.get_Cell(i, 0).ProgressMax = 200;  // maximum value 0-200
            axSftTree1.get_Cell(i, 0).ProgressValue = 33; // current value

            i = axSftTree1.Items.Add("Progress Bar - with gradient fill");
            axSftTree1.get_Item(i).Level = 1;
            axSftTree1.get_Cell(i, 0).ProgressColorOrientation = SftTreeOrientationDefaultConstants.horizontalDefaultOrientationSftTree;
            axSftTree1.get_Cell(i, 0).ProgressStyle = SftTreeProgressStyleDefaultConstants.smallDefaultProgressStyleSftTree;
            axSftTree1.get_Cell(i, 0).ProgressColor = (uint) ColorTranslator.ToOle(Color.FromArgb(128, 128, 0));
            axSftTree1.get_Cell(i, 0).ProgressColorEnd = (uint) ColorTranslator.ToOle(Color.FromArgb(255, 255, 0));
            axSftTree1.get_Cell(i, 0).ProgressMax = 50;   // maximum value 0-50
            axSftTree1.get_Cell(i, 0).ProgressValue = 40; // current value

            i = axSftTree1.Items.Add("Progress Bar - customizable colors");
            axSftTree1.get_Item(i).Level = 1;
            axSftTree1.get_Cell(i, 0).ProgressColorOrientation = SftTreeOrientationDefaultConstants.verticalDefaultOrientationSftTree;
            axSftTree1.get_Cell(i, 0).ProgressStyle = SftTreeProgressStyleDefaultConstants.smallDefaultProgressStyleSftTree;
            axSftTree1.get_Cell(i, 0).ProgressColor = (uint) ColorTranslator.ToOle(Color.FromArgb(128, 128, 0));
            axSftTree1.get_Cell(i, 0).ProgressColorEnd = (uint) ColorTranslator.ToOle(Color.FromArgb(255, 255, 0));
            axSftTree1.get_Cell(i, 0).ProgressMax = 150;   // maximum value 0-150
            axSftTree1.get_Cell(i, 0).ProgressValue = 40; // current value
            axSftTree1.get_Cell(i, 0).BackColor = (uint) ColorTranslator.ToOle(Color.FromKnownColor(KnownColor.Window));
            axSftTree1.get_Cell(i, 0).BackColorEnd = (uint)ColorTranslator.ToOle(Color.FromArgb(255, 0, 0));
            axSftTree1.get_Cell(i, 0).BackColorOrientation = SftTreeOrientationDefaultConstants.horizontalDefaultOrientationSftTree;


            itemIndex = axSftTree1.Items.Add("Supported Picture Types");
            axSftTree1.get_Cell(itemIndex, 1).Text = "SftTree/OCX supports numerous image types, such as GDI+, bitmaps, icons, ImageLists and also offers numerous built-in images.";

            // add GDI+ samples

            itemIndex = axSftTree1.Items.Add("GDI+ Images");
            axSftTree1.get_Item(itemIndex).Level = 1;
            axSftTree1.get_Cell(itemIndex, 1).Text = "All GDI+ images are supported, like GIF, JPEG, Exif, PNG, TIFF and device-independent bitmaps (up to 64bpp) with semi-transparent and translucent areas.";

            i = axSftTree1.Items.Add("PNG Sample with alpha-channel for translucent edges");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, picturePNG1.Image, SftTreeHAlignConstants.halignSftTreeRight);

            i = axSftTree1.Items.Add("Another PNG Sample with alpha-channel for translucent edges");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, picturePNG2.Image, SftTreeHAlignConstants.halignSftTreeRight);

            // add bitmap samples

            itemIndex = axSftTree1.Items.Add("Bitmaps");
            axSftTree1.get_Item(itemIndex).Level = 1;
            axSftTree1.get_Cell(itemIndex, 1).Text = "Bitmaps can be of varying sizes and also support Bitmap Transparency, which allows the background to show through the image (in areas selected by the bitmap designer).";

            i = axSftTree1.Items.Add("Large Bitmap");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, PictureLogo.Image, SftTreeHAlignConstants.halignSftTreeRight);
            // or, could also use the following (which is COM-style)
            // UpdatePictures(i, OLECvt.ToIPictureDisp(PictureLogo.Image), SftTreeHAlignConstants.halignSftTreeRight);

            i = axSftTree1.Items.Add("Various bitmap sizes");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, PictureSmallBitmap.Image, SftTreeHAlignConstants.halignSftTreeRight);
            // or, could also use the following (which is COM-style)
            // UpdatePictures(i, OLECvt.ToIPictureDisp(PictureSmallBitmap.Image), SftTreeHAlignConstants.halignSftTreeRight);

            // add icon samples

            itemIndex = axSftTree1.Items.Add("Icons");
            axSftTree1.get_Item(itemIndex).Level = 1;
            axSftTree1.get_Cell(itemIndex, 1).Text = "The supported icons can be standard size icons (32x32) or any other size supported by the operating system.";

            i = axSftTree1.Items.Add("Standard Icon (32x32)");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, PictureIcon.Image, SftTreeHAlignConstants.halignSftTreeRight);
            // or, could also use the following (which is COM-style)
            // UpdatePictures(i, OLECvt.ToIPictureDisp(PictureIcon.Image), SftTreeHAlignConstants.halignSftTreeRight);

            i = axSftTree1.Items.Add("Any other size");
            axSftTree1.get_Item(i).Level = 2;
            UpdateImages(i, PictureIconSmall.Image, SftTreeHAlignConstants.halignSftTreeRight);
            // or, could also use the following (which is COM-style)
            // UpdatePictures(i, OLECvt.ToIPictureDisp(PictureIconSmall.Image), SftTreeHAlignConstants.halignSftTreeRight);

            // add imagelist samples

            itemIndex = axSftTree1.Items.Add("ImageLists");
            axSftTree1.get_Item(itemIndex).Level = 1;
            axSftTree1.get_Cell(itemIndex, 1).Text = "Complete ImageList support simplifies bitmap handling and can avoid the limited resource availability on earlier Windows versions.";

            for (int c = 0 ; c < imageList1.Images.Count ; ++c) {
                i = axSftTree1.Items.Add("Image " + c.ToString());
                axSftTree1.get_Item(i).Level = 2;
                UpdateImageList(i, imageList1, c, SftTreeHAlignConstants.halignSftTreeRight);
            }

            // add color samples

            itemIndex = axSftTree1.Items.Add("Color Samples");
            axSftTree1.get_Item(itemIndex).Level = 1;
            axSftTree1.get_Cell(itemIndex, 1).Text = "Using the built-in color sample image, simple color selection can easily be implemented.  Color samples can display all colors available.";

            AddColor("Black", System.Drawing.Color.Black);
            AddColor("Blue", System.Drawing.Color.Blue);
            AddColor("Cyan", System.Drawing.Color.Cyan);
            AddColor("Green", System.Drawing.Color.Lime);
            AddColor("Magenta", System.Drawing.Color.Magenta);
            AddColor("Red", System.Drawing.Color.Red);
            AddColor("White", System.Drawing.Color.White);
            AddColor("Yellow", System.Drawing.Color.Yellow);

            AddColor("3DDKSHADOW - Dark shadow for 3D elements", System.Drawing.SystemColors.ControlDarkDark);
            AddColor("3DFACE - Face color for 3D elements", System.Drawing.SystemColors.Control);
            AddColor("3DHILIGHT - Edges facing the light source", System.Drawing.SystemColors.ControlLightLight);
            AddColor("3DLIGHT - Edges facing the light source", System.Drawing.SystemColors.ControlLight);
            AddColor("3DSHADOW - Edges facing away from the light source", System.Drawing.SystemColors.ControlDark);
            AddColor("INFOBK - Background color for tooltip controls", System.Drawing.SystemColors.Info);
            AddColor("INFOTEXT - text color for tooltip controls", System.Drawing.SystemColors.InfoText);
            AddColor("MENUTEXT - text in menus", System.Drawing.SystemColors.MenuText);
            AddColor("ACTIVEBORDER - Active window border", System.Drawing.SystemColors.ActiveBorder);
            AddColor("ACTIVECAPTION - Active window caption", System.Drawing.SystemColors.ActiveCaption);
            AddColor("APPWORKSPACE - Background color MDI applications", System.Drawing.SystemColors.AppWorkspace);
            AddColor("BACKGROUND - Desktop", System.Drawing.SystemColors.Desktop);
            AddColor("BTNFACE - Face shading on push buttons", System.Drawing.SystemColors.Control);
            AddColor("BTNHILIGHT - Highlight color for buttons", System.Drawing.SystemColors.ControlLightLight);
            AddColor("BTNSHADOW - Edge shading on push buttons", System.Drawing.SystemColors.ControlDark);
            AddColor("BTNTEXT - text on push buttons", System.Drawing.SystemColors.ControlText);
            AddColor("CAPTIONTEXT - text in caption", System.Drawing.SystemColors.ActiveCaptionText);
            AddColor("GRAYTEXT - Grayed (disabled); text", System.Drawing.SystemColors.GrayText);
            AddColor("HIGHLIGHT - Selected Item(s)", System.Drawing.SystemColors.Highlight);
            AddColor("HIGHLIGHTTEXT - text of selected item(s)", System.Drawing.SystemColors.HighlightText);
            AddColor("INACTIVEBORDER - Inactive window border", System.Drawing.SystemColors.InactiveBorder);
            AddColor("INACTIVECAPTION - Inactive window caption", System.Drawing.SystemColors.InactiveCaption);
            AddColor("INACTIVECAPTIONTEXT - Inactive caption text color", System.Drawing.SystemColors.InactiveCaptionText);
            AddColor("MENU - Menu background", System.Drawing.SystemColors.Menu);
            AddColor("SCROLLBAR - Scroll bar gray area", System.Drawing.SystemColors.ScrollBar);
            AddColor("WINDOW - Window background", System.Drawing.SystemColors.Window);
            AddColor("WINDOWFRAME - Window frame", System.Drawing.SystemColors.WindowFrame);
            AddColor("WINDOWTEXT - text in windows", System.Drawing.SystemColors.WindowText);

            // add predefined image samples

            itemIndex = axSftTree1.Items.Add("Predefined (Built-in) Pictures");
            axSftTree1.get_Cell(itemIndex, 1).Text = "Predefined images are available for commonly used items, such as check boxes, radio buttons, sort direction indicators and more...";

            itemIndex = axSftTree1.Items.Add("Check Boxes - Honors Windows Themes");
            axSftTree1.get_Item(itemIndex).Level = 1;

            AddBuiltinImage("Enabled, Selected Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxYes, 14, 14);
            AddBuiltinImage("Disabled, Selected Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxYesDisabled, 14, 14);
            AddBuiltinImage("Enabled Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNo, 14, 14);
            AddBuiltinImage("Disabled Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxNoDisabled, 14, 14);
            AddBuiltinImage("Enabled, Unknown Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxUnknown, 14, 14);
            AddBuiltinImage("Disabled, Unknown Check Box", SftTreeLib80.SftPictureImageConstants.sftImageCheckboxUnknownDisabled, 14, 14);

            itemIndex = axSftTree1.Items.Add("Radio Buttons - Honors Windows Themes");
            axSftTree1.get_Item(itemIndex).Level = 1;

            AddBuiltinImage("Enabled, Selected Radio Button", SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonYes, 14, 14);
            AddBuiltinImage("Disabled, Selected Radio Button", SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonYesDisabled, 14, 14);
            AddBuiltinImage("Enabled Radio Button", SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonNo, 14, 14);
            AddBuiltinImage("Disabled Radio Button", SftTreeLib80.SftPictureImageConstants.sftImageRadioButtonNoDisabled, 14, 14);

            itemIndex = axSftTree1.Items.Add("Up/Down Buttons - Honors Windows Themes");
            axSftTree1.get_Item(itemIndex).Level = 1;

            AddBuiltinImage("Enabled Up Button", SftTreeLib80.SftPictureImageConstants.sftImageUp, 14, 14);
            AddBuiltinImage("Disabled Up Button", SftTreeLib80.SftPictureImageConstants.sftImageUpDisabled, 14, 14);
            AddBuiltinImage("Enabled Down Button", SftTreeLib80.SftPictureImageConstants.sftImageDown, 14, 14);
            AddBuiltinImage("Disabled Down Button", SftTreeLib80.SftPictureImageConstants.sftImageDownDisabled, 14, 14);

            itemIndex = axSftTree1.Items.Add("Sort Direction Indicator");
            axSftTree1.get_Item(itemIndex).Level = 1;

            AddBuiltinImage("Enabled ascending Indicator", SftTreeLib80.SftPictureImageConstants.sftImageSortAsc, 8, 8);
            AddBuiltinImage("Disabled ascending Indicator", SftTreeLib80.SftPictureImageConstants.sftImageSortAscDisabled, 8, 8);
            AddBuiltinImage("Enabled Descending Indicator", SftTreeLib80.SftPictureImageConstants.sftImageSortDesc, 8, 8);
            AddBuiltinImage("Disabled Descending Indicator", SftTreeLib80.SftPictureImageConstants.sftImageSortDescDisabled, 8, 8);


            axSftTree1.RowHeaders.MakeOptimal(); // make the row headers optimal
            axSftTree1.get_Column(0).MakeOptimal(); // make the first column optimal
            axSftTree1.Items.RecalcHorizontalExtent(); // update horizontal scroll bar

            axSftTree1.get_Item(0).Selected = true;
            axSftTree1.Items.Current = 0;

            CopyImageFromCurrentItem();
        }

        private void axSftTree1_ItemClick(object sender, AxSftTreeLib80._DSftTreeEvents_ItemClickEvent e)
        {
            SftTreeAreaTypeConstants areaType = (SftTreeAreaTypeConstants) e.areaType;
            if (areaType == SftTreeAreaTypeConstants.constSftTreeExpandAll)
                axSftTree1.get_Item(e.itemIndex).Expand(true, true);
            else if (areaType == SftTreeAreaTypeConstants.constSftTreeColumn && e.colIndex == 0)
                SetSortDirection(!m_SortDirection);
            else if (areaType == SftTreeAreaTypeConstants.constSftTreeCellGraphic)
                ToggleImage(axSftTree1.get_Cell(e.itemIndex, e.colIndex).Image);
            else if (areaType == SftTreeAreaTypeConstants.constSftTreeItem)
                ToggleImage(axSftTree1.get_Item(e.itemIndex).Image);
            else if (areaType == SftTreeAreaTypeConstants.constSftTreeLabel)
                ToggleImage(axSftTree1.get_Item(e.itemIndex).LabelImage);
        }

        private void axSftTree1_ItemDblClick(object sender, AxSftTreeLib80._DSftTreeEvents_ItemDblClickEvent e) {
            SftTreeAreaTypeConstants areaType = (SftTreeAreaTypeConstants) e.areaType;
            if (areaType == SftTreeAreaTypeConstants.constSftTreeColumnRes) {
                axSftTree1.get_Column(e.colIndex).MakeOptimal(); // Make column width optimal
                axSftTree1.Items.RecalcHorizontalExtent(); // Update horizontal scroll bar
            } else if (areaType == SftTreeAreaTypeConstants.constSftTreeColumn && e.colIndex == 0) 
                SetSortDirection(!m_SortDirection);
            else if (areaType == SftTreeAreaTypeConstants.constSftTreeCellGraphic)
                ToggleImage(axSftTree1.get_Cell(e.itemIndex, e.colIndex).Image);
        }

        private void axSftTree1_SelectionChange(object sender, System.EventArgs e) {
            CopyImageFromCurrentItem();
        }

        private void timer1_Tick(object sender, EventArgs e) {
            // update all cells that have a progress bar by incrementing the progress value
            int items = axSftTree1.Items.Count;
            int cols = axSftTree1.ColumnsObj.Count;
            for (int item = 0; item < items; ++item) {
                ISftTreeCell cellObj;
                cellObj = axSftTree1.get_Cell(item, 0);
                if (cellObj.ProgressMax > 0)
                    cellObj.ProgressValue = (cellObj.ProgressValue + 4) % cellObj.ProgressMax;
            }
        }
    }
}
