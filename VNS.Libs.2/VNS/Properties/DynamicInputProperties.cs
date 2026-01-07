using System;
using System.ComponentModel;
using System.Drawing;

namespace VNS.Properties
{
	// Token: 0x02000009 RID: 9
	public class DynamicInputProperties
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00003998 File Offset: 0x00001B98
		public DynamicInputProperties()
		{
			this.DynamicSize = new Size(378, 35);
			this.LabelSize = new Size(257, 35);
			this.TextSize = new Size(121, 22);
			this.RtfDynamicSize = new Size(378, 35);
			this.RtfLabelSize = new Size(257, 35);
			this.RtfTextSize = new Size(121, 22);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003A1C File Offset: 0x00001C1C
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00003A33 File Offset: 0x00001C33
		[DisplayName("Kích thước đối tượng")]
		[Browsable(true)]
		[Description("DynamicSize")]
		[ReadOnly(false)]
		[Category("DynamicInput Properties")]
		public Size DynamicSize { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003A3C File Offset: 0x00001C3C
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00003A53 File Offset: 0x00001C53
		[Description("LabelSize")]
		[DisplayName("Kích thước mô tả")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("DynamicInput Properties")]
		public Size LabelSize { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003A5C File Offset: 0x00001C5C
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00003A73 File Offset: 0x00001C73
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("DynamicInput Properties")]
		[DisplayName("Kích thước giá trị")]
		[Description("TextSize")]
		public Size TextSize { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003A7C File Offset: 0x00001C7C
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00003A93 File Offset: 0x00001C93
		[Description("DynamicSize")]
		[DisplayName("Kích thước đối tượng")]
		[Category("RichtextBox DynamicInput Properties")]
		[ReadOnly(false)]
		[Browsable(true)]
		public Size RtfDynamicSize { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003A9C File Offset: 0x00001C9C
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00003AB3 File Offset: 0x00001CB3
		[Category("RichtextBox DynamicInput Properties")]
		[Description("LabelSize")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Kích thước mô tả ")]
		public Size RtfLabelSize { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003ABC File Offset: 0x00001CBC
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00003AD3 File Offset: 0x00001CD3
		[Category("RichtextBox DynamicInput Properties")]
		[DisplayName("Kích thước giá trị ")]
		[Description("TextSize")]
		[Browsable(true)]
		[ReadOnly(false)]
		public Size RtfTextSize { get; set; }
	}
}
