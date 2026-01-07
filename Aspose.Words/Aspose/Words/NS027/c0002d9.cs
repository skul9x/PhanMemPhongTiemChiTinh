using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002DB RID: 731
	internal class c0002d9 : c0002d4
	{
		// Token: 0x060019C3 RID: 6595 RVA: 0x000772D4 File Offset: 0x000754D4
		internal c0002d9(c00057e part) : base(part)
		{
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000772E0 File Offset: 0x000754E0
		internal override void m0005dd(c0002d0 p0)
		{
			c0005d7 c0005d = (c0005d7)this.f000f20;
			if (c0005d != null)
			{
				p0.m00092e(this);
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x00077304 File Offset: 0x00075504
		internal string p0000a1
		{
			get
			{
				return ((c0005d7)base.p000027).p0000a1;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x00077318 File Offset: 0x00075518
		internal bool p000245
		{
			get
			{
				return ((c0005d7)this.f000f20).p00065a == enum00058c.f000cde;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x00077330 File Offset: 0x00075530
		internal override PointF p0001ed
		{
			get
			{
				if (this.f000f67 == null)
				{
					this.f000f67 = c000603.m00109b(new Point(base.p000027.p000666, 0));
				}
				return (PointF)this.f000f67;
			}
		}
	}
}
