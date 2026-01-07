using System;
using System.IO;
using Aspose.Words.NS012;

namespace Aspose.Words.NS003
{
	// Token: 0x0200008C RID: 140
	internal class c000020 : c000090
	{
		// Token: 0x0600070D RID: 1805 RVA: 0x000116FC File Offset: 0x0000F8FC
		internal c000020() : base(0)
		{
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00011708 File Offset: 0x0000F908
		internal c000020(c0000b1 fib, BinaryReader tableStreamReader, int sectionCount) : this()
		{
			this.f001f94 = sectionCount;
			bool flag = c000020.f00000d;
			base.m00001a(tableStreamReader, fib.f0003bd, fib.f0003be);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00011730 File Offset: 0x0000F930
		internal override int m000006(BinaryWriter p0)
		{
			if (base.p00005a <= 6)
			{
				return 0;
			}
			return base.m000006(p0);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00011744 File Offset: 0x0000F944
		internal c000093 m0013ef(int p0, HeaderFooterType p1)
		{
			int p2 = (int)(6 + p0 * 6 + p1);
			return this.m0013f1(p2);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00011760 File Offset: 0x0000F960
		internal c000093 m0013f0(enum0000ad p0)
		{
			return this.m0013f1((int)p0);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001176C File Offset: 0x0000F96C
		private c000093 m0013f1(int p0)
		{
			int num = base.p000059 - 1;
			if (this.m0013f2())
			{
				num--;
			}
			num--;
			if (p0 <= num)
			{
				c000093 c = new c000093(base.m00018e(p0), base.m00018e(p0 + 1));
				if (p0 == num && !this.m0013f2())
				{
					c.p00005c--;
				}
				return c;
			}
			return null;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000117CC File Offset: 0x0000F9CC
		private bool m0013f2()
		{
			int num = 6 + this.f001f94 * 6 + 1 + 1;
			return num == base.p000059;
		}

		// Token: 0x0400042F RID: 1071
		internal const int f001f92 = 6;

		// Token: 0x04000430 RID: 1072
		internal const int f001f93 = 6;

		// Token: 0x04000431 RID: 1073
		private readonly int f001f94;

		// Token: 0x04000432 RID: 1074
		internal static bool f00000d;
	}
}
