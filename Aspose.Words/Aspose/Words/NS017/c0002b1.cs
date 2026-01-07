using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS037;

namespace Aspose.Words.NS017
{
	// Token: 0x0200026B RID: 619
	internal class c0002b1
	{
		// Token: 0x060014ED RID: 5357 RVA: 0x000591AC File Offset: 0x000573AC
		private c0002b1()
		{
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x000591B4 File Offset: 0x000573B4
		internal static void m000006(Section p0, c000063 p1)
		{
			c00009f p0000ae = p0.p0000ae;
			c00005f p2 = p1.p000568;
			p2.m000708("w:sectPr");
			p2.m000a3a("w:rsidSect", c0001b6.m0005f5(p0000ae.m0006ed(2250)));
			if (p0000ae.p000577 != null)
			{
				c00009f p3 = (c00009f)p0000ae.Clone();
				c00009f c00009f = (c00009f)p0000ae.Clone();
				c00009f.m0012b1(true);
				c0002b1.m0008b4(p0, p1);
				c0002b1.m0000e0(c00009f, false, p1);
				p1.m00128c("w:sectPrChange", p0000ae.p000577);
				p2.m000708("w:sectPr");
				p2.m000a3a("w:rsidSect", c0001b6.m0005f5(p0000ae.m0006ed(2250)));
				c0002b1.m0000e0(p3, true, p1);
				p2.m000709();
				p1.m00128d();
			}
			else
			{
				c0002b1.m0008b4(p0, p1);
				c0002b1.m0000e0(p0000ae, false, p1);
			}
			p2.m000709();
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00059290 File Offset: 0x00057490
		private static void m0000e0(c000212 p0, bool p1, c000063 p2)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			string text7 = null;
			string text8 = null;
			string text9 = null;
			string text10 = null;
			string text11 = null;
			string text12 = null;
			string text13 = null;
			string p3 = null;
			string p4 = null;
			string p5 = null;
			Border border = null;
			Border border2 = null;
			Border border3 = null;
			Border border4 = null;
			string text14 = null;
			string text15 = null;
			string text16 = null;
			string text17 = null;
			string text18 = null;
			string text19 = null;
			string text20 = null;
			string text21 = null;
			object obj = null;
			string text22 = null;
			string text23 = null;
			object obj2 = null;
			c0001df c0001df = null;
			string text24 = null;
			string text25 = null;
			string text26 = null;
			string p6 = null;
			string p7 = null;
			object p8 = null;
			object p9 = null;
			object p10 = null;
			object p11 = null;
			object p12 = null;
			object p13 = null;
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				object obj3 = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 2220)
				{
					if (num2 <= 2110)
					{
						if (num2 <= 2060)
						{
							if (num2 <= 2020)
							{
								if (num2 != 2010)
								{
									if (num2 == 2020)
									{
										text21 = c000108.m000359((enum0001d6)obj3);
									}
								}
								else
								{
									text18 = c0000f3.m0002ec((NumberStyle)obj3);
								}
							}
							else if (num2 != 2030)
							{
								if (num2 != 2040)
								{
									if (num2 == 2060)
									{
										obj2 = obj3;
									}
								}
								else
								{
									p10 = obj3;
								}
							}
							else
							{
								p6 = c000108.m000363((SectionStart)obj3);
							}
						}
						else if (num2 <= 2080)
						{
							if (num2 != 2070)
							{
								if (num2 == 2080)
								{
									text13 = c000239.m00076b((int)obj3);
								}
							}
							else
							{
								text12 = c000239.m00076b((int)obj3);
							}
						}
						else if (num2 != 2090)
						{
							if (num2 != 2100)
							{
								if (num2 == 2110)
								{
									text17 = c000108.m00035b((LineNumberRestartMode)obj3);
								}
							}
							else
							{
								p12 = obj3;
							}
						}
						else
						{
							text4 = c000239.m00076b((int)obj3);
						}
					}
					else if (num2 <= 2160)
					{
						if (num2 <= 2130)
						{
							if (num2 != 2120)
							{
								if (num2 == 2130)
								{
									border = (Border)obj3;
								}
							}
							else
							{
								text14 = c000239.m00076b((int)obj3);
							}
						}
						else if (num2 != 2140)
						{
							if (num2 != 2150)
							{
								if (num2 == 2160)
								{
									border4 = (Border)obj3;
								}
							}
							else
							{
								border3 = (Border)obj3;
							}
						}
						else
						{
							border2 = (Border)obj3;
						}
					}
					else if (num2 <= 2190)
					{
						if (num2 != 2170)
						{
							if (num2 != 2180)
							{
								if (num2 == 2190)
								{
									text20 = c000239.m00076b((int)obj3);
								}
							}
							else
							{
								text15 = c000239.m00076b((int)obj3 - 1);
							}
						}
						else
						{
							text25 = c000239.m00076b((int)obj3);
						}
					}
					else if (num2 != 2200)
					{
						if (num2 != 2210)
						{
							if (num2 == 2220)
							{
								p4 = c000108.m00035f((PageBorderAppliesTo)obj3);
							}
						}
						else
						{
							text3 = c000108.m000361((Orientation)obj3);
						}
					}
					else
					{
						bool flag = (bool)p0.m0006a1(2050);
						if (flag)
						{
							text19 = c000239.m00076b((int)obj3);
						}
					}
				}
				else if (num2 <= 2340)
				{
					if (num2 <= 2280)
					{
						if (num2 <= 2240)
						{
							if (num2 != 2230)
							{
								if (num2 == 2240)
								{
									p5 = c000108.m00035d((PageBorderDistanceFrom)obj3);
								}
							}
							else if ((bool)obj3)
							{
								p3 = "front";
							}
							else
							{
								p3 = "back";
							}
						}
						else if (num2 != 2260)
						{
							if (num2 != 2270)
							{
								if (num2 == 2280)
								{
									text8 = c000239.m00076b((int)obj3);
								}
							}
							else
							{
								text2 = c000239.m00076b((int)obj3);
							}
						}
						else
						{
							text = c000239.m00076b((int)obj3);
						}
					}
					else if (num2 <= 2312)
					{
						if (num2 != 2290)
						{
							if (num2 != 2300)
							{
								switch (num2)
								{
								case 2310:
									text7 = c000239.m00076b((int)obj3);
									break;
								case 2312:
									text11 = c000239.m00076b((int)obj3);
									break;
								}
							}
							else
							{
								text5 = c000239.m00076b((int)obj3);
							}
						}
						else
						{
							text6 = c000239.m00076b((int)obj3);
						}
					}
					else if (num2 != 2320)
					{
						if (num2 != 2330)
						{
							if (num2 == 2340)
							{
								p7 = c000108.m000357((PageVerticalAlignment)obj3);
							}
						}
						else
						{
							text10 = c000239.m00076b((int)obj3);
						}
					}
					else
					{
						text9 = c000239.m00076b((int)obj3);
					}
				}
				else if (num2 <= 2390)
				{
					if (num2 <= 2360)
					{
						if (num2 != 2350)
						{
							if (num2 == 2360)
							{
								obj = obj3;
							}
						}
						else
						{
							text23 = c000239.m00076b((int)obj3);
						}
					}
					else if (num2 != 2370)
					{
						if (num2 != 2380)
						{
							if (num2 == 2390)
							{
								p11 = obj3;
							}
						}
						else
						{
							c0001df = (c0001df)obj3;
						}
					}
					else
					{
						text22 = c000239.m00076b((int)obj3);
					}
				}
				else if (num2 <= 2420)
				{
					if (num2 != 2400)
					{
						if (num2 != 2410)
						{
							if (num2 == 2420)
							{
								text26 = c000239.m00076b((int)obj3);
							}
						}
						else
						{
							p9 = obj3;
						}
					}
					else
					{
						text16 = c000239.m00076b((int)obj3);
					}
				}
				else if (num2 != 2430)
				{
					if (num2 != 2440)
					{
						if (num2 == 2450)
						{
							p8 = obj3;
						}
					}
					else
					{
						p13 = c0000f3.m0002f0((enum0001ca)obj3);
					}
				}
				else
				{
					text24 = c000108.m00034f((enum0001dd)obj3);
				}
			}
			if (!p1)
			{
				if (text9 == null)
				{
					text9 = c000239.m00076b((int)c0001e0.m0012dd(2320));
				}
				if (text10 == null)
				{
					text10 = c000239.m00076b((int)c0001e0.m0012dd(2330));
				}
				if (text22 == null)
				{
					text22 = c000239.m00076b((int)c0001e0.m0012dd(2370));
				}
			}
			p2.m00016e(p0, false);
			c00005f p14 = p2.p000568;
			p14.m000a33("w:type", p6);
			p14.m000a37("w:pgSz", new object[]
			{
				"w:w",
				text,
				"w:h",
				text2,
				"w:orient",
				text3,
				"w:code",
				text4
			});
			p14.m000a37("w:pgMar", new object[]
			{
				"w:top",
				text5,
				"w:right",
				text6,
				"w:bottom",
				text7,
				"w:left",
				text8,
				"w:header",
				text9,
				"w:footer",
				text10,
				"w:gutter",
				text11
			});
			p14.m000a37("w:paperSrc", new object[]
			{
				"w:first",
				text12,
				"w:other",
				text13
			});
			if (border != null || border2 != null || border3 != null || border4 != null)
			{
				p14.m000708("w:pgBorders");
				p14.m000a3a("w:zOrder", p3);
				p14.m000a3a("w:display", p4);
				p14.m000a3a("w:offsetFrom", p5);
				p14.m000a3f("w:top", border);
				p14.m000a3f("w:left", border2);
				p14.m000a3f("w:bottom", border3);
				p14.m000a3f("w:right", border4);
				p14.m000709();
			}
			p14.m000a37("w:lnNumType", new object[]
			{
				"w:countBy",
				text14,
				"w:start",
				text15,
				"w:distance",
				text16,
				"w:restart",
				text17
			});
			p14.m000a37("w:pgNumType", new object[]
			{
				"w:fmt",
				text18,
				"w:start",
				text19,
				"w:chapStyle",
				text20,
				"w:chapSep",
				text21
			});
			if (p14.m000a38("w:cols", new object[]
			{
				"w:num",
				text23,
				"w:sep",
				obj2,
				"w:space",
				text22,
				"w:equalWidth",
				obj
			}))
			{
				if (c0001df != null)
				{
					for (int j = 0; j < c0001df.p000006; j++)
					{
						p14.m000a37("w:col", new object[]
						{
							"w:w",
							c0001df.get_p000013(j).p00034c,
							"w:space",
							(c0001df.get_p000013(j).p00034d > 0) ? c0001df.get_p000013(j).p00034d : null
						});
					}
				}
				p14.m000709();
			}
			p14.m000a33("w:formProt", p11);
			p14.m000a33("w:vAlign", p7);
			p14.m000a33("w:noEndnote", p12);
			p14.m000a33("w:titlePg", p10);
			p14.m000a33("w:textDirection", p13);
			p14.m000a33("w:bidi", p8);
			p14.m000a33("w:rtlGutter", p9);
			p14.m000a37("w:docGrid", new object[]
			{
				"w:type",
				text24,
				"w:linePitch",
				text25,
				"w:charSpace",
				text26
			});
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00059D50 File Offset: 0x00057F50
		private static void m0008b4(Section p0, c000063 p1)
		{
			p1.p00012b = true;
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderEven], p1);
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderPrimary], p1);
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterEven], p1);
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterPrimary], p1);
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.HeaderFirst], p1);
			c0002b1.m0008b5(p0.HeadersFooters[HeaderFooterType.FooterFirst], p1);
			p1.p00012b = false;
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00059DD8 File Offset: 0x00057FD8
		private static void m0008b5(HeaderFooter p0, c000063 p1)
		{
			if (p0 == null)
			{
				return;
			}
			string p2;
			string p3;
			string p4;
			string p5;
			if (p0.IsHeader)
			{
				p2 = string.Format("header{0}.xml", p1.m00128f());
				p3 = "application/vnd.openxmlformats-officedocument.wordprocessingml.header+xml";
				p4 = "w:hdr";
				p5 = "w:headerReference";
			}
			else
			{
				p2 = string.Format("footer{0}.xml", p1.m001290());
				p3 = "application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml";
				p4 = "w:ftr";
				p5 = "w:footerReference";
			}
			string p6 = p0.IsHeader ? "http://schemas.openxmlformats.org/officeDocument/2006/relationships/header" : "http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer";
			string p7;
			c00005f c00005f = p1.m001291(p2, p3, p6, out p7);
			c00005f.m001281(p4);
			c00005f p8 = p1.p000568;
			p1.p000568 = c00005f;
			p0.Accept(p1);
			p1.p000568 = p8;
			c00005f.m000707();
			p8.m000708(p5);
			p8.m000710("w:type", c000108.m000351(p0.HeaderFooterType));
			p8.m000710("r:id", p7);
			p8.m000709();
		}
	}
}
