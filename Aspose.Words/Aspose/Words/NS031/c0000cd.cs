using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000319 RID: 793
	internal class c0000cd
	{
		// Token: 0x06001C00 RID: 7168 RVA: 0x0008EAAC File Offset: 0x0008CCAC
		private c0000cd()
		{
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x0008EAB4 File Offset: 0x0008CCB4
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles");
			if (c0004c == null)
			{
				return;
			}
			c0004c0 c0004c2 = new c0004c0();
			while (c0004c.m000238("styles"))
			{
				string p0001e;
				if ((p0001e = c0004c.p0001e3) != null)
				{
					if (p0001e == "docDefaults")
					{
						c0000cd.m00021e(p0);
						continue;
					}
					if (p0001e == "latentStyles")
					{
						c0000cd.m000221(p0);
						continue;
					}
					if (p0001e == "style")
					{
						c0000cd.m000223(p0, c0004c2);
						continue;
					}
				}
				c0004c.m00087d();
			}
			c0004c2.m000c8c(p0);
			p0.m0013ac();
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x0008EB48 File Offset: 0x0008CD48
		private static void m00021e(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("docDefaults"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "rPrDefault")
					{
						c0000cd.m00021f(p0);
						continue;
					}
					if (p0001e == "pPrDefault")
					{
						c0000cd.m000220(p0);
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x0008EBA8 File Offset: 0x0008CDA8
		private static void m00021f(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("rPrDefault"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "rPr")
				{
					c0001fe p = p0.p00001f.Styles.p000348;
					c000111.m00001a(p0, p);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x0008EC04 File Offset: 0x0008CE04
		private static void m000220(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("pPrDefault"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "pPr")
				{
					c00028a p = p0.p00001f.Styles.p000349;
					c0004bf.m00001a(p0, p, null, true);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0008EC64 File Offset: 0x0008CE64
		private static void m000221(c00010b p0)
		{
			c000238 p00027d = p0.p00001f.Styles.p00027d;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "count":
					p00027d.p0001a8 = c000239.m00076c(p0000a.p000158);
					break;
				case "defLockedState":
					p00027d.p0001a3 = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "defQFormat":
					p00027d.p0001a4 = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "defSemiHidden":
					p00027d.p0001a5 = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "defUIPriority":
					p00027d.p0001a6 = c000239.m00076c(p0000a.p000158);
					break;
				case "defUnhideWhenUsed":
					p00027d.p0001a7 = c0001b6.m0005f1(p0000a.p000158);
					break;
				}
			}
			while (p0000a.m000238("latentStyles"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "lsdException")
				{
					c0000cd.m000222(p0);
				}
			}
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		private static void m000222(c00010b p0)
		{
			c000238 p00027d = p0.p00001f.Styles.p00027d;
			bool locked = p00027d.p0001a3;
			string p = "";
			bool quickFormat = p00027d.p0001a4;
			bool semiHidden = p00027d.p0001a5;
			int uiPriority = p00027d.p0001a6;
			bool unhideWhenUsed = p00027d.p0001a7;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "locked":
					locked = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "name":
					p = p0000a.p000158;
					break;
				case "qFormat":
					quickFormat = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "semiHidden":
					semiHidden = c0001b6.m0005f1(p0000a.p000158);
					break;
				case "uiPriority":
					uiPriority = c000239.m00076c(p0000a.p000158);
					break;
				case "unhideWhenUsed":
					unhideWhenUsed = c0001b6.m0005f1(p0000a.p000158);
					break;
				}
			}
			StyleIdentifier styleIdentifier = c0001b3.m0005e2(p);
			if (styleIdentifier != StyleIdentifier.User)
			{
				p00027d.p0001a9.m000063(new c000291(styleIdentifier, locked, quickFormat, semiHidden, uiPriority, unhideWhenUsed));
			}
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0008EF60 File Offset: 0x0008D160
		private static void m000223(c00010b p0, ArrayList p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			StyleCollection styles = p0.p00001f.Styles;
			bool p2 = false;
			string p3 = null;
			StyleType p4 = StyleType.Paragraph;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "customStyle"))
					{
						if (!(p0001e == "default"))
						{
							if (!(p0001e == "styleId"))
							{
								if (p0001e == "type")
								{
									p4 = c0000f3.m0002f3(p0000a.p000158);
								}
							}
							else
							{
								p3 = p0000a.p000158;
							}
						}
					}
					else
					{
						p2 = c0001b6.m0005f1(p0000a.p000158);
					}
				}
			}
			Style style = Style.m000c57(p4);
			c0004c2 c0004c = new c0004c2(style);
			string text = null;
			while (p0000a.m000238("style"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "name":
				{
					string p5 = p0000a.m000c92();
					if (c0001c3.m00064e(p5))
					{
						c0004c4.m000c8e(p5, styles, p2, style);
						p0.m000c91(p3, style.p0002ee);
						continue;
					}
					continue;
				}
				case "aliases":
					text = p0000a.m000c92();
					continue;
				case "basedOn":
					c0004c.f001724 = p0000a.m000c92();
					continue;
				case "next":
					c0004c.f001725 = p0000a.m000c92();
					continue;
				case "link":
					c0004c.f001726 = p0000a.m000c92();
					continue;
				case "autoRedefine":
					style.p000340 = p0000a.m000c94();
					continue;
				case "hidden":
					style.p000341 = p0000a.m000c94();
					continue;
				case "uiPriority":
					style.p0001d4 = p0000a.m000c93();
					continue;
				case "unhideWhenUsed":
					style.p0001d5 = p0000a.m000c94();
					continue;
				case "qFormat":
					style.p0001d2 = p0000a.m000c94();
					continue;
				case "semiHidden":
					style.p0001d3 = p0000a.m000c94();
					continue;
				case "locked":
					style.p0001d1 = p0000a.m000c94();
					continue;
				case "personal":
					style.p000344 = p0000a.m000c94();
					continue;
				case "personalCompose":
					style.p000342 = p0000a.m000c94();
					continue;
				case "personalReply":
					style.p000343 = p0000a.m000c94();
					continue;
				case "rsid":
					style.p00033f = c0001b6.m0005f6(p0000a.m000c92());
					continue;
				case "pPr":
					c0004bf.m00001a(p0, style.p00017d, null, true);
					continue;
				case "rPr":
					c000111.m00001a(p0, style.p00017e);
					continue;
				}
				c0000cd.m000224(p0, style);
			}
			string[] p6 = null;
			if (text != null)
			{
				p6 = text.Split(new char[]
				{
					','
				});
			}
			if (c0001c3.m00064e(style.Name))
			{
				styles.m000c68(style, p6);
				p1.Add(c0004c);
			}
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x0008F338 File Offset: 0x0008D538
		private static void m000224(c00010b p0, Style p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			c000214 c = p1 as c000214;
			if (c == null)
			{
				p0000a.m00087d();
				return;
			}
			string p0001e;
			if ((p0001e = p0000a.p0001e3) != null)
			{
				if (p0001e == "tblPr")
				{
					c000116.m0001eb(p0, c.p0000ba);
					return;
				}
				if (p0001e == "trPr")
				{
					int num = 0;
					c000107.m00001a(p0, c.p00017f, ref num);
					return;
				}
				if (p0001e == "tcPr")
				{
					c000103.m00001a(p0, c.p000180);
					return;
				}
				if (p0001e == "tblStylePr")
				{
					c.p0005ba.Add(c0000cd.m000225(p0));
					return;
				}
			}
			p0000a.m00087d();
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0008F3E4 File Offset: 0x0008D5E4
		private static c000215 m000225(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			c000215 c = new c000215();
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "type")
				{
					c.p00000a = c0001b3.m0005de(p0000a.p000158);
				}
			}
			while (p0000a.m000238("tblStylePr"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (!(p0001e2 == "pPr"))
					{
						if (!(p0001e2 == "rPr"))
						{
							if (!(p0001e2 == "tblPr"))
							{
								if (!(p0001e2 == "trPr"))
								{
									if (p0001e2 == "tcPr")
									{
										c.p000180 = new c000068();
										c000103.m00001a(p0, c.p000180);
									}
								}
								else
								{
									c.p00017f = new c000066();
									int num = 0;
									c000107.m00001a(p0, c.p00017f, ref num);
								}
							}
							else
							{
								c.p0000ba = new c000066();
								c000116.m0001eb(p0, c.p0000ba);
							}
						}
						else
						{
							c.p00017e = new c0001fe();
							c000111.m00001a(p0, c.p00017e);
						}
					}
					else
					{
						c.p00017d = new c00028a();
						c0004bf.m00001a(p0, c.p00017d, null, true);
					}
				}
			}
			return c;
		}
	}
}
