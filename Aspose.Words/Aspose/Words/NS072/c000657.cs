using System;
using System.Collections;
using System.Collections.Specialized;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D7 RID: 1495
	internal class c000657
	{
		// Token: 0x060039DB RID: 14811 RVA: 0x00135C8C File Offset: 0x00133E8C
		internal c000657()
		{
			this.f001c82 = new ArrayList();
			this.f001c83 = CollectionsUtil.CreateCaseInsensitiveHashtable();
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x00135CAC File Offset: 0x00133EAC
		internal void m0011b9(c000656 p0)
		{
			this.f001c82.Add(p0);
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x00135CBC File Offset: 0x00133EBC
		internal void m0011ba(string p0, c00064d p1)
		{
			this.f001c83[p0] = p1;
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x00135CCC File Offset: 0x00133ECC
		internal void m00118e(c000621 p0)
		{
			for (int i = 0; i < this.f001c82.Count; i++)
			{
				c000656 c = (c000656)this.f001c82[i];
				if (c.p000494)
				{
					c.p000522 = (c00064d)this.f001c83[c.p000138];
					if (c.p000522 == null)
					{
						c.p000522 = (c00064d)this.f001c83['#' + c.p000138];
					}
				}
				c.WriteToPdf(p0);
			}
		}

		// Token: 0x04002963 RID: 10595
		private readonly ArrayList f001c82;

		// Token: 0x04002964 RID: 10596
		private readonly Hashtable f001c83;
	}
}
