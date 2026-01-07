using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS015
{
	// Token: 0x02000249 RID: 585
	[DefaultMember("Item")]
	internal class c000171 : ArrayList
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00050B38 File Offset: 0x0004ED38
		internal c000175 p000013
		{
			get
			{
				foreach (object obj in this)
				{
					c000175 c = (c000175)obj;
					if (c.p0000a6 == p0)
					{
						return c;
					}
				}
				return null;
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00050B9C File Offset: 0x0004ED9C
		internal int m000063(c000175 p0)
		{
			return base.Add(p0);
		}
	}
}
