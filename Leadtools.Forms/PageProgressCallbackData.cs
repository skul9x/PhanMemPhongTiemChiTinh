using System;

namespace Leadtools.Forms
{
	// Token: 0x0200000F RID: 15
	public class PageProgressCallbackData
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004BF8 File Offset: 0x00002DF8
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004C0C File Offset: 0x00002E0C
		public int Percentage
		{
			get
			{
				return this.a;
			}
			internal set
			{
				this.a = value;
			}
		}

		// Token: 0x04000030 RID: 48
		private int a;
	}
}
