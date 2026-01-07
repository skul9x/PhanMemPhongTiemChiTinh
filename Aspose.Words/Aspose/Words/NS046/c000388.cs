using System;
using System.Collections;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E0 RID: 992
	internal class c000388
	{
		// Token: 0x06002331 RID: 9009 RVA: 0x000BEE38 File Offset: 0x000BD038
		internal c000388(StyleCollection styles)
		{
			this.f000545 = styles;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000BEE54 File Offset: 0x000BD054
		internal void m000a73()
		{
			for (int i = 0; i < this.f000545.Count; i++)
			{
				Style p = this.f000545[i];
				this.m000a74(p);
			}
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000BEE8C File Offset: 0x000BD08C
		private void m000a74(Style p0)
		{
			int p00033c = p0.p00033c;
			if (p00033c == 4095)
			{
				return;
			}
			if (p00033c == p0.p0002ee)
			{
				return;
			}
			if (this.m000a75(p0))
			{
				return;
			}
			Style style = this.f000545.m000c6f(p00033c, 4095);
			if (style == null)
			{
				return;
			}
			if (!this.m000a75(style))
			{
				this.m000a74(style);
			}
			p0.p00017e.m0006f0(style.p00017e, 50);
			p0.p00017d.m0006f0(style.p00017d, 1000);
			this.f0013c1.Add(p0, null);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000BEF1C File Offset: 0x000BD11C
		private bool m000a75(Style p0)
		{
			return this.f0013c1.Contains(p0);
		}

		// Token: 0x04001DDF RID: 7647
		private readonly StyleCollection f000545;

		// Token: 0x04001DE0 RID: 7648
		private readonly Hashtable f0013c1 = new Hashtable();
	}
}
