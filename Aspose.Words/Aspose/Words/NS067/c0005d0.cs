using System;
using System.Collections;
using System.Diagnostics;

namespace Aspose.Words.NS067
{
	// Token: 0x0200054E RID: 1358
	internal class c0005d0
	{
		// Token: 0x0600343D RID: 13373 RVA: 0x0011F7D4 File Offset: 0x0011D9D4
		private c0005d0()
		{
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x0011F7DC File Offset: 0x0011D9DC
		internal static void m000f52(c0005cd p0, int p1)
		{
			c0005d0.m000ff8(p0);
			if (!p0.p00003f)
			{
				c0005d0.c0005d1 p2 = new c0005d0.c0005d1(p0, p1);
				c000584 c = null;
				while ((c = c0005d0.m001003(p0, c)) != null)
				{
					c0005d0.m001004(c, p2);
					if (c.p0003ee + c.p0003f0 > p1 || (enum000580.f000f32 == c.p0003e7 && ((c0005a0)c).p0001f9))
					{
						break;
					}
				}
			}
			p0.p0003f7 = false;
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x0011F844 File Offset: 0x0011DA44
		internal static void m000ff8(c0005cd p0)
		{
			while (p0.p0003e8 != null)
			{
				if (p0.p0003e8.p00003f)
				{
					p0.p0003e8.p000288.m000f3e(p0.p0003e8);
					p0.p0003e8.p000212.m000f3e(p0.p0003e8);
				}
				else
				{
					if (!p0.p00003f && enum000580.f000f2d == p0.f001a40.p0003e7)
					{
						c0005cf.m000ff8((c0005ce)p0.f001a40);
					}
					p0.m000909();
				}
			}
			if (p0.p000212.p00045f != enum0005c2.f0000e3 && p0.p000212.p00045f != enum0005c2.f001ac2)
			{
				c0005cd c0005cd = c0005d0.m001001(p0, false);
				if (c0005cd != null)
				{
					c0005cd.p000288.m000f50();
					c0005d0.m000ff8(c0005cd);
					c0005cd.p000288.m000f51();
				}
			}
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x0011F908 File Offset: 0x0011DB08
		internal static void m0009c0(c0005cd p0, int p1)
		{
			p0.m000f50();
			c0005cd c0005cd = new c0005cd();
			p0.p000212.m000f41(p0, null, c0005cd, true);
			if (!p0.p00003f && !p0.p00046c && p1 < p0.p0003ef)
			{
				c00057e c00057e = p0.f001a3f;
				int num = c0005d2.m00100e(p0.p000212);
				int num2 = p0.p000400;
				while (c00057e != null)
				{
					num2 += c00057e.p0003f0;
					if (num2 + num > p1)
					{
						c0005ce c0005ce = c00057e as c0005ce;
						if (c0005ce != null && (!c0005ce.p000212.p00022b.p000676 || c0005ce.p000473 <= p1 - c0005ce.p0003ee) && (c0005ce.p000472 <= p1 - c0005ce.p0003ee || c00057e.p0003e9) && 0 < c0005cf.m0009c0(c0005ce, p1 - c0005ce.p0003ee))
						{
							c00057e = c0005ce.p0003e8;
							break;
						}
						break;
					}
					else
					{
						c00057e = c00057e.m000f29();
					}
				}
				if (c00057e != null && !c00057e.p0003e9)
				{
					c00057e f001a;
					do
					{
						f001a = p0.f001a40;
						p0.f001a40.m000f2d(c0005cd);
					}
					while (f001a != c00057e);
				}
			}
			p0.m000f51();
			p0.p0000b3 = int.MinValue;
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x0011FA2C File Offset: 0x0011DC2C
		internal static c0005cd m001001(c0005cd p0, bool p1)
		{
			c0005cd result;
			c0005cd c0005cd;
			c0005d0.m001006(p0, p1, out result, out c0005cd);
			return result;
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x0011FA48 File Offset: 0x0011DC48
		internal static c0005c1 m001002(c0005c1 p0, c0005c3 p1)
		{
			while (p0 != null)
			{
				if (p0.p000212 == p1)
				{
					return p0;
				}
				p0 = p0.p00045e;
			}
			return null;
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x0011FA64 File Offset: 0x0011DC64
		private static c000584 m001003(c0005cd p0, c00057e p1)
		{
			return (p1 != null) ? ((c000584)p1.m000f2b()) : p0.m000ff6();
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x0011FA8C File Offset: 0x0011DC8C
		private static void m001004(c000584 p0, c0005d0.c0005d1 p1)
		{
			if (p0.p0003f7)
			{
				p0.m000f52(p1.f001ae6);
				p1.f001ae7 = true;
				return;
			}
			if (p0.p0003f3)
			{
				p1.f001ae7 = true;
				return;
			}
			if (p1.f001ae7)
			{
				int p2 = p0.p000174;
				p0.m000f35(c00057e.enum00057f.f001a36);
				p1.f001ae7 = (p2 != p0.p000174);
			}
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x0011FAF4 File Offset: 0x0011DCF4
		[Conditional("DEBUG")]
		internal static void m001005(c0005c1 p0)
		{
			if (p0.p00045f != enum0005c2.f001ac2)
			{
				return;
			}
			c0005ce c0005ce = null;
			for (c0005cd c0005cd = (c0005cd)p0.p0003fb; c0005cd != null; c0005cd = c0005cd.p0003e8)
			{
				if (c0005ce != null)
				{
					c000584 p0003e = c0005ce.f001a2f.p0003e8;
					while (p0003e.p00003f)
					{
						p0003e = p0003e.p0003e8;
					}
				}
				c0005ce = c0005cd.p000288;
			}
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x0011FB4C File Offset: 0x0011DD4C
		internal static void m001006(c0005cd p0, bool p1, out c0005cd p2, out c0005cd p3)
		{
			ArrayList arrayList;
			ArrayList arrayList2;
			c0005d0.m001007(p0, out arrayList, out arrayList2);
			if (arrayList.Count == arrayList2.Count)
			{
				p2 = (c0005cd)arrayList[arrayList.Count - 1];
				p3 = (c0005cd)arrayList2[arrayList2.Count - 1];
				return;
			}
			p3 = (c0005cd)arrayList2[arrayList2.Count - 1];
			p2 = null;
			if (!p1)
			{
				return;
			}
			for (int i = arrayList.Count; i < arrayList2.Count; i++)
			{
				p2 = c0005d0.m001008((c0005cd)arrayList2[i]);
			}
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x0011FBE4 File Offset: 0x0011DDE4
		internal static void m001007(c0005cd p0, out ArrayList p1, out ArrayList p2)
		{
			p1 = new ArrayList();
			p2 = new ArrayList();
			c0005cd c0005cd = (c0005cd)p0.p000212.m000fcc().p0003fb;
			c0005cd c0005cd2 = c0005cd;
			while (c0005cd != null || c0005cd2 != null)
			{
				if (c0005cd != null && c0005cd2 != null && c0005cd.p000288 != c0005cd2.p000288)
				{
					c0005cd.p000288 = c0005cd2.p000288;
				}
				if (c0005cd != null)
				{
					p1.Add(c0005cd);
				}
				if (c0005cd2 != null)
				{
					p2.Add(c0005cd2);
				}
				if (p0 == c0005cd || p0 == c0005cd2)
				{
					return;
				}
				if (c0005cd != null)
				{
					c0005cd = c0005cd.p0003e8;
				}
				if (c0005cd2 != null)
				{
					c0005ce p3 = c0005cd2.p000288;
					while ((c0005cd2 = c0005d0.m00100a(c0005cd2)) != null && p3.f001a2f == c0005cd2.p000288.f001a2f)
					{
						if (p0 == c0005cd2)
						{
							return;
						}
					}
				}
			}
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x0011FCA4 File Offset: 0x0011DEA4
		private static c0005cd m001008(c0005cd p0)
		{
			c0005c1 c0005c = p0.p000212.m000fcc();
			c0005cd c0005cd = (c0005cd)c0005c.p0003fc;
			int p = c0005cd.p000288.f001a2f.p0000b3 - c0005cd.p000288.p0003ee;
			c0005ce c0005ce = (c0005ce)c0005cd.p000212.m000f32(c0005cd);
			c0005ce.m000f50();
			c0005d0.m0009c0(c0005cd, p);
			c0005ce c0005ce2 = (c0005ce)p0.p000288.m000f2c();
			c0005ce2.m000fd1(true);
			c0005ce.m000f51();
			if (c0005cd.p0003e8.p0003ea)
			{
				c0005cd.p0003e8.p000288.p0003fc = (c0005cd)c0005cd.p0003e8.m000f2a();
			}
			c0005cd.p0003e8.m000f52(c0005cd.m000f30().p0000b3);
			c0005cd.p0003e8.p000288 = p0.p000288;
			return c0005cd.p0003e8;
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x0011FD80 File Offset: 0x0011DF80
		private static c0005cd m001009(c0005cd p0)
		{
			if (p0.p000288.p000212 == p0.p000212.p000212)
			{
				if (p0.p00020b != null)
				{
					return p0.p00020b;
				}
				if (p0.p000212.p00045f == enum0005c2.f001ac2 || p0.p000212.p00045f == enum0005c2.f0000e3)
				{
					return null;
				}
				c0005c1 p00045d = p0.p000212.p00045d;
				p0 = (c0005cd)p00045d.p0003fc;
				if (p00045d.p00045f != enum0005c2.f001ac2)
				{
					return p0;
				}
			}
			while (p0 != null && p0.p000288.p000212 != p0.p000212.p000212)
			{
				p0 = p0.p00020b;
			}
			return p0;
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x0011FE1C File Offset: 0x0011E01C
		private static c0005cd m00100a(c0005cd p0)
		{
			if (p0.p000288.p000212 == p0.p000212.p000212)
			{
				if (p0.p0003e8 == null)
				{
					if (p0.p000212.p00045e != null)
					{
						return (c0005cd)p0.p000212.p00045e.p0003fb;
					}
					return null;
				}
				else if (p0.p000212.p00045f != enum0005c2.f001ac2 || p0.p0003e8.p000288.p000212 == p0.p000212.p000212)
				{
					return p0.p0003e8;
				}
			}
			return (c0005cd)p0.p000212.p00045e.p0003fb;
		}

		// Token: 0x0200054F RID: 1359
		private struct c0005d1
		{
			// Token: 0x0600344B RID: 13387 RVA: 0x0011FEB8 File Offset: 0x0011E0B8
			internal c0005d1(c0005cd cell, int maxHeight)
			{
				this.f000f2e = cell;
				this.f001ae6 = maxHeight;
				this.f001ae7 = true;
			}

			// Token: 0x040026E5 RID: 9957
			internal readonly c0005cd f000f2e;

			// Token: 0x040026E6 RID: 9958
			internal readonly int f001ae6;

			// Token: 0x040026E7 RID: 9959
			internal bool f001ae7;
		}
	}
}
