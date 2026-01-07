using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools.Annotations;

namespace App.Properties
{
	// Token: 0x0200005A RID: 90
	public class AnnotationProperty
	{
		// Token: 0x06000375 RID: 885 RVA: 0x0000E90C File Offset: 0x0000CB0C
		public AnnotationProperty()
		{
			this._AnnUnit = 11;
			this._Color = Color.Red;
			this._AnnotationFont = new Font("Arial", 50f, FontStyle.Bold);
			this._BurnRulerFont = new Font("Arial", 14f, FontStyle.Regular);
			this._MarkerFont = new Font("Arial", 50f, FontStyle.Bold);
			this.GaugeLen = 30.0;
			this.TicmarkLen = 30.0;
			this.PenWidth = 1.5;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000E9AC File Offset: 0x0000CBAC
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000E9C3 File Offset: 0x0000CBC3
		[DisplayName("PenWidth")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình thước kẻ")]
		[Description("Độ dầy của nét bút vẽ(mặc định=1.5)")]
		public double PenWidth { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000E9CC File Offset: 0x0000CBCC
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000E9E3 File Offset: 0x0000CBE3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("GaugeLen")]
		[Category("Cấu hình thước kẻ")]
		[Description("Độ dài của các đường vuông góc 2 đầu mút(mặc định=30)")]
		public double GaugeLen { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000E9EC File Offset: 0x0000CBEC
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000EA03 File Offset: 0x0000CC03
		[Browsable(true)]
		[DisplayName("TicmarkLen")]
		[ReadOnly(false)]
		[Category("Cấu hình thước kẻ")]
		[Description("Độ dài của các điểm kết thúc 1 đơn vị đo(mặc định=30)")]
		public double TicmarkLen { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000EA23 File Offset: 0x0000CC23
		[ReadOnly(false)]
		[DisplayName("BurnRuler Font")]
		[Description("Font chữ của đơn vị đo thước kẻ khi in...")]
		[Browsable(true)]
		[Category("Cấu hình thước kẻ")]
		[XmlIgnore]
		public Font _BurnRulerFont { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0000EA49 File Offset: 0x0000CC49
		[Browsable(false)]
		[XmlElement("BurnRuler FontName")]
		public string _BurnRulerFontName
		{
			get
			{
				return this._BurnRulerFont.Name;
			}
			set
			{
				this._BurnRulerFont = new Font(value, this._BurnRulerFontsize, this._BurnRulerFontstyle);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0000EA68 File Offset: 0x0000CC68
		// (set) Token: 0x06000381 RID: 897 RVA: 0x0000EA85 File Offset: 0x0000CC85
		[XmlElement("BurnRuler Fontsize")]
		[Browsable(false)]
		public float _BurnRulerFontsize
		{
			get
			{
				return this._BurnRulerFont.Size;
			}
			set
			{
				this._BurnRulerFont = new Font(this._BurnRulerFontName, value, this._BurnRulerFontstyle);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		// (set) Token: 0x06000383 RID: 899 RVA: 0x0000EAC1 File Offset: 0x0000CCC1
		[XmlElement("BurnRuler Fontstyle")]
		[Browsable(false)]
		public FontStyle _BurnRulerFontstyle
		{
			get
			{
				return this._BurnRulerFont.Style;
			}
			set
			{
				this._BurnRulerFont = new Font(this._BurnRulerFontName, this._BurnRulerFontsize, value);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000EAE0 File Offset: 0x0000CCE0
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0000EAF7 File Offset: 0x0000CCF7
		[XmlIgnore]
		[DisplayName("Annotation Font")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình thước kẻ")]
		[Description("Font chữ của đơn vị đo thước kẻ...")]
		public Font _AnnotationFont { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0000EB00 File Offset: 0x0000CD00
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0000EB1D File Offset: 0x0000CD1D
		[Browsable(false)]
		[XmlElement("Annotation FontName")]
		public string _AnnotationFontName
		{
			get
			{
				return this._AnnotationFont.Name;
			}
			set
			{
				this._AnnotationFont = new Font(value, this._AnnotationFontsize, this._AnnotationFontstyle);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		// (set) Token: 0x06000389 RID: 905 RVA: 0x0000EB59 File Offset: 0x0000CD59
		[XmlElement("Annotation Fontsize")]
		[Browsable(false)]
		public float _AnnotationFontsize
		{
			get
			{
				return this._AnnotationFont.Size;
			}
			set
			{
				this._AnnotationFont = new Font(this._AnnotationFontName, value, this._AnnotationFontstyle);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000EB78 File Offset: 0x0000CD78
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0000EB95 File Offset: 0x0000CD95
		[Browsable(false)]
		[XmlElement("Annotation Fontstyle")]
		public FontStyle _AnnotationFontstyle
		{
			get
			{
				return this._AnnotationFont.Style;
			}
			set
			{
				this._AnnotationFont = new Font(this._AnnotationFontName, this._AnnotationFontsize, value);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0000EBCB File Offset: 0x0000CDCB
		[Description("Font chữ")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình thước kẻ")]
		[DisplayName("Marker Font")]
		public Font _MarkerFont { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0000EBF1 File Offset: 0x0000CDF1
		[Browsable(false)]
		[XmlElement("Marker FontName")]
		public string _MarkerFontName
		{
			get
			{
				return this._MarkerFont.Name;
			}
			set
			{
				this._MarkerFont = new Font(value, this._MarkerFontsize, this._MarkerFontstyle);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000EC10 File Offset: 0x0000CE10
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0000EC2D File Offset: 0x0000CE2D
		[Browsable(false)]
		[XmlElement("Marker Fontsize")]
		public float _MarkerFontsize
		{
			get
			{
				return this._MarkerFont.Size;
			}
			set
			{
				this._MarkerFont = new Font(this._MarkerFontName, value, this._MarkerFontstyle);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000EC4C File Offset: 0x0000CE4C
		// (set) Token: 0x06000393 RID: 915 RVA: 0x0000EC69 File Offset: 0x0000CE69
		[XmlElement("Marker Fontstyle")]
		[Browsable(false)]
		public FontStyle _MarkerFontstyle
		{
			get
			{
				return this._MarkerFont.Style;
			}
			set
			{
				this._MarkerFont = new Font(this._MarkerFontName, this._MarkerFontsize, value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000EC88 File Offset: 0x0000CE88
		// (set) Token: 0x06000395 RID: 917 RVA: 0x0000EC9F File Offset: 0x0000CE9F
		[ReadOnly(false)]
		[DisplayName("AnnUnit")]
		[Browsable(true)]
		[Category("Cấu hình thước kẻ")]
		[Description("Hiển thị tùy chọn nhập dấu khi chọn dấu khác Phải,trái,trên,dưới.")]
		public AnnUnit _AnnUnit { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000ECA8 File Offset: 0x0000CEA8
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0000ECBF File Offset: 0x0000CEBF
		[Category("Cấu hình đặt dấu")]
		[DisplayName("Color")]
		[Description("Màu sắc")]
		[XmlIgnore]
		[Browsable(true)]
		[ReadOnly(false)]
		public Color _Color { get; set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000ECC8 File Offset: 0x0000CEC8
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		[Browsable(false)]
		[XmlElement("_Color")]
		public string _MyColor
		{
			get
			{
				return this._Color.Name;
			}
			set
			{
				this._Color = Color.FromName(value);
			}
		}
	}
}
