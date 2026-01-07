using System;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FB RID: 763
	internal class c0000c7
	{
		// Token: 0x06001B0B RID: 6923 RVA: 0x00082B20 File Offset: 0x00080D20
		private c0000c7()
		{
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00082B28 File Offset: 0x00080D28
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
				case "hmerge":
				{
					string text = p0000a.m000c92();
					if (text == null)
					{
						text = "continue";
					}
					p1.SetAttr(3040, c0000bd.m0001e6(text));
					continue;
				}
				case "vmerge":
				{
					string text2 = p0000a.m000c92();
					if (text2 == null)
					{
						text2 = "continue";
					}
					p1.SetAttr(3030, c0000bd.m0001e6(text2));
					continue;
				}
				case "tcBorders":
					c0000c7.m0001ef(p1, p0000a);
					continue;
				case "shd":
					p1.SetAttr(3170, p0000a.m000c97());
					continue;
				case "noWrap":
					p1.SetAttr(3180, !p0000a.m000c94());
					continue;
				case "tcMar":
					c0000c7.m0001f1(p1, p0000a);
					continue;
				case "textFlow":
					p1.SetAttr(3050, c0001b3.m0005ec(p0000a.m000c92()));
					continue;
				case "tcFitText":
					p1.SetAttr(3190, p0000a.m000c94());
					continue;
				case "vAlign":
					p1.SetAttr(3060, c0000bd.m0001e4(p0000a.m000c92()));
					continue;
				case "annotation":
					c0000d2.m00023e(p1, p0);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x00082E14 File Offset: 0x00081014
		private static void m0001ef(c000068 p0, c0004c6 p1)
		{
			while (p1.m000238("tcBorders"))
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "top":
					p0.SetAttr(3110, p1.m00058f());
					continue;
				case "left":
					p0.SetAttr(3120, p1.m00058f());
					continue;
				case "bottom":
					p0.SetAttr(3130, p1.m00058f());
					continue;
				case "right":
					p0.SetAttr(3140, p1.m00058f());
					continue;
				case "tl2br":
					p0.SetAttr(3150, p1.m00058f());
					continue;
				case "tr2bl":
					p0.SetAttr(3160, p1.m00058f());
					continue;
				case "insideH":
					p0.SetAttr(3200, p1.m00058f());
					continue;
				case "insideV":
					p0.SetAttr(3210, p1.m00058f());
					continue;
				}
				p1.m00087d();
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00082F9C File Offset: 0x0008119C
		private static void m0001f1(c000068 p0, c0004c6 p1)
		{
			while (p1.m000238("tcMar"))
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (p0001e == "top")
					{
						p0.SetAttr(3070, p1.m000c98());
						continue;
					}
					if (p0001e == "left")
					{
						p0.SetAttr(3090, p1.m000c98());
						continue;
					}
					if (p0001e == "bottom")
					{
						p0.SetAttr(3080, p1.m000c98());
						continue;
					}
					if (p0001e == "right")
					{
						p0.SetAttr(3100, p1.m000c98());
						continue;
					}
				}
				p1.m00087d();
			}
		}
	}
}
