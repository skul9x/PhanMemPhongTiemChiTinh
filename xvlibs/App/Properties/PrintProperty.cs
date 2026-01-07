using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Xml.Serialization;
using Leadtools;
using Leadtools.Drawing;
using Leadtools.ImageProcessing;
using Leadtools.MedicalViewer;

namespace App.Properties
{
	// Token: 0x02000054 RID: 84
	public class PrintProperty
	{
		// Token: 0x0600024B RID: 587 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		public PrintProperty()
		{
			this.Warning = "Warning: This image is not used for diagnostic";
			this.DicomPrint = true;
			this.FontPrint = new Font("Arial", 20f, FontStyle.Bold);
			this.DisplayPrintOption = false;
			this.SelectedColor = Color.DarkOrange;
			this.ShowPrintPreview = false;
			this.DicomPrintType = DicomPrintType.LT;
			this.VerifyPrint = VerifyType.LT;
			this.DicomStoreType = StoreType.LT;
			this.PrintQueue = true;
			this._CombineFastCommandFlags1 = CombineFastCommandFlags.SourceCopy;
			this._CombineFastCommandFlags2 = CombineFastCommandFlags.SourceNot;
			this.SleepTime = 1000;
			this.FilmBorderDensity = "BLACK";
			this.FilmMediumType = "BLUE FILM";
			this._RasterRegionCombineMode = RasterRegionCombineMode.Set;
			this.PrintForeColor = Color.White;
			this.X = 0;
			this.Y = 0;
			this.X_LEFT = 36;
			this.X_RIGHT = 0;
			this.Y_UP = 30;
			this.Y_DOWN = 20;
			this.TOP_BOTTOM_DISTANCE = 100;
			this.FROM_TOP = false;
			this.AllTheSame = false;
			this.ForcedTags = "Scale ";
			this.DummyDcmImg = "";
			this.DummyW = 10;
			this.DummyH = 10;
			this.BPP = 4;
			this.CurrentPrinterCode_Laser = "";
			this.CurrentPrinterCode_Film = "";
			this._RasterPaintSizeMode = RasterPaintSizeMode.FitAlways;
			this._HorizontalAlignMode = RasterPaintAlignMode.Center;
			this._VerticalAlignMode = RasterPaintAlignMode.Center;
			this._RasterPaintDisplayModeFlags = 16;
			this.ExcludeModalityList = "MR,CT,PET";
			this._RatioType = RatioType.Image_vs_Film;
			this.BurnRuler = true;
			this.PenDashStyle = DashStyle.Solid;
			this.PenWidth = 2f;
			this.UseOutline = true;
			this.PrintScreen = false;
			this.PrintRulerColor_Monochrome1 = Color.Black;
			this.PrintRulerColor_Monochrome1 = Color.White;
			this.UseBrush = false;
			this.NumberOfCharacter = 10;
			this.StandardImgWidth = 2560m;
			this.AutodetectFontRatio = true;
			this.FontRatioVsImg = 10m;
			this.RowIdx = 0;
			this._MedicalViewerTagAlignment = 4;
			this.MarginRightMinus = 50;
			this.XR = 0;
			this.YR = 0;
			this.ShowPrinterPropertiesInNextTime = true;
			this.SelectResolution = false;
			this.AutoDetectResolution = false;
			this.ManualResolution = true;
			this.UsePageSettings = false;
			this.VisiblePageSettings = false;
			this.ExtraHeightB = 100;
			this.ExtraHeightT = 100;
			this.SeperateImageAndInfo = false;
			this.OpenRule = "MR CT PT ES NM RF US MG OT RT XA SC-DX CR";
			this.ReCombined = "MR CT PT ES NM RF US MG OT RT XA SC";
			this.Nocombined = "DX,CR";
			this.StandardExtraHeight = 2560;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D278 File Offset: 0x0000B478
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000D28F File Offset: 0x0000B48F
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Open by RasCodecs (Modality List)-Open by DicomDataset(Modality List). Mẫu:CT,MR-DX,CR")]
		[Category("Image Settings")]
		[DisplayName("Open Rules")]
		public string OpenRule { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000D298 File Offset: 0x0000B498
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000D2AF File Offset: 0x0000B4AF
		[Description("Modality Nocombined")]
		[Browsable(true)]
		[DisplayName("Modality Nocombined")]
		[ReadOnly(false)]
		[Category("Image Settings")]
		public string Nocombined { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000D2CF File Offset: 0x0000B4CF
		[Browsable(true)]
		[DisplayName("Modality can recombined")]
		[ReadOnly(false)]
		[Category("Image Settings")]
		[Description("Modality can recombined")]
		public string ReCombined { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000D2EF File Offset: 0x0000B4EF
		[DisplayName("SeperateImageAndInfo")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Extra Height")]
		[Description("Tách ảnh và thông tin khi in Film")]
		public bool SeperateImageAndInfo { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000D30F File Offset: 0x0000B50F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Extra Height")]
		[Description("StandardExtraHeight")]
		[DisplayName("StandardExtraHeight")]
		public int StandardExtraHeight { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000D318 File Offset: 0x0000B518
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000D32F File Offset: 0x0000B52F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("ExtraHeight TOP")]
		[Category("Extra Height")]
		[Description("ExtraHeight TOP")]
		public int ExtraHeightT { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000D338 File Offset: 0x0000B538
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000D34F File Offset: 0x0000B54F
		[Browsable(true)]
		[DisplayName("ExtraHeight Bottom")]
		[ReadOnly(false)]
		[Category("Extra Height")]
		[Description("ExtraHeight Bottom")]
		public int ExtraHeightB { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000D358 File Offset: 0x0000B558
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000D36F File Offset: 0x0000B56F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Laser Printings")]
		[Description("Hiển thị phần cấu hình PageSettings")]
		[DisplayName("VisiblePageSettings")]
		public bool VisiblePageSettings { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000D378 File Offset: 0x0000B578
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000D38F File Offset: 0x0000B58F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Sử dụng các giá trị canh lề tại phần cấu hình PageSettings")]
		[DisplayName("UsePageSettings")]
		public bool UsePageSettings { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000D398 File Offset: 0x0000B598
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000D3AF File Offset: 0x0000B5AF
		[DisplayName("ManualResolution")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Đặt giá trị X và Y bằng giá trị cụ thể nào đó. Thứ tự ưu tiên: SelectResolution-->ManualResolution-->AutoDetectResolution")]
		public bool ManualResolution { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000D3CF File Offset: 0x0000B5CF
		[DisplayName("AutoDetectResolution")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Tự động dò độ tương phản khi không sử dụng các thuộc tính PrinterResolutions,PaperSources,PaperSizes. Thứ tự ưu tiên: SelectResolution-->ManualResolution-->AutoDetectResolution")]
		public bool AutoDetectResolution { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000D3D8 File Offset: 0x0000B5D8
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000D3EF File Offset: 0x0000B5EF
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("SelectResolution")]
		[Category("Laser Printings")]
		[Description("Tự chọn và sử dụng các thuộc tính PrinterResolutions,PaperSources,PaperSizes. Thứ tự ưu tiên: SelectResolution-->ManualResolution-->AutoDetectResolution")]
		public bool SelectResolution { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000D40F File Offset: 0x0000B60F
		[Browsable(true)]
		[DisplayName("Show Printer Settings in next time")]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Show Printer Settings in next time")]
		public bool ShowPrinterPropertiesInNextTime { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000D418 File Offset: 0x0000B618
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000D42F File Offset: 0x0000B62F
		[DisplayName("PaperSizes")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("PaperSizes")]
		public int PaperSizes { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000D438 File Offset: 0x0000B638
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000D44F File Offset: 0x0000B64F
		[Category("Laser Printings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("PaperSources")]
		[DisplayName("PaperSources")]
		public int PaperSources { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000D458 File Offset: 0x0000B658
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000D46F File Offset: 0x0000B66F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("PrinterResolutions")]
		[DisplayName("PrinterResolutions")]
		public int PrinterResolutions { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000D478 File Offset: 0x0000B678
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000D48F File Offset: 0x0000B68F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("X Resolution")]
		[DisplayName("X Resolution")]
		public int XR { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000D498 File Offset: 0x0000B698
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000D4AF File Offset: 0x0000B6AF
		[Category("Laser Printings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Y Resolutions")]
		[DisplayName("Y Resolution")]
		public int YR { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000D4CF File Offset: 0x0000B6CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Margin right minus")]
		[DisplayName("Margin right minus")]
		public int MarginRightMinus { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000D4EF File Offset: 0x0000B6EF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Laser Printings")]
		[Description("Mặc định=RasterPaintSizeMode.FitAlways")]
		[DisplayName("RasterPaintSizeMode")]
		public RasterPaintSizeMode _RasterPaintSizeMode { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000D50F File Offset: 0x0000B70F
		[Category("Laser Printings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Mặc định=RasterPaintAlignMode.Center")]
		[DisplayName("HorizontalAlignMode")]
		public RasterPaintAlignMode _HorizontalAlignMode { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000D518 File Offset: 0x0000B718
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000D52F File Offset: 0x0000B72F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser Printings")]
		[Description("Mặc định=RasterPaintAlignMode.Center")]
		[DisplayName("VerticalAlignMode")]
		public RasterPaintAlignMode _VerticalAlignMode { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000D538 File Offset: 0x0000B738
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000D54F File Offset: 0x0000B74F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Laser Printings")]
		[Description("Mặc định=RasterPaintDisplayModeFlags.ScaleToGray")]
		[DisplayName("RasterPaintDisplayModeFlags")]
		public RasterPaintDisplayModeFlags _RasterPaintDisplayModeFlags { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000D558 File Offset: 0x0000B758
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000D56F File Offset: 0x0000B76F
		[DisplayName("DummyDcmImg")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Dummy Printings")]
		[Description("File đường dẫn ảnh Dicom trắng dùng để in kèm khi ghép film không đủ khung")]
		public string DummyDcmImg { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000D578 File Offset: 0x0000B778
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000D58F File Offset: 0x0000B78F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Width")]
		[Category("Dummy Printings")]
		[Description("Chiều rộng")]
		public int DummyW { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000D598 File Offset: 0x0000B798
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000D5AF File Offset: 0x0000B7AF
		[Browsable(true)]
		[DisplayName("Heigh")]
		[ReadOnly(false)]
		[Category("Dummy Printings")]
		[Description("Chiều cao")]
		public int DummyH { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000D5CF File Offset: 0x0000B7CF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Dummy Printings")]
		[Description("Bit per pixel")]
		[DisplayName("BPP")]
		public int BPP { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000D5EF File Offset: 0x0000B7EF
		[Category("Annotations Printings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Các Tag bắt buộc phải hiển thị khi in. Danh sách cách nhau bởi dấu cách(Patient_ID, PatientName_Age_Sex, Bodypart/Viewposition, Print_date, Study_date, Hospital_Name, Department_Name, kVp_mAs,Scale)")]
		[DisplayName("ForcedTags")]
		public string ForcedTags { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000D60F File Offset: 0x0000B80F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Annotations Printings")]
		[Description("True=Ảnh nào cũng in đủ các góc như phần cấu hình Annotations. False=Hệ thống tự xác định")]
		[DisplayName("Ảnh nào cũng in chữ như nhau")]
		public bool AllTheSame { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000D618 File Offset: 0x0000B818
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000D62F File Offset: 0x0000B82F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser warning")]
		[Description("Có tất cả 6 hàng in đánh số vị trí từ 0 đến 5")]
		[DisplayName("Hàng in")]
		public int RowIdx { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000D638 File Offset: 0x0000B838
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000D64F File Offset: 0x0000B84F
		[Category("Laser warning")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("FROM TOP(true) OR FROM BOTTOM(false)")]
		[DisplayName("FROM TOP")]
		public bool FROM_TOP { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000D658 File Offset: 0x0000B858
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000D66F File Offset: 0x0000B86F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser warning")]
		[Description("Vị trí in cảnh báo laser(Chú ý: Các vị trí center chỉ được in ở hàng trên cùng hoặc dưới cùng)")]
		[DisplayName("LaserWarningTagAlignment")]
		public MedicalViewerTagAlignment _MedicalViewerTagAlignment { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000D678 File Offset: 0x0000B878
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000D68F File Offset: 0x0000B88F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser warning")]
		[Description("TOP(OR BOTTOM) DISTANCE")]
		[DisplayName("TOP(OR BOTTOM) DISTANCE")]
		public int TOP_BOTTOM_DISTANCE { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000D698 File Offset: 0x0000B898
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000D6AF File Offset: 0x0000B8AF
		[Category("Start point")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("X_RIGHT(0)")]
		[DisplayName("X_RIGHT")]
		public int X_RIGHT { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000D6B8 File Offset: 0x0000B8B8
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000D6CF File Offset: 0x0000B8CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Start point")]
		[Description("X_LEFT(36)")]
		[DisplayName("X_LEFT")]
		public int X_LEFT { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000D6EF File Offset: 0x0000B8EF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Start point")]
		[Description("Y_UP(30)")]
		[DisplayName("Y_UP")]
		public int Y_UP { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000D70F File Offset: 0x0000B90F
		[Category("Start point")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Y_DOWN(20)")]
		[DisplayName("Y_DOWN")]
		public int Y_DOWN { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000D718 File Offset: 0x0000B918
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000D72F File Offset: 0x0000B92F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("OutLine Text")]
		[Description("X")]
		[DisplayName("X")]
		public int X { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000D738 File Offset: 0x0000B938
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000D74F File Offset: 0x0000B94F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("OutLine Text")]
		[Description("Y")]
		[DisplayName("Y")]
		public int Y { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000D758 File Offset: 0x0000B958
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000D76F File Offset: 0x0000B96F
		[Category("Cấu hình chung")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Loại ảnh không cho phép hiển thị và in tại chức năng Quản lý in ảnh. Ví dụ, MR,CT,PET")]
		[DisplayName("Exclude Modality List")]
		public string ExcludeModalityList { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000D778 File Offset: 0x0000B978
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000D78F File Offset: 0x0000B98F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("Mang các giá trị: BLACK,WHITE. Mặc định=Black")]
		[DisplayName("FilmBorderDensity")]
		public string FilmBorderDensity { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000D798 File Offset: 0x0000B998
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000D7AF File Offset: 0x0000B9AF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("Mang các giá trị: BLUE FILM, CLEAR FILM, PAPER, MAMMO BLUE FILM. Mặc định=BLUE FILM")]
		[DisplayName("FilmMediumType")]
		public string FilmMediumType { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000D7CF File Offset: 0x0000B9CF
		[Category("Cấu hình chung")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Thời gian nghỉ sau khi thực hiện lệnh in(tính bằng mili giây). Sau đó người dùng có thể thực hiện tác vụ khác")]
		[DisplayName("Thời gian nghỉ")]
		public int SleepTime { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000D7EF File Offset: 0x0000B9EF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("RasterRegionCombineMode(default=set)!")]
		[DisplayName("RasterRegionCombineMode")]
		public RasterRegionCombineMode _RasterRegionCombineMode { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000D80F File Offset: 0x0000BA0F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chung")]
		[Description("Phần này căn cứ vào từng thiết bị tạo ảnh. Thường là giá trị SourceNot hoặc SourceCopy!")]
		[DisplayName("Cách burn chữ trên film cho ảnh Monochrome1")]
		public CombineFastCommandFlags _CombineFastCommandFlags1 { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000D818 File Offset: 0x0000BA18
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000D82F File Offset: 0x0000BA2F
		[Category("Cấu hình chung")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Phần này căn cứ vào từng thiết bị tạo ảnh. Thường là giá trị SourceNot hoặc SourceCopy!")]
		[DisplayName("Cách burn chữ trên film cho ảnh Monochrome2")]
		public CombineFastCommandFlags _CombineFastCommandFlags2 { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000D838 File Offset: 0x0000BA38
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000D84F File Offset: 0x0000BA4F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Laser warning")]
		[Description("Dòng cảnh báo khi thực hiện in laser. Ví dụ: Ảnh này không nên dùng cho chẩn đoán!")]
		[DisplayName("Cảnh báo khi in laser")]
		public string Warning { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000D858 File Offset: 0x0000BA58
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000D86F File Offset: 0x0000BA6F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chung")]
		[Description("In dicom =true . In laser=false")]
		[DisplayName("In Dicom")]
		public bool DicomPrint { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000D878 File Offset: 0x0000BA78
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000D88F File Offset: 0x0000BA8F
		[DisplayName("Hiển thị ảnh thumbnail tại chức năng Quản lý in")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("true=Hiển thị;false=Không hiển thị")]
		public bool ShowThumbnail { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000D898 File Offset: 0x0000BA98
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000D8AF File Offset: 0x0000BAAF
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Cách tính tỉ lệ")]
		[Category("Cấu hình chung")]
		[Description("Film_vs_Image=Kích thước Film in chia cho kích thước ảnh; Image_vs_Film=Kích thước ảnh chia cho kích thước Film in")]
		public RatioType _RatioType { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000D8CF File Offset: 0x0000BACF
		[Browsable(true)]
		[DisplayName("Ruler.Pen DashStyle")]
		[ReadOnly(false)]
		[Category("Cấu hình in thước kẻ")]
		[Description("Ruler.Pen DashStyle")]
		public DashStyle PenDashStyle { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000D8EF File Offset: 0x0000BAEF
		[DisplayName("In cả thước kẻ")]
		[Description("true= in cả thước kẻ. False= không in thước kẻ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in thước kẻ")]
		public bool BurnRuler { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000D8F8 File Offset: 0x0000BAF8
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000D90F File Offset: 0x0000BB0F
		[DisplayName("Độ dầy thước kẻ khi in")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in thước kẻ")]
		[Description("Độ dầy thước kẻ khi in(mặc định=1.5)")]
		public float PenWidth { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000D918 File Offset: 0x0000BB18
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000D92F File Offset: 0x0000BB2F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chung")]
		[Description("Print screen")]
		[DisplayName("Print Screen")]
		public bool PrintScreen { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000D938 File Offset: 0x0000BB38
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000D94F File Offset: 0x0000BB4F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("In Text outline")]
		[Category("OutLine Text")]
		[Description("true=In chữ nổi 3D;false= in chữ phẳng(không có outline)")]
		public bool UseOutline { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000D958 File Offset: 0x0000BB58
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000D96F File Offset: 0x0000BB6F
		[Browsable(true)]
		[DisplayName("UseBrush")]
		[ReadOnly(false)]
		[Category("OutLine Text")]
		[Description("UseBrush")]
		public bool UseBrush { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000D978 File Offset: 0x0000BB78
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000D98F File Offset: 0x0000BB8F
		[DisplayName("In theo hàng đợi")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("true=In ảnh dicom theo cơ chế hàng đợi nhằm tăng hiệu năng hệ thống")]
		public bool PrintQueue { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000D998 File Offset: 0x0000BB98
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000D9AF File Offset: 0x0000BBAF
		[Category("Cấu hình chung")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Kiểu test máy in Dicom)")]
		[DisplayName("Kiểu test Dicom")]
		public VerifyType VerifyPrint { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000D9CF File Offset: 0x0000BBCF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chung")]
		[Description("Kiểu in ra máy in Dicom")]
		[DisplayName("Kiểu in Dicom")]
		public DicomPrintType DicomPrintType { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000D9EF File Offset: 0x0000BBEF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình font chữ khi in")]
		[Description("0=Tính theo chiều rộng chuẩn của ảnh.<>0=Tính theo số lượng font này")]
		[DisplayName("Số lượng chữ tối đa in 1 hàng trên ảnh")]
		public int NumberOfCharacter { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000DA0F File Offset: 0x0000BC0F
		[DisplayName("AutodetectFontRatio")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình font chữ khi in")]
		[Description("true=Tự động tính lại cỡ chữ trên từng khung ảnh khi in theo tỉ lệ giữa chiều rộng chuẩn và Font chuẩn. False= Giữ nguyên font chuẩn")]
		public bool AutodetectFontRatio { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000DA18 File Offset: 0x0000BC18
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000DA2F File Offset: 0x0000BC2F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("StandardImgWidth")]
		[Category("Cấu hình font chữ khi in")]
		[Description("Kích cỡ tiêu chuẩn của ảnh dùng để tự động tính toán lại font chữ khi in với các ảnh có biến động phóng to - thu nhỏ")]
		public decimal StandardImgWidth { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000DA38 File Offset: 0x0000BC38
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000DA4F File Offset: 0x0000BC4F
		[Browsable(true)]
		[DisplayName("FontRatioVsImg")]
		[ReadOnly(false)]
		[Category("Cấu hình font chữ khi in")]
		[Description("Tỉ lệ font OverlayTextSize so với Chiều rộng của ảnh")]
		public decimal FontRatioVsImg { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000DA58 File Offset: 0x0000BC58
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000DA6F File Offset: 0x0000BC6F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình chung")]
		[Description("Kiểu Dicom Store")]
		[DisplayName("Kiểu Dicom Store")]
		public StoreType DicomStoreType { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000DA78 File Offset: 0x0000BC78
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000DA8F File Offset: 0x0000BC8F
		[Category("Hiển thị form in ảnh")]
		[ReadOnly(false)]
		[Browsable(false)]
		[Description("Mã máy in film sử dụng lần gần nhất")]
		[DisplayName("PrinterCode_Film")]
		public string CurrentPrinterCode_Film { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000DA98 File Offset: 0x0000BC98
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000DAAF File Offset: 0x0000BCAF
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Hiển thị form in ảnh")]
		[Description("Mã máy in Laser sử dụng lần gần nhất")]
		[DisplayName("PrinterCode_Laser")]
		public string CurrentPrinterCode_Laser { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000DAB8 File Offset: 0x0000BCB8
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000DACF File Offset: 0x0000BCCF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Hiển thị form in ảnh")]
		[Description("Hiển thị form in ảnh")]
		[DisplayName("PrintPreview")]
		public bool ShowPrintPreview { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000DAEF File Offset: 0x0000BCEF
		[ReadOnly(false)]
		[Browsable(true)]
		[XmlIgnore]
		[Category("Cấu hình font chữ khi in")]
		[Description("Chọn font chữ in trên film hoặc giấy in")]
		[DisplayName("Font chữ")]
		public Font FontPrint { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000DB15 File Offset: 0x0000BD15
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000DB34 File Offset: 0x0000BD34
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000DB51 File Offset: 0x0000BD51
		[Browsable(false)]
		[XmlElement("Fontsize")]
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000DB70 File Offset: 0x0000BD70
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000DB8D File Offset: 0x0000BD8D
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

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000DBAC File Offset: 0x0000BDAC
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000DBC3 File Offset: 0x0000BDC3
		[DisplayName("Hiển thị tùy chọn in")]
		[ReadOnly(false)]
		[Category("Cấu hình in mặc định")]
		[Description("Cấu hình hiển thị tùy chọn in hay không?")]
		[Browsable(true)]
		public bool DisplayPrintOption { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000DBE3 File Offset: 0x0000BDE3
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in thước kẻ")]
		[Description("True=màu trắng(xám). False=Màu đen")]
		[DisplayName("Màu sắc thước kẻ khi in")]
		public bool PrintRulerColor { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000DBEC File Offset: 0x0000BDEC
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000DC03 File Offset: 0x0000BE03
		[Category("Cấu hình in thước kẻ")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Màu Ruler với ảnh Monochrome1(Muốn in chữ đen thì để màu trắng, chữ trắng để màu đen)")]
		[DisplayName("Màu Ruler với ảnh Monochrome1")]
		public Color PrintRulerColor_Monochrome1 { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000DC0C File Offset: 0x0000BE0C
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		[Browsable(false)]
		[XmlElement("PrintRulerColor_Monochrome1")]
		public string _PrintRulerColor_Monochrome1
		{
			get
			{
				return this.PrintRulerColor_Monochrome1.Name;
			}
			set
			{
				this.PrintRulerColor_Monochrome1 = Color.FromName(value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000DC53 File Offset: 0x0000BE53
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(true)]
		[Category("Cấu hình in thước kẻ")]
		[Description("Màu Ruler với ảnh Monochrome2(Muốn in chữ đen thì để màu đen, chữ trắng để màu trắng)")]
		[DisplayName("Màu Ruler với ảnh Monochrome2")]
		public Color PrintRulerColor_Monochrome2 { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		[Browsable(false)]
		[XmlElement("PrintRulerColor_Monochrome2")]
		public string _PrintRulerColor_Monochrome2
		{
			get
			{
				return this.PrintRulerColor_Monochrome2.Name;
			}
			set
			{
				this.PrintRulerColor_Monochrome2 = Color.FromName(value);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000DC8C File Offset: 0x0000BE8C
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0000DCA3 File Offset: 0x0000BEA3
		[DisplayName("Màu in chữ trên Film")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[Description("Màu in chữ trên Film")]
		public Color PrintForeColor { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000DCAC File Offset: 0x0000BEAC
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000DCCC File Offset: 0x0000BECC
		[XmlElement("PrintForeColor")]
		[Browsable(false)]
		public string _PrintForeColor
		{
			get
			{
				return this.PrintForeColor.Name;
			}
			set
			{
				this.PrintForeColor = Color.FromName(value);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000DCF3 File Offset: 0x0000BEF3
		[Description("Màu các mục cỡ phim(cỡ giấy), chiều in(Ngang, dọc) khi được lựa chọn")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình màu sắc")]
		[DisplayName("Màu tùy chọn")]
		public Color SelectedColor { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000DCFC File Offset: 0x0000BEFC
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000DD1C File Offset: 0x0000BF1C
		[Browsable(false)]
		[XmlElement("SelectedColor")]
		public string _MyColor
		{
			get
			{
				return this.SelectedColor.Name;
			}
			set
			{
				this.SelectedColor = Color.FromName(value);
			}
		}
	}
}
