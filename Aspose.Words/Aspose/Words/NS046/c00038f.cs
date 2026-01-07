using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E8 RID: 1000
	internal class c00038f : c00036b
	{
		// Token: 0x0600237D RID: 9085 RVA: 0x000C044C File Offset: 0x000BE64C
		public c00038f(c000395 context) : base(context, new Shape(context.p00001f, ShapeType.Image))
		{
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x000C0464 File Offset: 0x000BE664
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f0008eb)
			{
				base.p0005c9.WrapType = WrapType.Inline;
				base.p00001f.Lists.m000c24(base.p0005c9);
			}
			base.m000a4a();
		}
	}
}
