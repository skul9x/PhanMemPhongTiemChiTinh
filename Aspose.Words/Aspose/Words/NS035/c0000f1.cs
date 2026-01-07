using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS035
{
	// Token: 0x0200034D RID: 845
	internal class c0000f1
	{
		// Token: 0x06001DC7 RID: 7623 RVA: 0x0009D89C File Offset: 0x0009BA9C
		private c0000f1()
		{
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x0009D8A4 File Offset: 0x0009BAA4
		internal static double m0002de(int p0)
		{
			return (double)p0 / 100000.0;
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x0009D8B4 File Offset: 0x0009BAB4
		internal static int m0002df(double p0)
		{
			return c0001c3.m00065f(p0 * 100000.0);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0009D8C8 File Offset: 0x0009BAC8
		internal static int m0002e0(int p0)
		{
			return c00026e.m000812(c0000f1.m0002de(p0));
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x0009D8D8 File Offset: 0x0009BAD8
		internal static int m0002e1(int p0)
		{
			return c0000f1.m0002df(c00026e.m000811(p0));
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x0009D8E8 File Offset: 0x0009BAE8
		internal static int m0002e2(int p0)
		{
			return c00026e.m000812((double)p0 / 200000.0);
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x0009D8FC File Offset: 0x0009BAFC
		internal static int m0002e3(int p0)
		{
			return c0001c3.m00065f(c00026e.m000811(p0) * 200000.0);
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x0009D914 File Offset: 0x0009BB14
		internal static int m0002e4(int p0)
		{
			double p = (double)(p0 + 100000) / 200000.0;
			return c00026e.m000812(ImageData.m000c01(p));
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x0009D940 File Offset: 0x0009BB40
		internal static int m0002e5(int p0)
		{
			double num = ImageData.m000c00(c00026e.m000811(p0));
			return c0001c3.m00065f(num * 200000.0 - 100000.0);
		}

		// Token: 0x0400199E RID: 6558
		private const double f00059e = 100000.0;

		// Token: 0x0400199F RID: 6559
		private const double f00059f = 1.0;

		// Token: 0x040019A0 RID: 6560
		private const double f0005a0 = 1.0;

		// Token: 0x040019A1 RID: 6561
		private const int f0005a1 = 100000;

		// Token: 0x040019A2 RID: 6562
		private const int f0005a2 = -100000;

		// Token: 0x040019A3 RID: 6563
		private const int f0005a3 = 200000;

		// Token: 0x040019A4 RID: 6564
		private const double f0005a4 = 200000.0;

		// Token: 0x040019A5 RID: 6565
		private const double f0005a5 = 200000.0;
	}
}
