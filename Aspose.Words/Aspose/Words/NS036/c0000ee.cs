using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS035;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS036
{
	// Token: 0x02000350 RID: 848
	internal class c0000ee
	{
		// Token: 0x06001DD6 RID: 7638 RVA: 0x0009D9C8 File Offset: 0x0009BBC8
		private c0000ee()
		{
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x0009D9D0 File Offset: 0x0009BBD0
		internal static Color m0002c7(c0004c6 p0)
		{
			string p0001e = p0.p0001e3;
			if (!p0.m000238(p0001e))
			{
				return Color.Empty;
			}
			return c0000ee.m0002c8(p0);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x0009D9FC File Offset: 0x0009BBFC
		internal static Color m0002c8(c0004c6 p0)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "prstClr")
				{
					return c0000ee.m0002c9(p0);
				}
				if (p0001e == "schemeClr")
				{
					return c0000ee.m0002ca(p0);
				}
				if (p0001e == "srgbClr")
				{
					return c0000ee.m0002cb(p0);
				}
			}
			p0.m00087d();
			return Color.Empty;
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x0009DA5C File Offset: 0x0009BC5C
		private static Color m0002c9(c0004c6 p0)
		{
			Color p = Color.Empty;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "val")
				{
					p = c0000ec.m0002bb(p0.p000158);
				}
			}
			return c0000ee.m0002cc(p0, p);
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x0009DAA4 File Offset: 0x0009BCA4
		private static Color m0002ca(c0004c6 p0)
		{
			Color empty = Color.Empty;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "val")
				{
					c0000ec.m0002bd(p0.p000158);
					empty = Color.Empty;
				}
			}
			return c0000ee.m0002cc(p0, empty);
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x0009DAF4 File Offset: 0x0009BCF4
		private static Color m0002cb(c0004c6 p0)
		{
			Color p = Color.Empty;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "val")
				{
					p = c0001b6.m0005fa(p0.p000158);
				}
			}
			return c0000ee.m0002cc(p0, p);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0009DB3C File Offset: 0x0009BD3C
		private static Color m0002cc(c0004c6 p0, Color p1)
		{
			p0.m000880();
			string p0001e = p0.p0001e3;
			while (p0.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = p0.p0001e3) != null)
				{
					if (p0001e2 == "alpha")
					{
						double num = c0000f1.m0002de(c000239.m00076c(p0.m000c92()));
						int alpha = c0001c3.m00065f((double)p1.A * num);
						p1 = Color.FromArgb(alpha, p1);
						continue;
					}
					if (p0001e2 == "tint")
					{
						c0000f1.m0002de(c000239.m00076c(p0.m000c92()));
						continue;
					}
					if (p0001e2 == "satMod")
					{
						c0000f1.m0002de(c000239.m00076c(p0.m000c92()));
						continue;
					}
					if (p0001e2 == "shade")
					{
						p0.m00087d();
						continue;
					}
				}
				p0.m00087d();
			}
			return p1;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x0009DC0C File Offset: 0x0009BE0C
		internal static Point m0002cd(c0004c6 p0)
		{
			Point result = default(Point);
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "x"))
					{
						if (p0001e == "y")
						{
							result.Y = c000239.m00076c(p0.p000158);
						}
					}
					else
					{
						result.X = c000239.m00076c(p0.p000158);
					}
				}
			}
			return result;
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x0009DC78 File Offset: 0x0009BE78
		internal static Size m0002ce(c0004c6 p0)
		{
			Size result = default(Size);
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "cx"))
					{
						if (p0001e == "cy")
						{
							result.Height = c000239.m00076c(p0.p000158);
						}
					}
					else
					{
						result.Width = c000239.m00076c(p0.p000158);
					}
				}
			}
			return result;
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x0009DCE4 File Offset: 0x0009BEE4
		internal static Rectangle m0002cf(c0004c6 p0)
		{
			int left = 0;
			int top = 0;
			int right = 0;
			int bottom = 0;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "l"))
					{
						if (!(p0001e == "t"))
						{
							if (!(p0001e == "r"))
							{
								if (p0001e == "b")
								{
									bottom = c000239.m00076c(p0.p000158);
								}
							}
							else
							{
								right = c000239.m00076c(p0.p000158);
							}
						}
						else
						{
							top = c000239.m00076c(p0.p000158);
						}
					}
					else
					{
						left = c000239.m00076c(p0.p000158);
					}
				}
			}
			return Rectangle.FromLTRB(left, top, right, bottom);
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x0009DD90 File Offset: 0x0009BF90
		internal static void m0002d0(c0004c6 p0, c0001be p1)
		{
			while (p0.m000881())
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "noAdjustHandles":
					p1.SetAttr(126, c0001b6.m0005f1(p0.p000158));
					break;
				case "noChangeArrowheads":
					p1.SetAttr(4140, c0001b6.m0005f1(p0.p000158));
					break;
				case "noChangeAspect":
					p1.SetAttr(120, c0001b6.m0005f1(p0.p000158));
					break;
				case "noDrilldown":
					p1.SetAttr(4142, c0001b6.m0005f1(p0.p000158));
					break;
				case "noChangeShapeType":
					p1.SetAttr(828, c0001b6.m0005f1(p0.p000158));
					break;
				case "noCrop":
					p1.SetAttr(123, c0001b6.m0005f1(p0.p000158));
					break;
				case "noEditPoints":
					p1.SetAttr(124, c0001b6.m0005f1(p0.p000158));
					break;
				case "noGrp":
					p1.SetAttr(127, c0001b6.m0005f1(p0.p000158));
					break;
				case "noMove":
					p1.SetAttr(121, c0001b6.m0005f1(p0.p000158));
					break;
				case "noResize":
					p1.SetAttr(4141, c0001b6.m0005f1(p0.p000158));
					break;
				case "noRot":
					p1.SetAttr(119, c0001b6.m0005f1(p0.p000158));
					break;
				case "noSelect":
					p1.SetAttr(122, c0001b6.m0005f1(p0.p000158));
					break;
				}
			}
			p0.m000880();
			string p0001e2 = p0.p0001e3;
			while (p0.m000238(p0001e2))
			{
				string p0001e3;
				if ((p0001e3 = p0.p0001e3) == null || !(p0001e3 == "extLst"))
				{
					p0.m00087d();
				}
			}
		}
	}
}
