using System;
using System.Diagnostics;
using Aspose.Words.Tables;

namespace Aspose.Words.NS067
{
	// Token: 0x0200054D RID: 1357
	internal class c0005cf
	{
		// Token: 0x06003431 RID: 13361 RVA: 0x0011F0B8 File Offset: 0x0011D2B8
		private c0005cf()
		{
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x0011F0C0 File Offset: 0x0011D2C0
		internal static void m000f52(c0005ce p0, int p1)
		{
			if (p0.p0003eb)
			{
				c0005cf.m000ffc(p0.p000212);
			}
			c0005cf.m000ff8(p0);
			for (c0005cd c0005cd = p0.p0003fb; c0005cd != null; c0005cd = (c0005cd.m000f29() as c0005cd))
			{
				c0005cd.m000f52(p1);
			}
			p0.p0003f7 = false;
			c0005cf.m000ff9(p0);
			c0005cf.m000ffd(p0);
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x0011F118 File Offset: 0x0011D318
		internal static void m000ff8(c0005ce p0)
		{
			p0.m000fd1(false);
			for (c0005cd c0005cd = p0.p0003fb; c0005cd != null; c0005cd = (c0005cd)c0005cd.m000f29())
			{
				c0005d0.m000ff8(c0005cd);
			}
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x0011F14C File Offset: 0x0011D34C
		internal static int m0009c0(c0005ce p0, int p1)
		{
			p1 = c0005cf.m001000(p0, p1);
			if (0 >= p1)
			{
				return p1;
			}
			p0.m000f50();
			c00057e[] array = p0.m0008dc(null, null);
			foreach (c0005cd p2 in array)
			{
				c0005d0.m0009c0(p2, p1);
			}
			c0005ce c0005ce = new c0005ce();
			p0.p000212.m000f41(p0, null, c0005ce, true);
			int num = array.Length - 1;
			while (0 <= num)
			{
				array[num].p0003e8.m000f2d(c0005ce);
				num--;
			}
			p0.m000fd1(true);
			c0005cf.m000ffd(p0);
			p0.m000f51();
			return p0.p0003ef;
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x0011F1EC File Offset: 0x0011D3EC
		internal static void m000ff9(c0005ce p0)
		{
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p00046c)
			{
				if (c0005cd.p000212.p00045f != enum0005c2.f0000e3)
				{
					c0005d0.m001001(c0005cd, true);
				}
				c0005cd = (c0005cd)c0005cd.m000f29();
			}
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x0011F230 File Offset: 0x0011D430
		[Conditional("DEBUG")]
		internal static void m000ffa(c0005c3 p0)
		{
			for (c0005c1 c0005c = p0.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				if (c0005c.p0003e8 != null)
				{
					bool p = c0005c.p00022b.p000672;
					c0005c1 c0005c2 = c0005c.m000fcf();
				}
			}
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x0011F270 File Offset: 0x0011D470
		[Conditional("DEBUG")]
		internal static void m000ffb(c0005c3 p0)
		{
			for (c0005c1 c0005c = p0.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				for (c0005c1 c0005c2 = c0005c; c0005c2 != null; c0005c2 = c0005c2.p00045d)
				{
				}
				for (c0005c1 c0005c3 = c0005c; c0005c3 != null; c0005c3 = c0005c3.p00045e)
				{
				}
			}
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x0011F2AC File Offset: 0x0011D4AC
		private static void m000ffc(c0005c3 p0)
		{
			for (c0005c1 c0005c = p0.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				if (c0005c.p0003e8 == null)
				{
					c0005c.p00045d = (c0005c.p00045e = null);
				}
				else
				{
					c0005c1 c0005c2 = c0005c;
					while (c0005c2.p00022b.p000672)
					{
						c0005c1 c0005c3 = c0005c2.m000fce();
						if (c0005c3 == null)
						{
							break;
						}
						c0005c2 = c0005c3;
					}
					c0005c2.p00045d = null;
					for (;;)
					{
						c0005c2.p00045e = null;
						c0005c1 c0005c3 = c0005c2.m000fcf();
						if (c0005c3 == null || !c0005c3.p00022b.p000672)
						{
							break;
						}
						c0005c2.p00045e = c0005c3;
						c0005c3.p00045d = c0005c2;
						c0005c2 = c0005c3;
					}
				}
			}
			c0005c1 c0005c4 = p0.p000438;
			while (c0005c4 != null && c0005c4.p0003e8 != null)
			{
				if (c0005c4.p00045f == enum0005c2.f001ac2 && !c0005c4.p00022b.p000412)
				{
					c000598 c = c0005c4.p00022b.p000452.get_p000013(BorderType.Bottom);
					for (c0005c1 c0005c5 = c0005c4; c0005c5 != null; c0005c5 = c0005c5.p00045e)
					{
						c0005c5.p00022b = c00057b.m000f67(c0005c5.p00022b);
						if (c0005c5.p00045d != null)
						{
							c0005c5.p00022b.p000671 = c0005c4.p00022b.p000671;
							c0005c5.p00022b.p00066d = c0005c4.p00022b.p00066d;
							c0005c5.p00022b.p00066f = c0005c4.p00022b.p00066f;
							c0005c5.p00022b.p0002ef = c0005c4.p00022b.p0002ef;
							c000598 p = c0005c5.p00022b.p000452.get_p000013(BorderType.Bottom);
							c0005c5.p00022b.p000452 = c000599.m000f67(c0005c4.p00022b.p000452);
							c0005c5.p00022b.p000452.set_p000013(BorderType.Top, c000598.f0014c8);
							c0005c5.p00022b.p000452.set_p000013(BorderType.Bottom, p);
							c0005c5.p00022b.p000218 = null;
						}
						if (c0005c5.p00045e != null)
						{
							c0005c5.p00022b.p000452.set_p000013(BorderType.Bottom, c000598.f0014c8);
						}
						else if (c.p000235)
						{
							c0005c5.p00022b.p000452.set_p000013(BorderType.Bottom, c);
						}
					}
				}
				c0005c4 = c0005c4.p0003e8;
			}
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x0011F4D8 File Offset: 0x0011D6D8
		internal static void m000ffd(c0005ce p0)
		{
			c0005cf.m000ffe(p0);
			if (!p0.p0003eb)
			{
				return;
			}
			int num = int.MinValue;
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p0003ea)
			{
				if (c0005cd.p000212.p00022b.p0002ef != CellVerticalAlignment.Top && c0005cd.p000212.p00045f != enum0005c2.f0008d2)
				{
					c0005cd c0005cd2 = c0005cd;
					int p;
					int num2;
					if (enum0005c2.f001ac3 == c0005cd.p000212.p00045f)
					{
						c0005cd c0005cd3;
						c0005cd c0005cd4;
						c0005d0.m001006(c0005cd, false, out c0005cd3, out c0005cd4);
						p = c0005cd3.p000308;
						num2 = c0005d2.m001014(c0005cd3) - c0005cd4.p000288.p000212.p000460 - p0.p000212.p000463;
						c0005cd2 = c0005cd3;
					}
					else
					{
						p = c0005cd.p000308;
						num2 = c0005d3.m001015(p0, true) - p0.p000212.p000460 - p0.p000212.p000461;
					}
					if (!c0005cd2.p00003f)
					{
						if (num == -2147483648)
						{
							num = ((p0.f001a2f is c0005cd || !p0.p0003ea) ? int.MaxValue : (p0.f001a2f.p0000b3 - p0.p0003ee - p0.p000212.p000460));
						}
						num2 = Math.Min(num2, num);
						int num3 = num2 - p;
						if (CellVerticalAlignment.Center == c0005cd.p000212.p00022b.p0002ef)
						{
							num3 /= 2;
						}
						if (0 < num3)
						{
							c0005cd2.f001a3f.p0003ee += num3;
							for (c00057e c00057e = c0005cd2.f001a3f.m000f29(); c00057e != null; c00057e = c00057e.m000f29())
							{
								c00057e.p0003ee = int.MinValue;
							}
						}
					}
				}
				c0005cd = (c0005cd.m000f29() as c0005cd);
			}
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x0011F678 File Offset: 0x0011D878
		private static void m000ffe(c0005ce p0)
		{
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p0003ea)
			{
				if (c0005cd.p000212.p00045f == enum0005c2.f001ac3)
				{
					c0005cd p;
					c0005cd c0005cd2;
					c0005d0.m001006(c0005cd, false, out p, out c0005cd2);
					c0005cf.m000fff(p);
				}
				c0005cf.m000fff(c0005cd);
				c0005cd = (c0005cd)c0005cd.m000f29();
			}
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x0011F6CC File Offset: 0x0011D8CC
		private static void m000fff(c0005cd p0)
		{
			if (p0.p00003f)
			{
				return;
			}
			p0.p0003f6 = null;
			for (c00057e c00057e = p0.f001a3f; c00057e != null; c00057e = c00057e.m000f29())
			{
				c00057e.m000f35(c00057e.enum00057f.f001a36);
			}
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x0011F704 File Offset: 0x0011D904
		private static int m001000(c0005ce p0, int p1)
		{
			if (p0.p0003ef <= p1)
			{
				return 0;
			}
			if (p0.p000473 > p1)
			{
				return -1;
			}
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p00046c)
			{
				int num;
				c00057e f001a;
				switch (c0005cd.p000212.p00045f)
				{
				case enum0005c2.f0000e3:
				case enum0005c2.f001ac2:
					goto IL_6F;
				case enum0005c2.f0008d2:
				case enum0005c2.f001ac3:
				{
					c0005cd c0005cd2;
					c0005cd c0005cd3;
					c0005d0.m001006(c0005cd, false, out c0005cd2, out c0005cd3);
					num = p0.p0003ee - c0005cd3.p000288.p0003ee;
					f001a = c0005cd2.f001a40;
					break;
				}
				default:
					goto IL_6F;
				}
				IL_7A:
				if (f001a != null)
				{
					num += f001a.p000174 + p0.p000212.p000461;
					if (p1 < num && f001a.m000f2a() != null)
					{
						return p1;
					}
				}
				c0005cd = (c0005cd)c0005cd.m000f29();
				continue;
				IL_6F:
				num = 0;
				f001a = c0005cd.f001a40;
				goto IL_7A;
			}
			return 0;
		}
	}
}
