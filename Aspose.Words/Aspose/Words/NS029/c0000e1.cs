using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000303 RID: 771
	internal class c0000e1
	{
		// Token: 0x06001B3F RID: 6975 RVA: 0x000845C8 File Offset: 0x000827C8
		private c0000e1()
		{
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x000845D0 File Offset: 0x000827D0
		internal static void m00001a(c0000ef p0)
		{
			c0004c0 c0004c = new c0004c0();
			Hashtable p = new Hashtable();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("styles"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "versionOfBuiltInStylenames")
					{
						continue;
					}
					if (p0001e == "latentStyles")
					{
						c0000e1.m000221(p0);
						continue;
					}
					if (p0001e == "style")
					{
						c0000e1.m000223(p0, c0004c, p);
						continue;
					}
				}
				p0000a.m00087d();
			}
			c0004c.m000c8c(p0);
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x00084654 File Offset: 0x00082854
		private static void m000221(c0000ef p0)
		{
			c000238 p00027d = p0.p00001f.Styles.p00027d;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "defLockedState"))
					{
						if (p0001e == "latentStyleCount")
						{
							p00027d.p0001a8 = c000239.m00076c(p0000a.p000158);
						}
					}
					else
					{
						p00027d.p0001a3 = c0001b6.m0005f1(p0000a.p000158);
					}
				}
			}
			while (p0000a.m000238("latentStyles"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "lsdException")
				{
					c0000e1.m000222(p0);
				}
			}
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000846FC File Offset: 0x000828FC
		private static void m000222(c0000ef p0)
		{
			c000238 p00027d = p0.p00001f.Styles.p00027d;
			c0004c6 p0000a = p0.p0000a5;
			bool locked = p00027d.p0001a3;
			string p = "";
			bool p0001a = p00027d.p0001a4;
			bool p0001a2 = p00027d.p0001a5;
			int p0001a3 = p00027d.p0001a6;
			bool p0001a4 = p00027d.p0001a7;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "locked"))
					{
						if (p0001e == "name")
						{
							p = p0000a.p000158;
						}
					}
					else
					{
						locked = c0001b6.m0005f1(p0000a.p000158);
					}
				}
			}
			StyleIdentifier styleIdentifier = c0001b3.m0005e2(p);
			if (styleIdentifier != StyleIdentifier.User)
			{
				p00027d.p0001a9.m000063(new c000291(styleIdentifier, locked, p0001a, p0001a2, p0001a3, p0001a4));
			}
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000847C4 File Offset: 0x000829C4
		private static void m000223(c0000ef p0, ArrayList p1, Hashtable p2)
		{
			StyleCollection styles = p0.p00001f.Styles;
			c0004c6 p0000a = p0.p0000a5;
			StyleType p3 = StyleType.Paragraph;
			string p4 = null;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "default"))
						{
							if (p0001e == "styleId")
							{
								p4 = p0000a.p000158;
							}
						}
					}
					else
					{
						p3 = c0000fe.m000340(p0000a.p000158);
					}
				}
			}
			Style style = Style.m000c57(p3);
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
						c0004c4.m000c8e(p5, styles, false, style);
						p0.m000c91(p4, style.p0002ee);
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
					c0004bf.m00001a(p0, style.p00017d, null, false);
					continue;
				case "rPr":
					c0000c4.m00001a(p0, style.p00017e);
					continue;
				case "uiName":
				{
					string p6 = p0000a.m000c92();
					if (c0001c3.m00064e(p6))
					{
						style.m000c0d(p6);
						continue;
					}
					continue;
				}
				}
				c0000e1.m000224(p0, style);
			}
			string[] p7 = null;
			if (text != null)
			{
				p7 = text.Split(new char[]
				{
					','
				});
			}
			if (c0001c3.m00064e(style.Name))
			{
				styles.m000c68(style, p7);
				p1.Add(c0004c);
			}
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00084B40 File Offset: 0x00082D40
		private static void m000224(c0000ef p0, Style p1)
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
					c0000bf.m0001eb(c.p0000ba, p0);
					return;
				}
				if (p0001e == "trPr")
				{
					int num = 0;
					c0000c2.m00001a(c.p00017f, p0, ref num);
					return;
				}
				if (p0001e == "tcPr")
				{
					c0000c7.m00001a(p0, c.p000180);
					return;
				}
				if (p0001e == "tblStylePr")
				{
					c.p0005ba.Add(c0000e1.m000225(p0));
					return;
				}
			}
			p0000a.m00087d();
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x00084BEC File Offset: 0x00082DEC
		private static c000215 m000225(c0000ef p0)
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
										c0000c7.m00001a(p0, c.p000180);
									}
								}
								else
								{
									c.p00017f = new c000066();
									int num = 0;
									c0000c2.m00001a(c.p00017f, p0, ref num);
								}
							}
							else
							{
								c.p0000ba = new c000066();
								c0000bf.m0001eb(c.p0000ba, p0);
							}
						}
						else
						{
							c.p00017e = new c0001fe();
							c0000c4.m00001a(p0, c.p00017e);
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
