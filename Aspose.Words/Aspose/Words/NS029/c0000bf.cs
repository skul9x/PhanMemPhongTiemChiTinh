using System;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F4 RID: 756
	internal class c0000bf
	{
		// Token: 0x06001AE9 RID: 6889 RVA: 0x00080ECC File Offset: 0x0007F0CC
		private c0000bf()
		{
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x00080ED4 File Offset: 0x0007F0D4
		internal static void m0001eb(c000066 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "tblStyle":
				{
					int num2 = p1.m000c90(p0000a.m000c92(), 11);
					p0.SetAttr(4005, num2);
					continue;
				}
				case "tblpPr":
					c0000bf.m0001ec(p0, p0000a);
					continue;
				case "tblOverlap":
					if (p0000a.m000c92() == "Never")
					{
						p0.SetAttr(4350, false);
						continue;
					}
					continue;
				case "tblRtl":
					p0000a.m00087d();
					continue;
				case "bidiVisual":
					p0.SetAttr(4380, p0000a.m000c94());
					continue;
				case "tblStyleRowBandSize":
					p0.SetAttr(4500, p0000a.m000c93());
					continue;
				case "tblStyleColBandSize":
					p0.SetAttr(4510, p0000a.m000c93());
					continue;
				}
				c0000bf.m0001ee(p0, p1);
			}
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x00081068 File Offset: 0x0007F268
		private static void m0001ec(c000066 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "leftFromText":
					p0.SetAttr(4210, c000239.m00076c(p1.p000158));
					break;
				case "rightFromText":
					p0.SetAttr(4270, c000239.m00076c(p1.p000158));
					break;
				case "topFromText":
					p0.SetAttr(4220, c000239.m00076c(p1.p000158));
					break;
				case "bottomFromText":
					p0.SetAttr(4280, c000239.m00076c(p1.p000158));
					break;
				case "vertAnchor":
					p0.SetAttr(4160, c0001b3.m00031b(p1.p000158));
					break;
				case "horzAnchor":
					p0.SetAttr(4150, c0001b3.m000319(p1.p000158));
					break;
				case "tblpXSpec":
					p0.SetAttr(4180, c0001b3.m000317(p1.p000158));
					break;
				case "tblpX":
					p0.SetAttr(4170, c000239.m00076c(p1.p000158));
					break;
				case "tblpYSpec":
					p0.SetAttr(4200, c0001b3.m000315(p1.p000158));
					break;
				case "tblpY":
					p0.SetAttr(4190, c000239.m00076c(p1.p000158));
					break;
				}
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x0008129C File Offset: 0x0007F49C
		internal static void m0001ed(c000066 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			while (p0000a.m000238("tblPrEx"))
			{
				c0000bf.m0001ee(p0, p1);
			}
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000812C8 File Offset: 0x0007F4C8
		private static void m0001ee(c000066 p0, c0004c1 p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			string p0001e;
			switch (p0001e = p0000a.p0001e3)
			{
			case "tblW":
				p0.SetAttr(4230, p0000a.m000c99());
				return;
			case "jc":
				p0.SetAttr(4010, c0000bd.m0001e2(p0000a.m000c92()));
				return;
			case "tblCellSpacing":
				p0.SetAttr(4290, p0000a.m000c98());
				return;
			case "tblInd":
				p0.SetAttr(4340, p0000a.m000c98());
				return;
			case "tblBorders":
				c0000bf.m0001ef(p0, p0000a);
				return;
			case "shd":
				p0.SetAttr(4330, p0000a.m000c97());
				return;
			case "tblLayout":
				c0000bf.m0001f0(p0, p0000a);
				return;
			case "tblCellMar":
				c0000bf.m0001f1(p0, p0000a);
				return;
			case "tblLook":
				p0.SetAttr(4140, (enum000067)c0001b6.m0005f6(p0000a.m000c92()));
				return;
			case "annotation":
				c0000d2.m00023f(p0, p1);
				return;
			}
			p0000a.m00087d();
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x00081474 File Offset: 0x0007F674
		private static void m0001ef(c000066 p0, c0004c6 p1)
		{
			while (p1.m000238("tblBorders"))
			{
				string p0001e;
				switch (p0001e = p1.p0001e3)
				{
				case "top":
					p0.SetAttr(4050, p1.m00058f());
					continue;
				case "left":
					p0.SetAttr(4060, p1.m00058f());
					continue;
				case "bottom":
					p0.SetAttr(4070, p1.m00058f());
					continue;
				case "right":
					p0.SetAttr(4080, p1.m00058f());
					continue;
				case "insideH":
					p0.SetAttr(4090, p1.m00058f());
					continue;
				case "insideV":
					p0.SetAttr(4100, p1.m00058f());
					continue;
				}
				p1.m00087d();
			}
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000815B0 File Offset: 0x0007F7B0
		private static void m0001f0(c000066 p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null && p0001e == "type" && p1.p000158 == "Fixed")
				{
					p0.SetAttr(4240, false);
				}
			}
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x00081604 File Offset: 0x0007F804
		private static void m0001f1(c000066 p0, c0004c6 p1)
		{
			while (p1.m000238("tblCellMar"))
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (p0001e == "top")
					{
						p0.SetAttr(4300, p1.m000c98());
						continue;
					}
					if (p0001e == "left")
					{
						p0.SetAttr(4020, p1.m000c98());
						continue;
					}
					if (p0001e == "bottom")
					{
						p0.SetAttr(4310, p1.m000c98());
						continue;
					}
					if (p0001e == "right")
					{
						p0.SetAttr(4320, p1.m000c98());
						continue;
					}
				}
				p1.m00087d();
			}
		}
	}
}
