using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E0 RID: 736
	internal class c0002e0 : c0002c7
	{
		// Token: 0x060019D7 RID: 6615 RVA: 0x00077654 File Offset: 0x00075854
		internal c0002e0(c00057e part) : base(part)
		{
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00077674 File Offset: 0x00075874
		internal override void m0005dd(c0002d0 p0)
		{
			p0.m000923(this);
			bool flag = false;
			this.f0001cb = ((c0005ce)this.f000f20).p0003fb;
			while (!flag && this.f0001cb != null)
			{
				c0005cd c0005cd = (c0005cd)this.f0001cb;
				if (c0005cd.p00046c)
				{
					flag = true;
				}
				else
				{
					new c0002e1(c0005cd).m0005dd(p0);
				}
				this.f0001cb = this.f0001cb.m000f29();
			}
			p0.m000924(this);
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000776EC File Offset: 0x000758EC
		internal override float p000171
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ed - this.p000247.X);
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x00077718 File Offset: 0x00075918
		internal override float p000172
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ee - this.p000247.Y);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00077744 File Offset: 0x00075944
		internal Point p000247
		{
			get
			{
				if (this.f000f84.X == -2147483648)
				{
					this.f000f84 = c0002e0.m000935((c0005ce)this.f000f20);
				}
				return this.f000f84;
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00077774 File Offset: 0x00075974
		internal static Point m000935(c0005ce p0)
		{
			c0005ce c0005ce;
			while (!p0.p0003e9 && (c0005ce = (p0.m000f2a() as c0005ce)) != null)
			{
				p0 = c0005ce;
			}
			return p0.p0003f1;
		}

		// Token: 0x040017D5 RID: 6101
		private Point f000f84 = new Point(int.MinValue, int.MinValue);
	}
}
