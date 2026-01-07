using System;
using System.ComponentModel;

namespace App.Properties
{
	// Token: 0x0200004E RID: 78
	public class ScaleProperty
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		public ScaleProperty()
		{
			this.ScaleOut = 1.2;
			this.ScaleIn = 0.8;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000C20B File Offset: 0x0000A40B
		[Browsable(true)]
		[DisplayName("Zoom in")]
		[ReadOnly(false)]
		[Category("Cấu hình phóng to-thu nhỏ")]
		[Description("Tỉ lệ thu nhỏ")]
		public double ScaleIn { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000C214 File Offset: 0x0000A414
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000C22B File Offset: 0x0000A42B
		[DisplayName("Zoom out")]
		[Category("Cấu hình phóng to-thu nhỏ")]
		[Description("Tỉ lệ phóng to")]
		[Browsable(true)]
		[ReadOnly(false)]
		public double ScaleOut { get; set; }
	}
}
