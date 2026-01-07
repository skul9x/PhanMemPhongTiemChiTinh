using System;
using System.Collections.Generic;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200021C RID: 540
	internal class c000130
	{
		// Token: 0x060012C1 RID: 4801 RVA: 0x0004B678 File Offset: 0x00049878
		private c000130()
		{
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0004B680 File Offset: 0x00049880
		internal static void m00001a(c0000d6 p0, c000166 p1)
		{
			c0000dc p00008b = p0.p00008b;
			c0001be c0001be = new c0001be();
			string text = null;
			string p2 = null;
			VerticalAlignment verticalAlignment = VerticalAlignment.None;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m0001ef(p00008b, p1.p000452) && !c0000d6.m0001f1(p00008b, p1.p0000af) && !c0000d6.m000255(p00008b, p1.p00057e) && (p0001e = p00008b.p0001e3) != null)
				{
					if (c000341.f0012bc == null)
					{
						c000341.f0012bc = new Dictionary<string, int>(29)
						{
							{
								"wrap",
								0
							},
							{
								"horizontal-pos",
								1
							},
							{
								"horizontal-rel",
								2
							},
							{
								"vertical-pos",
								3
							},
							{
								"vertical-rel",
								4
							},
							{
								"stroke-width",
								5
							},
							{
								"stroke-color",
								6
							},
							{
								"stroke-opacity",
								7
							},
							{
								"shadow-color",
								8
							},
							{
								"shadow",
								9
							},
							{
								"shadow-opacity",
								10
							},
							{
								"shadow-offset-x",
								11
							},
							{
								"shadow-offset-y",
								12
							},
							{
								"run-through",
								13
							},
							{
								"stroke",
								14
							},
							{
								"stroke-dash",
								15
							},
							{
								"marker-start",
								16
							},
							{
								"marker-end",
								17
							},
							{
								"background-color",
								18
							},
							{
								"fill-color",
								19
							},
							{
								"secondary-fill-color",
								20
							},
							{
								"fill",
								21
							},
							{
								"background-transparency",
								22
							},
							{
								"opacity",
								23
							},
							{
								"stroke-dash-names",
								24
							},
							{
								"marker-start-width",
								25
							},
							{
								"marker-end-width",
								26
							},
							{
								"marker-start-center",
								27
							},
							{
								"marker-end-center",
								28
							}
						};
					}
					int num;
					if (c000341.f0012bc.TryGetValue(p0001e, out num))
					{
						switch (num)
						{
						case 0:
							c0001be.SetAttr(4097, c000159.m00043f(p00008b.p000158));
							c0001be.SetAttr(4098, c000159.m000440(p00008b.p000158));
							break;
						case 1:
							c0001be.SetAttr(911, c000159.m000450(p00008b.p000158));
							break;
						case 2:
							c0001be.SetAttr(912, c000159.m00044e(p00008b.p000158));
							break;
						case 3:
							verticalAlignment = c000159.m00044a(p00008b.p000158);
							break;
						case 4:
							c0001be.SetAttr(914, c000159.m000448(p00008b.p000158));
							break;
						case 5:
							c0001be.SetAttr(459, c000158.m000410(p00008b.p000158));
							break;
						case 6:
							c0001be.SetAttr(448, c000158.m000421(p00008b.p000158));
							break;
						case 7:
							c0001be.SetAttr(449, c000158.m000422(p00008b.p000158));
							break;
						case 8:
							c0001be.SetAttr(513, c000158.m000421(p00008b.p000158));
							break;
						case 9:
							if (p00008b.p000158 == "visible")
							{
								c0001be.SetAttr(574, true);
							}
							break;
						case 10:
							c0001be.SetAttr(516, c000158.m000422(p00008b.p000158));
							break;
						case 11:
							c0001be.SetAttr(517, c000158.m000410(p00008b.p000158));
							break;
						case 12:
							c0001be.SetAttr(518, c000158.m000410(p00008b.p000158));
							break;
						case 13:
							c0001be.SetAttr(954, p00008b.p000158 == "background");
							break;
						case 14:
							text = p00008b.p000158;
							break;
						case 15:
							p2 = p00008b.p000158;
							break;
						case 16:
							c000159.m000432(p0, p00008b.p000158, c0001be, true);
							break;
						case 17:
							c000159.m000432(p0, p00008b.p000158, c0001be, false);
							break;
						case 18:
						case 19:
							c0001be.SetAttr(385, c000158.m000421(p00008b.p000158));
							break;
						case 20:
							c0001be.SetAttr(387, c000158.m000421(p00008b.p000158));
							break;
						case 21:
							if (p00008b.p000158 == "none")
							{
								c0001be.SetAttr(443, false);
							}
							else
							{
								c0001be.SetAttr(384, c000159.m000435(p00008b.p000158));
							}
							break;
						case 22:
							c0001be.SetAttr(386, c000158.m000423(p00008b.p000158));
							break;
						case 23:
							c0001be.SetAttr(386, c000158.m000422(p00008b.p000158));
							break;
						}
					}
				}
			}
			object obj = c0001be.m0006ed(914);
			if (obj != null && (RelativeVerticalPosition)obj != RelativeVerticalPosition.Line)
			{
				c0001be.SetAttr(913, verticalAlignment);
			}
			c000157 p3 = p0.p00008c.get_p000013(p2, null, false, false) as c000157;
			DashStyle dashStyle = c000159.m000431(text, p3);
			if (dashStyle != DashStyle.Solid && dashStyle != DashStyle.Solid)
			{
				c0001be.SetAttr(462, dashStyle);
			}
			if (text == "none")
			{
				c0001be.SetAttr(508, false);
			}
			c000130.m00039e(c0001be, p1);
			if (c0001be.p000006 > 0)
			{
				p1.p00027b = c0001be;
			}
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0004BC84 File Offset: 0x00049E84
		private static void m00039e(c0001be p0, c00015e p1)
		{
			c000150 p2 = p1.p000452;
			c00014f p00057e = p1.p00057e;
			c00015d p0000af = p1.p0000af;
			if (p2.p0000c4 != null || p00057e.p0000c0 != 0.0)
			{
				p0.SetAttr(4106, c00016f.m00049b(p2.p0000c4, p00057e.p0000c0));
			}
			p0.SetAttr(901, c00026e.m00080b(p0000af.p0000dc.p0000c8));
			if (p2.p0000c5 != null || p00057e.p0000c1 != 0.0)
			{
				p0.SetAttr(4108, c00016f.m00049b(p2.p0000c5, p00057e.p0000c1));
			}
			p0.SetAttr(903, c00026e.m00080b(p0000af.p0000dc.p0000c9));
			if (p2.p0000c6 != null || p00057e.p0000c2 != 0.0)
			{
				p0.SetAttr(4107, c00016f.m00049b(p2.p0000c6, p00057e.p0000c2));
			}
			p0.SetAttr(900, c00026e.m00080b(p0000af.p0000db.p0000d7));
			if (p2.p0000c7 != null || p00057e.p0000c3 != 0.0)
			{
				p0.SetAttr(4109, c00016f.m00049b(p2.p0000c7, p00057e.p0000c3));
			}
			p0.SetAttr(902, c00026e.m00080b(p0000af.p0000db.p0000d8));
		}
	}
}
