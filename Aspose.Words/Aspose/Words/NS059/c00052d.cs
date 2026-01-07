using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;
using Aspose.Words.NS028;
using Aspose.Words.NS037;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B6 RID: 1206
	internal class c00052d
	{
		// Token: 0x06002BAC RID: 11180 RVA: 0x000F8288 File Offset: 0x000F6488
		private c00052d()
		{
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000F8290 File Offset: 0x000F6490
		internal static void m000006(Document p0, c000529 p1)
		{
			p1.m000708("w:fonts");
			p1.m000708("w:defaultFonts");
			p1.m000710("w:ascii", p0.Styles.p000348.p0005a6);
			p1.m000710("w:fareast", p0.Styles.p000348.p0005a7);
			p1.m000710("w:h-ansi", p0.Styles.p000348.p0005a8);
			p1.m000710("w:cs", p0.Styles.p000348.p0005a9);
			p1.m000709();
			foreach (object obj in p0.FontInfos)
			{
				FontInfo fontInfo = (FontInfo)obj;
				p1.m000708("w:font");
				p1.m000710("w:name", fontInfo.Name);
				if (c0001c3.m00064e(fontInfo.AltName))
				{
					if (fontInfo.AltName.IndexOf("\0") >= 0)
					{
						fontInfo.AltName = fontInfo.AltName.Substring(0, fontInfo.AltName.IndexOf("\0"));
					}
					p1.m000a33("w:altName", fontInfo.AltName.Replace("\0", ";"));
				}
				if (fontInfo.Panose != null)
				{
					p1.m000a33("w:panose-1", c0001b6.m0005f4(fontInfo.Panose));
				}
				p1.m000a33("w:charset", fontInfo.Charset.ToString("X2"));
				p1.m000a33("w:family", c0000fe.m000339(fontInfo.Family));
				if (!fontInfo.IsTrueType)
				{
					p1.m00070c("w:notTrueType");
				}
				p1.m000a33("w:pitch", c0001b3.m0005e1(fontInfo.Pitch));
				if (fontInfo.p0002f1 != null)
				{
					p1.m000708("w:sig");
					p1.m000710("w:usb-0", c0001b6.m0005f5(fontInfo.p0002f1, 0));
					p1.m000710("w:usb-1", c0001b6.m0005f5(fontInfo.p0002f1, 4));
					p1.m000710("w:usb-2", c0001b6.m0005f5(fontInfo.p0002f1, 8));
					p1.m000710("w:usb-3", c0001b6.m0005f5(fontInfo.p0002f1, 12));
					p1.m000710("w:csb-0", c0001b6.m0005f5(fontInfo.p0002f1, 16));
					p1.m000710("w:csb-1", c0001b6.m0005f5(fontInfo.p0002f1, 20));
					p1.m000709();
				}
				p1.m000709();
			}
			p1.m000709();
		}
	}
}
