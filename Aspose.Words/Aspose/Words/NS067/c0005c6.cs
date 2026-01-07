using System;
using System.Collections;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000544 RID: 1348
	internal class c0005c6
	{
		// Token: 0x060033BF RID: 13247 RVA: 0x0011D6E0 File Offset: 0x0011B8E0
		internal c0005c6(c0005c4 tableLayout)
		{
			this.f001ad7 = tableLayout;
			this.f001ad2 = this.f001ad7.p00022b.f001ad2;
			this.f0011d7 = 0;
			this.f001ad3 = 0;
			int num = c0005c6.m000fe7(this.f001ad7);
			int num2 = 0;
			for (c0005c3 c0005c = this.f001ad7.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				c0005c8 c0005c2 = new c0005c8();
				this.f001385.Add(c0005c2);
				int num3 = 0;
				c0005c1 c0005c3 = c0005c.p000438;
				while (c0005c3 != null && !c0005c3.p0003ec)
				{
					c0005c9 c0005c4 = new c0005c9(c0005c3, num3, num2);
					if (this.f001ad7.p00022b.f001f35)
					{
						c0005c4.f001ad5 = Math.Max(c0005c4.f001ad5, c0005c3.p000422);
						c0005c4.f001ad4 = Math.Max(c0005c4.f001ad4, c0005c3.p000423);
					}
					else if (c0005c3.p00022b.p000671.p000105 && 0 < c0005c3.p00022b.p000671.p0004a5)
					{
						c0005c4.f001ad5 = (c0005c4.f001ad4 = c0005c3.p00022b.p000671.p0004a5);
					}
					c0005c4.f001ad5 = Math.Max(c0005c4.f001ad5, 20);
					c0005c4.f001ad4 = Math.Max(c0005c4.f001ad4, 20);
					c0005c4.f001ad4 = Math.Max(c0005c4.f001ad4, c0005c4.f001ad5);
					c0005c2.m000063(c0005c4);
					num3 += c0005c3.p00022b.p00034e;
					c0005c3 = c0005c3.p0003e8;
				}
				num2++;
			}
			this.f00014f = new c0005c7[num];
			while (0 < num--)
			{
				this.f00014f[num] = new c0005c7();
			}
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x0011D8C0 File Offset: 0x0011BAC0
		internal c0005c9 m000fe3(int p0, int p1)
		{
			return ((c0005c8)this.f001385[p0]).m000fe3(p1);
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x0011D8DC File Offset: 0x0011BADC
		internal c0005c7 m000f31(int p0)
		{
			return this.f00014f[p0];
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x0011D8E8 File Offset: 0x0011BAE8
		internal c0005c8 m000fe4(int p0)
		{
			return this.f001385[p0] as c0005c8;
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x0011D8FC File Offset: 0x0011BAFC
		internal int p000466
		{
			get
			{
				return this.f001385.Count;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x0011D90C File Offset: 0x0011BB0C
		internal int p00034e
		{
			get
			{
				return this.f00014f.Length;
			}
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x0011D918 File Offset: 0x0011BB18
		internal int m000fe5(int p0, int p1)
		{
			int val;
			if (this.f001ad2.p000105 && 0 < this.f001ad2.p0004a5)
			{
				val = this.f001ad2.p0004a3;
			}
			else
			{
				int num = (int)c000603.m00109d(this.f001ad7.m000fd3());
				if (this.f001ad2.p000106 && 0 < this.f001ad2.p0004a5)
				{
					val = (int)((float)num * this.f001ad2.p0004a4 / 100f);
				}
				else
				{
					val = Math.Min(num, p1);
				}
			}
			return Math.Max(val, p0);
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x0011D9A4 File Offset: 0x0011BBA4
		internal bool m000fe6()
		{
			bool result = true;
			c0005c4 c0005c3;
			for (c0005c4 c0005c = this.f001ad7; c0005c != null; c0005c = c0005c3)
			{
				c000602 c = c0005c.p00022b.f001ad2;
				if (c.p000105)
				{
					break;
				}
				c0005c1 c0005c2 = (c0005c1)c0005c.m000f4c(enum000582.f000f2e);
				if (c0005c2 == null || c0005c2.p00022b.p000671.p000105)
				{
					break;
				}
				if (c.p000106)
				{
					result = false;
					break;
				}
				c0005c3 = (c0005c4)c0005c2.m000f4c(enum000582.f000f2c);
				if (c0005c2.p00022b.p00034e > 1 || c0005c3.p00022b.f001ad2.p0004a0)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x0011DA48 File Offset: 0x0011BC48
		internal static int m000fe7(c0005c4 p0)
		{
			int num = 0;
			for (c0005c3 c0005c = p0.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				int num2 = 0;
				c0005c1 c0005c2 = c0005c.p000438;
				while (c0005c2 != null && !c0005c2.p0003ec)
				{
					num2 += c0005c2.p00022b.p00034e;
					c0005c2 = c0005c2.p0003e8;
				}
				num = Math.Max(num, num2);
			}
			return num;
		}

		// Token: 0x040026BA RID: 9914
		internal int f0011d7;

		// Token: 0x040026BB RID: 9915
		internal c000602 f001ad2;

		// Token: 0x040026BC RID: 9916
		internal int f001ad3;

		// Token: 0x040026BD RID: 9917
		internal int f001ad4;

		// Token: 0x040026BE RID: 9918
		internal int f001ad5;

		// Token: 0x040026BF RID: 9919
		internal ArrayList f001ad6;

		// Token: 0x040026C0 RID: 9920
		internal bool f00014c;

		// Token: 0x040026C1 RID: 9921
		private readonly c0005c4 f001ad7;

		// Token: 0x040026C2 RID: 9922
		private readonly c0005c7[] f00014f;

		// Token: 0x040026C3 RID: 9923
		private readonly ArrayList f001385 = new ArrayList();
	}
}
