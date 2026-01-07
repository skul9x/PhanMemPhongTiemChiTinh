using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D3 RID: 723
	internal class c0002d1 : c0002c7
	{
		// Token: 0x0600197A RID: 6522 RVA: 0x00076458 File Offset: 0x00074658
		internal c0002d1(c00057e part) : base(part)
		{
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x00076464 File Offset: 0x00074664
		internal SizeF p00013c
		{
			get
			{
				return new SizeF(c000603.m00109b(this.f000f20.p0000e9), c000603.m00109b(this.f000f20.p0000b3));
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x0007648C File Offset: 0x0007468C
		private c0005a6 p000231
		{
			get
			{
				return (c0005a6)this.f000f20;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x0007649C File Offset: 0x0007469C
		internal c0002d2 p000232
		{
			get
			{
				if (this.f000116 == null)
				{
					this.f000116 = c0005a8.m000fae(this.p000231);
				}
				return this.f000116;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x000764C0 File Offset: 0x000746C0
		internal PaperTray p000233
		{
			get
			{
				c0005aa p00022b = this.p000231.p000212.p00022b;
				if (!this.p000231.p0003eb)
				{
					return p00022b.p000458;
				}
				return p00022b.p000457;
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000764F8 File Offset: 0x000746F8
		internal override void m0005dd(c0002d0 p0)
		{
			c0005a6 c0005a = (c0005a6)this.f000f20;
			p0.m000917(this);
			foreach (object obj in c0005a.p000441[0])
			{
				c0005ac part = (c0005ac)obj;
				new c0002d8(part).m0005dd(p0);
			}
			if (!c0005a.p00043b)
			{
				c0002de c0002de = new c0002de(c0005a.p000017);
				c0002de.m0005dd(p0);
			}
			if (!c0005a.p00043d)
			{
				c0002de c0002de2 = new c0002de(c0005a.p00043c);
				c0002de2.m0005dd(p0);
			}
			foreach (object obj2 in c0005a.p000441[1])
			{
				c0005ac part2 = (c0005ac)obj2;
				new c0002d8(part2).m0005dd(p0);
			}
			c0005d4[] array = c0005a.m000fa6(null, null);
			foreach (c0005d4 part3 in array)
			{
				new c0002e2(part3).m0005dd(p0);
			}
			foreach (object obj3 in c0005a.p000441[2])
			{
				c0005ac part4 = (c0005ac)obj3;
				new c0002d8(part4).m0005dd(p0);
			}
			p0.m000918(this);
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x00076694 File Offset: 0x00074894
		internal override float p000171
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x0007669C File Offset: 0x0007489C
		internal override float p000172
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x040017C6 RID: 6086
		private c0002d2 f000116;
	}
}
