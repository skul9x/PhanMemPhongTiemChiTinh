using System;
using System.ComponentModel;
using System.Drawing;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000067 RID: 103
	public class DynamicInputProperties
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x00020CA4 File Offset: 0x0001EEA4
		public DynamicInputProperties()
		{
			this.DynamicSize = new Size(378, 35);
			this.LabelSize = new Size(257, 35);
			this.TextSize = new Size(121, 22);
			this.RtfDynamicSize = new Size(378, 35);
			this.RtfLabelSize = new Size(257, 35);
			this.RtfTextSize = new Size(121, 22);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00020D28 File Offset: 0x0001EF28
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00020D3F File Offset: 0x0001EF3F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("DynamicInput Properties")]
		[Description("DynamicSize")]
		[DisplayName("Kích thước đối tượng")]
		public Size DynamicSize { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00020D48 File Offset: 0x0001EF48
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00020D5F File Offset: 0x0001EF5F
		[Description("LabelSize")]
		[ReadOnly(false)]
		[Category("DynamicInput Properties")]
		[DisplayName("Kích thước mô tả")]
		[Browsable(true)]
		public Size LabelSize { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00020D68 File Offset: 0x0001EF68
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00020D7F File Offset: 0x0001EF7F
		[Description("TextSize")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Kích thước giá trị")]
		[Category("DynamicInput Properties")]
		public Size TextSize { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00020D88 File Offset: 0x0001EF88
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00020D9F File Offset: 0x0001EF9F
		[ReadOnly(false)]
		[Category("RichtextBox DynamicInput Properties")]
		[Description("DynamicSize")]
		[DisplayName("Kích thước đối tượng")]
		[Browsable(true)]
		public Size RtfDynamicSize { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00020DA8 File Offset: 0x0001EFA8
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00020DBF File Offset: 0x0001EFBF
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("LabelSize")]
		[DisplayName("Kích thước mô tả ")]
		[Category("RichtextBox DynamicInput Properties")]
		public Size RtfLabelSize { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00020DC8 File Offset: 0x0001EFC8
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00020DDF File Offset: 0x0001EFDF
		[Description("TextSize")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Kích thước giá trị ")]
		[Category("RichtextBox DynamicInput Properties")]
		public Size RtfTextSize { get; set; }
	}
}
