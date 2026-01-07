using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DC RID: 988
	internal class c000384 : c00036c
	{
		// Token: 0x06002322 RID: 8994 RVA: 0x000BEA9C File Offset: 0x000BCC9C
		internal c000384(c000395 context) : base(context)
		{
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x000BEAA8 File Offset: 0x000BCCA8
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f00143f)
			{
				return;
			}
			this.f0013bf = p0.m000a81();
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000BEAD4 File Offset: 0x000BCCD4
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f00143f)
			{
				return;
			}
			base.p000275.m001341(this.f0013bf, p0.m000a80());
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000BEB0C File Offset: 0x000BCD0C
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a == enum00039f.f00143f)
			{
				return this;
			}
			return null;
		}

		// Token: 0x04001DDC RID: 7644
		private int f0013bf;
	}
}
