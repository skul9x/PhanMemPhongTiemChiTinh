using System;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D8 RID: 984
	internal class c00037f : c00037c
	{
		// Token: 0x06002309 RID: 8969 RVA: 0x000BE450 File Offset: 0x000BC650
		internal c00037f(c000395 context) : base(context)
		{
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000BE45C File Offset: 0x000BC65C
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f00141f)
			{
				this.f0013b6 = new Comment(base.p00001f, base.p000261.m001349());
				this.f0013b6.Initial = base.p000275.p000603;
				this.f0013b6.Author = base.p000275.p000604;
				base.p000277.m0005d2(this.f0013b6);
				return;
			}
			base.m000a49(p0);
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000BE4DC File Offset: 0x000BC6DC
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f00141f)
			{
				base.p000277.m0005d3();
				this.f0013b6 = null;
				return;
			}
			base.m000a4a();
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x000BE514 File Offset: 0x000BC714
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f001422)
			{
				int p;
				if (this.f0013b6 != null && c0001c3.m000657(p0.m000a80(), out p))
				{
					this.f0013b6.DateTime = c000007.m000018(p);
					return;
				}
			}
			else
			{
				base.m000a4e(p0);
			}
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x000BE564 File Offset: 0x000BC764
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a == enum00039f.f001422)
			{
				return this;
			}
			return base.m000a4f(p0);
		}

		// Token: 0x04001DD2 RID: 7634
		private Comment f0013b6;
	}
}
