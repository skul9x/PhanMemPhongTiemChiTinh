using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS037;
using Aspose.Words.NS045;

namespace Aspose.Words.NS017
{
	// Token: 0x02000267 RID: 615
	internal class c0002ac
	{
		// Token: 0x060014D9 RID: 5337 RVA: 0x00057158 File Offset: 0x00055358
		private c0002ac()
		{
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00057160 File Offset: 0x00055360
		internal static void m000006(c00028a p0, c000063 p1)
		{
			if (c0002ac.m0000df(p0, p1))
			{
				p1.p000568.m000709();
			}
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x00057178 File Offset: 0x00055378
		internal static bool m0000df(c00028a p0, c000063 p1)
		{
			if (p0 == null)
			{
				return false;
			}
			c00005f p2 = p1.p000568;
			if (p0.p000577 != null)
			{
				p2.m000708("w:pPr");
				c00009f c00009f = (c00009f)p0.Clone();
				c00009f.m0012b1(true);
				c0002ac.m0000e0(c00009f, false, p1);
				p1.m00128c("w:pPrChange", p0.p000577);
				p2.m000708("w:pPr");
				c00028a c00028a = (c00028a)p0.Clone();
				c00028a.m000071(1125);
				c0002ac.m0000e0(c00028a, false, p1);
				p2.m000709();
				p1.m00128d();
				return true;
			}
			return c0002ac.m0000e0(p0, true, p1);
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00057214 File Offset: 0x00055414
		private static bool m0000e0(c00009f p0, bool p1, c000063 p2)
		{
			c00005f p3 = p2.p000568;
			int num = 0;
			string text = null;
			object p4 = null;
			object p5 = null;
			object p6 = null;
			string text2 = null;
			object obj = null;
			object obj2 = null;
			object obj3 = null;
			object obj4 = null;
			object obj5 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			object obj6 = null;
			string text6 = null;
			object obj7 = null;
			string text7 = null;
			string text8 = null;
			object obj8 = null;
			object p7 = null;
			object obj9 = null;
			object obj10 = null;
			object p8 = null;
			Border border = null;
			Border border2 = null;
			Border border3 = null;
			Border border4 = null;
			Border border5 = null;
			Border border6 = null;
			Shading p9 = null;
			TabStopCollection p10 = null;
			object p11 = null;
			object p12 = null;
			object p13 = null;
			object p14 = null;
			object p15 = null;
			object p16 = null;
			object p17 = null;
			object p18 = null;
			object p19 = null;
			object p20 = null;
			object obj11 = null;
			object obj12 = null;
			object obj13 = null;
			object obj14 = null;
			object obj15 = null;
			string text9 = null;
			object obj16 = null;
			object obj17 = null;
			object obj18 = null;
			object obj19 = null;
			object p21 = null;
			object p22 = null;
			string p23 = null;
			string p24 = null;
			string p25 = null;
			object p26 = null;
			c00023b c00023b = null;
			int i = 0;
			while (i < p0.p000006)
			{
				int num2 = p0.m00006c(i);
				object obj20 = p0.m00006b(i);
				num++;
				int num3 = num2;
				if (num3 <= 1260)
				{
					if (num3 <= 1125)
					{
						if (num3 <= 1060)
						{
							if (num3 <= 1030)
							{
								if (num3 != 1000)
								{
									switch (num3)
									{
									case 1020:
										p23 = c0000f8.m000324((ParagraphAlignment)obj20);
										break;
									case 1021:
										goto IL_7FF;
									case 1022:
										p21 = obj20;
										break;
									default:
										if (num3 != 1030)
										{
											goto IL_7FF;
										}
										p22 = obj20;
										break;
									}
								}
								else
								{
									if ((int)obj20 != 0)
									{
										text = p2.m000a47((int)obj20);
									}
									else
									{
										text = null;
										num--;
									}
									if (text != null)
									{
										Style style = p2.p00001f.Styles.m000c6b((int)obj20, false);
										if (style.Type == StyleType.List || p2.p000568.p000563)
										{
											text = null;
											num--;
										}
									}
								}
							}
							else if (num3 != 1040)
							{
								if (num3 != 1050)
								{
									if (num3 != 1060)
									{
										goto IL_7FF;
									}
									p6 = obj20;
								}
								else
								{
									p4 = obj20;
								}
							}
							else
							{
								p5 = obj20;
							}
						}
						else if (num3 <= 1090)
						{
							if (num3 != 1070)
							{
								if (num3 != 1080)
								{
									if (num3 != 1090)
									{
										goto IL_7FF;
									}
									p14 = obj20;
								}
								else
								{
									p13 = obj20;
								}
							}
							else
							{
								p12 = obj20;
							}
						}
						else if (num3 <= 1110)
						{
							if (num3 != 1100)
							{
								if (num3 != 1110)
								{
									goto IL_7FF;
								}
								obj10 = obj20;
							}
							else
							{
								p15 = obj20;
							}
						}
						else if (num3 != 1120)
						{
							if (num3 != 1125)
							{
								goto IL_7FF;
							}
							c00023b = (c00023b)obj20;
							if (!c00023b.p0005be)
							{
								c00023b = null;
								num--;
							}
						}
						else
						{
							obj9 = obj20;
						}
					}
					else if (num3 <= 1190)
					{
						if (num3 <= 1150)
						{
							if (num3 != 1130)
							{
								if (num3 != 1140)
								{
									if (num3 != 1150)
									{
										goto IL_7FF;
									}
									obj17 = obj20;
								}
								else
								{
									p10 = (TabStopCollection)obj20;
								}
							}
							else
							{
								p8 = obj20;
							}
						}
						else if (num3 <= 1170)
						{
							if (num3 != 1160)
							{
								if (num3 != 1170)
								{
									goto IL_7FF;
								}
								if ((int)obj20 < 0)
								{
									obj18 = -(int)obj20;
								}
								else
								{
									obj19 = obj20;
								}
							}
							else
							{
								obj16 = obj20;
							}
						}
						else if (num3 != 1180)
						{
							if (num3 != 1190)
							{
								goto IL_7FF;
							}
							text9 = c0000f8.m000322((LineSpacingRule)obj20, true);
						}
						else
						{
							obj15 = obj20;
						}
					}
					else if (num3 <= 1220)
					{
						if (num3 != 1200)
						{
							if (num3 != 1210)
							{
								if (num3 != 1220)
								{
									goto IL_7FF;
								}
								obj13 = obj20;
							}
							else
							{
								obj12 = obj20;
							}
						}
						else
						{
							obj11 = obj20;
						}
					}
					else if (num3 <= 1240)
					{
						if (num3 != 1230)
						{
							if (num3 != 1240)
							{
								goto IL_7FF;
							}
							p16 = obj20;
						}
						else
						{
							obj14 = obj20;
						}
					}
					else if (num3 != 1250)
					{
						if (num3 != 1260)
						{
							goto IL_7FF;
						}
						p20 = obj20;
					}
					else
					{
						p17 = obj20;
					}
				}
				else if (num3 <= 1400)
				{
					if (num3 <= 1330)
					{
						if (num3 <= 1292)
						{
							if (num3 != 1270)
							{
								if (num3 != 1280)
								{
									switch (num3)
									{
									case 1290:
										text6 = c0000f8.m000318((HorizontalAlignment)obj20);
										break;
									case 1291:
										goto IL_7FF;
									case 1292:
										obj6 = obj20;
										break;
									default:
										goto IL_7FF;
									}
								}
								else
								{
									p26 = (int)obj20;
								}
							}
							else
							{
								p19 = obj20;
							}
						}
						else if (num3 <= 1310)
						{
							switch (num3)
							{
							case 1300:
								text7 = c0000f8.m000316((VerticalAlignment)obj20);
								break;
							case 1301:
								goto IL_7FF;
							case 1302:
								obj7 = obj20;
								break;
							default:
								if (num3 != 1310)
								{
									goto IL_7FF;
								}
								obj2 = obj20;
								break;
							}
						}
						else if (num3 != 1320)
						{
							if (num3 != 1330)
							{
								goto IL_7FF;
							}
							text5 = c0000f8.m00031c((RelativeVerticalPosition)obj20);
						}
						else
						{
							text4 = c0000f8.m00031a((RelativeHorizontalPosition)obj20);
						}
					}
					else if (num3 <= 1360)
					{
						if (num3 != 1340)
						{
							if (num3 != 1350)
							{
								if (num3 != 1360)
								{
									goto IL_7FF;
								}
								border2 = (Border)obj20;
							}
							else
							{
								border = (Border)obj20;
							}
						}
						else
						{
							text3 = c0000f8.m00031e((WrapType)obj20, true);
						}
					}
					else if (num3 <= 1380)
					{
						if (num3 != 1370)
						{
							if (num3 != 1380)
							{
								goto IL_7FF;
							}
							border4 = (Border)obj20;
						}
						else
						{
							border3 = (Border)obj20;
						}
					}
					else if (num3 != 1390)
					{
						if (num3 != 1400)
						{
							goto IL_7FF;
						}
						border6 = (Border)obj20;
					}
					else
					{
						border5 = (Border)obj20;
					}
				}
				else if (num3 <= 1470)
				{
					if (num3 <= 1430)
					{
						if (num3 != 1410)
						{
							if (num3 != 1420)
							{
								if (num3 != 1430)
								{
									goto IL_7FF;
								}
								text8 = c0000f8.m000320((HeightRule)obj20, true);
							}
							else
							{
								obj3 = obj20;
							}
						}
						else
						{
							p11 = obj20;
						}
					}
					else if (num3 <= 1450)
					{
						if (num3 != 1440)
						{
							if (num3 != 1450)
							{
								goto IL_7FF;
							}
							obj = obj20;
						}
						else
						{
							text2 = c0000f8.m000314((enum00028b)obj20);
						}
					}
					else if (num3 != 1460)
					{
						if (num3 != 1470)
						{
							goto IL_7FF;
						}
						p7 = obj20;
					}
					else
					{
						p9 = (Shading)obj20;
					}
				}
				else if (num3 <= 1500)
				{
					if (num3 != 1480)
					{
						if (num3 != 1490)
						{
							if (num3 != 1500)
							{
								goto IL_7FF;
							}
							obj5 = obj20;
						}
						else
						{
							obj4 = obj20;
						}
					}
					else
					{
						p24 = c0001b3.m0005ed((TextOrientation)obj20, true);
					}
				}
				else if (num3 <= 1520)
				{
					if (num3 != 1510)
					{
						if (num3 != 1520)
						{
							goto IL_7FF;
						}
						obj8 = obj20;
					}
					else
					{
						p25 = c0000f8.m000312((enum00028c)obj20);
					}
				}
				else if (num3 != 1560)
				{
					if (num3 != 10010)
					{
						goto IL_7FF;
					}
					num--;
				}
				else
				{
					p18 = obj20;
				}
				IL_803:
				i++;
				continue;
				IL_7FF:
				num--;
				goto IL_803;
			}
			if (num == 0)
			{
				return false;
			}
			if (p1)
			{
				p3.m000708("w:pPr");
			}
			p3.m000a33("w:pStyle", text);
			p3.m000a33("w:keepNext", p4);
			p3.m000a33("w:keepLines", p5);
			p3.m000a33("w:pageBreakBefore", p6);
			if (c0001c3.m00064e(text6))
			{
				obj6 = null;
			}
			if (c0001c3.m00064e(text7))
			{
				obj7 = null;
			}
			p3.m000a37("w:framePr", new object[]
			{
				"w:dropCap",
				text2,
				"w:lines",
				obj,
				"w:w",
				obj2,
				"w:h",
				obj3,
				"w:hRule",
				text8,
				"w:hSpace",
				obj5,
				"w:vSpace",
				obj4,
				"w:wrap",
				text3,
				"w:vAnchor",
				text5,
				"w:hAnchor",
				text4,
				"w:x",
				obj6,
				"w:xAlign",
				text6,
				"w:y",
				obj7,
				"w:yAlign",
				text7,
				"w:anchorLock",
				obj8
			});
			p3.m000a33("w:widowControl", p7);
			bool flag = obj10 != null;
			bool flag2 = obj9 != null;
			bool flag3 = c00023b != null && c00023b.p0005c0;
			bool flag4 = c00023b != null && c00023b.p0005bf;
			if (flag || flag2 || flag3 || flag4)
			{
				p3.m000708("w:numPr");
				if (flag)
				{
					p3.m000a33("w:ilvl", obj10);
				}
				if (flag2)
				{
					p3.m000a33("w:numId", obj9);
				}
				if (flag3)
				{
					p2.m00128c(c00023b);
					p2.m00128d();
				}
				else if (flag4)
				{
					p2.m00128c(c00023b);
					p3.m000a3a("w:original", c0001b6.m0005ef(c00023b));
					p2.m00128d();
				}
				p3.m000709();
			}
			p3.m000a33("w:suppressLineNumbers", p8);
			p3.m000a3e("w:pBdr", new object[]
			{
				"w:top",
				border,
				"w:left",
				border2,
				"w:bottom",
				border3,
				"w:right",
				border4,
				"w:between",
				border5,
				"w:bar",
				border6
			});
			p3.m000a40(p9);
			c0002ac.m0008ad(p10, p3);
			p3.m000a33("w:suppressAutoHyphens", p11);
			p3.m000a33("w:kinsoku", p12);
			p3.m000a33("w:wordWrap", p13);
			p3.m000a33("w:overflowPunct", p14);
			p3.m000a33("w:topLinePunct", p15);
			p3.m000a33("w:autoSpaceDE", p16);
			p3.m000a33("w:autoSpaceDN", p17);
			p3.m000a33("w:bidi", p18);
			p3.m000a33("w:adjustRightInd", p19);
			p3.m000a33("w:snapToGrid", p20);
			p3.m000a37("w:spacing", new object[]
			{
				"w:before",
				obj11,
				"w:beforeAutospacing",
				obj12,
				"w:after",
				obj13,
				"w:afterAutospacing",
				obj14,
				"w:line",
				obj15,
				"w:lineRule",
				text9
			});
			p3.m000a37("w:ind", new object[]
			{
				"w:left",
				obj16,
				"w:right",
				obj17,
				"w:hanging",
				obj18,
				"w:firstLine",
				obj19
			});
			p3.m000a33("w:contextualSpacing", p21);
			p3.m000a33("w:suppressOverlap", p22);
			p3.m000a33("w:jc", p23);
			p3.m000a33("w:textDirection", p24);
			p3.m000a33("w:textAlignment", p25);
			p3.m000a33("w:outlineLvl", p26);
			return true;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x00057E84 File Offset: 0x00056084
		private static void m0008ad(TabStopCollection p0, c000367 p1)
		{
			if (p0 == null || p0.Count == 0)
			{
				return;
			}
			p1.m000708("w:tabs");
			for (int i = 0; i < p0.Count; i++)
			{
				TabStop tabStop = p0[i];
				string text = c0000f8.m000326(tabStop.Leader, true);
				p1.m000a37("w:tab", new object[]
				{
					"w:val",
					c0000f8.m000328(tabStop.Alignment, true),
					"w:leader",
					(text != "none") ? text : null,
					"w:pos",
					tabStop.PositionTwips
				});
			}
			p1.m000709();
		}
	}
}
