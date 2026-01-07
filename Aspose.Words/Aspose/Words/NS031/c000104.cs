using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032A RID: 810
	internal class c000104
	{
		// Token: 0x06001C71 RID: 7281 RVA: 0x00092B00 File Offset: 0x00090D00
		private c000104()
		{
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00092B08 File Offset: 0x00090D08
		internal static void m00001a(c0004c1 p0, c0001e0 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "rsidSect")
				{
					p1.SetAttr(2250, c0001b6.m0005f6(p0000a.p000158));
				}
			}
			while (p0000a.m000238("sectPr"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "headerReference":
				case "footerReference":
					c00010c.m00001a(p0);
					break;
				case "footnotePr":
				case "endnotePr":
					c00010d.m000281(p0000a, p0000a.p0001e3, p1);
					break;
				case "type":
					p1.SetAttr(2030, c000108.m000362(p0000a.m000c92()));
					break;
				case "pgSz":
					c000104.m000284(p0000a, p1);
					break;
				case "pgMar":
					c000104.m000285(p0000a, p1);
					break;
				case "paperSrc":
					c000104.m000286(p0000a, p1);
					break;
				case "pgBorders":
					c000104.m0001ef(p0000a, p1);
					break;
				case "lnNumType":
					c000104.m000287(p0000a, p1);
					break;
				case "pgNumType":
					c000104.m000288(p0000a, p1);
					break;
				case "cols":
					c000104.m000289(p0000a, p1);
					break;
				case "formProt":
					p1.SetAttr(2390, p0000a.m000c94());
					break;
				case "vAlign":
					p1.SetAttr(2340, c000108.m000356(p0000a.m000c92()));
					break;
				case "noEndnote":
					p1.SetAttr(2100, p0000a.m000c94());
					break;
				case "titlePg":
					p1.SetAttr(2040, p0000a.m000c94());
					break;
				case "textDirection":
					p1.SetAttr(2440, c0000f3.m0002ef(p0000a.m000c92()));
					break;
				case "bidi":
					p1.SetAttr(2450, p0000a.m000c94());
					break;
				case "rtlGutter":
					p1.SetAttr(2410, p0000a.m000c94());
					break;
				case "docGrid":
					c000104.m00028b(p0000a, p1);
					break;
				case "sectPrChange":
					c0000fa.m00023d(p0, p1);
					break;
				}
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00092E6C File Offset: 0x0009106C
		private static void m000284(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "w"))
					{
						if (!(p0001e == "h"))
						{
							if (!(p0001e == "orient"))
							{
								if (p0001e == "code")
								{
									p1.SetAttr(2090, c000239.m00076c(p0.p000158));
								}
							}
							else
							{
								p1.SetAttr(2210, c000108.m000360(p0.p000158));
							}
						}
						else
						{
							p1.SetAttr(2270, c000239.m00076c(p0.p000158));
						}
					}
					else
					{
						p1.SetAttr(2260, c000239.m00076c(p0.p000158));
					}
				}
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00092F40 File Offset: 0x00091140
		private static void m000285(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "top":
					p1.SetAttr(2300, c000239.m00076c(p0.p000158));
					break;
				case "right":
					p1.SetAttr(2290, c000239.m00076c(p0.p000158));
					break;
				case "bottom":
					p1.SetAttr(2310, c000239.m00076c(p0.p000158));
					break;
				case "left":
					p1.SetAttr(2280, c000239.m00076c(p0.p000158));
					break;
				case "header":
					p1.SetAttr(2320, c000239.m00076c(p0.p000158));
					break;
				case "footer":
					p1.SetAttr(2330, c000239.m00076c(p0.p000158));
					break;
				case "gutter":
					p1.SetAttr(2312, c000239.m00076c(p0.p000158));
					break;
				}
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000930E0 File Offset: 0x000912E0
		private static void m000286(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "first"))
					{
						if (p0001e == "other")
						{
							p1.SetAttr(2080, c000239.m00076c(p0.p000158));
						}
					}
					else
					{
						p1.SetAttr(2070, c000239.m00076c(p0.p000158));
					}
				}
			}
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00093158 File Offset: 0x00091358
		private static void m0001ef(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					string p2;
					if (!(p0001e == "zOrder"))
					{
						if (!(p0001e == "display"))
						{
							if (p0001e == "offsetFrom")
							{
								p1.SetAttr(2240, c000108.m00035c(p0.p000158));
							}
						}
						else
						{
							p1.SetAttr(2220, c000108.m00035e(p0.p000158));
						}
					}
					else if ((p2 = p0.p000158) != null)
					{
						if (!(p2 == "front"))
						{
							if (p2 == "back")
							{
								p1.SetAttr(2230, false);
							}
						}
						else
						{
							p1.SetAttr(2230, true);
						}
					}
				}
			}
			while (p0.m000238("pgBorders"))
			{
				string p0001e2;
				if ((p0001e2 = p0.p0001e3) != null)
				{
					if (!(p0001e2 == "top"))
					{
						if (!(p0001e2 == "left"))
						{
							if (!(p0001e2 == "bottom"))
							{
								if (p0001e2 == "right")
								{
									p1.SetAttr(2160, p0.m00058f());
								}
							}
							else
							{
								p1.SetAttr(2150, p0.m00058f());
							}
						}
						else
						{
							p1.SetAttr(2140, p0.m00058f());
						}
					}
					else
					{
						p1.SetAttr(2130, p0.m00058f());
					}
				}
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000932DC File Offset: 0x000914DC
		private static void m000287(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "countBy"))
					{
						if (!(p0001e == "start"))
						{
							if (!(p0001e == "distance"))
							{
								if (p0001e == "restart")
								{
									p1.SetAttr(2110, c000108.m00035a(p0.p000158));
								}
							}
							else
							{
								p1.SetAttr(2400, c000239.m00076c(p0.p000158));
							}
						}
						else
						{
							p1.SetAttr(2180, c000239.m00076c(p0.p000158) + 1);
						}
					}
					else
					{
						p1.SetAttr(2120, c000239.m00076c(p0.p000158));
					}
				}
			}
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000933B0 File Offset: 0x000915B0
		private static void m000288(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "fmt"))
					{
						if (!(p0001e == "start"))
						{
							if (!(p0001e == "chapStyle"))
							{
								if (p0001e == "chapSep")
								{
									p1.p00030a = c000108.m000358(p0.p000158);
								}
							}
							else
							{
								p1.p000309 = c000239.m00076c(p0.p000158);
							}
						}
						else
						{
							p1.p000456 = c000239.m00076c(p0.p000158);
							p1.p000584 = true;
						}
					}
					else
					{
						p1.p000582 = c0000f3.m0002eb(p0.p000158);
					}
				}
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00093464 File Offset: 0x00091664
		private static void m000289(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "num"))
					{
						if (!(p0001e == "sep"))
						{
							if (!(p0001e == "space"))
							{
								if (p0001e == "equalWidth")
								{
									p1.SetAttr(2360, c0001b6.m0005f1(p0.p000158));
								}
							}
							else
							{
								p1.SetAttr(2370, c000239.m00076c(p0.p000158));
							}
						}
						else
						{
							p1.SetAttr(2060, c0001b6.m0005f1(p0.p000158));
						}
					}
					else
					{
						p1.SetAttr(2350, c000239.m00076c(p0.p000158));
					}
				}
			}
			c0001df c0001df = new c0001df();
			while (p0.m000238("cols"))
			{
				string p0001e2;
				if ((p0001e2 = p0.p0001e3) != null && p0001e2 == "col")
				{
					c0001df.m000063(c000104.m00028a(p0));
				}
			}
			if (c0001df.p000006 > 0)
			{
				p1.SetAttr(2380, c0001df);
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00093584 File Offset: 0x00091784
		private static TextColumn m00028a(c0004c6 p0)
		{
			TextColumn textColumn = new TextColumn();
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "w"))
					{
						if (p0001e == "space")
						{
							textColumn.p00034d = c000239.m00076c(p0.p000158);
						}
					}
					else
					{
						textColumn.p00034c = c000239.m00076c(p0.p000158);
					}
				}
			}
			return textColumn;
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000935EC File Offset: 0x000917EC
		private static void m00028b(c0004c6 p0, c0001e0 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "linePitch"))
						{
							if (p0001e == "charSpace")
							{
								p1.SetAttr(2420, c000239.m00076c(p0.p000158));
							}
						}
						else
						{
							p1.SetAttr(2170, c000239.m00076c(p0.p000158));
						}
					}
					else
					{
						p1.SetAttr(2430, (int)c000108.m00034e(p0.p000158));
					}
				}
			}
		}
	}
}
