using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS035
{
	// Token: 0x0200034E RID: 846
	internal class c0000f6
	{
		// Token: 0x06001DD0 RID: 7632 RVA: 0x0009D974 File Offset: 0x0009BB74
		private c0000f6()
		{
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x0009D97C File Offset: 0x0009BB7C
		internal static double m00030d(int p0)
		{
			return (double)p0 / 60000.0;
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x0009D98C File Offset: 0x0009BB8C
		internal static int m00030e(double p0)
		{
			return c0001c3.m00065f(p0 * 60000.0);
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x0009D9A0 File Offset: 0x0009BBA0
		internal static int m00030f(int p0)
		{
			return c00026e.m000812(c0000f6.m00030d(p0));
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x0009D9B0 File Offset: 0x0009BBB0
		internal static int m000310(int p0)
		{
			return c0000f6.m00030e(c00026e.m000811(p0));
		}

		// Token: 0x040019A6 RID: 6566
		private const int f0005bc = 60000;
	}
}
