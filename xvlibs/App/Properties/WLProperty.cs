using System;
using System.ComponentModel;

namespace App.Properties
{
	// Token: 0x0200004F RID: 79
	public class WLProperty
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000C234 File Offset: 0x0000A434
		public WLProperty()
		{
			this.Sensitivity = 1000;
			this.CircularMouseMove = true;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000C254 File Offset: 0x0000A454
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000C26B File Offset: 0x0000A46B
		[Category("Windowlevel settings")]
		[Description("CircularMouseMove")]
		[DisplayName("CircularMouseMove")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool CircularMouseMove { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000C274 File Offset: 0x0000A474
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000C28B File Offset: 0x0000A48B
		[Category("Windowlevel settings")]
		[Browsable(true)]
		[DisplayName("Sensitivity")]
		[ReadOnly(false)]
		[Description("Sensitivity")]
		public int Sensitivity { get; set; }
	}
}
