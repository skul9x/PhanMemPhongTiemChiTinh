using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000305 RID: 773
	internal class c0000e3
	{
		// Token: 0x06001B50 RID: 6992 RVA: 0x000864D0 File Offset: 0x000846D0
		private c0000e3()
		{
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000864D8 File Offset: 0x000846D8
		internal static void m00001a(c0004c1 p0, Section p1)
		{
			c0001e0 p0000ae = p1.p0000ae;
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("sectPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "hdr":
				case "ftr":
					c0000e3.m000283(p1, p0);
					break;
				case "footnotePr":
				case "endnotePr":
					c0000e2.m000281(p0, p0000a.p0001e3, p0000ae);
					break;
				case "type":
					p0000ae.SetAttr(2030, c0000e4.m0002a0(p0000a.m000c92()));
					break;
				case "pgSz":
					c0000e3.m000284(p0000ae, p0000a);
					break;
				case "pgMar":
					c0000e3.m000285(p0000ae, p0000a);
					break;
				case "paperSrc":
					c0000e3.m000286(p0000ae, p0000a);
					break;
				case "pgBorders":
					c0000e3.m0001ef(p0000ae, p0000a);
					break;
				case "lnNumType":
					c0000e3.m000287(p0000ae, p0000a);
					break;
				case "pgNumType":
					c0000e3.m000288(p0000ae, p0000a);
					break;
				case "cols":
					c0000e3.m000289(p0000ae, p0000a);
					break;
				case "formProt":
					p0000ae.SetAttr(2390, p0000a.m000c94());
					break;
				case "vAlign":
					p0000ae.SetAttr(2340, c0000e4.m000294(p0000a.m000c92()));
					break;
				case "noEndnote":
					p0000ae.SetAttr(2100, p0000a.m000c94());
					break;
				case "titlePg":
					p0000ae.SetAttr(2040, p0000a.m000c94());
					break;
				case "textFlow":
					p0000ae.SetAttr(2440, c0000fe.m00033c(p0000a.m000c92()));
					break;
				case "bidi":
					p0000ae.SetAttr(2450, p0000a.m000c94());
					break;
				case "rtlGutter":
					p0000ae.SetAttr(2410, p0000a.m000c94());
					break;
				case "docGrid":
					c0000e3.m00028b(p0000ae, p0000a);
					break;
				case "annotation":
					c0000d2.m00023d(p0000ae, p0);
					break;
				}
			}
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x00086808 File Offset: 0x00084A08
		private static void m000283(Section p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			bool p2 = p0000a.p0001e3 == "hdr";
			HeaderFooterType headerFooterType = c0000e4.m00028e(p0000a.m00087e("type", ""), p2);
			HeaderFooter headerFooter = new HeaderFooter(p0.Document, headerFooterType);
			p1.p00012b = true;
			c0000d1.m00001a(p1, headerFooter);
			p1.p00012b = false;
			if (p0.HeadersFooters[headerFooter.HeaderFooterType] == null)
			{
				p0.InsertBefore(headerFooter, p0.Body);
			}
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00086888 File Offset: 0x00084A88
		private static void m000284(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "w"))
					{
						if (!(p0001e == "h"))
						{
							if (!(p0001e == "orient"))
							{
								if (p0001e == "code")
								{
									p0.SetAttr(2090, c000239.m00076c(p1.p000158));
								}
							}
							else
							{
								p0.SetAttr(2210, c0000e4.m00029e(p1.p000158));
							}
						}
						else
						{
							p0.SetAttr(2270, c000239.m00076c(p1.p000158));
						}
					}
					else
					{
						p0.SetAttr(2260, c000239.m00076c(p1.p000158));
					}
				}
			}
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0008695C File Offset: 0x00084B5C
		private static void m000285(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "top":
					p0.SetAttr(2300, c000239.m00076c(p1.p000158));
					break;
				case "right":
					p0.SetAttr(2290, c000239.m00076c(p1.p000158));
					break;
				case "bottom":
					p0.SetAttr(2310, c000239.m00076c(p1.p000158));
					break;
				case "left":
					p0.SetAttr(2280, c000239.m00076c(p1.p000158));
					break;
				case "header":
					p0.SetAttr(2320, c000239.m00076c(p1.p000158));
					break;
				case "footer":
					p0.SetAttr(2330, c000239.m00076c(p1.p000158));
					break;
				case "gutter":
					p0.SetAttr(2312, c000239.m00076c(p1.p000158));
					break;
				}
			}
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x00086AFC File Offset: 0x00084CFC
		private static void m000286(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "first"))
					{
						if (p0001e == "other")
						{
							p0.SetAttr(2080, c000239.m00076c(p1.p000158));
						}
					}
					else
					{
						p0.SetAttr(2070, c000239.m00076c(p1.p000158));
					}
				}
			}
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x00086B74 File Offset: 0x00084D74
		private static void m0001ef(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					string p2;
					if (!(p0001e == "z-order"))
					{
						if (!(p0001e == "display"))
						{
							if (p0001e == "offset-from")
							{
								p0.SetAttr(2240, c0000e4.m00029a(p1.p000158));
							}
						}
						else
						{
							p0.SetAttr(2220, c0000e4.m00029c(p1.p000158));
						}
					}
					else if ((p2 = p1.p000158) != null)
					{
						if (!(p2 == "front"))
						{
							if (p2 == "back")
							{
								p0.SetAttr(2230, false);
							}
						}
						else
						{
							p0.SetAttr(2230, true);
						}
					}
				}
			}
			while (p1.m000238("pgBorders"))
			{
				string p0001e2;
				if ((p0001e2 = p1.p0001e3) != null)
				{
					if (!(p0001e2 == "top"))
					{
						if (!(p0001e2 == "left"))
						{
							if (!(p0001e2 == "bottom"))
							{
								if (p0001e2 == "right")
								{
									p0.SetAttr(2160, p1.m00058f());
								}
							}
							else
							{
								p0.SetAttr(2150, p1.m00058f());
							}
						}
						else
						{
							p0.SetAttr(2140, p1.m00058f());
						}
					}
					else
					{
						p0.SetAttr(2130, p1.m00058f());
					}
				}
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x00086CF8 File Offset: 0x00084EF8
		private static void m000287(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "count-by"))
					{
						if (!(p0001e == "start"))
						{
							if (!(p0001e == "distance"))
							{
								if (p0001e == "restart")
								{
									p0.SetAttr(2110, c0000e4.m000298(p1.p000158));
								}
							}
							else
							{
								p0.SetAttr(2400, c000239.m00076c(p1.p000158));
							}
						}
						else
						{
							p0.SetAttr(2180, c000239.m00076c(p1.p000158) + 1);
						}
					}
					else
					{
						p0.SetAttr(2120, c000239.m00076c(p1.p000158));
					}
				}
			}
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00086DCC File Offset: 0x00084FCC
		private static void m000288(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "fmt"))
					{
						if (!(p0001e == "start"))
						{
							if (!(p0001e == "chap-style"))
							{
								if (p0001e == "chap-sep")
								{
									p0.p00030a = c0000e4.m000296(p1.p000158);
								}
							}
							else
							{
								p0.p000309 = c000239.m00076c(p1.p000158);
							}
						}
						else
						{
							p0.p000456 = c000239.m00076c(p1.p000158);
							p0.p000584 = true;
						}
					}
					else
					{
						p0.p000582 = c0000fe.m00033a(p1.p000158);
					}
				}
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00086E80 File Offset: 0x00085080
		private static void m000289(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "num"))
					{
						if (!(p0001e == "sep"))
						{
							if (!(p0001e == "space"))
							{
								if (p0001e == "equalWidth")
								{
									p0.SetAttr(2360, c0001b6.m0005f1(p1.p000158));
								}
							}
							else
							{
								p0.SetAttr(2370, c000239.m00076c(p1.p000158));
							}
						}
						else
						{
							p0.SetAttr(2060, c0001b6.m0005f1(p1.p000158));
						}
					}
					else
					{
						p0.SetAttr(2350, c000239.m00076c(p1.p000158));
					}
				}
			}
			c0001df c0001df = new c0001df();
			while (p1.m000238("cols"))
			{
				string p0001e2;
				if ((p0001e2 = p1.p0001e3) != null && p0001e2 == "col")
				{
					c0001df.m000063(c0000e3.m00028a(p1));
				}
			}
			if (c0001df.p000006 > 0)
			{
				p0.SetAttr(2380, c0001df);
			}
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00086FA0 File Offset: 0x000851A0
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

		// Token: 0x06001B5B RID: 7003 RVA: 0x00087008 File Offset: 0x00085208
		private static void m00028b(c0001e0 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "line-pitch"))
						{
							if (p0001e == "char-space")
							{
								p0.SetAttr(2420, c000239.m00076c(p1.p000158));
							}
						}
						else
						{
							p0.SetAttr(2170, c000239.m00076c(p1.p000158));
						}
					}
					else
					{
						p0.SetAttr(2430, (int)c0000e4.m00028c(p1.p000158));
					}
				}
			}
		}
	}
}
