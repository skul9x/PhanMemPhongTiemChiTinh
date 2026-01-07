using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools;

namespace App.Properties
{
	// Token: 0x02000053 RID: 83
	public class ThumbProperty
	{
		// Token: 0x06000238 RID: 568 RVA: 0x0000CE1C File Offset: 0x0000B01C
		public ThumbProperty()
		{
			this.ImageFormat = RasterImageFormat.Png;
			this.IMGWidth = 100;
			this.IMGHeight = 100;
			this.NormalColor = Color.WhiteSmoke;
			this.SelectedColor = Color.DarkOrange;
			this.FocusColor = Color.DarkOrange;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000CE74 File Offset: 0x0000B074
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000CE8B File Offset: 0x0000B08B
		[DisplayName("ImageFormat")]
		[Description("ImageFormat")]
		[ReadOnly(false)]
		[Category("Thumbnail settings")]
		[Browsable(true)]
		public RasterImageFormat ImageFormat { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000CE94 File Offset: 0x0000B094
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000CEAB File Offset: 0x0000B0AB
		[Browsable(true)]
		[DisplayName("IMGWidth")]
		[Description("IMG Width")]
		[ReadOnly(false)]
		[Category("Thumbnail settings")]
		public int IMGWidth { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000CEB4 File Offset: 0x0000B0B4
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000CECB File Offset: 0x0000B0CB
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("IMGHeight")]
		[Category("Thumbnail settings")]
		[Description("IMG Height")]
		public int IMGHeight { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000CEEB File Offset: 0x0000B0EB
		[Browsable(true)]
		[XmlIgnore]
		[Category("Thumbnail settings")]
		[ReadOnly(false)]
		[Description("FocusColor")]
		[DisplayName("Focus color")]
		public Color FocusColor { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000CEF4 File Offset: 0x0000B0F4
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000CF14 File Offset: 0x0000B114
		[XmlElement("FocusColor")]
		[Browsable(false)]
		public string _MyFocusColor
		{
			get
			{
				return this.FocusColor.Name;
			}
			set
			{
				this.FocusColor = Color.FromName(value);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000CF24 File Offset: 0x0000B124
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000CF3B File Offset: 0x0000B13B
		[DisplayName("Normal color")]
		[Description("NormalColor")]
		[XmlIgnore]
		[Browsable(true)]
		[Category("Thumbnail settings")]
		[ReadOnly(false)]
		public Color NormalColor { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000CF44 File Offset: 0x0000B144
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0000CF64 File Offset: 0x0000B164
		[Browsable(false)]
		[XmlElement("NormalColor")]
		public string _MyNormalColor
		{
			get
			{
				return this.NormalColor.Name;
			}
			set
			{
				this.NormalColor = Color.FromName(value);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000CF74 File Offset: 0x0000B174
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000CF8B File Offset: 0x0000B18B
		[DisplayName("Selected color")]
		[Category("Thumbnail settings")]
		[Description("SelectedColor")]
		[XmlIgnore]
		[ReadOnly(false)]
		[Browsable(true)]
		public Color SelectedColor { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000CF94 File Offset: 0x0000B194
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		[Browsable(false)]
		[XmlElement("SelectedColor")]
		public string _MySelectedColor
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
