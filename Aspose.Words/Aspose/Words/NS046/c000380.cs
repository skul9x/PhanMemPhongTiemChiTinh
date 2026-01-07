using System;
using System.Collections;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D9 RID: 985
	internal class c000380
	{
		// Token: 0x0600230E RID: 8974 RVA: 0x000BE588 File Offset: 0x000BC788
		internal c000380(c000395 context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x000BE5A4 File Offset: 0x000BC7A4
		internal void m000152()
		{
			this.f00001a = new c00039c(this.f000129);
			this.f0013b7.Push(this.f00001a);
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x000BE5C8 File Offset: 0x000BC7C8
		internal void m000152(c00039e p0)
		{
			this.f00001a = new c00039c(this.f000129, this.p000261, p0);
			this.f0013b7.Push(this.f00001a);
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x000BE5F4 File Offset: 0x000BC7F4
		internal void m000742()
		{
			this.f00001a = (c00039c)this.f0013b7.Pop();
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x000BE60C File Offset: 0x000BC80C
		internal c00039c p000261
		{
			get
			{
				if (this.p000006 <= 0)
				{
					return this.f00001a;
				}
				return (c00039c)this.f0013b7.Peek();
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x000BE630 File Offset: 0x000BC830
		internal c00039c p00027c
		{
			get
			{
				return this.p000261.p00027c;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002314 RID: 8980 RVA: 0x000BE640 File Offset: 0x000BC840
		internal int p000006
		{
			get
			{
				return this.f0013b7.Count;
			}
		}

		// Token: 0x04001DD3 RID: 7635
		private readonly c000395 f000129;

		// Token: 0x04001DD4 RID: 7636
		private c00039c f00001a;

		// Token: 0x04001DD5 RID: 7637
		private readonly Stack f0013b7 = new Stack();
	}
}
