using System;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS026;
using Aspose.Words.NS030;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000273 RID: 627
	internal class c0002bd
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x0005BC94 File Offset: 0x00059E94
		private c0002bd()
		{
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0005BC9C File Offset: 0x00059E9C
		internal static void m000006(c000063 p0)
		{
			DocumentBase p00001f = p0.p00001f;
			if (p00001f.Lists.p0002f5 == 0 && p00001f.Lists.Count == 0)
			{
				return;
			}
			c00005f c00005f = p0.m001291("numbering.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.numbering+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/numbering");
			p0.p000568 = c00005f;
			c00005f.m000706("w:numbering");
			c00005f.m000710("xmlns:ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
			c00005f.m000710("xmlns:o", "urn:schemas-microsoft-com:office:office");
			c00005f.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			c00005f.m000710("xmlns:m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
			c00005f.m000710("xmlns:v", "urn:schemas-microsoft-com:vml");
			c00005f.m000710("xmlns:wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
			c00005f.m000710("xmlns:w10", "urn:schemas-microsoft-com:office:word");
			c00005f.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			c00005f.m000710("xmlns:wne", "http://schemas.microsoft.com/office/word/2006/wordml");
			c0002bd.m0008c4(p00001f, p0);
			c0002bd.m000780(p00001f, p0);
			c0002bd.m0008c5(p00001f, p0);
			c00005f.m000707();
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0005BDA0 File Offset: 0x00059FA0
		private static void m0008c4(DocumentBase p0, c000063 p1)
		{
			c00005f p2 = p1.p000568;
			for (int i = 0; i < p0.Lists.p0002f6; i++)
			{
				Shape p3 = p0.Lists.m000c25(i);
				p2.m000708("w:numPicBullet");
				p2.m000a3a("w:numPicBulletId", i);
				p2.m000708("w:pict");
				c0002c1.m000006(p3, p2, p1);
				p2.m000709();
				p2.m000709();
				p2.m000709();
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0005BE14 File Offset: 0x0005A014
		private static void m000780(DocumentBase p0, c000063 p1)
		{
			c00005f p2 = p1.p000568;
			for (int i = 0; i < p0.Lists.p0002f5; i++)
			{
				c000236 c = p0.Lists.m000c1a(i);
				p2.m000708("w:abstractNum");
				p2.m000a3a("w:abstractNumId", i);
				p2.m000a33("w:nsid", c0001b6.m0005f5(c.p00019a));
				p2.m000a33("w:multiLevelType", c0000c9.m000218(c.p00019b));
				p2.m000a33("w:tmpl", c0001b6.m0005f5(c.p00019c));
				p2.m000a33("w:name", c.p0000a1);
				if (c.p00019d)
				{
					p2.m000a33("w:styleLink", p1.m000a47(c.p00019f));
				}
				if (c.p00019e)
				{
					p2.m000a33("w:numStyleLink", p1.m000a47(c.p00019f));
				}
				else
				{
					for (int j = 0; j < c.p0001a0.Count; j++)
					{
						c0002bd.m000785(c.p0001a0[j], p1);
					}
				}
				p2.m000709();
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0005BF2C File Offset: 0x0005A12C
		private static void m0008c5(DocumentBase p0, c000063 p1)
		{
			c00005f p2 = p1.p000568;
			foreach (object obj in p0.Lists)
			{
				List list = (List)obj;
				int num = p0.Lists.m000c1c(list.p00019a);
				if (num >= 0)
				{
					p2.m000708("w:num");
					p2.m000a3a("w:numId", list.ListId);
					p2.m000a33("w:abstractNumId", num);
					foreach (object obj2 in list.p0002f3)
					{
						c000237 c = (c000237)obj2;
						p2.m000708("w:lvlOverride");
						p2.m000a3a("w:ilvl", c.p000093.p0002fb);
						if (c.f000b52)
						{
							p2.m000a33("w:startOverride", c.f000b51);
						}
						if (c.f000b53)
						{
							c0002bd.m000785(c.p000093, p1);
						}
						p2.m000709();
					}
					p2.m000709();
				}
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0005C078 File Offset: 0x0005A278
		private static void m000785(ListLevel p0, c000063 p1)
		{
			c00005f p2 = p1.p000568;
			p2.m000708("w:lvl");
			p2.m000a3a("w:ilvl", p0.p0002fb);
			p2.m000a3a("w:tentative", p0.f0015d9 ? "1" : "");
			p2.m000a33("w:start", p0.StartAt);
			p2.m000a33("w:numFmt", c0000f3.m0002ec(p0.NumberStyle));
			if (p0.p0002fc)
			{
				p2.m000a33("w:lvlRestart", p0.RestartAfterLevel + 1);
			}
			if (p0.f0015d8 != 4095)
			{
				p2.m000a33("w:pStyle", p1.m000a47(p0.f0015d8));
			}
			p2.m000a36("w:isLgl", p0.IsLegal);
			if (p0.TrailingCharacter != ListTrailingCharacter.Tab)
			{
				p2.m000a33("w:suff", c0000c9.m000216(p0.TrailingCharacter));
			}
			if (c0001c3.m00064e(p0.NumberFormat))
			{
				p2.m000708("w:lvlText");
				p2.m000710("w:val", c0001b6.m0005ee(p0.NumberFormat));
				p2.m000709();
			}
			if (p0.p0002f9)
			{
				p2.m000a33("w:lvlPicBulletId", p0.p0002f8);
			}
			if (p0.f0015da)
			{
				p2.m000a37("w:legacy", new object[]
				{
					"w:legacy",
					p0.f0015da,
					"w:legacySpace",
					p0.f0015dd,
					"w:legacyIndent",
					p0.f0015de
				});
			}
			p2.m000a33("w:lvlJc", c0000c9.m000214(p0.Alignment));
			if (c0002ac.m0000df(p0.p00017d, p1))
			{
				p1.p000568.m000709();
			}
			c000064.m0000dd(p0.p00017e, p0.p00017e, p1);
			p2.m000709();
		}
	}
}
