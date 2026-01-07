using System;
using System.Collections.Specialized;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C7 RID: 1479
	internal class c000643 : StringCollection
	{
		// Token: 0x06003939 RID: 14649 RVA: 0x0013359C File Offset: 0x0013179C
		internal void m00118e(c000622 p0)
		{
			p0.m000006("[");
			for (int i = 0; i < base.Count; i++)
			{
				p0.m000006(base[i]);
				p0.m000006(" ");
			}
			p0.m000006("]");
		}
	}
}
