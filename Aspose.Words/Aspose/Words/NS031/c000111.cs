using System;
using Aspose.Words.NS012;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000335 RID: 821
	internal class c000111
	{
		// Token: 0x06001CB0 RID: 7344 RVA: 0x00095D34 File Offset: 0x00093F34
		private c000111()
		{
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00095D3C File Offset: 0x00093F3C
		internal static void m00001a(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("rPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "rStyle":
				{
					int num2 = p0.m000c90(p0000a.m000c92(), 10);
					p1.SetAttr(50, num2);
					continue;
				}
				case "rFonts":
					c000111.m000208(p0000a, p1);
					continue;
				case "font":
					if (!p1.m000067(230))
					{
						p1.SetAttr(230, p0000a.m000c92());
						continue;
					}
					continue;
				case "b":
					p1.SetAttr(60, p0000a.m000c95());
					continue;
				case "bCs":
					p1.SetAttr(250, p0000a.m000c95());
					continue;
				case "i":
					p1.SetAttr(70, p0000a.m000c95());
					continue;
				case "iCs":
					p1.SetAttr(260, p0000a.m000c95());
					continue;
				case "caps":
					p1.SetAttr(120, p0000a.m000c95());
					continue;
				case "smallCaps":
					p1.SetAttr(110, p0000a.m000c95());
					continue;
				case "strike":
					p1.SetAttr(80, p0000a.m000c95());
					continue;
				case "dstrike":
					p1.SetAttr(300, p0000a.m000c95());
					continue;
				case "outline":
					p1.SetAttr(90, p0000a.m000c95());
					continue;
				case "shadow":
					p1.SetAttr(100, p0000a.m000c95());
					continue;
				case "emboss":
					p1.SetAttr(170, p0000a.m000c95());
					continue;
				case "imprint":
					p1.SetAttr(180, p0000a.m000c95());
					continue;
				case "noProof":
					p1.SetAttr(440, p0000a.m000c95());
					continue;
				case "vanish":
					p1.SetAttr(130, p0000a.m000c95());
					continue;
				case "snapToGrid":
					p1.SetAttr(330, p0000a.m000c95());
					continue;
				case "webHidden":
					p1.SetAttr(132, p0000a.m000c95());
					continue;
				case "color":
					c000111.m000370(p0000a, p1);
					continue;
				case "spacing":
					p1.SetAttr(150, p0000a.m000c93());
					continue;
				case "w":
					p1.SetAttr(290, p0000a.m000c93());
					continue;
				case "kern":
					p1.SetAttr(220, p0000a.m000c93());
					continue;
				case "position":
					p1.SetAttr(200, p0000a.m000c93());
					continue;
				case "sz":
					p1.SetAttr(190, p0000a.m000c93());
					continue;
				case "szCs":
					p1.SetAttr(350, p0000a.m000c93());
					continue;
				case "highlight":
					p1.SetAttr(20, c000112.m00037f(p0000a.m000c92()));
					continue;
				case "u":
					c000111.m000209(p0000a, p1);
					continue;
				case "effect":
					p1.SetAttr(310, c000112.m00037b(p0000a.m000c92()));
					continue;
				case "bdr":
					p1.SetAttr(360, p0000a.m00058f());
					continue;
				case "shd":
					p1.SetAttr(370, p0000a.m000c97());
					continue;
				case "fitText":
					p0000a.m00087d();
					continue;
				case "vertAlign":
					p1.SetAttr(210, c000112.m000381(p0000a.m000c92()));
					continue;
				case "rtl":
					p1.SetAttr(265, p0000a.m000c95());
					continue;
				case "cs":
					p1.SetAttr(268, p0000a.m000c95());
					continue;
				case "em":
					p0000a.m00087d();
					continue;
				case "lang":
					c000111.m00020b(p0000a, p1);
					continue;
				case "specVanish":
					p1.SetAttr(10, p0000a.m000c95());
					continue;
				case "rPrChange":
					c0000fa.m000240(p0, p1);
					continue;
				case "ins":
					c0000fa.m00032d(p0000a, p1);
					continue;
				case "del":
					c0000fa.m00032e(p0000a, p1);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00096410 File Offset: 0x00094610
		private static void m000370(c0004c6 p0, c0001fe p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (!(p0001e == "themeColor"))
						{
							if (!(p0001e == "themeShade"))
							{
								if (p0001e == "themeTint")
								{
									p1.SetAttr(520, p0.p000158);
								}
							}
							else
							{
								p1.SetAttr(510, p0.p000158);
							}
						}
						else
						{
							p1.SetAttr(500, p0.p000158);
						}
					}
					else
					{
						p1.SetAttr(160, c0001b6.m0005fa(p0.p000158));
					}
				}
			}
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000964C4 File Offset: 0x000946C4
		private static void m000208(c0004c6 p0, c0001fe p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "ascii":
					p1.SetAttr(230, p0.p000158);
					break;
				case "hAnsi":
					p1.SetAttr(240, p0.p000158);
					break;
				case "eastAsia":
					p1.SetAttr(235, p0.p000158);
					break;
				case "cs":
					p1.SetAttr(270, p0.p000158);
					break;
				case "hint":
					p1.SetAttr(400, c000112.m000375(p0.p000158));
					break;
				case "asciiTheme":
					p1.SetAttr(530, c000112.m000371(p0.p000158));
					break;
				case "hAnsiTheme":
					p1.SetAttr(540, c000112.m000371(p0.p000158));
					break;
				case "eastAsiaTheme":
					p1.SetAttr(550, c000112.m000371(p0.p000158));
					break;
				case "cstheme":
				case "csTheme":
					p1.SetAttr(560, c000112.m000371(p0.p000158));
					break;
				}
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000966B0 File Offset: 0x000948B0
		private static void m000209(c0004c6 p0, c0001fe p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (!(p0001e == "color"))
						{
							if (!(p0001e == "themeColor"))
							{
								if (!(p0001e == "themeShade"))
								{
									if (p0001e == "themeTint")
									{
										p1.SetAttr(523, p0.p000158);
									}
								}
								else
								{
									p1.SetAttr(522, p0.p000158);
								}
							}
							else
							{
								p1.SetAttr(521, p0.p000158);
							}
						}
						else
						{
							p1.SetAttr(450, c0001b6.m0005fa(p0.p000158));
						}
					}
					else
					{
						p1.SetAttr(140, c000112.m00037d(p0.p000158));
					}
				}
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00096790 File Offset: 0x00094990
		private static void m00020b(c0004c6 p0, c0001fe p1)
		{
			bool flag = false;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (!(p0001e == "eastAsia"))
						{
							if (p0001e == "bidi")
							{
								p1.SetAttr(340, c000112.m000373(p0.p000158));
								flag = true;
							}
						}
						else
						{
							p1.SetAttr(390, c000112.m000373(p0.p000158));
							flag = true;
						}
					}
					else
					{
						p1.SetAttr(380, c000112.m000373(p0.p000158));
						flag = true;
					}
				}
			}
			if (!flag)
			{
				p1.SetAttr(380, 0);
			}
		}
	}
}
