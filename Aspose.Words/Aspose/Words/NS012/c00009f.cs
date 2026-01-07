using System;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014A RID: 330
	internal abstract class c00009f : c000212
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x00033400 File Offset: 0x00031600
		internal void m0012b1(bool p0)
		{
			if (p0)
			{
				c00026c p = this.p000577;
				if (p != null)
				{
					c00009f p0005ca = p.p0005ca;
					for (int i = 0; i < p0005ca.p000006; i++)
					{
						this.SetAttr(p0005ca.m00006c(i), p0005ca.m00006b(i));
					}
				}
			}
			base.m000071(10010);
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00033454 File Offset: 0x00031654
		internal bool p000576
		{
			get
			{
				c00026c p = this.p000577;
				return p != null && p.p0005ca.p000006 > 0;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x0003347C File Offset: 0x0003167C
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x00033490 File Offset: 0x00031690
		internal c00026c p000577
		{
			get
			{
				return (c00026c)base.m0006ed(10010);
			}
			set
			{
				this.SetAttr(10010, value);
			}
		}
	}
}
