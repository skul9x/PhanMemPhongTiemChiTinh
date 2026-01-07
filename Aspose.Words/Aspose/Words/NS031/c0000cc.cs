using System;
using Aspose.Words.NS012;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000318 RID: 792
	internal class c0000cc
	{
		// Token: 0x06001BFE RID: 7166 RVA: 0x0008E8B4 File Offset: 0x0008CAB4
		private c0000cc()
		{
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x0008E8BC File Offset: 0x0008CABC
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/webSettings");
			if (c0004c == null)
			{
				return;
			}
			DocumentBase p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			while (c0004c.m000238("webSettings"))
			{
				string p0001e;
				switch (p0001e = c0004c.p0001e3)
				{
				case "frameset":
				case "divs":
					continue;
				case "encoding":
					p.f0009dc = c0004c.m000c92();
					continue;
				case "optimizeForBrowser":
					p.f0009dd = c0004c.m000c94();
					continue;
				case "relyOnVML":
					p.f0009de = c0004c.m000c94();
					continue;
				case "allowPNG":
					p.f0009df = c0004c.m000c94();
					continue;
				case "doNotRelyOnCSS":
					p.f0009e0 = c0004c.m000c94();
					continue;
				case "doNotSaveAsSingleFile":
					p.f0009e1 = c0004c.m000c94();
					continue;
				case "doNotOrganizeInFolder":
					p.f0009e2 = c0004c.m000c94();
					continue;
				case "doNotUseLongFileNames":
					p.f0009e3 = c0004c.m000c94();
					continue;
				case "pixelsPerInch":
					p.f0009e4 = c0004c.m000c93();
					continue;
				case "targetScreenSz":
					p.f0009e5 = c0001b3.m0005e6(c0004c.m000c92());
					continue;
				}
				c0004c.m00087d();
			}
			p0.m0013ac();
		}
	}
}
