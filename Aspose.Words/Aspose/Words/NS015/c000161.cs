using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS015
{
	// Token: 0x0200023A RID: 570
	[DefaultMember("Item")]
	internal class c000161 : ArrayList
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0004F800 File Offset: 0x0004DA00
		internal c000169 p000013
		{
			get
			{
				foreach (object obj in this)
				{
					c000169 c = (c000169)obj;
					if (c.p0000a1 == p0)
					{
						return c;
					}
				}
				return null;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x0004F864 File Offset: 0x0004DA64
		internal c000169 p000013
		{
			get
			{
				return (c000169)base[p0];
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0004F874 File Offset: 0x0004DA74
		internal int m000063(c000169 p0)
		{
			return base.Add(p0);
		}
	}
}
