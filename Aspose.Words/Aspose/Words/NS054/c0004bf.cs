using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS029;
using Aspose.Words.NS031;
using Aspose.Words.NS037;

namespace Aspose.Words.NS054
{
	// Token: 0x02000448 RID: 1096
	internal class c0004bf
	{
		// Token: 0x0600275C RID: 10076 RVA: 0x000DB8EC File Offset: 0x000D9AEC
		private c0004bf()
		{
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000DB8F4 File Offset: 0x000D9AF4
		internal static bool m00001a(c0004c1 p0, c00028a p1, c0001fe p2, bool p3)
		{
			bool result = false;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("pPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "pStyle":
				{
					int num2 = p0.m000c90(p0000a.m000c92(), 0);
					p1.SetAttr(1000, num2);
					continue;
				}
				case "keepNext":
					p1.SetAttr(1050, p0000a.m000c94());
					continue;
				case "keepLines":
					p1.SetAttr(1040, p0000a.m000c94());
					continue;
				case "pageBreakBefore":
					p1.SetAttr(1060, p0000a.m000c94());
					continue;
				case "framePr":
					c0004bf.m000c87(p0000a, p1);
					continue;
				case "widowControl":
					p1.SetAttr(1470, p0000a.m000c94());
					continue;
				case "numPr":
				case "listPr":
					c0004bf.m000c8b(p0000a, p1);
					continue;
				case "suppressLineNumbers":
				case "supressLineNumbers":
					p1.SetAttr(1130, p0000a.m000c94());
					continue;
				case "pBdr":
					c0004bf.m0001ef(p0000a, p1);
					continue;
				case "shd":
					p1.SetAttr(1460, p0000a.m000c97());
					continue;
				case "tabs":
					c0004bf.m000c8a(p0000a, p1);
					continue;
				case "suppressAutoHyphens":
					p1.SetAttr(1410, p0000a.m000c94());
					continue;
				case "kinsoku":
					p1.SetAttr(1070, p0000a.m000c94());
					continue;
				case "wordWrap":
					p1.SetAttr(1080, p0000a.m000c94());
					continue;
				case "overflowPunct":
					p1.SetAttr(1090, p0000a.m000c94());
					continue;
				case "topLinePunct":
					p1.SetAttr(1100, p0000a.m000c94());
					continue;
				case "autoSpaceDE":
					p1.SetAttr(1240, p0000a.m000c94());
					continue;
				case "autoSpaceDN":
					p1.SetAttr(1250, p0000a.m000c94());
					continue;
				case "bidi":
					p1.SetAttr(1560, p0000a.m000c94());
					continue;
				case "adjustRightInd":
					p1.SetAttr(1270, p0000a.m000c94());
					continue;
				case "snapToGrid":
					p1.SetAttr(1260, p0000a.m000c94());
					continue;
				case "spacing":
					c0004bf.m000c89(p0000a, p1);
					continue;
				case "ind":
					c0004bf.m000c88(p0000a, p1);
					continue;
				case "contextualSpacing":
					p1.SetAttr(1022, p0000a.m000c94());
					continue;
				case "suppressOverlap":
					p1.SetAttr(1030, p0000a.m000c94());
					continue;
				case "jc":
					p1.SetAttr(1020, c0000f8.m000323(p0000a.m000c92()));
					continue;
				case "textDirection":
					p1.SetAttr(1480, c0001b3.m0005ec(p0000a.m000c92()));
					continue;
				case "textAlignment":
					p1.SetAttr(1510, c0000f8.m000311(p0000a.m000c92()));
					continue;
				case "outlineLvl":
					p1.SetAttr(1280, (OutlineLevel)p0000a.m000c93());
					continue;
				case "rPr":
					if (p2 == null)
					{
						continue;
					}
					if (p3)
					{
						c000111.m00001a(p0, p2);
						continue;
					}
					c0000c4.m00001a(p0, p2);
					continue;
				case "sectPr":
				{
					Paragraph paragraph = (Paragraph)p0.p000653;
					if (p3)
					{
						c000104.m00001a(p0, paragraph.ParentSection.p0000ae);
					}
					else
					{
						c0000e3.m00001a(p0, paragraph.ParentSection);
					}
					result = true;
					continue;
				}
				case "pPrChange":
					c0000fa.m00023c(p0, p1, p2);
					continue;
				case "annotation":
					c0000d2.m00023c(p1, p2, p0);
					continue;
				}
				p0000a.m00087d();
			}
			return result;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000DBEE4 File Offset: 0x000DA0E4
		internal static void m000c87(c0004c6 p0, c00028a p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "dropCap":
				case "drop-cap":
					p1.SetAttr(1440, c0000f8.m000313(p0.p000158));
					break;
				case "lines":
					p1.SetAttr(1450, c000239.m00076c(p0.p000158));
					break;
				case "w":
					p1.SetAttr(1310, c000239.m00076c(p0.p000158));
					break;
				case "h":
					p1.SetAttr(1420, c000239.m00076c(p0.p000158));
					break;
				case "vSpace":
				case "vspace":
					p1.SetAttr(1490, c000239.m00076c(p0.p000158));
					break;
				case "hSpace":
				case "hspace":
					p1.SetAttr(1500, c000239.m00076c(p0.p000158));
					break;
				case "wrap":
					p1.SetAttr(1340, c0000f8.m00031d(p0.p000158));
					break;
				case "hAnchor":
				case "hanchor":
					p1.SetAttr(1320, c0000f8.m000319(p0.p000158));
					break;
				case "vAnchor":
				case "vanchor":
					p1.SetAttr(1330, c0000f8.m00031b(p0.p000158));
					break;
				case "x":
					p1.SetAttr(1292, c000239.m00076c(p0.p000158));
					break;
				case "y":
					p1.SetAttr(1302, c000239.m00076c(p0.p000158));
					break;
				case "xAlign":
				case "x-align":
					p1.SetAttr(1290, c0000f8.m000317(p0.p000158));
					break;
				case "yAlign":
				case "y-align":
					p1.SetAttr(1300, c0000f8.m000315(p0.p000158));
					break;
				case "hRule":
				case "h-rule":
					p1.SetAttr(1430, c0000f8.m00031f(p0.p000158));
					break;
				case "anchorLock":
					p1.SetAttr(1520, c0001b6.m0005f1(p0.p000158));
					break;
				case "anchor-lock":
					p1.SetAttr(1520, c0001b6.m0005f1(p0.p000158));
					break;
				}
			}
			if (p1.m000067(1420) && !p1.m000067(1430))
			{
				p1.SetAttr(1430, HeightRule.AtLeast);
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000DC2F0 File Offset: 0x000DA4F0
		internal static void m000c88(c0004c6 p0, c00028a p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "left":
					p1.SetAttr(1160, c000239.m00076c(p0.p000158));
					break;
				case "right":
					p1.SetAttr(1150, c000239.m00076c(p0.p000158));
					break;
				case "firstLine":
				case "first-line":
					p1.SetAttr(1170, c000239.m00076c(p0.p000158));
					break;
				case "hanging":
					p1.SetAttr(1170, -c000239.m00076c(p0.p000158));
					break;
				}
			}
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000DC498 File Offset: 0x000DA698
		internal static void m000c89(c0004c6 p0, c00028a p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "before":
					p1.SetAttr(1200, c000239.m00076c(p0.p000158));
					break;
				case "beforeLines":
				case "before-lines":
					p1.SetAttr(1200, c00026e.m000800(c000239.m00076c(p0.p000158)));
					break;
				case "beforeAutospacing":
				case "before-autospacing":
					p1.SetAttr(1210, c0001b6.m0005f1(p0.p000158));
					break;
				case "after":
					p1.SetAttr(1220, c000239.m00076c(p0.p000158));
					break;
				case "afterLines":
				case "after-lines":
					p1.SetAttr(1220, c00026e.m000800(c000239.m00076c(p0.p000158)));
					break;
				case "afterAutospacing":
				case "after-autospacing":
					p1.SetAttr(1230, c0001b6.m0005f1(p0.p000158));
					break;
				case "line":
					p1.SetAttr(1180, c000239.m00076c(p0.p000158));
					break;
				case "lineRule":
				case "line-rule":
					p1.SetAttr(1190, c0000f8.m000321(p0.p000158));
					break;
				}
			}
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x000DC6CC File Offset: 0x000DA8CC
		internal static void m000c8a(c0004c6 p0, c00028a p1)
		{
			TabStopCollection tabStopCollection = new TabStopCollection();
			while (p0.m000238("tabs"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "tab")
				{
					TabAlignment alignment = TabAlignment.Clear;
					TabLeader leader = TabLeader.None;
					int positionTwips = 0;
					while (p0.m000881())
					{
						string p0001e2;
						if ((p0001e2 = p0.p0001e3) != null)
						{
							if (!(p0001e2 == "val"))
							{
								if (!(p0001e2 == "leader"))
								{
									if (p0001e2 == "pos")
									{
										positionTwips = c000239.m00076c(p0.p000158);
									}
								}
								else
								{
									leader = c0000f8.m000325(p0.p000158);
								}
							}
							else
							{
								alignment = c0000f8.m000327(p0.p000158);
							}
						}
					}
					tabStopCollection.Add(new TabStop(positionTwips, alignment, leader));
				}
			}
			if (tabStopCollection.Count > 0)
			{
				p1.SetAttr(1140, tabStopCollection);
			}
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x000DC7A8 File Offset: 0x000DA9A8
		internal static void m0001ef(c0004c6 p0, c00028a p1)
		{
			while (p0.m000238("pBdr"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "top"))
					{
						if (!(p0001e == "left"))
						{
							if (!(p0001e == "bottom"))
							{
								if (!(p0001e == "right"))
								{
									if (!(p0001e == "between"))
									{
										if (p0001e == "bar")
										{
											p1.SetAttr(1400, p0.m00058f());
										}
									}
									else
									{
										p1.SetAttr(1390, p0.m00058f());
									}
								}
								else
								{
									p1.SetAttr(1380, p0.m00058f());
								}
							}
							else
							{
								p1.SetAttr(1370, p0.m00058f());
							}
						}
						else
						{
							p1.SetAttr(1360, p0.m00058f());
						}
					}
					else
					{
						p1.SetAttr(1350, p0.m00058f());
					}
				}
			}
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x000DC898 File Offset: 0x000DAA98
		internal static void m000c8b(c0004c6 p0, c00028a p1)
		{
			string p0001e = p0.p0001e3;
			while (p0.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0.p0001e3)
				{
				case "ilvl":
					p1.SetAttr(1110, p0.m000c93());
					continue;
				case "numId":
				case "ilfo":
					p1.SetAttr(1120, p0.m000c93());
					continue;
				case "ins":
					c0000fa.m00032f(p0, p1);
					continue;
				case "numberingChange":
					c0000fa.m000330(p0, p1);
					continue;
				case "annotation":
					c0000d2.m00023a(p1, p0);
					continue;
				}
				p0.m00087d();
			}
		}
	}
}
