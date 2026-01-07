using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS046
{
	// Token: 0x020003C3 RID: 963
	internal class c00036a : c00036c
	{
		// Token: 0x0600224F RID: 8783 RVA: 0x000B5984 File Offset: 0x000B3B84
		internal c00036a(c000395 context, ShapeBase shape) : base(context)
		{
			this.f00012c = shape;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000B5994 File Offset: 0x000B3B94
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f001429)
			{
				this.f00012c.HRef = c0001c4.m00066b(this.f00075a, this.f001b2e);
			}
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000B59C4 File Offset: 0x000B3BC4
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f00142a:
				this.f001b2e = p0.m000a80();
				return;
			case enum00039f.f00142b:
				this.f00075a = p0.m000a80();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000B5A08 File Offset: 0x000B3C08
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f00142a:
			case enum00039f.f00142b:
			case enum00039f.f00142c:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x04001D78 RID: 7544
		private ShapeBase f00012c;

		// Token: 0x04001D79 RID: 7545
		private string f00075a;

		// Token: 0x04001D7A RID: 7546
		private string f001b2e;
	}
}
