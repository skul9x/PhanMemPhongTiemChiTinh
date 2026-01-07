using System;
using System.Drawing;
using System.Globalization;
using Aspose.Words.NS035;
using Aspose.Words.NS045;

namespace Aspose.Words.NS018
{
	// Token: 0x02000277 RID: 631
	internal class c000086
	{
		// Token: 0x06001543 RID: 5443 RVA: 0x0005D864 File Offset: 0x0005BA64
		private c000086()
		{
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0005D86C File Offset: 0x0005BA6C
		internal static void m000169(string p0, Color p1, c000367 p2)
		{
			p2.m000708(p0);
			p2.m000708("a:srgbClr");
			p2.m000a3a("val", p1.ToArgb().ToString("X8", CultureInfo.InvariantCulture).Substring(2));
			if (p1.A != 255)
			{
				p2.m000708("a:alpha");
				p2.m000a3a("val", c0000f1.m0002df((double)p1.A / 255.0));
				p2.m000709();
			}
			p2.m000709();
			p2.m000709();
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0005D904 File Offset: 0x0005BB04
		internal static void m00016a(string p0, int p1, int p2, c000367 p3)
		{
			p3.m000708(p0);
			p3.m000a3a("x", p1);
			p3.m000a3a("y", p2);
			p3.m000709();
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0005D92C File Offset: 0x0005BB2C
		internal static void m00016b(string p0, int p1, int p2, c000367 p3)
		{
			p3.m000708(p0);
			p3.m000a3a("cx", p1);
			p3.m000a3a("cy", p2);
			p3.m000709();
		}
	}
}
