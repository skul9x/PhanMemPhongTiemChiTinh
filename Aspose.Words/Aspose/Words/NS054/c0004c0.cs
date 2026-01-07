using System;
using System.Collections;

namespace Aspose.Words.NS054
{
	// Token: 0x02000449 RID: 1097
	internal class c0004c0 : ArrayList
	{
		// Token: 0x06002765 RID: 10085 RVA: 0x000DC9B4 File Offset: 0x000DABB4
		internal void m000c8c(i0004c5 p0)
		{
			foreach (object obj in this)
			{
				c0004c2 c0004c = (c0004c2)obj;
				Style f = c0004c.f000599;
				if (c0004c.f001724 != null)
				{
					f.p00033c = p0.m000c90(c0004c.f001724, 4095);
				}
				if (c0004c.f001725 != null)
				{
					f.p00033d = p0.m000c90(c0004c.f001725, f.p0002ee);
				}
				if (c0004c.f001726 != null)
				{
					f.p00033e = p0.m000c90(c0004c.f001726, 4095);
				}
			}
		}
	}
}
