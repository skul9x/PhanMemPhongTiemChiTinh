using System;
using System.Collections;

namespace Aspose.Words.NS020
{
	// Token: 0x02000289 RID: 649
	internal class c00006c : IComparer
	{
		// Token: 0x06001619 RID: 5657 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
		internal c00006c()
		{
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0005F6E0 File Offset: 0x0005D8E0
		public int Compare(object x, object y)
		{
			c000074 c = (c000074)x;
			c000074 c2 = (c000074)y;
			int p = c.p000027;
			int p2 = c2.p000027;
			return p.CompareTo(p2);
		}
	}
}
