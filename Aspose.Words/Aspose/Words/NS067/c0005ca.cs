using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000548 RID: 1352
	internal class c0005ca
	{
		// Token: 0x060033D1 RID: 13265 RVA: 0x0011DCB4 File Offset: 0x0011BEB4
		internal c0005ca(c00059f layout)
		{
			this.f001adf = layout;
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x0011DCC4 File Offset: 0x0011BEC4
		internal void m000fe9()
		{
			this.f001a8b = 0;
			this.f001a8c = 0;
			this.f001a8c = (this.f001a8b = 0);
			int num = 0;
			c0005cb c0005cb = new c0005cb(this.f001adf.p00041f, this.f001adf.p000420.p0003e8);
			c0005cb.m000fec(this.f001adf.p00041f, false);
			while (!c0005cb.p000201 && c0005cb.p000027 != this.f001adf.p000420)
			{
				int num2;
				c00058a spanType = c0005ca.m000fea(c0005cb, this.f001a8c, out num2);
				this.f001a8c += num2;
				int num3 = spanType;
				if (num3 != 9217)
				{
					if (num3 == 10754)
					{
						num = 0;
						continue;
					}
					if (num3 == 12803)
					{
						num = num2;
					}
				}
				else
				{
					num2 += num;
					num = 0;
				}
				this.f001a8b = Math.Max(this.f001a8b, num2);
			}
			int num4 = this.f001adf.p00022b.p0005d3 + this.f001adf.p00022b.p0005d5 + Math.Max(0, this.f001adf.p00022b.p0005d4);
			this.f001a8b += num4;
			this.f001a8c += num4;
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x0011DE04 File Offset: 0x0011C004
		private static c00058a m000fea(c0005cb p0, int p1, out int p2)
		{
			p2 = 0;
			c00058a c00058a = p0.p000027.p000238;
			if (10754 == c00058a)
			{
				while (p0.f001ae0 != p0.p000027)
				{
					if (!(10754 == p0.p000027.p000238))
					{
						break;
					}
					p2 += p0.p000027.p0000e9;
					p2 += p0.p000027.p00001b * 50;
					p0.m000fec(p0.p000027.p0003e8, false);
				}
			}
			else
			{
				if (c00058a.p000409 != enum00058b.f000bde)
				{
					if (c00058a.p000409 != enum00058b.f000aba)
					{
						if (c00058a.p0001f0 || c00058a.p0001ef)
						{
							p2 = p0.p000027.p0000e9;
							c00058a = 10754;
						}
						else
						{
							TabAlignment tabAlignment;
							c0005ca.m000feb(p1, p0.p000027, out p2, out tabAlignment);
						}
						p0.m000fec(p0.p000027.p0003e8, false);
						return c00058a;
					}
				}
				while (p0.f001ae0 != p0.p000027 && (c00058a.p000409 == enum00058b.f000bde || c00058a.p000409 == enum00058b.f000aba))
				{
					bool flag = c00058a.p000409 == enum00058b.f000bde;
					bool p00046b;
					do
					{
						p2 += p0.m000f63();
						p2 += 50;
						flag |= (9217 == p0.p000027.p000238 && p0.p000469 == '-');
						p00046b = p0.p00046b;
						p0.MoveNext();
					}
					while (!flag && !p00046b);
					if (flag)
					{
						break;
					}
					c00058a = p0.p000027.p000238;
				}
				c00058a = 9217;
			}
			return c00058a;
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x0011DFC0 File Offset: 0x0011C1C0
		internal static bool m000feb(int p0, c00057a p1, out int p2, out TabAlignment p3)
		{
			bool result;
			c0005cc.m000ff1(p1.p000288, p1, p0, out p2, out p3, out result);
			return result;
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x0011DFE0 File Offset: 0x0011C1E0
		internal int p000422
		{
			get
			{
				return this.f001a8b;
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x0011DFE8 File Offset: 0x0011C1E8
		internal int p000423
		{
			get
			{
				return this.f001a8c;
			}
		}

		// Token: 0x040026D8 RID: 9944
		private readonly c00059f f001adf;

		// Token: 0x040026D9 RID: 9945
		private int f001a8b;

		// Token: 0x040026DA RID: 9946
		private int f001a8c;
	}
}
