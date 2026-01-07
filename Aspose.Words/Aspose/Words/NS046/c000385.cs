using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DD RID: 989
	internal class c000385 : c00037c
	{
		// Token: 0x06002326 RID: 8998 RVA: 0x000BEB28 File Offset: 0x000BCD28
		internal c000385(c000395 context) : base(context)
		{
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000BEB34 File Offset: 0x000BCD34
		internal override void m000a49(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f000360:
				base.p000277.m0005c1(enum0000ad.f000360);
				return;
			case enum00039f.f000361:
				base.p000277.m0005c1(enum0000ad.f000361);
				return;
			case enum00039f.f000362:
				base.p000277.m0005c1(enum0000ad.f000362);
				return;
			case enum00039f.f000363:
				base.p000277.m0005c1(enum0000ad.f000363);
				return;
			case enum00039f.f000364:
				base.p000277.m0005c1(enum0000ad.f000364);
				return;
			case enum00039f.f000365:
				base.p000277.m0005c1(enum0000ad.f000365);
				return;
			default:
				base.m000a49(p0);
				return;
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000BEBC8 File Offset: 0x000BCDC8
		internal override void m000a4a()
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f000360:
			case enum00039f.f000361:
			case enum00039f.f000362:
			case enum00039f.f000363:
			case enum00039f.f000364:
			case enum00039f.f000365:
				base.p000277.m0005c2();
				return;
			default:
				base.m000a4a();
				return;
			}
		}
	}
}
