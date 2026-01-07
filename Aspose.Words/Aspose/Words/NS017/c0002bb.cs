using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000271 RID: 625
	internal class c0002bb
	{
		// Token: 0x06001504 RID: 5380 RVA: 0x0005AB78 File Offset: 0x00058D78
		private c0002bb()
		{
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x0005AB80 File Offset: 0x00058D80
		internal static void m000006(c000063 p0)
		{
			c00005f c00005f = p0.m001291("fontTable.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.fontTable+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/fontTable");
			c00005f.m000706("w:fonts");
			c00005f.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			c00005f.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			DocumentBase p00001f = p0.p00001f;
			foreach (object obj in p00001f.FontInfos)
			{
				FontInfo fontInfo = (FontInfo)obj;
				c00005f.m000708("w:font");
				c00005f.m000710("w:name", fontInfo.Name);
				if (c0001c3.m00064e(fontInfo.AltName))
				{
					if (fontInfo.AltName.IndexOf("\0") >= 0)
					{
						fontInfo.AltName = fontInfo.AltName.Substring(0, fontInfo.AltName.IndexOf("\0"));
					}
					c00005f.m000a33("w:altName", fontInfo.AltName.Replace("\0", ";"));
				}
				if (fontInfo.Panose != null)
				{
					c00005f.m000a33("w:panose1", c0001b6.m0005f4(fontInfo.Panose));
				}
				c00005f.m000a33("w:charset", fontInfo.Charset.ToString("X2"));
				c00005f.m000a33("w:family", c0000f3.m0002ee(fontInfo.Family));
				if (!fontInfo.IsTrueType)
				{
					c00005f.m00070c("w:notTrueType");
				}
				c00005f.m000a33("w:pitch", c0001b3.m0005e1(fontInfo.Pitch));
				if (fontInfo.p0002f1 != null)
				{
					c00005f.m000708("w:sig");
					c00005f.m000710("w:usb0", c0001b6.m0005f5(fontInfo.p0002f1, 0));
					c00005f.m000710("w:usb1", c0001b6.m0005f5(fontInfo.p0002f1, 4));
					c00005f.m000710("w:usb2", c0001b6.m0005f5(fontInfo.p0002f1, 8));
					c00005f.m000710("w:usb3", c0001b6.m0005f5(fontInfo.p0002f1, 12));
					c00005f.m000710("w:csb0", c0001b6.m0005f5(fontInfo.p0002f1, 16));
					c00005f.m000710("w:csb1", c0001b6.m0005f5(fontInfo.p0002f1, 20));
					c00005f.m000709();
				}
				c00005f.m000709();
			}
			c00005f.m000707();
		}
	}
}
