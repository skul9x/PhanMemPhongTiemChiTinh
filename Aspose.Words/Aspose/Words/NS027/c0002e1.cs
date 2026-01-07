using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E1 RID: 737
	internal sealed class c0002e1 : c0002c7
	{
		// Token: 0x060019DD RID: 6621 RVA: 0x000777A4 File Offset: 0x000759A4
		internal c0002e1(c0005cd part) : base(part)
		{
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000777B0 File Offset: 0x000759B0
		internal c0002e1(c0005cd shared, c0005cd sink) : base(shared)
		{
			this.f0000d6 = sink;
			Point p0003f = this.f0000d6.p000288.p0003f1;
			Point p0003f2 = this.f000f20.f001a2f.p0003f1;
			this.p000171 -= c000603.m00109b(p0003f.X - p0003f2.X);
			this.p000172 -= c000603.m00109b(p0003f.Y - p0003f2.Y);
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00077830 File Offset: 0x00075A30
		internal override void m0005dd(c0002d0 p0)
		{
			c0005cd c0005cd = (c0005cd)this.f000f20;
			p0.m000925(this);
			if (this.p00024a || c0005cd.p000212.p00045f == enum0005c2.f0000e3 || (c0005cd.p000212.p00045f == enum0005c2.f001ac2 && c0005cd.p000288.p0003ea))
			{
				c0002c7 c0002c;
				for (c00057e c00057e = c0005cd.f001a3f; c00057e != null; c00057e = c0002c.f0001cb)
				{
					if (c00057e.p0003e7 == enum000580.f000f32)
					{
						(c0002c = new c0002ce(c00057e)).m0005dd(p0);
					}
					else
					{
						(c0002c = new c0002df(c00057e)).m0005dd(p0);
					}
				}
			}
			p0.m000926(this);
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060019E0 RID: 6624 RVA: 0x000778C4 File Offset: 0x00075AC4
		internal Shading p000218
		{
			get
			{
				c000597 p = ((c0005cd)this.f000f20).p000212.p00022b.p000218;
				return new Shading
				{
					ForegroundPatternColor = p.p000419,
					BackgroundPatternColor = p.p000116,
					Texture = p.p000418
				};
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00077918 File Offset: 0x00075B18
		internal RectangleF p000226
		{
			get
			{
				RectangleF result = c0005d2.m000f80((c0005cd)this.f000f20);
				result.Offset(this.p000171, this.p000172);
				return result;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060019E2 RID: 6626 RVA: 0x0007794C File Offset: 0x00075B4C
		internal RectangleF p000248
		{
			get
			{
				RectangleF result = c0005d2.m000f80((c0005cd)this.f000f20);
				result.Inflate(1f, 1f);
				return result;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x0007797C File Offset: 0x00075B7C
		internal RectangleF p000249
		{
			get
			{
				RectangleF result = c0005d2.m001012((c0005cd)this.f000f20);
				result.Offset(this.p000171, this.p000172);
				c0002e0 c0002e = new c0002e0(this.f000f20.f001a2f);
				result.Offset(c0002e.p000171, c0002e.p000172);
				return result;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x000779D4 File Offset: 0x00075BD4
		internal Border p00021d
		{
			get
			{
				return this.m00039f(BorderType.Left);
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000779E0 File Offset: 0x00075BE0
		internal Border p00021e
		{
			get
			{
				return this.m00039f(BorderType.Right);
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x000779EC File Offset: 0x00075BEC
		internal Border p00021f
		{
			get
			{
				return this.m00039f(BorderType.Top);
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x000779F8 File Offset: 0x00075BF8
		internal Border p000220
		{
			get
			{
				return this.m00039f(BorderType.Bottom);
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x00077A04 File Offset: 0x00075C04
		internal bool p00024a
		{
			get
			{
				return null != this.f0000d6;
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00077A14 File Offset: 0x00075C14
		private Border m00039f(BorderType p0)
		{
			if (this.f0000d6 != null)
			{
				return new Border();
			}
			c000598 p = ((c0005cd)this.f000f20).p000212.p00022b.p000452.get_p000013(p0);
			return c0005a8.m00039f(p);
		}

		// Token: 0x040017D6 RID: 6102
		private readonly c0005cd f0000d6;
	}
}
