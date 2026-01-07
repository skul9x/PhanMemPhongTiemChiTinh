using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;

namespace Aspose.Words.NS056
{
	// Token: 0x02000484 RID: 1156
	internal class c0004fb
	{
		// Token: 0x0600299D RID: 10653 RVA: 0x000E997C File Offset: 0x000E7B7C
		private c0004fb()
		{
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000E9984 File Offset: 0x000E7B84
		internal static void m000006(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			p.m000cbe();
			p.m000cc7("\\fonttbl");
			FontInfoCollection fontInfos = p0.p00001f.FontInfos;
			for (int i = 0; i < fontInfos.Count; i++)
			{
				p.m0007c7();
				p.m000cc1();
				FontInfo fontInfo = fontInfos[i];
				p.m000cc3("\\f", i);
				c0004fb.m000d2f(p, fontInfo);
				p.m000cc3("\\fcharset0");
				c0004fb.m000d30(p, fontInfo);
				c0004fb.m000d31(p, fontInfo);
				if (c0001c3.m00064e(fontInfo.AltName))
				{
					p.m000cc9("\\*\\falt", fontInfo.AltName);
				}
				p.m000ccb(fontInfo.Name);
				p.m000cc0();
				p.m000cc2();
			}
			p.m000cc8();
			p.m0007c7();
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		private static void m000d2f(c0004e6 p0, FontInfo p1)
		{
			switch (p1.Family)
			{
			case FontFamily.Roman:
				p0.m000cc3("\\froman");
				return;
			case FontFamily.Swiss:
				p0.m000cc3("\\fswiss");
				return;
			case FontFamily.Modern:
				p0.m000cc3("\\fmodern");
				return;
			case FontFamily.Script:
				p0.m000cc3("\\fscript");
				return;
			case FontFamily.Decorative:
				p0.m000cc3("\\fdecor");
				return;
			}
			p0.m000cc3("\\fnil");
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000E9AC8 File Offset: 0x000E7CC8
		private static void m000d30(c0004e6 p0, FontInfo p1)
		{
			switch (p1.Pitch)
			{
			case FontPitch.Default:
				break;
			case FontPitch.Fixed:
				p0.m000cc3("\\fprq1");
				return;
			case FontPitch.Variable:
				p0.m000cc3("\\fprq2");
				break;
			default:
				return;
			}
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000E9B08 File Offset: 0x000E7D08
		private static void m000d31(c0004e6 p0, FontInfo p1)
		{
			if (p1.Panose != null)
			{
				p0.m000cc7("\\*\\panose");
				p0.m000cce(p1.Panose);
				p0.m000cc8();
			}
		}
	}
}
