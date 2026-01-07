using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000327 RID: 807
	internal class c0000fb
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x0009220C File Offset: 0x0009040C
		private c0000fb()
		{
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00092214 File Offset: 0x00090414
		internal static void m0001ea(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				c0000fb.m000238(p0);
			}
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00092248 File Offset: 0x00090448
		internal static void m000238(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			switch (p0001e = p0000a.p0001e3)
			{
			case "bookmarkStart":
				c0000f9.m000329(p0);
				return;
			case "bookmarkEnd":
				c0000f9.m00032a(p0);
				return;
			case "commentRangeStart":
			case "commentRangeEnd":
				return;
			case "subDoc":
				p0000a.m00087d();
				return;
			case "r":
				c0000f7.m00001a(p0);
				return;
			case "fldSimple":
				c00010f.m00001a(p0);
				return;
			case "hyperlink":
				c000110.m00001a(p0);
				return;
			case "smartTag":
				c000114.m00001a(p0);
				return;
			case "del":
				c0000fa.m00032b(p0);
				return;
			case "ins":
				c0000fa.m00032c(p0);
				return;
			case "sdt":
				c000118.m000385(p0);
				return;
			}
			c0000fb.m0001ea(p0);
		}
	}
}
