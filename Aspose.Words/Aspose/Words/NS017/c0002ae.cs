using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x02000268 RID: 616
	internal class c0002ae
	{
		// Token: 0x060014DE RID: 5342 RVA: 0x00057F34 File Offset: 0x00056134
		private c0002ae()
		{
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x00057F3C File Offset: 0x0005613C
		internal static void m000006(c000063 p0)
		{
			c00005f c00005f = p0.m001291("styles.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles");
			p0.p000568 = c00005f;
			c00005f.m000706("w:styles");
			c00005f.m000710("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			c00005f.m000710("xmlns:w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			c0002ae.m0008ae(p0);
			c0002ae.m0008af(p0);
			c0002ae.m000799(p0);
			c00005f.m000707();
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x00057FAC File Offset: 0x000561AC
		private static void m0008ae(c000063 p0)
		{
			StyleCollection styles = p0.p00001f.Styles;
			c00005f p = p0.p000568;
			p.m000708("w:docDefaults");
			p.m000708("w:rPrDefault");
			c000064.m0000dd(styles.p000348, styles.p000348, p0);
			p.m000709();
			p.m000708("w:pPrDefault");
			if (c0002ac.m0000df(styles.p000349, p0))
			{
				p0.p000568.m000709();
			}
			p.m000709();
			p.m000709();
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0005802C File Offset: 0x0005622C
		private static void m0008af(c000063 p0)
		{
			DocumentBase p00001f = p0.p00001f;
			c000238 p00027d = p00001f.Styles.p00027d;
			c00005f p = p0.p000568;
			p.m000708("w:latentStyles");
			p.m000a3a("w:defLockedState", p00027d.p0001a3);
			p.m000a3a("w:defUIPriority", p00027d.p0001a6);
			p.m000a3a("w:defSemiHidden", p00027d.p0001a5);
			p.m000a3a("w:defUnhideWhenUsed", p00027d.p0001a7);
			p.m000a3a("w:defQFormat", p00027d.p0001a4);
			p.m000a3a("w:count", p00027d.p0001a8);
			for (int i = 0; i < p00027d.p0001a9.p000006; i++)
			{
				c000291 c = p00027d.p0001a9.get_p000013(i);
				string text = c0001b3.m0005e3(c.p0001d0, "");
				if (c0001c3.m00064e(text))
				{
					p.m000708("w:lsdException");
					p.m000710("w:name", text);
					if (c.p0001d1 != p00027d.p0001a3)
					{
						p.m000a3a("w:locked", c.p0001d1);
					}
					if (c.p0001d3 != p00027d.p0001a5)
					{
						p.m000a3a("w:semiHidden", c.p0001d3);
					}
					if (c.p0001d4 != p00027d.p0001a6)
					{
						p.m000a3a("w:uiPriority", c.p0001d4);
					}
					if (c.p0001d5 != p00027d.p0001a7)
					{
						p.m000a3a("w:unhideWhenUsed", c.p0001d5);
					}
					if (c.p0001d2 != p00027d.p0001a4)
					{
						p.m000a3a("w:qFormat", c.p0001d2);
					}
					p.m000709();
				}
			}
			p.m000709();
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000581D8 File Offset: 0x000563D8
		private static void m000799(c000063 p0)
		{
			StyleCollection styles = p0.p00001f.Styles;
			for (int i = 0; i < styles.Count; i++)
			{
				c0002ae.m00079a(p0, styles[i]);
			}
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x00058210 File Offset: 0x00056410
		private static void m00079a(c000063 p0, Style p1)
		{
			c00005f p2 = p0.p000568;
			p2.m000708("w:style");
			p2.m000710("w:type", c0000f3.m0002f4(p1.Type));
			StyleIdentifier styleIdentifier = p1.StyleIdentifier;
			if (styleIdentifier <= StyleIdentifier.DefaultParagraphFont)
			{
				if (styleIdentifier != StyleIdentifier.Normal && styleIdentifier != StyleIdentifier.DefaultParagraphFont)
				{
					goto IL_80;
				}
			}
			else
			{
				switch (styleIdentifier)
				{
				case StyleIdentifier.TableNormal:
				case StyleIdentifier.NoList:
					break;
				case StyleIdentifier.CommentSubject:
					goto IL_80;
				default:
					if (styleIdentifier != StyleIdentifier.User)
					{
						goto IL_80;
					}
					p2.m000710("w:customStyle", "1");
					goto IL_80;
				}
			}
			p2.m000710("w:default", "1");
			IL_80:
			p2.m000710("w:styleId", p0.m000a47(p1.p0002ee));
			p2.m000a33("w:name", c0001b3.m0005e3(p1.StyleIdentifier, p1.Name));
			p2.m000a33("w:aliases", p1.Styles.m000c6a(p1, false));
			p2.m000a33("w:basedOn", p0.m000a47(p1.p00033c));
			if (p1.p00033d != p1.p0002ee)
			{
				p2.m000a33("w:next", p0.m000a47(p1.p00033d));
			}
			p2.m000a33("w:link", p0.m000a47(p1.p00033e));
			p2.m000a36("w:autoRedefine", p1.p000340);
			p2.m000a35("w:uiPriority", p1.p0001d4);
			p2.m000a36("w:hidden", p1.p000341);
			p2.m000a36("w:semiHidden", p1.p0001d3);
			p2.m000a36("w:unhideWhenUsed", p1.p0001d5);
			p2.m000a36("w:qFormat", p1.p0001d2);
			p2.m000a36("w:locked", p1.p0001d1);
			p2.m000a36("w:personal", p1.p000344);
			p2.m000a36("w:personalCompose", p1.p000342);
			p2.m000a36("w:personalReply", p1.p000343);
			if (p1.p00033f != 0)
			{
				p2.m000a33("w:rsid", c0001b6.m0005f5(p1.p00033f));
			}
			if (p1.Type != StyleType.Character)
			{
				c0002ac.m000006(p1.p00017d, p0);
			}
			c000064.m0000dd(p1.p00017e, p1, p0);
			if (p1.Type == StyleType.Table)
			{
				c000214 c = (c000214)p1;
				c0002b0.m0008b2(c.p0000ba, null, p0);
				c0002b0.m0008b3(c.p00017f, null, p0);
				c0002b4.m000006(c.p000180, 1, p0);
				foreach (object obj in c.p0005ba)
				{
					c000215 p3 = (c000215)obj;
					c0002ae.m0008b0(p3, p0);
				}
			}
			p2.m000709();
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x000584B4 File Offset: 0x000566B4
		private static void m0008b0(c000215 p0, c000063 p1)
		{
			c00005f p2 = p1.p000568;
			p2.m000708("w:tblStylePr");
			p2.m000a3a("w:type", c0001b3.m0005df(p0.p00000a));
			c0002ac.m000006(p0.p00017d, p1);
			c000064.m0000dd(p0.p00017e, p0.p00017e, p1);
			c0002b0.m0008b2(p0.p0000ba, null, p1);
			c0002b0.m0008b3(p0.p00017f, null, p1);
			c0002b4.m000006(p0.p000180, 1, p1);
			p2.m000709();
		}
	}
}
