using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS015
{
	// Token: 0x02000244 RID: 580
	[DefaultMember("Item")]
	internal class c00016c : ArrayList
	{
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x000507DC File Offset: 0x0004E9DC
		internal c00016d p000013
		{
			get
			{
				foreach (object obj in this)
				{
					c00016d c00016d = (c00016d)obj;
					if (c00016d.p0000a1 == p0)
					{
						return c00016d;
					}
				}
				return null;
			}
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00050840 File Offset: 0x0004EA40
		internal c000175 m000499(string p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				c000175 c = ((c00016d)base[i]).p0000e2.get_p000013(p0);
				if (c != null)
				{
					return c;
				}
			}
			return null;
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0005087C File Offset: 0x0004EA7C
		internal int m000063(c000175 p0)
		{
			return base.Add(p0);
		}
	}
}
