using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS015
{
	// Token: 0x02000248 RID: 584
	[DefaultMember("Item")]
	internal class c000170 : ArrayList
	{
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x00050AC0 File Offset: 0x0004ECC0
		internal c00016e p000013
		{
			get
			{
				foreach (object obj in this)
				{
					c00016e c00016e = (c00016e)obj;
					if (c00016e.p0000a1 == p0)
					{
						return c00016e;
					}
				}
				return null;
			}
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00050B24 File Offset: 0x0004ED24
		internal int m000063(c00016e p0)
		{
			return base.Add(p0);
		}
	}
}
