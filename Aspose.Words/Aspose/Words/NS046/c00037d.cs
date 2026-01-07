using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D6 RID: 982
	internal class c00037d : c00037c
	{
		// Token: 0x060022FF RID: 8959 RVA: 0x000BDFF4 File Offset: 0x000BC1F4
		internal c00037d(c000395 context) : base(context)
		{
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000BE000 File Offset: 0x000BC200
		internal override void m000a49(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f00140a:
				base.p000277.m0005c8();
				return;
			case enum00039f.f00140c:
				base.p000277.m0005c9(null);
				return;
			}
			base.m000a49(p0);
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000BE050 File Offset: 0x000BC250
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f00140a)
			{
				base.p000277.m0005ca();
				return;
			}
			base.m000a4a();
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000BE080 File Offset: 0x000BC280
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f00140b:
			case enum00039f.f00140c:
				return this;
			default:
				return base.m000a4f(p0);
			}
		}
	}
}
