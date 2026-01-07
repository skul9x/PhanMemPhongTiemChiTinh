using System;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000338 RID: 824
	internal class c000116
	{
		// Token: 0x06001CBE RID: 7358 RVA: 0x00096B94 File Offset: 0x00094D94
		private c000116()
		{
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00096B9C File Offset: 0x00094D9C
		internal static void m0001eb(c0004c1 p0, c000066 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "tblStyle":
				{
					int num2 = p0.m000c90(p0000a.m000c92(), 11);
					p1.SetAttr(4005, num2);
					continue;
				}
				case "tblpPr":
					c000116.m0001ec(p0000a, p1);
					continue;
				case "tblOverlap":
					if (p0000a.m000c92() == "never")
					{
						p1.SetAttr(4350, false);
						continue;
					}
					continue;
				case "bidiVisual":
					p1.SetAttr(4380, p0000a.m000c94());
					continue;
				case "tblStyleRowBandSize":
					p1.SetAttr(4500, p0000a.m000c93());
					continue;
				case "tblStyleColBandSize":
					p1.SetAttr(4510, p0000a.m000c93());
					continue;
				}
				c000116.m0001ee(p0, p1);
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00096D18 File Offset: 0x00094F18
		private static void m0001ec(c0004c6 p0, c000066 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "leftFromText":
					p1.SetAttr(4210, c000239.m00076c(p0.p000158));
					break;
				case "rightFromText":
					p1.SetAttr(4270, c000239.m00076c(p0.p000158));
					break;
				case "topFromText":
					p1.SetAttr(4220, c000239.m00076c(p0.p000158));
					break;
				case "bottomFromText":
					p1.SetAttr(4280, c000239.m00076c(p0.p000158));
					break;
				case "vertAnchor":
					p1.SetAttr(4160, c0001b3.m00031b(p0.p000158));
					break;
				case "horzAnchor":
					p1.SetAttr(4150, c0001b3.m000319(p0.p000158));
					break;
				case "tblpXSpec":
					p1.SetAttr(4180, c0001b3.m000317(p0.p000158));
					break;
				case "tblpX":
					p1.SetAttr(4170, c000239.m00076c(p0.p000158));
					break;
				case "tblpYSpec":
					p1.SetAttr(4200, c0001b3.m000315(p0.p000158));
					break;
				case "tblpY":
					p1.SetAttr(4190, c000239.m00076c(p0.p000158));
					break;
				}
			}
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00096F4C File Offset: 0x0009514C
		internal static void m0001ed(c0004c1 p0, c000066 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("tblPrEx"))
			{
				c000116.m0001ee(p0, p1);
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00096F78 File Offset: 0x00095178
		private static void m0001ee(c0004c1 p0, c000066 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			switch (p0001e = p0000a.p0001e3)
			{
			case "tblW":
				p1.SetAttr(4230, p0000a.m000c99());
				return;
			case "jc":
				p1.SetAttr(4010, c00010e.m00036a(p0000a.m000c92()));
				return;
			case "tblCellSpacing":
				p1.SetAttr(4290, p0000a.m000c98());
				return;
			case "tblInd":
				p1.SetAttr(4340, p0000a.m000c98());
				return;
			case "tblBorders":
				c000116.m0001ef(p0000a, p1);
				return;
			case "shd":
				p1.SetAttr(4330, p0000a.m000c97());
				return;
			case "tblLayout":
				c000116.m0001f0(p0000a, p1);
				return;
			case "tblCellMar":
				c000116.m0001f1(p0000a, p1);
				return;
			case "tblLook":
				p1.SetAttr(4140, (enum000067)c0001b6.m0005f6(p0000a.m000c92()));
				return;
			case "tblPrChange":
			case "tblPrExChange":
				c0000fa.m00023f(p0, p1);
				return;
			}
			p0000a.m00087d();
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00097134 File Offset: 0x00095334
		private static void m0001ef(c0004c6 p0, c000066 p1)
		{
			while (p0.m000238("tblBorders"))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "top":
					p1.SetAttr(4050, p0.m00058f());
					continue;
				case "left":
					p1.SetAttr(4060, p0.m00058f());
					continue;
				case "bottom":
					p1.SetAttr(4070, p0.m00058f());
					continue;
				case "right":
					p1.SetAttr(4080, p0.m00058f());
					continue;
				case "insideH":
					p1.SetAttr(4090, p0.m00058f());
					continue;
				case "insideV":
					p1.SetAttr(4100, p0.m00058f());
					continue;
				}
				p0.m00087d();
			}
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00097270 File Offset: 0x00095470
		private static void m0001f0(c0004c6 p0, c000066 p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "type" && p0.p000158 == "fixed")
				{
					p1.SetAttr(4240, false);
				}
			}
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000972C4 File Offset: 0x000954C4
		private static void m0001f1(c0004c6 p0, c000066 p1)
		{
			while (p0.m000238("tblCellMar"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "top")
					{
						p1.SetAttr(4300, p0.m000c98());
						continue;
					}
					if (p0001e == "left")
					{
						p1.SetAttr(4020, p0.m000c98());
						continue;
					}
					if (p0001e == "bottom")
					{
						p1.SetAttr(4310, p0.m000c98());
						continue;
					}
					if (p0001e == "right")
					{
						p1.SetAttr(4320, p0.m000c98());
						continue;
					}
				}
				p0.m00087d();
			}
		}
	}
}
