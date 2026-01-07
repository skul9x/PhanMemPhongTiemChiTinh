using System;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002DE RID: 734
	internal class c0002de : c0002c7
	{
		// Token: 0x060019CD RID: 6605 RVA: 0x000774A8 File Offset: 0x000756A8
		internal c0002de(c00057e part) : base(((c0005a7)part).f001a9c)
		{
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x000774BC File Offset: 0x000756BC
		internal override float p000171
		{
			get
			{
				if (this.f000f20 == null)
				{
					return 0f;
				}
				return c000603.m00109b(this.f000f20.p0003ed);
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000774DC File Offset: 0x000756DC
		internal override float p0000e9
		{
			get
			{
				if (this.f000f20 == null)
				{
					return 0f;
				}
				return c000603.m00109b(this.f000f20.p0000e9);
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000774FC File Offset: 0x000756FC
		internal override float p000172
		{
			get
			{
				if (this.f000f20 == null)
				{
					return 0f;
				}
				return c000603.m00109b(this.f000f20.p0003ee);
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x0007751C File Offset: 0x0007571C
		internal override float p0000b3
		{
			get
			{
				if (this.f000f20 == null)
				{
					return 0f;
				}
				return c000603.m00109b(this.f000f20.p0000b3);
			}
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0007753C File Offset: 0x0007573C
		internal override void m0005dd(c0002d0 p0)
		{
			if (this.f000f20 == null)
			{
				return;
			}
			c0005be c0005be = (c0005be)this.f000f20;
			p0.m00091d(this);
			c0002c7 c0002c;
			for (c00057e c00057e = c0005be.p0003fb; c00057e != null; c00057e = c0002c.f0001cb)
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
			p0.m00091e(this);
		}
	}
}
