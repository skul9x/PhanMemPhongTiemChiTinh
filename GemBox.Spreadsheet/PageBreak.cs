using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000187 RID: 391
	public abstract class PageBreak
	{
		// Token: 0x06000CB5 RID: 3253 RVA: 0x00048BAC File Offset: 0x00047BAC
		internal PageBreak(int A_0, int A_1, int A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00048BC9 File Offset: 0x00047BC9
		internal PageBreak(PageBreak A_0) : this(A_0.a, A_0.b, A_0.c)
		{
		}

		// Token: 0x0400084E RID: 2126
		internal int a;

		// Token: 0x0400084F RID: 2127
		internal int b;

		// Token: 0x04000850 RID: 2128
		internal int c;
	}
}
