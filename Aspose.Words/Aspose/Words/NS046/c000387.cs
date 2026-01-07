using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DF RID: 991
	internal class c000387 : c00037c
	{
		// Token: 0x0600232D RID: 9005 RVA: 0x000BED10 File Offset: 0x000BCF10
		internal c000387(c000395 context) : base(context)
		{
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000BED1C File Offset: 0x000BCF1C
		internal override void m000a49(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001402:
			case enum00039f.f001403:
			case enum00039f.f001404:
			case enum00039f.f001405:
			case enum00039f.f001406:
			case enum00039f.f001407:
			case enum00039f.f001408:
			case enum00039f.f001409:
				base.p000277.m0005bf(this.m000a72());
				return;
			default:
				base.m000a49(p0);
				return;
			}
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000BED7C File Offset: 0x000BCF7C
		internal override void m000a4a()
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001402:
			case enum00039f.f001403:
			case enum00039f.f001404:
			case enum00039f.f001405:
			case enum00039f.f001406:
			case enum00039f.f001407:
			case enum00039f.f001408:
			case enum00039f.f001409:
				base.p000277.m0005c0();
				return;
			default:
				base.m000a4a();
				return;
			}
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000BEDD4 File Offset: 0x000BCFD4
		private HeaderFooterType m000a72()
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001402:
			case enum00039f.f001403:
				return HeaderFooterType.HeaderPrimary;
			case enum00039f.f001404:
			case enum00039f.f001405:
				return HeaderFooterType.FooterPrimary;
			case enum00039f.f001406:
				return HeaderFooterType.HeaderEven;
			case enum00039f.f001407:
				return HeaderFooterType.HeaderFirst;
			case enum00039f.f001408:
				return HeaderFooterType.FooterEven;
			case enum00039f.f001409:
				return HeaderFooterType.FooterFirst;
			default:
				throw new InvalidOperationException(string.Intern("Unexpected destination type."));
			}
		}
	}
}
