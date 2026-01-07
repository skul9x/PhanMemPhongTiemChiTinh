using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS035;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS036
{
	// Token: 0x02000352 RID: 850
	internal class c0000f5
	{
		// Token: 0x06001DF0 RID: 7664 RVA: 0x0009F0B8 File Offset: 0x0009D2B8
		private c0000f5()
		{
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x0009F0C0 File Offset: 0x0009D2C0
		internal static void m0002fd(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("pic"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "blipFill")
					{
						c0000f5.m000301(p0, p1);
						continue;
					}
					if (p0001e == "extLst")
					{
						continue;
					}
					if (p0001e == "nvPicPr")
					{
						c0000f5.m0002fe(p0, p1);
						continue;
					}
					if (p0001e == "spPr")
					{
						c0000f5.m000308(p0, p1);
						continue;
					}
					if (p0001e == "style")
					{
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0009F158 File Offset: 0x0009D358
		private static void m0002fe(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("nvPicPr"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "cNvPicPr")
					{
						c0000f5.m0002ff(p0, p1);
						continue;
					}
					if (p0001e == "cNvPr")
					{
						c0000f5.m000300(p0, p1.p00027b);
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x0009F1C0 File Offset: 0x0009D3C0
		private static void m0002ff(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "preferRelativeResize")
				{
					p1.m000558(827, c0001b6.m0005f1(p0000a.p000158));
				}
			}
			while (p0000a.m000238("cNvPicPr"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "extLst")
					{
						continue;
					}
					if (p0001e2 == "picLocks")
					{
						c0000ee.m0002d0(p0000a, p1.p00027b);
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x0009F258 File Offset: 0x0009D458
		private static void m000300(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "descr"))
					{
						if (!(p0001e == "hidden") && !(p0001e == "id"))
						{
							if (p0001e == "name")
							{
								if (c0001c3.m00064e(p0000a.p000158))
								{
									p1.SetAttr(896, p0000a.p000158);
								}
							}
						}
					}
					else
					{
						p1.SetAttr(4103, p0000a.p000158);
					}
				}
			}
			p0000a.m000880();
			string p0001e2 = p0000a.p0001e3;
			while (p0000a.m000238(p0001e2))
			{
				string p0001e3;
				if ((p0001e3 = p0000a.p0001e3) == null || (!(p0001e3 == "extLst") && !(p0001e3 == "hlinkClick") && !(p0001e3 == "hlinkHover")))
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x0009F340 File Offset: 0x0009D540
		private static void m000301(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && !(p0001e == "dpi") && p0001e == "rotWithShape")
				{
					p1.m000558(442, c0001b6.m0005f1(p0000a.p000158));
				}
			}
			while (p0000a.m000238("blipFill"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "blip")
					{
						c0000f5.m000302(p0, p1);
						continue;
					}
					if (p0001e2 == "srcRect")
					{
						c0000f5.m000307(p0, p1);
						continue;
					}
					if (p0001e2 == "stretch")
					{
						p0000a.m00087d();
						continue;
					}
					if (p0001e2 == "tile")
					{
						p0000a.m00087d();
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x0009F41C File Offset: 0x0009D61C
		private static void m000302(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && !(p0001e == "cstate"))
				{
					if (!(p0001e == "embed"))
					{
						if (p0001e == "link")
						{
							p1.p00027b.SetAttr(4104, p0.m0004a6(p0000a.p000158));
						}
					}
					else
					{
						p1.ImageData.m000bfb(p0.m0004a5(p0000a.p000158));
					}
				}
			}
			while (p0000a.m000238("blip"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "biLevel":
					c0000f5.m000303(p0, p1.p00027b);
					continue;
				case "clrChange":
					c0000f5.m000304(p0, p1.p00027b);
					continue;
				case "duotone":
					c0000f5.m000306(p0, p1.p00027b);
					continue;
				case "grayscl":
					p1.p00027b.SetAttr(317, true);
					continue;
				case "lum":
					c0000f5.m000305(p0, p1.p00027b);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0009F67C File Offset: 0x0009D87C
		private static void m000303(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "thresh")
				{
					c0000f1.m0002de(c000239.m00076c(p0000a.p000158));
				}
			}
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x0009F6C4 File Offset: 0x0009D8C4
		private static void m000304(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			bool flag = true;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "useA")
				{
					flag = c0001b6.m0005f1(p0000a.p000158);
				}
			}
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			while (p0000a.m000238("clrChange"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "clrFrom")
					{
						color = c0000ee.m0002c7(p0000a);
						continue;
					}
					if (p0001e2 == "clrTo")
					{
						color2 = c0000ee.m0002c7(p0000a);
						continue;
					}
				}
				p0000a.m00087d();
			}
			if (flag && !color.IsEmpty && !color2.IsEmpty && color.R == color2.R && color.G == color2.G && color.B == color2.B && color.A != color2.A)
			{
				p1.SetAttr(263, color);
			}
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x0009F7CC File Offset: 0x0009D9CC
		private static void m000305(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "bright"))
					{
						if (p0001e == "contrast")
						{
							p1.SetAttr(264, c0000f1.m0002e4(c000239.m00076c(p0000a.p000158)));
						}
					}
					else
					{
						p1.SetAttr(265, c0000f1.m0002e2(c000239.m00076c(p0000a.p000158)));
					}
				}
			}
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x0009F858 File Offset: 0x0009DA58
		private static void m000306(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			Color empty = Color.Empty;
			Color empty2 = Color.Empty;
			int num = 0;
			while (p0000a.m000238("duotone"))
			{
				Color color = c0000ee.m0002c8(p0000a);
				switch (num)
				{
				default:
					num++;
					break;
				}
			}
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x0009F8A4 File Offset: 0x0009DAA4
		private static void m000307(c0004c1 p0, Shape p1)
		{
			Rectangle rectangle = c0000ee.m0002cf(p0.p0000a5);
			if (rectangle.IsEmpty)
			{
				return;
			}
			p1.m000558(258, c0000f1.m0002e0(rectangle.Left));
			p1.m000558(256, c0000f1.m0002e0(rectangle.Top));
			p1.m000558(259, c0000f1.m0002e0(rectangle.Right));
			p1.m000558(257, c0000f1.m0002e0(rectangle.Bottom));
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x0009F938 File Offset: 0x0009DB38
		private static void m000308(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "bwMode")
				{
					p1.m000558(772, c0000ec.m0002a9(p0000a.p000158));
				}
			}
			while (p0000a.m000238("spPr"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "effectLst":
					p0000a.m00087d();
					continue;
				case "ln":
					c0000f5.m00030a(p0, p1);
					continue;
				case "noFill":
					p1.m000558(443, false);
					continue;
				case "prstGeom":
					p0000a.m00087d();
					continue;
				case "solidFill":
					p1.m000558(385, c0000ee.m0002c7(p0000a));
					continue;
				case "xfrm":
					c0000f5.m000309(p0, p1.p00027b);
					continue;
				case "scene3d":
					p0000a.m00087d();
					continue;
				case "sp3d":
					p0000a.m00087d();
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x0009FAC4 File Offset: 0x0009DCC4
		private static void m000309(c0004c1 p0, c0001be p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			FlipOrientation flipOrientation = FlipOrientation.None;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "flipH"))
					{
						if (!(p0001e == "flipV"))
						{
							if (p0001e == "rot")
							{
								p1.SetAttr(4, c0000f6.m00030f(c000239.m00076c(p0000a.p000158)));
							}
						}
						else if (c0001b6.m0005f1(p0000a.p000158))
						{
							flipOrientation |= FlipOrientation.Vertical;
						}
					}
					else if (c0001b6.m0005f1(p0000a.p000158))
					{
						flipOrientation |= FlipOrientation.Horizontal;
					}
				}
			}
			if (flipOrientation != FlipOrientation.None)
			{
				p1.SetAttr(4096, flipOrientation);
			}
			while (p0000a.m000238("xfrm"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "off")
					{
						c0000ee.m0002cd(p0000a);
						continue;
					}
					if (p0001e2 == "ext")
					{
						c0000ee.m0002ce(p0000a);
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0009FBC4 File Offset: 0x0009DDC4
		private static void m00030a(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			p1.m000558(508, true);
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "align"))
					{
						if (!(p0001e == "cap"))
						{
							if (!(p0001e == "cmpd"))
							{
								if (p0001e == "w")
								{
									p1.m000558(459, c000239.m00076c(p0000a.p000158));
								}
							}
							else
							{
								p1.m000558(461, c0000ec.m0002ab(p0000a.p000158));
							}
						}
						else
						{
							p1.m000558(471, c0000ec.m0002ad(p0000a.p000158));
						}
					}
					else
					{
						p1.m000558(505, c0000ec.m0002af(p0000a.p000158));
					}
				}
			}
			while (p0000a.m000238("ln"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "bevel":
					p1.m000558(470, JoinStyle.Bevel);
					continue;
				case "headEnd":
					c0000f5.m00030c(p0, p1, 464, 467, 466);
					continue;
				case "miter":
					c0000f5.m00030b(p0, p1);
					continue;
				case "noFill":
					p1.m000558(508, false);
					continue;
				case "prstDash":
					p1.m000558(462, c0000ec.m0002bf(p0000a.m000c92()));
					continue;
				case "round":
					p1.m000558(470, JoinStyle.Round);
					continue;
				case "solidFill":
					p1.m000558(448, c0000ee.m0002c7(p0000a));
					continue;
				case "tailEnd":
					c0000f5.m00030c(p0, p1, 465, 469, 468);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x0009FE3C File Offset: 0x0009E03C
		private static void m00030b(c0004c1 p0, Shape p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			p1.m000558(470, JoinStyle.Miter);
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "lim")
				{
					p1.m000558(460, c0000f1.m0002e0(c000239.m00076c(p0000a.p000158)));
				}
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x0009FEA4 File Offset: 0x0009E0A4
		private static void m00030c(c0004c1 p0, Shape p1, int p2, int p3, int p4)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "type"))
					{
						if (!(p0001e == "len"))
						{
							if (p0001e == "w")
							{
								p1.m000558(p4, c0000ec.m0002c1(p0000a.p000158));
							}
						}
						else
						{
							p1.m000558(p3, c0000ec.m0002c3(p0000a.p000158));
						}
					}
					else
					{
						p1.m000558(p2, c0000ec.m0002c5(p0000a.p000158));
					}
				}
			}
		}
	}
}
