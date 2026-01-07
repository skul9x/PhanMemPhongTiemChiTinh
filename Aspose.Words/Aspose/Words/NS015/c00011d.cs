using System;
using System.Collections;
using Aspose.Words.Lists;

namespace Aspose.Words.NS015
{
	// Token: 0x02000209 RID: 521
	internal class c00011d : c000156
	{
		// Token: 0x0600126D RID: 4717 RVA: 0x00048CF4 File Offset: 0x00046EF4
		internal c00011d()
		{
			this.f001fa1 = new ArrayList();
			for (int i = 0; i < 9; i++)
			{
				this.f001fa1.Add(null);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x00048D2C File Offset: 0x00046F2C
		// (set) Token: 0x0600126F RID: 4719 RVA: 0x00048D34 File Offset: 0x00046F34
		internal List p0006bb
		{
			get
			{
				return this.f000af5;
			}
			set
			{
				this.f000af5 = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00048D40 File Offset: 0x00046F40
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x00048D48 File Offset: 0x00046F48
		internal ArrayList p0006bc
		{
			get
			{
				return this.f001fa1;
			}
			set
			{
				this.f001fa1 = value;
			}
		}

		// Token: 0x04001469 RID: 5225
		private ArrayList f001fa1;

		// Token: 0x0400146A RID: 5226
		private List f000af5;
	}
}
