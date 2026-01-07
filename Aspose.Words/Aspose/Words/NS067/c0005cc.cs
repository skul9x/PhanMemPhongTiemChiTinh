using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200054A RID: 1354
	internal class c0005cc
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x0011E3EC File Offset: 0x0011C5EC
		internal void m0000c3()
		{
			this.f000a3f = null;
			this.f001ae1 = 0;
			this.f001ae2 = TabAlignment.Left;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x0011E404 File Offset: 0x0011C604
		internal void m000fef(c0005a0 p0, c00057a p1, int p2, out bool p3, out int p4)
		{
			c0005cc.m000ff1(p0, p1, p2, out this.f001ae1, out this.f001ae2, out p3);
			if (this.f001ae2 == TabAlignment.Left || TabAlignment.List == this.f001ae2)
			{
				c0005cc.m000ff5(p1, this.f001ae1);
				p4 = this.f001ae1 + p1.m0013c1(false);
				return;
			}
			this.f000a3f = p1;
			this.f000a3f.p0003ed = p2;
			p4 = 0;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0011E470 File Offset: 0x0011C670
		internal void m000ff0(c00057a p0, int p1)
		{
			if (p0.p000238.p0001f0)
			{
				int num = 0;
				c00057a p2 = p0.p000661;
				while (p2 != null && p2.p000409 == enum00058b.f0015a1)
				{
					num += p2.p0000e9;
					p2 = p2.p000661;
				}
				if (0 < num)
				{
					p1 -= num;
				}
			}
			int num2 = p1 - this.f000a3f.p0003ed + this.f000a3f.m0013c1(true);
			int num3;
			switch (this.f001ae2)
			{
			case TabAlignment.Left:
			case TabAlignment.List:
				num3 = this.f001ae1;
				goto IL_F2;
			case TabAlignment.Center:
				num3 = this.f001ae1 - num2 / 2;
				goto IL_F2;
			case TabAlignment.Right:
				num3 = this.f001ae1 - num2;
				goto IL_F2;
			case TabAlignment.Decimal:
				num3 = c0005cc.m000ff4(this.f000a3f, p0, this.f001ae1);
				goto IL_F2;
			}
			throw new InvalidOperationException(string.Intern("Unexpected alignment value, ") + this.f001ae2.ToString() + ".");
			IL_F2:
			if (0 > num3)
			{
				num3 = 0;
			}
			c0005cc.m000ff5(this.f000a3f, num3);
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x0011E584 File Offset: 0x0011C784
		internal static void m000ff1(c0005a0 p0, c00057a p1, int p2, out int p3, out TabAlignment p4, out bool p5)
		{
			p5 = false;
			p3 = p1.m0013c1(true);
			p2 = c0005cc.m000ff3(p2, p0);
			p2 += p3;
			c00058e p00022b = p0.p000212.p00022b;
			int num = c0005cc.m000ff2(p00022b, p2);
			if (p0.p000432 && 0 > p00022b.p0005d4)
			{
				int num2 = p3 + p00022b.p0005d3 + -p00022b.p0005d4 - p2;
				if (0 < num2 && (0 > num || (p00022b.p00067f[num] >= p2 + num2 && p00022b.p000680[num] != TabAlignment.List)))
				{
					p3 = num2;
					p4 = TabAlignment.Left;
					return;
				}
			}
			if (0 <= num)
			{
				p4 = ((enum00058b.f001a6f == p1.p000409) ? TabAlignment.Left : p00022b.p000680[num]);
				p3 += p00022b.p00067f[num] - p2;
				p1.p000240 = p1.p000212.p00022b.p000681[num];
				p5 = true;
				return;
			}
			int num3 = c00058f.m0013d4(p1.p000212);
			if (0 < num3)
			{
				if (0 <= p2)
				{
					p3 += (p2 / num3 + 1) * num3 - p2;
				}
				else
				{
					p3 += -p2 - -p2 / num3 * num3;
				}
			}
			p4 = TabAlignment.Left;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x0011E690 File Offset: 0x0011C890
		private static int m000ff2(c00058e p0, int p1)
		{
			for (int i = 0; i < p0.p000682; i++)
			{
				if (p0.p00067f[i] > p1 && p0.p000680[i] != TabAlignment.Bar)
				{
					return i;
				}
				if (p0.p00067f[i] >= p1 && p0.p000680[i] == TabAlignment.List)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x0011E6E0 File Offset: 0x0011C8E0
		internal static int m000ff3(int p0, c0005a0 p1)
		{
			p0 += p1.p0003ed - p1.f001a2f.p0003ff;
			return p0;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x0011E6FC File Offset: 0x0011C8FC
		internal static int m000ff4(c00057a p0, c00057a p1, int p2)
		{
			c0005cb c0005cb = new c0005cb(p0.p0003e8, null);
			c0005cb.m0008f6();
			bool flag = char.IsDigit(c0005cb.p000469);
			int num = 0;
			while (c0005cb.p000027 != p1 && c0005cb.p000469 != '.' && (!flag || char.IsDigit(c0005cb.p000469)))
			{
				if (!flag && char.IsDigit(c0005cb.p000469))
				{
					flag = true;
				}
				num += c0005cb.m000f63();
				if (!c0005cb.MoveNext())
				{
					break;
				}
			}
			p2 = Math.Max(0, p2 - num);
			return p2;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x0011E780 File Offset: 0x0011C980
		private static void m000ff5(c00057a p0, int p1)
		{
			p0.p000239 = p1 - p0.m0013c1(true);
		}

		// Token: 0x040026DF RID: 9951
		internal c00057a f000a3f;

		// Token: 0x040026E0 RID: 9952
		internal int f001ae1;

		// Token: 0x040026E1 RID: 9953
		internal TabAlignment f001ae2;
	}
}
