using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace App.Properties
{
	// Token: 0x02000059 RID: 89
	public class MarkerProperty
	{
		// Token: 0x0600035A RID: 858 RVA: 0x0000E694 File Offset: 0x0000C894
		public MarkerProperty()
		{
			this.R = "R";
			this.L = "L";
			this.U = "U";
			this.L = "L";
			this.O = "O";
			this.MFont = new Font("Arial", 50f, FontStyle.Bold);
			this.ShowCustomMarker = true;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000E708 File Offset: 0x0000C908
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000E71F File Offset: 0x0000C91F
		[DisplayName("BrushColor")]
		[ReadOnly(false)]
		[Description("Màu nền của chữ. Chỉ có ý nghĩa khi Sử dụng nền chữ")]
		[Browsable(true)]
		[XmlIgnore]
		[Category("Cấu hình đặt dấu")]
		public Color BrushColor { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000E728 File Offset: 0x0000C928
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0000E748 File Offset: 0x0000C948
		[XmlElement("BrushColor")]
		[Browsable(false)]
		public string _BrushColor
		{
			get
			{
				return this.BrushColor.Name;
			}
			set
			{
				this.BrushColor = Color.FromName(value);
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000E758 File Offset: 0x0000C958
		// (set) Token: 0x06000360 RID: 864 RVA: 0x0000E76F File Offset: 0x0000C96F
		[ReadOnly(false)]
		[DisplayName("Nền chữ")]
		[Browsable(true)]
		[Category("Cấu hình đặt dấu")]
		[Description("Sử dụng nền chữ")]
		public bool UseBrush { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0000E778 File Offset: 0x0000C978
		// (set) Token: 0x06000362 RID: 866 RVA: 0x0000E78F File Offset: 0x0000C98F
		[Browsable(true)]
		[Category("Cấu hình đặt dấu")]
		[Description("Dấu phải")]
		[DisplayName("Right")]
		[ReadOnly(false)]
		public string R { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000E798 File Offset: 0x0000C998
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000E7AF File Offset: 0x0000C9AF
		[Category("Cấu hình đặt dấu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Left")]
		[Description("Dấu trái")]
		public string L { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000E7CF File Offset: 0x0000C9CF
		[DisplayName("Up")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình đặt dấu")]
		[Description("Dấu trên")]
		public string U { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0000E7EF File Offset: 0x0000C9EF
		[Description("Dấu dưới")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình đặt dấu")]
		[DisplayName("Bottom")]
		public string B { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000E7F8 File Offset: 0x0000C9F8
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000E80F File Offset: 0x0000CA0F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình đặt dấu")]
		[Description("Tùy chọn")]
		[DisplayName("Other")]
		public string O { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000E818 File Offset: 0x0000CA18
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000E82F File Offset: 0x0000CA2F
		[XmlIgnore]
		[DisplayName("Font")]
		[Description("Font chữ")]
		[ReadOnly(false)]
		[Category("Cấu hình đặt dấu")]
		[Browsable(true)]
		public Font MFont { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000E838 File Offset: 0x0000CA38
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0000E855 File Offset: 0x0000CA55
		[Browsable(false)]
		[XmlElement("FontName")]
		public string FontName
		{
			get
			{
				return this.MFont.Name;
			}
			set
			{
				this.MFont = new Font(value, this.Fontsize, this.Fontstyle);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000E874 File Offset: 0x0000CA74
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0000E891 File Offset: 0x0000CA91
		[XmlElement("Fontsize")]
		[Browsable(false)]
		public float Fontsize
		{
			get
			{
				return this.MFont.Size;
			}
			set
			{
				this.MFont = new Font(this.FontName, value, this.Fontstyle);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0000E8CD File Offset: 0x0000CACD
		[XmlElement("Fontstyle")]
		[Browsable(false)]
		public FontStyle Fontstyle
		{
			get
			{
				return this.MFont.Style;
			}
			set
			{
				this.MFont = new Font(this.FontName, this.Fontsize, value);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0000E903 File Offset: 0x0000CB03
		[DisplayName("ShowCustomMarker")]
		[Description("Hiển thị tùy chọn nhập dấu khi chọn dấu khác Phải,trái,trên,dưới.")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình đặt dấu")]
		public bool ShowCustomMarker { get; set; }
	}
}
