using System;
using Aspose.Words.NS012;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000270 RID: 624
	internal class c0002ba
	{
		// Token: 0x06001502 RID: 5378 RVA: 0x0005AA4C File Offset: 0x00058C4C
		private c0002ba()
		{
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0005AA54 File Offset: 0x00058C54
		internal static void m000006(c000063 p0)
		{
			DocumentBase p00001f = p0.p00001f;
			c0001d1 p = p00001f.p000619;
			c00005f c00005f = p0.m001291("webSettings.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.webSettings+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/webSettings");
			c00005f.m000706("w:webSettings");
			c00005f.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			c00005f.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			c00005f.m000a33("w:encoding", p.f0009dc);
			c00005f.m000a36("w:optimizeForBrowser", p.f0009dd);
			c00005f.m000a36("w:relyOnVML", p.f0009de);
			c00005f.m000a36("w:allowPNG", p.f0009df);
			c00005f.m000a36("w:doNotRelyOnCSS", p.f0009e0);
			c00005f.m000a36("w:doNotSaveAsSingleFile", p.f0009e1);
			c00005f.m000a36("w:doNotOrganizeInFolder", p.f0009e2);
			c00005f.m000a36("w:doNotUseLongFileNames", p.f0009e3);
			if (p.f0009e4 != 96)
			{
				c00005f.m000a33("w:pixelsPerInch", p.f0009e4);
			}
			if (p.f0009e5 != enum0001ba.f00091a)
			{
				c00005f.m000a33("w:targetScreenSz", c0001b3.m0005e7(p.f0009e5));
			}
			c00005f.m000707();
		}
	}
}
