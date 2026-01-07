using System;
using Aspose.Words.Lists;

namespace Aspose.Words.NS067
{
	// Token: 0x02000557 RID: 1367
	internal class c0005d9
	{
		// Token: 0x060034D3 RID: 13523 RVA: 0x00121950 File Offset: 0x0011FB50
		internal c0005d9(c0005a0 line)
		{
			this.f001aed = line;
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x00121960 File Offset: 0x0011FB60
		internal void m000f52()
		{
			this.f00001a = c0005d9.enum0005da.f0000e3;
			this.m00102d();
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x00121970 File Offset: 0x0011FB70
		private void m00102d()
		{
			if (!this.f001aed.p0003f7)
			{
				return;
			}
			int num = 0;
			bool flag = true;
			bool flag2 = true;
			this.f001aed.p0003ed = int.MinValue;
			this.f001aee = new c0005cc();
			c0005cb c0005cb = new c0005cb(this.f001aed.p0003fb, null);
			c0005cb.m0008f6();
			this.m00102e(c0005cb);
			for (;;)
			{
				if (this.f00001a == c0005d9.enum0005da.f0000e3)
				{
					c0005cb.p000027.m0013c3();
				}
				bool flag3 = (enum00058b.f001a6f == c0005cb.p000027.p000409 && 12803 != c0005cb.p000027.p000238) || (c0005cb.p000027.p000238.p0001ee && num + c0005cb.p000027.p0000e9 <= this.f001aed.p0000e9);
				if (c0005cb.p000027.p000409 == enum00058b.f0015a1 || flag3)
				{
					num += c0005cb.p000027.p0000e9;
					c0005cb.m000fec(c0005cb.p000027.p0003e8, false);
				}
				else if ((c0005cb.p000027.p000238 == 12803 || c0005cb.p000027.p000238.p0001f0) && this.f001aee.f000a3f != null)
				{
					this.f001aee.m000ff0(c0005cb.p000027, num);
					c0005cb.m000fec(this.f001aee.f000a3f.p0003e8, false);
					num = this.f001aee.f000a3f.p0003ed + this.f001aee.f000a3f.p0000e9;
					this.f001aee.m0000c3();
				}
				else
				{
					if (c0005cb.p000027.p000238.p0001f0)
					{
						goto IL_2D0;
					}
					int num2;
					bool flag4;
					this.m001033(c0005cb, num, this.f001aed, out num2, out flag4);
					num += num2;
					if (flag && enum00058b.f001a6f != c0005cb.p000027.p000409)
					{
						if (flag4 && (num >= this.f001aed.p0000e9 || (num2 == 0 && num + this.f001aee.f001ae1 >= this.f001aed.p0000e9)))
						{
							flag = false;
						}
						else if (num > this.f001aed.p0000e9)
						{
							break;
						}
					}
					if (c0005cb.p000200)
					{
						goto IL_2D0;
					}
					c0005cb.MoveNext();
				}
			}
			flag2 = false;
			if (c0005cb.p0001ff)
			{
				c0005cb.MoveNext();
				if (c0005cb.p000027.p000238.p0001f0)
				{
					flag2 = true;
					goto IL_2D0;
				}
			}
			else if (12803 == c0005cb.p000027.p000238)
			{
				flag2 = true;
			}
			c0005cb.m0008f5();
			if (enum00058b.f001a6f == c0005cb.p000027.p000409 && 12803 == c0005cb.p000027.p000238)
			{
				c0005cb.MoveNext();
			}
			IL_2D0:
			if (!flag2)
			{
				c0005d9.m001035(this.f001aed.p0003fb, c0005cb);
			}
			if (this.f00001a == c0005d9.enum0005da.f0000e3)
			{
				this.f00001a = (c0005d9.m00102f(this.f001aed.p0003fb, c0005cb.p000027) ? c0005d9.enum0005da.f001af0 : c0005d9.enum0005da.f001aef);
				if (c0005d9.enum0005da.f001aef != this.f00001a)
				{
					this.m00102d();
					if (c0005d9.m001031(this.f001aed.p0003fb, this.f001aed.p0003fc))
					{
						c0005a1.m000f82(this.f001aed);
					}
					return;
				}
			}
			c0005d9.m001034(this.f001aed, c0005cb);
			c0005d9.m001036(this.f001aed.p0003fb);
			this.f001aed.p0003f7 = false;
			c0005a1.m000f82(this.f001aed);
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x00121CF8 File Offset: 0x0011FEF8
		private void m00102e(c0005cb p0)
		{
			ListLevelAlignment p = this.f001aed.p000212.p00022b.p000683;
			if (this.f001aed.p000432 && p != ListLevelAlignment.Left)
			{
				int num;
				if (ListLevelAlignment.Center == p)
				{
					num = p0.p000027.p0000e9 / 2;
				}
				else if (ListLevelAlignment.Right == p)
				{
					num = p0.p000027.p0000e9;
				}
				else
				{
					num = 0;
				}
				if (num != 0)
				{
					this.f001aed.p0003ed -= num;
					this.f001aed.p0000e9 += num;
				}
			}
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x00121D7C File Offset: 0x0011FF7C
		private static bool m00102f(c00057a p0, c00057a p1)
		{
			c00057a c00057a;
			if (c0005d9.m001032(p0, p1, out c00057a))
			{
				return false;
			}
			while (p0 != null && !p0.p00066c && !p0.p000238.p0001f0)
			{
				if (p0.p00065a == enum00058c.f0000e3 && p0.p00022b != null && p0.p00022b.p0005b3.p000235)
				{
					c00057a c00057a2 = c0005d9.m001030(p0, c00057a);
					p0.p00023b = (c00057a2.p00023a = false);
					p0.p00023a = (c00057a2.p00023b = true);
					while (p0 != c00057a2)
					{
						p0 = p0.p0003e8;
						if (p0 != c00057a2)
						{
							p0.p00023a = (p0.p00023b = false);
						}
					}
				}
				if (p0 == p1 || p0 == c00057a)
				{
					break;
				}
				p0 = p0.p0003e8;
			}
			return true;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x00121E40 File Offset: 0x00120040
		private static c00057a m001030(c00057a p0, c00057a p1)
		{
			c00057a c00057a = p0;
			while (p0 != null)
			{
				if (p0.p00065a == enum00058c.f0000e3)
				{
					if (p0.p00022b.p0005b3 != c00057a.p00022b.p0005b3)
					{
						break;
					}
					c00057a = p0;
				}
				if (p0 == p1)
				{
					break;
				}
				p0 = p0.p0003e8;
			}
			return c00057a;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x00121E84 File Offset: 0x00120084
		private static bool m001031(c00057a p0, c00057a p1)
		{
			bool result = false;
			if (p1 != p0 && p1.p000238.p0001f0)
			{
				p1 = p1.p00020b;
			}
			while (c0005d9.m001037(p1))
			{
				if (p1.p00022b != null && p1.p00022b.p0005b3.p000235)
				{
					result = true;
					if (p1 != p0 && p1.p00020b.p00022b.p0005b3 == p1.p00022b.p0005b3)
					{
						p1.p00020b.p00023b = true;
					}
					p1.p00023b = false;
					p1.p00023a = false;
				}
				p1.p00066c = true;
				if (p1 == p0)
				{
					return result;
				}
				p1 = p1.p00020b;
			}
			if (p1.p00022b.p0005b3.p000235)
			{
				p1.p00023b = true;
				return result;
			}
			return result;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x00121F48 File Offset: 0x00120148
		private static bool m001032(c00057a p0, c00057a p1, out c00057a p2)
		{
			c0005a0 p3 = p0.p000288;
			p3.p00042b = true;
			p2 = null;
			if (p1.p000238.p0001f0)
			{
				if (p0 == p1)
				{
					return true;
				}
				p1 = p1.p00020b;
			}
			while (p1 != null)
			{
				if (p3.p00042b)
				{
					if (c0005d9.m001037(p1))
					{
						p1.p00066c = true;
					}
					else
					{
						p3.p00042b = false;
					}
				}
				if (p1.p00022b != null && p1.p00022b.p0005b3.p000235 && !p3.p00042b)
				{
					p2 = p1;
					return false;
				}
				if (p1 == p0)
				{
					break;
				}
				p1 = p1.p00020b;
			}
			return true;
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x00121FE0 File Offset: 0x001201E0
		internal void m001033(c0005cb p0, int p1, c0005a0 p2, out int p3, out bool p4)
		{
			p4 = false;
			if (12803 == p0.p000027.p000238)
			{
				this.f001aee.m000fef(p2, p0.p000027, p1, out p4, out p3);
				return;
			}
			p3 = p0.m000f63();
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x00122030 File Offset: 0x00120230
		internal static void m001034(c0005a0 p0, c0005cb p1)
		{
			if (p1.p00046b)
			{
				if (p1.p000027.p0003ea && p1.p000027.p000288 == p0)
				{
					return;
				}
			}
			else
			{
				c00057a p2 = p1.p000027;
				p1.p000027.m000634(p1.p0001fe + 1, null);
				p1.m000fec(p1.p000027.p00020b, true);
			}
			if (p0 == p1.p000027.p000288)
			{
				if (p0.p0003e8 == null)
				{
					p0.p000212.m000f41(p0, null, new c0005a0(), true);
				}
				for (c00057a c00057a = p0.p0003fc; c00057a != p1.p000027; c00057a = c00057a.p00020b)
				{
					c00057a.m000f2d(p0.p0003e8);
				}
				return;
			}
			for (c00057a p0003e = p0.p0003fc.p0003e8; p0003e != null; p0003e = p0003e.p0003e8)
			{
				p0003e.m000f2d(p0);
				if (p0003e == p1.p000027)
				{
					return;
				}
			}
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x00122108 File Offset: 0x00120308
		internal static void m001035(c00057a p0, c0005cb p1)
		{
			c0005cb c0005cb = new c0005cb(p1);
			p0 = c0005a1.m000f92(p0, p0, p1.p000027.p0003e8, true, false);
			while (c0005cb.p000027.p000409 != enum00058b.f001a6f)
			{
				if (c0005cb.p000027.p000409 == enum00058b.f0015a1)
				{
					p1.m000fec(c0005cb.p000027, true);
					return;
				}
				if (c0005cb.p000027.p000409 == enum00058b.f001a5e)
				{
					if (c0005cb.p000027 != p0)
					{
						p1.m000fec(c0005cb.p000027.p00020b, true);
						return;
					}
					return;
				}
				else
				{
					if (9217 == c0005cb.p000027.p000238 && '-' == c0005cb.p000027.p00007c[c0005cb.p0001fe])
					{
						p1.m000fec(c0005cb.p000027, false);
						for (int i = 0; i < c0005cb.p0001fe; i++)
						{
							p1.MoveNext();
						}
						return;
					}
					if (c0005cb.p0001fe == 0 && c0005cb.p000027 == p0)
					{
						return;
					}
					c0005cb.m0008f5();
				}
			}
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x00122214 File Offset: 0x00120414
		internal static void m001036(c00057a p0)
		{
			while (p0 != null)
			{
				if (!p0.m000909())
				{
					p0 = p0.p000660;
				}
			}
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x0012222C File Offset: 0x0012042C
		internal static bool m001037(c00057a p0)
		{
			return p0.p000409 == enum00058b.f0015a1 || p0.p000238 == 0 || p0.p000238.p0001f0;
		}

		// Token: 0x040026F7 RID: 9975
		private readonly c0005a0 f001aed;

		// Token: 0x040026F8 RID: 9976
		private c0005d9.enum0005da f00001a;

		// Token: 0x040026F9 RID: 9977
		private c0005cc f001aee;

		// Token: 0x02000558 RID: 1368
		private enum enum0005da
		{
			// Token: 0x040026FB RID: 9979
			f0000e3,
			// Token: 0x040026FC RID: 9980
			f001aef,
			// Token: 0x040026FD RID: 9981
			f001af0
		}
	}
}
