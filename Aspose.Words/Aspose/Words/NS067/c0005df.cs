using System;
using System.Diagnostics;

namespace Aspose.Words.NS067
{
	// Token: 0x0200055D RID: 1373
	internal class c0005df
	{
		// Token: 0x06003503 RID: 13571 RVA: 0x00122D84 File Offset: 0x00120F84
		private c0005df()
		{
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x00122D8C File Offset: 0x00120F8C
		internal static c0005d4 m000f52(c0005d4 p0)
		{
			c000584 c = null;
			c0005df.enum0005e0 enum0005e;
			do
			{
				c = c0005df.m001055(p0, c);
				enum0005e = ((enum000580.f000f32 == c.p0003e7) ? c0005df.m00104c(p0, c) : c0005df.m001050(p0, c));
				if (c.f001a2f != p0 && (enum0005e == c0005df.enum0005e0.f001af3 || enum0005e == c0005df.enum0005e0.f001af4))
				{
					enum0005e = c0005df.enum0005e0.f0000e3;
				}
				if (c.f001a2f == p0 && !c0005df.m00104e(c) && c0005df.m001057(c))
				{
					enum0005e = c0005df.enum0005e0.f001af4;
				}
			}
			while (enum0005e == c0005df.enum0005e0.f001af2);
			if (enum0005e == c0005df.enum0005e0.f000352 || enum0005e == c0005df.enum0005e0.f000a2e || enum0005e == c0005df.enum0005e0.f001af4)
			{
				p0 = c0005e1.m001059(c, enum0005e == c0005df.enum0005e0.f000a2e);
			}
			else if (enum0005e == c0005df.enum0005e0.f000f31 || enum0005e == c0005df.enum0005e0.f001af3)
			{
				p0 = c0005e1.m001058(c, enum0005e == c0005df.enum0005e0.f000f31);
			}
			if (p0 != null)
			{
				if (!p0.p00003f)
				{
					p0 = c0005e2.m001066(p0);
					if (p0 != null)
					{
						p0 = c0005e2.m001064(p0);
					}
					if (p0 != null)
					{
						p0 = c0005e2.m001065(p0);
					}
				}
				if (p0 != null)
				{
					p0.p0003f7 = false;
				}
			}
			return p0;
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x00122E54 File Offset: 0x00121054
		internal static c0005df.enum0005e0 m00104c(c0005d4 p0, c000584 p1)
		{
			if (p1.f001a2f != p0)
			{
				p1.m000f2d(p0);
			}
			c0005df.m001054(p1);
			c0005a0 c0005a = (c0005a0)p1;
			c0005df.enum0005e0 result;
			if (c0005a.p000426 && c0005df.m00104d(c0005a, out result))
			{
				return result;
			}
			int num = Math.Max(p1.p0000b3, p1.p0003ef);
			bool flag = num + p1.p0003ee > p0.p0000b3;
			bool flag2 = !p0.p000482 && p1.p0003ee + p1.p0003ef <= p0.p0000b3;
			if (!flag)
			{
				c0005df.m00104d(c0005a, out result);
				return result;
			}
			if (!flag2)
			{
				if (!p1.p0003e9)
				{
					return c0005df.enum0005e0.f001af3;
				}
				if (!p0.p000477)
				{
					return c0005df.enum0005e0.f000352;
				}
			}
			if (c0005df.m00104d(c0005a, out result))
			{
				return result;
			}
			if (c0005df.m00104f(p1))
			{
				return c0005df.enum0005e0.f001af2;
			}
			return c0005df.enum0005e0.f000f31;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x00122F18 File Offset: 0x00121118
		internal static bool m00104d(c0005a0 p0, out c0005df.enum0005e0 p1)
		{
			c00058a p2 = p0.p00042f.p000238;
			p1 = c0005df.enum0005e0.f001af2;
			if (21639 == p2)
			{
				p1 = c0005df.enum0005e0.f001af5;
			}
			else if (p2.p0001f3)
			{
				p1 = c0005df.enum0005e0.f001af5;
			}
			else if (21788 == p2)
			{
				p1 = c0005df.enum0005e0.f000a2e;
			}
			else
			{
				if (!(21779 == p2))
				{
					return false;
				}
				p1 = c0005df.enum0005e0.f000f31;
			}
			return true;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x00122F8C File Offset: 0x0012118C
		internal static bool m00104e(c000584 p0)
		{
			return p0.p0003e9 && enum000580.f000f31 == p0.f001a2f.p0003e7 && ((c0005d4)p0.f001a2f).p000477;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x00122FB8 File Offset: 0x001211B8
		internal static bool m00104f(c000584 p0)
		{
			c0005a0 c0005a = p0.m000f2b() as c0005a0;
			return c0005a != null && c0005a.p0003fb != null && c0005a1.m000f90(c0005a.p0003fb.p000238);
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x00122FF0 File Offset: 0x001211F0
		private static c0005df.enum0005e0 m001050(c0005d4 p0, c000584 p1)
		{
			c0005ce c0005ce = (c0005ce)p1;
			c0005df.m001051(c0005ce);
			c0005df.m001054(p1);
			int num = c0005df.m001053(p0, p1);
			c0005df.enum0005e0 enum0005e;
			if (c0005ce.p0003ef <= num)
			{
				enum0005e = c0005df.enum0005e0.f001af2;
			}
			else
			{
				bool flag = p0.p00003f || (c0005ce.f001a2f == p0 && c0005ce.p0003e9);
				if (c0005ce.p000212.p00022b.p000676 && c0005ce.p000473 <= num)
				{
					if (c0005ce.p000472 <= num || (flag && p0.p000477))
					{
						if (c0005cf.m0009c0(c0005ce, num) == 0 && c0005df.m00104f(c0005ce))
						{
							enum0005e = c0005df.enum0005e0.f001af2;
						}
						else
						{
							enum0005e = c0005df.enum0005e0.f000f31;
						}
					}
					else if (!flag)
					{
						enum0005e = c0005df.enum0005e0.f001af3;
					}
					else if (c0005ce.p000212.p00022b.p000674 == HeightRule.AtLeast)
					{
						enum0005e = c0005df.enum0005e0.f000f31;
					}
					else
					{
						enum0005e = c0005df.enum0005e0.f001af4;
					}
				}
				else if (!flag)
				{
					enum0005e = c0005df.enum0005e0.f001af3;
				}
				else if (!p0.p000477)
				{
					enum0005e = c0005df.enum0005e0.f001af4;
				}
				else
				{
					enum0005e = c0005df.enum0005e0.f000f31;
				}
			}
			if (enum0005e != c0005df.enum0005e0.f001af3 && enum0005e != c0005df.enum0005e0.f001af4)
			{
				if (c0005ce.f001a2f != p0)
				{
					c0005ce.m000f2d(p0);
				}
				c0005ce.m000fd1(true);
				c0005ce.p0000b3 = Math.Min(c0005ce.p0000b3, p0.p0000b3 - c0005ce.p0003ee);
			}
			if (enum0005e == c0005df.enum0005e0.f000f31 && c0005df.m00104f(c0005ce))
			{
				enum0005e = c0005df.enum0005e0.f001af2;
			}
			c0005cf.m000ffd(c0005ce);
			return enum0005e;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x00123120 File Offset: 0x00121320
		private static void m001051(c0005ce p0)
		{
			if (p0.p0003f7)
			{
				return;
			}
			if (!p0.p0003ec || c0005df.m001052(p0.p000212))
			{
				p0.m000f36();
			}
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x00123148 File Offset: 0x00121348
		internal static bool m001052(c0005c3 p0)
		{
			c0005c1 c0005c = p0.p000438;
			while (c0005c != null && c0005c.p0003e8 != null)
			{
				if (c0005c.p00022b.p000672)
				{
					return true;
				}
				c0005c = c0005c.p0003e8;
			}
			return false;
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x00123180 File Offset: 0x00121380
		internal static int m001053(c0005d4 p0, c000584 p1)
		{
			if (p1.f001a2f == p0)
			{
				return p0.p0000b3 - p1.p0003ee;
			}
			if (p0.p0003fb == null)
			{
				return p0.p0000b3;
			}
			return p0.p0000b3 - p0.p0003fc.p0003ee - p0.p0003fc.p0003f0;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x001231D4 File Offset: 0x001213D4
		internal static void m001054(c000584 p0)
		{
			if (!p0.p0003f7)
			{
				int p0003ee = p0.p0003ee;
				p0.p0003ee = int.MinValue;
				p0.p0003ed = int.MinValue;
				if (p0.p0003ee != p0003ee)
				{
					p0.m000f35(c00057e.enum00057f.f001a36);
				}
			}
			c0005a0 c0005a = p0 as c0005a0;
			if (c0005a != null && c0005a.p0003eb && c0005a.p000212.p00022b.p00067c)
			{
				int num = 1;
				if (enum000580.f000f31 == c0005a.f001a2f.p0003e7)
				{
					num = ((c0005d4)c0005a.f001a2f).p000212.p00022b.p00034e;
				}
				int num2 = c0005a.m000f30().p0000b3 * num;
				while (c0005a != null)
				{
					c0005a.m000f52(int.MaxValue);
					if (c0005a.p0003ee + c0005a.p0003ef > num2)
					{
						break;
					}
					c0005a = c0005a.p0003e8;
				}
			}
			if (p0.p0003f7)
			{
				p0.m000f52(int.MaxValue);
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x001232B4 File Offset: 0x001214B4
		internal static c000584 m001055(c000584 p0, c000584 p1)
		{
			if (p1 != null)
			{
				return p1.m000f2b() as c000584;
			}
			if (enum000580.f000f31 == p0.p0003e7)
			{
				return ((c0005d4)p0).m000ff6();
			}
			return ((c0005cd)p0).m000ff6();
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x001232E8 File Offset: 0x001214E8
		internal static c0005a0 m001056(c00057e p0)
		{
			return p0 as c0005a0;
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x001232F0 File Offset: 0x001214F0
		internal static bool m001057(c00057e p0)
		{
			if (!p0.p0003eb)
			{
				return false;
			}
			if (enum000580.f000f32 == p0.p0003e7 && c0005df.m001056(p0).p00042f.p000238.p0001f3)
			{
				return false;
			}
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			c00058e c00058e = null;
			if (enum000580.f000f32 == p0.p0003e7)
			{
				c0005a0 c0005a = (c0005a0)p0;
				c00058e = c0005a.p000212.p00022b;
			}
			else if (enum000580.f000f2d == p0.p0003e7)
			{
				c00059f c00059f = c00059f.m000f77(p0.f000a35);
				c00058e = c00059f.p00022b;
			}
			return c00058e != null && c00058e.p00057d;
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x00123380 File Offset: 0x00121580
		[Conditional("DEBUG")]
		private static void m001005(c0005d4 p0)
		{
			if (p0 == null)
			{
				return;
			}
			for (c00057e c00057e = p0.p0003fb; c00057e != null; c00057e = c00057e.m000f29())
			{
				c0005ce c0005ce = c00057e as c0005ce;
				if (c0005ce != null)
				{
					for (c0005cd c0005cd = c0005ce.p0003fb; c0005cd != null; c0005cd = (c0005cd)c0005cd.m000f29())
					{
						if (c0005cd.p000212.p00045f != enum0005c2.f0000e3 && !c0005cd.p00046e)
						{
							bool p00046d = c0005cd.p00046d;
						}
					}
				}
			}
		}

		// Token: 0x0200055E RID: 1374
		internal enum enum0005e0
		{
			// Token: 0x04002702 RID: 9986
			f0000e3,
			// Token: 0x04002703 RID: 9987
			f001af2,
			// Token: 0x04002704 RID: 9988
			f000352,
			// Token: 0x04002705 RID: 9989
			f000f31,
			// Token: 0x04002706 RID: 9990
			f001af3,
			// Token: 0x04002707 RID: 9991
			f000a2e,
			// Token: 0x04002708 RID: 9992
			f001af4,
			// Token: 0x04002709 RID: 9993
			f001af5
		}
	}
}
