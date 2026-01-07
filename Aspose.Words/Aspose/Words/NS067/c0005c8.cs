using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000546 RID: 1350
	internal class c0005c8
	{
		// Token: 0x060033CB RID: 13259 RVA: 0x0011DAF0 File Offset: 0x0011BCF0
		internal c0005c9 m000fe3(int p0)
		{
			if (0 <= p0)
			{
				return this.f00138c[p0] as c0005c9;
			}
			for (int i = 0; i < this.f00138c.Count; i++)
			{
				c0005c9 c0005c = this.f00138c[i] as c0005c9;
				if (p0 == 0)
				{
					return c0005c;
				}
				p0 += c0005c.f001138;
				if (0 < p0)
				{
					break;
				}
			}
			return null;
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x0011DB50 File Offset: 0x0011BD50
		internal void m000063(c0005c9 p0)
		{
			this.f00138c.Add(p0);
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060033CD RID: 13261 RVA: 0x0011DB60 File Offset: 0x0011BD60
		internal int p000467
		{
			get
			{
				return this.f00138c.Count;
			}
		}

		// Token: 0x040026CB RID: 9931
		private readonly ArrayList f00138c = new ArrayList();
	}
}
