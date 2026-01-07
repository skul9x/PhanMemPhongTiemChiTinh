using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools;
using Leadtools.ImageProcessing;

namespace App.Properties
{
	// Token: 0x02000055 RID: 85
	public class ConvertProperty
	{
		// Token: 0x060002EE RID: 750 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		public ConvertProperty()
		{
			this.FolderOptions = 0;
			this.formatList = "PNG";
			this.ImgFolder = "Select destination folder";
			this.RebuildImgPath = false;
			this.BurnPatientInfo = true;
			this.RemainImgSize = true;
			this.ImgWidth = 2560;
			this.OriginalWidth = 2560;
			this.CTImgHeight = 512;
			this.CTImgWidth = 512;
			this.ImgHeight = 3072;
			this._CombineFastCommandFlags_MONO1 = CombineFastCommandFlags.SourceNot;
			this._CombineFastCommandFlags_MONO2 = CombineFastCommandFlags.SourceCopy;
			this._RasterRegionCombineMode_MONO2 = RasterRegionCombineMode.Set;
			this._RasterRegionCombineMode_MONO1 = RasterRegionCombineMode.Set;
			this.FontPrint = new Font("Arial", 60f, FontStyle.Bold);
			this.CTFontPrint = new Font("Arial", 20f, FontStyle.Bold);
			this.PrintBottom = false;
			this.AllowConvertFolder = false;
			this.LimitedNumber = "";
			this.CT_PET_MRI_Modality = "MR CT PT ES NM RF US MG OT RT XA SC";
			this.X = 5;
			this.Y = -5;
			this.X_LEFT = 36;
			this.X_RIGHT = 0;
			this.Y_UP = 30;
			this.Y_DOWN = 20;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000DE64 File Offset: 0x0000C064
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000DE7B File Offset: 0x0000C07B
		[DisplayName("X_RIGHT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Start point")]
		[Description("X_RIGHT(0)")]
		public int X_RIGHT { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000DE84 File Offset: 0x0000C084
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000DE9B File Offset: 0x0000C09B
		[DisplayName("X_LEFT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Start point")]
		[Description("X_LEFT(36)")]
		public int X_LEFT { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000DEBB File Offset: 0x0000C0BB
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Start point")]
		[Description("Y_UP(30)")]
		[DisplayName("Y_UP")]
		public int Y_UP { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000DEDB File Offset: 0x0000C0DB
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Start point")]
		[Description("Y_DOWN(20)")]
		[DisplayName("Y_DOWN")]
		public int Y_DOWN { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000DEE4 File Offset: 0x0000C0E4
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000DEFB File Offset: 0x0000C0FB
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("X")]
		[Category("OutLine Text")]
		[Description("X")]
		public int X { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000DF04 File Offset: 0x0000C104
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000DF1B File Offset: 0x0000C11B
		[Browsable(true)]
		[DisplayName("Y")]
		[ReadOnly(false)]
		[Category("OutLine Text")]
		[Description("Y")]
		public int Y { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000DF24 File Offset: 0x0000C124
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000DF3B File Offset: 0x0000C13B
		[Browsable(true)]
		[DisplayName("CT_PET_MRI_Modality")]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("CT_PET_MRI_Modality")]
		public string CT_PET_MRI_Modality { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000DF44 File Offset: 0x0000C144
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000DF5B File Offset: 0x0000C15B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("LimitedNumber")]
		[Category("Convert settings")]
		[Description("Super Admin can create this number")]
		public string LimitedNumber { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000DF64 File Offset: 0x0000C164
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000DF7B File Offset: 0x0000C17B
		[Browsable(true)]
		[DisplayName("AllowConvertImageFolder")]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("Allowed convert dicom image folder to PGN,JPG,...")]
		public bool AllowConvertFolder { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000DF84 File Offset: 0x0000C184
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000DF9B File Offset: 0x0000C19B
		[DisplayName("FontPrint")]
		[Description("FontPrint")]
		[Category("Convert settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		[XmlIgnore]
		public Font FontPrint { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000DFC1 File Offset: 0x0000C1C1
		[Browsable(false)]
		[XmlElement("FontName")]
		public string FontName
		{
			get
			{
				return this.FontPrint.Name;
			}
			set
			{
				this.FontPrint = new Font(value, this.Fontsize, this.Fontstyle);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000DFFD File Offset: 0x0000C1FD
		[XmlElement("Fontsize")]
		[Browsable(false)]
		public float Fontsize
		{
			get
			{
				return this.FontPrint.Size;
			}
			set
			{
				this.FontPrint = new Font(this.FontName, value, this.Fontstyle);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000E01C File Offset: 0x0000C21C
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000E039 File Offset: 0x0000C239
		[XmlElement("Fontstyle")]
		[Browsable(false)]
		public FontStyle Fontstyle
		{
			get
			{
				return this.FontPrint.Style;
			}
			set
			{
				this.FontPrint = new Font(this.FontName, this.Fontsize, value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000E058 File Offset: 0x0000C258
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000E06F File Offset: 0x0000C26F
		[XmlIgnore]
		[DisplayName("CTFontPrint")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("CTFontPrint")]
		public Font CTFontPrint { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000E078 File Offset: 0x0000C278
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000E095 File Offset: 0x0000C295
		[Browsable(false)]
		[XmlElement("CTFontName")]
		public string CTFontName
		{
			get
			{
				return this.CTFontPrint.Name;
			}
			set
			{
				this.CTFontPrint = new Font(value, this.CTFontsize, this.CTFontstyle);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000E0D1 File Offset: 0x0000C2D1
		[XmlElement("CTFontsize")]
		[Browsable(false)]
		public float CTFontsize
		{
			get
			{
				return this.CTFontPrint.Size;
			}
			set
			{
				this.CTFontPrint = new Font(this.CTFontName, value, this.CTFontstyle);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000E10D File Offset: 0x0000C30D
		[Browsable(false)]
		[XmlElement("CTFontstyle")]
		public FontStyle CTFontstyle
		{
			get
			{
				return this.CTFontPrint.Style;
			}
			set
			{
				this.CTFontPrint = new Font(this.CTFontName, this.CTFontsize, value);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000E12C File Offset: 0x0000C32C
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000E143 File Offset: 0x0000C343
		[Browsable(true)]
		[DisplayName("Original Width")]
		[ReadOnly(false)]
		[Category("Original Width")]
		[Description("Original Width")]
		public int OriginalWidth { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000E14C File Offset: 0x0000C34C
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000E163 File Offset: 0x0000C363
		[DisplayName("CombineFastCommandFlags1")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("SourceNot or SourceCopy!")]
		public CombineFastCommandFlags _CombineFastCommandFlags_MONO1 { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000E16C File Offset: 0x0000C36C
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000E183 File Offset: 0x0000C383
		[DisplayName("RasterRegionCombineMode1")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("RasterRegionCombineMode.Set!")]
		public RasterRegionCombineMode _RasterRegionCombineMode_MONO1 { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000E18C File Offset: 0x0000C38C
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000E1A3 File Offset: 0x0000C3A3
		[DisplayName("CombineFastCommandFlags2")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("SourceNot or SourceCopy!")]
		public CombineFastCommandFlags _CombineFastCommandFlags_MONO2 { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000E1AC File Offset: 0x0000C3AC
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000E1C3 File Offset: 0x0000C3C3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("RasterRegionCombineMode2")]
		[Category("Convert settings")]
		[Description("RasterRegionCombineMode.Set!")]
		public RasterRegionCombineMode _RasterRegionCombineMode_MONO2 { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000E1CC File Offset: 0x0000C3CC
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000E1E3 File Offset: 0x0000C3E3
		[Browsable(true)]
		[DisplayName("CTImg Width")]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("CTImg Width")]
		public int CTImgWidth { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000E1EC File Offset: 0x0000C3EC
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000E203 File Offset: 0x0000C403
		[DisplayName("CTImg Height")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("CTImg Height")]
		public int CTImgHeight { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000E20C File Offset: 0x0000C40C
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000E223 File Offset: 0x0000C423
		[Category("Convert settings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("ImgWidth")]
		[DisplayName("ImgWidth")]
		public int ImgWidth { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E22C File Offset: 0x0000C42C
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000E243 File Offset: 0x0000C443
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("ImgHeight")]
		[DisplayName("ImgHeight")]
		public int ImgHeight { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000E24C File Offset: 0x0000C44C
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000E263 File Offset: 0x0000C463
		[DisplayName("PrintBottom")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("PrintBottom")]
		public bool PrintBottom { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000E26C File Offset: 0x0000C46C
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000E283 File Offset: 0x0000C483
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("RemainImgSize")]
		[DisplayName("RemainImgSize")]
		public bool RemainImgSize { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000E28C File Offset: 0x0000C48C
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000E2A3 File Offset: 0x0000C4A3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Convert settings")]
		[Description("BurnPatientInfo")]
		[DisplayName("BurnPatientInfo")]
		public bool BurnPatientInfo { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000E2AC File Offset: 0x0000C4AC
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0000E2C3 File Offset: 0x0000C4C3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("RebuildImgPath")]
		[Category("Convert settings")]
		[Description("RebuildImgPath")]
		public bool RebuildImgPath { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000E2CC File Offset: 0x0000C4CC
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000E2E3 File Offset: 0x0000C4E3
		[Browsable(true)]
		[DisplayName("formatList")]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("formatList")]
		public string formatList { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000E303 File Offset: 0x0000C503
		[Browsable(true)]
		[DisplayName("ImgFolder")]
		[ReadOnly(false)]
		[Category("Convert settings")]
		[Description("ImgFolder")]
		public string ImgFolder { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000E30C File Offset: 0x0000C50C
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000E323 File Offset: 0x0000C523
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("FolderOptions")]
		[Category("Convert settings")]
		[Description("FolderOptions")]
		public int FolderOptions { get; set; }
	}
}
