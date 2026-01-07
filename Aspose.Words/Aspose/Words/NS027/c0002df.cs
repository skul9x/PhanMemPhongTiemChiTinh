using System;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002DF RID: 735
	internal class c0002df : c0002c7
	{
		// Token: 0x060019D3 RID: 6611 RVA: 0x000775B4 File Offset: 0x000757B4
		internal c0002df(c00057e part) : base(part)
		{
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000775C0 File Offset: 0x000757C0
		internal override void m0005dd(c0002d0 p0)
		{
			p0.m000921(this);
			bool flag = false;
			this.f0001cb = this.f000f20;
			while (!flag && this.f0001cb != null)
			{
				new c0002e0(this.f0001cb).m0005dd(p0);
				flag = this.f0001cb.f000a35.p0003ec;
				this.f0001cb = this.f0001cb.m000f29();
			}
			p0.m000922(this);
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x0007762C File Offset: 0x0007582C
		internal override float p000171
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ed);
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x00077640 File Offset: 0x00075840
		internal override float p000172
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ee);
			}
		}
	}
}
