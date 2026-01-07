using System;
using System.Collections.Generic;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000216 RID: 534
	internal class c00012a
	{
		// Token: 0x060012A2 RID: 4770 RVA: 0x0004A854 File Offset: 0x00048A54
		private c00012a()
		{
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0004A85C File Offset: 0x00048A5C
		internal static void m00001a(c0000d6 p0, c00015e p1)
		{
			c00028a c00028a = new c00028a();
			c00012a.m00039d(p0, p1, c00028a);
			c00012a.m0003a0(p0, p1, c00028a);
			if (c00028a.p000006 > 0)
			{
				if (p1.p00017d == null)
				{
					p1.p00017d = c00028a;
					return;
				}
				c00028a.m0006ef(p1.p00017d);
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0004A8A4 File Offset: 0x00048AA4
		private static void m00039d(c0000d6 p0, c00015e p1, c00028a p2)
		{
			c0000dc p00008b = p0.p00008b;
			bool p3 = false;
			int num = 0;
			int num2 = 0;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m000254(p00008b, p1, p2) && !c0000d6.m0001f1(p00008b, p1.p0000af) && !c0000d6.m0001ef(p00008b, p1.p000452) && !c0000d6.m000255(p00008b, p1.p00057e) && (p0001e = p00008b.p0001e3) != null)
				{
					if (c000341.f00133d == null)
					{
						c000341.f00133d = new Dictionary<string, int>(18)
						{
							{
								"master-page-name",
								0
							},
							{
								"text-align",
								1
							},
							{
								"writing-mode",
								2
							},
							{
								"text-indent",
								3
							},
							{
								"line-height",
								4
							},
							{
								"line-height-at-least",
								5
							},
							{
								"keep-together",
								6
							},
							{
								"keep-with-next",
								7
							},
							{
								"background-color",
								8
							},
							{
								"text-autospace",
								9
							},
							{
								"punctuation-wrap",
								10
							},
							{
								"vertical-align",
								11
							},
							{
								"snap-to-layout-grid",
								12
							},
							{
								"hyphenation-ladder-count",
								13
							},
							{
								"tab-stop-distance",
								14
							},
							{
								"shadow",
								15
							},
							{
								"widows",
								16
							},
							{
								"orphans",
								17
							}
						};
					}
					int num3;
					if (c000341.f00133d.TryGetValue(p0001e, out num3))
					{
						switch (num3)
						{
						case 0:
							if (!c0001c3.m00064e(p1.p0000d5))
							{
								p1.p0000d5 = c000158.m00042b(p00008b.p000158);
							}
							break;
						case 1:
							p2.p0005cb = c000159.m000460(p00008b.p000158);
							break;
						case 2:
							if (p00008b.p000158 == "rl-tb")
							{
								p2.m0006a7(1560, true);
							}
							break;
						case 3:
							p2.p0005d4 = c000158.m000404(p00008b.p000158);
							break;
						case 4:
							if (p00008b.p000158 != "normal")
							{
								p2.m0006a7(1180, c000158.m00040c(p00008b.p000158));
								if (p00008b.p000158.EndsWith("%"))
								{
									p2.m0006a7(1190, LineSpacingRule.Multiple);
								}
							}
							break;
						case 5:
							p2.m0006a7(1190, LineSpacingRule.AtLeast);
							p2.m0006a7(1180, c000158.m000404(p00008b.p000158));
							break;
						case 6:
							if (p00008b.p000158 == "always")
							{
								p2.m0006a7(1040, true);
							}
							break;
						case 7:
							if (p00008b.p000158 == "always")
							{
								p2.m0006a7(1050, true);
							}
							break;
						case 8:
							if (p00008b.p000158 != "transparent")
							{
								p2.m0006a7(1460, c000158.m000415(p00008b.p000158, (Shading)p2.m0006a3(1460)));
							}
							break;
						case 9:
							p2.m0006a7(1240, p00008b.p000158 == "ideograph-alpha");
							break;
						case 10:
							if (p00008b.p000158 == "simple")
							{
								p2.m0006a7(1090, false);
							}
							break;
						case 11:
						{
							enum00028c enum00028c = c000159.m00044c(p00008b.p000158);
							if (enum00028c != enum00028c.f0000e8)
							{
								p2.m0006a7(1510, enum00028c);
							}
							break;
						}
						case 12:
							if (p00008b.p000158 == "true")
							{
								p2.m0006a7(1260, true);
							}
							break;
						case 13:
							if (p00008b.p000158 == "no-limit")
							{
								p2.m0006a7(1410, true);
							}
							break;
						case 14:
							if (p1.p0000a1 == null)
							{
								p0.p00001f.p000619.f0009c0 = c000158.m000404(p00008b.p000158);
							}
							break;
						case 15:
							if (p00008b.p000158 != "none")
							{
								p3 = (c000158.m000404(p00008b.p000158.Split(new char[]
								{
									' '
								})[1]) > 0);
							}
							break;
						case 16:
							num = int.Parse(p00008b.p000158);
							break;
						case 17:
							num2 = int.Parse(p00008b.p000158);
							break;
						}
					}
				}
			}
			if (p1.p0000a1 == null || p1.p0000a1 == "Standard")
			{
				if (num < 2 || num2 < 2)
				{
					p0.p00001f.p000619.f0009fa = false;
				}
				else if (num == 2 && num2 == 2)
				{
					p0.p00001f.p000619.f0009fa = true;
				}
			}
			c00012a.m00039e(p2, p1, p3);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0004ADC0 File Offset: 0x00048FC0
		private static void m00039e(c00028a p0, c00015e p1, bool p2)
		{
			c000150 p3 = p1.p000452;
			c00014f p00057e = p1.p00057e;
			c00015d p0000af = p1.p0000af;
			if (p3.p0000c4 != null || p00057e.p0000c0 != 0.0)
			{
				p0.m0006a7(1350, c00012a.m00039f(p3.p0000c4, p00057e.p0000c0, p2));
			}
			if (p0000af.p0000dc.p0000ca)
			{
				p0.m0006a7(1200, p0000af.p0000dc.p0000c8);
			}
			if (p3.p0000c5 != null || p00057e.p0000c1 != 0.0)
			{
				p0.m0006a7(1370, c00012a.m00039f(p3.p0000c5, p00057e.p0000c1, p2));
			}
			if (p0000af.p0000dc.p0000cb)
			{
				p0.m0006a7(1220, p0000af.p0000dc.p0000c9);
			}
			if (p3.p0000c6 != null || p00057e.p0000c2 != 0.0)
			{
				p0.m0006a7(1360, c00012a.m00039f(p3.p0000c6, p00057e.p0000c2, p2));
			}
			if (p0000af.p0000db.p0000d9)
			{
				p0.m0006a7(1160, p0000af.p0000db.p0000d7);
			}
			if (p3.p0000c7 != null || p00057e.p0000c3 != 0.0)
			{
				p0.m0006a7(1380, c00012a.m00039f(p3.p0000c7, p00057e.p0000c3, p2));
			}
			if (p0000af.p0000db.p0000da)
			{
				p0.m0006a7(1150, p0000af.p0000db.p0000d8);
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0004AF5C File Offset: 0x0004915C
		private static Border m00039f(c00016f p0, double p1, bool p2)
		{
			Border border = c00016f.m00049b(p0, p1);
			border.Shadow = p2;
			return border;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0004AF7C File Offset: 0x0004917C
		private static void m0003a0(c0000d6 p0, c00015e p1, c00028a p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("paragraph-properties"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "tab-stops")
					{
						p2.m0006a7(1140, c00012a.m0003a1(p0, p1.p0000af.p0000db.p0000d7));
						continue;
					}
					if (p0001e == "drop-cap")
					{
						c00012a.m0003a3(p0, p2, p1);
						continue;
					}
					if (p0001e == "background-image")
					{
						c00012a.m0003a4(p0, p1);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0004B014 File Offset: 0x00049214
		private static TabStopCollection m0003a1(c0000d6 p0, int p1)
		{
			TabStopCollection tabStopCollection = new TabStopCollection();
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("tab-stops"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "tab-stop")
				{
					tabStopCollection.Add(c00012a.m0003a2(p0, p1));
				}
				else
				{
					p00008b.m00087d();
				}
			}
			return tabStopCollection;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0004B06C File Offset: 0x0004926C
		private static TabStop m0003a2(c0000d6 p0, int p1)
		{
			TabStop tabStop = new TabStop();
			c0000dc p00008b = p0.p00008b;
			string p2 = "";
			string text = "";
			string p3 = "";
			string p4 = "";
			while (p00008b.m000881())
			{
				string p0001e;
				switch (p0001e = p00008b.p0001e3)
				{
				case "type":
					p3 = p00008b.p000158;
					break;
				case "leader-style":
					p2 = p00008b.p000158;
					break;
				case "leader-text":
					text = p00008b.p000158;
					break;
				case "char":
					p4 = p00008b.p000158;
					break;
				case "position":
					tabStop.PositionTwips = c000158.m000404(p00008b.p000158) + p1;
					break;
				}
			}
			if (c0001c3.m00064e(p2) || c0001c3.m00064e(text))
			{
				tabStop.Leader = c000159.m00045c(p2, text);
			}
			tabStop.Alignment = c000159.m00045b(p3, p4);
			return tabStop;
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0004B1E8 File Offset: 0x000493E8
		private static void m0003a3(c0000d6 p0, c00028a p1, c00015e p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "lines"))
					{
						if (!(p0001e == "distance"))
						{
							if (!(p0001e == "length") && !(p0001e == "style-name"))
							{
							}
						}
						else
						{
							p1.m0006a7(1500, c000158.m000404(p00008b.p000158));
						}
					}
					else
					{
						p1.p00032a = int.Parse(p00008b.p000158);
					}
				}
			}
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0004B27C File Offset: 0x0004947C
		private static void m0003a4(c0000d6 p0, c00015e p1)
		{
		}
	}
}
