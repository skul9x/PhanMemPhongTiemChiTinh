using System;
using System.Collections;
using System.Reflection;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FD RID: 1277
	[DefaultMember("Item")]
	internal class c000574 : ArrayList
	{
		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x0010EF88 File Offset: 0x0010D188
		internal c00056c p000013
		{
			get
			{
				return base[p0] as c00056c;
			}
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x0010EF98 File Offset: 0x0010D198
		internal void m000f27()
		{
			this.m000f28();
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x0010EFA0 File Offset: 0x0010D1A0
		private void m000f28()
		{
			for (int i = 0; i < this.Count; i++)
			{
				c00056c c00056c = this.get_p000013(i);
				for (int j = i + 1; j < this.Count; j++)
				{
					c00056c c00056c2 = this.get_p000013(j);
					if (c00056c.p00005b == c00056c2.p00005b || c00056c.p00005b == c00056c2.p00005c || c00056c.p00005c == c00056c2.p00005b || c00056c.p00005c == c00056c2.p00005c)
					{
						throw new InvalidOperationException(string.Format(string.Intern("Mail merge regions '{0}' and '{1}' overlap. Two regions cannot start/end in the same paragraph or occupy the same table row."), c00056c.p0000a1, c00056c2.p0000a1));
					}
				}
			}
		}
	}
}
