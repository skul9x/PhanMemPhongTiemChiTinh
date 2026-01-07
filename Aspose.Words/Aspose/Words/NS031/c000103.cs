using System;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS031
{
	// Token: 0x02000329 RID: 809
	internal class c000103
	{
		// Token: 0x06001C6D RID: 7277 RVA: 0x000925B8 File Offset: 0x000907B8
		private c000103()
		{
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000925C0 File Offset: 0x000907C0
		internal static void m00001a(c0004c1 p0, c000068 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			p1.SetAttr(3180, true);
			p1.SetAttr(3190, false);
			p1.SetAttr(3040, CellMerge.None);
			p1.SetAttr(3030, CellMerge.None);
			p1.SetAttr(3060, CellVerticalAlignment.Top);
			p1.SetAttr(3050, TextOrientation.Horizontal);
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "cnfStyle":
					p0000a.m00087d();
					continue;
				case "tcW":
					p1.SetAttr(3020, p0000a.m000c99());
					continue;
				case "gridSpan":
					p1.f001f97 = p0000a.m000c93();
					continue;
				case "hMerge":
				{
					string text = p0000a.m000c92();
					if (text == null)
					{
						text = "continue";
					}
					p1.SetAttr(3040, c00010e.m00036e(text));
					continue;
				}
				case "vMerge":
				{
					string text2 = p0000a.m000c92();
					if (text2 == null)
					{
						text2 = "continue";
					}
					p1.SetAttr(3030, c00010e.m00036e(text2));
					continue;
				}
				case "tcBorders":
					c000103.m0001ef(p0000a, p1);
					continue;
				case "shd":
					p1.SetAttr(3170, p0000a.m000c97());
					continue;
				case "noWrap":
					p1.SetAttr(3180, !p0000a.m000c94());
					continue;
				case "tcMar":
					c000103.m0001f1(p0000a, p1);
					continue;
				case "textDirection":
					p1.SetAttr(3050, c0001b3.m0005ec(p0000a.m000c92()));
					continue;
				case "tcFitText":
					p1.SetAttr(3190, p0000a.m000c94());
					continue;
				case "vAlign":
					p1.SetAttr(3060, c00010e.m00036c(p0000a.m000c92()));
					continue;
				case "tcPrChange":
					c0000fa.m00023e(p0, p1);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000928AC File Offset: 0x00090AAC
		private static void m0001ef(c0004c6 p0, c000068 p1)
		{
			while (p0.m000238("tcBorders"))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "top":
					p1.SetAttr(3110, p0.m00058f());
					continue;
				case "left":
					p1.SetAttr(3120, p0.m00058f());
					continue;
				case "bottom":
					p1.SetAttr(3130, p0.m00058f());
					continue;
				case "right":
					p1.SetAttr(3140, p0.m00058f());
					continue;
				case "tl2br":
					p1.SetAttr(3150, p0.m00058f());
					continue;
				case "tr2bl":
					p1.SetAttr(3160, p0.m00058f());
					continue;
				case "insideH":
					p1.SetAttr(3200, p0.m00058f());
					continue;
				case "insideV":
					p1.SetAttr(3210, p0.m00058f());
					continue;
				}
				p0.m00087d();
			}
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00092A34 File Offset: 0x00090C34
		private static void m0001f1(c0004c6 p0, c000068 p1)
		{
			while (p0.m000238("tcMar"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "top")
					{
						p1.SetAttr(3070, p0.m000c98());
						continue;
					}
					if (p0001e == "left")
					{
						p1.SetAttr(3090, p0.m000c98());
						continue;
					}
					if (p0001e == "bottom")
					{
						p1.SetAttr(3080, p0.m000c98());
						continue;
					}
					if (p0001e == "right")
					{
						p1.SetAttr(3100, p0.m000c98());
						continue;
					}
				}
				p0.m00087d();
			}
		}
	}
}
