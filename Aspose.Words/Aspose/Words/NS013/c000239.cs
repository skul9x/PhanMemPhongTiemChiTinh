using System;
using System.Globalization;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B9 RID: 441
	internal class c000239
	{
		// Token: 0x0600103A RID: 4154 RVA: 0x0003D79C File Offset: 0x0003B99C
		public static string m000769(DateTime p0)
		{
			return p0.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0003D7B0 File Offset: 0x0003B9B0
		public static DateTime m00076a(string p0)
		{
			DateTime result;
			c0001c3.m000659(p0, out result);
			return result;
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0003D7C8 File Offset: 0x0003B9C8
		public static string m00076b(int p0)
		{
			return p0.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0003D7D8 File Offset: 0x0003B9D8
		public static int m00076c(string p0)
		{
			return (int)c000239.m00076f(p0);
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0003D7E4 File Offset: 0x0003B9E4
		public static string m00076d(double p0)
		{
			return c0001c3.m00065c(p0);
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0003D7EC File Offset: 0x0003B9EC
		public static string m00076e(double p0)
		{
			return c0001c3.m00065d(p0);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0003D7F4 File Offset: 0x0003B9F4
		public static double m00076f(string p0)
		{
			return double.Parse(p0, CultureInfo.InvariantCulture);
		}
	}
}
