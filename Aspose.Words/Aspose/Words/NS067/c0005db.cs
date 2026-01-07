using System;
using Aspose.Words.NS027;
using Aspose.Words.NS068;
using Aspose.Words.NS070;

namespace Aspose.Words.NS067
{
	// Token: 0x02000559 RID: 1369
	internal class c0005db : c0002d0
	{
		// Token: 0x060034E0 RID: 13536 RVA: 0x0012226C File Offset: 0x0012046C
		public c0005db(c0005a0 line)
		{
			this.f000129 = c0005a8.m000fb7(line, c0005a8.m000fb5(line));
			this.f001af1 = new c00060d(this.f000129);
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060034E1 RID: 13537 RVA: 0x00122298 File Offset: 0x00120498
		public c0005eb p0003f6
		{
			get
			{
				return this.f001a31;
			}
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x001222A0 File Offset: 0x001204A0
		internal override void m000927(c0002d5 p0)
		{
			this.f001af1.m0010cc(p0);
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x001222B0 File Offset: 0x001204B0
		internal override void m000928(c0002d5 p0)
		{
			this.f001af1.m0010cd();
			this.f001a31 = this.f000129.p000288;
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x001222D0 File Offset: 0x001204D0
		internal override void m00092e(c0002d9 p0)
		{
			this.f001af1.m0010d3(p0);
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x001222E0 File Offset: 0x001204E0
		internal override void m00092a(c0002dc p0)
		{
			this.f001af1.m0010cf(p0);
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x001222F0 File Offset: 0x001204F0
		internal override void m00092c(c0002da p0)
		{
			this.f001af1.m0010d1(p0);
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x00122300 File Offset: 0x00120500
		internal override void m00092d(c0002d8 p0)
		{
			this.f001af1.m0010d2(p0);
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x00122310 File Offset: 0x00120510
		internal override void m00092b(c0002d7 p0)
		{
			this.f001af1.m0010d0(p0);
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00122320 File Offset: 0x00120520
		internal override void m000929(c0002d6 p0)
		{
			this.f001af1.m0010ce(p0);
		}

		// Token: 0x040026FE RID: 9982
		private readonly c00060d f001af1;

		// Token: 0x040026FF RID: 9983
		private readonly c00060a f000129;

		// Token: 0x04002700 RID: 9984
		private c0005eb f001a31;
	}
}
