using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E3 RID: 739
	internal class c0002e3 : c0002c7
	{
		// Token: 0x060019ED RID: 6637 RVA: 0x00077B00 File Offset: 0x00075D00
		internal c0002e3(c00057e part, Point delta, float lineBetweenHeight) : base(part)
		{
			this.f000f69 = delta;
			this.f000f85 = lineBetweenHeight;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x00077B18 File Offset: 0x00075D18
		internal override void m0005dd(c0002d0 p0)
		{
			c0005d4 c0005d = (c0005d4)this.f000f20;
			p0.m00091b(this);
			c0002c7 c0002c;
			for (c00057e c00057e = c0005d.p0003fb; c00057e != null; c00057e = c0002c.f0001cb)
			{
				c0002c = null;
				if (c00057e.p0003e7 == enum000580.f000f32)
				{
					(c0002c = new c0002ce(c00057e)).m0005dd(p0);
				}
				else if (c00057e.p0003e7 == enum000580.f000f2d)
				{
					(c0002c = new c0002df(c00057e)).m0005dd(p0);
				}
			}
			p0.m00091c(this);
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x00077B84 File Offset: 0x00075D84
		internal float p00024b
		{
			get
			{
				return this.f000f85;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x00077B8C File Offset: 0x00075D8C
		internal float p00024c
		{
			get
			{
				c0005d4 c0005d = (c0005d4)this.f000f20;
				if (c0005d.p000475)
				{
					return 0f;
				}
				if (c0005d.p00003f)
				{
					return 0f;
				}
				if (!c0005d.p000212.p00022b.p00044d)
				{
					return 0f;
				}
				int p = c0005d.p000212.p00022b.p00044e[c0005d.p00020b.m000fcd()] / 2;
				return this.p000171 - c000603.m00109b(p);
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x00077C08 File Offset: 0x00075E08
		internal override float p000171
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ed - this.f000f69.X);
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00077C28 File Offset: 0x00075E28
		internal override float p000172
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ee - this.f000f69.Y);
			}
		}

		// Token: 0x040017D8 RID: 6104
		private Point f000f69;

		// Token: 0x040017D9 RID: 6105
		private readonly float f000f85;
	}
}
