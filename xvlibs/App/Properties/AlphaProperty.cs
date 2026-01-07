using System;
using System.ComponentModel;

namespace App.Properties
{
	// Token: 0x02000056 RID: 86
	public class AlphaProperty
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000E32C File Offset: 0x0000C52C
		public AlphaProperty()
		{
			this.Sensitivity = 1000;
			this.CircularMouseMove = true;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000E34C File Offset: 0x0000C54C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0000E363 File Offset: 0x0000C563
		[Browsable(true)]
		[DisplayName("CircularMouseMove")]
		[ReadOnly(false)]
		[Category("Alpha settings")]
		[Description("CircularMouseMove")]
		public bool CircularMouseMove { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000E36C File Offset: 0x0000C56C
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000E383 File Offset: 0x0000C583
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Alpha settings")]
		[Description("Sensitivity")]
		[DisplayName("Sensitivity")]
		public int Sensitivity { get; set; }
	}
}
