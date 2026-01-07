using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS019
{
	// Token: 0x02000280 RID: 640
	internal class c0002e9 : c0002ea
	{
		// Token: 0x06001602 RID: 5634 RVA: 0x0005F1D8 File Offset: 0x0005D3D8
		protected override void DoExpand(enum0001b4 type)
		{
			c000215 c = this.f000f8b.m00130e(type);
			if (c == null)
			{
				return;
			}
			if (c.p0000ba != null)
			{
				c.p0000ba.m0006ef(this.f000f8c);
			}
			if (c.p00017f != null)
			{
				c.p00017f.m0006ef(this.f000f8c);
			}
		}
	}
}
