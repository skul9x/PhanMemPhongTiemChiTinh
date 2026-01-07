using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.Tables;

namespace Aspose.Words.NS017
{
	// Token: 0x0200026D RID: 621
	internal class c0002b4
	{
		// Token: 0x060014F7 RID: 5367 RVA: 0x0005A110 File Offset: 0x00058310
		private c0002b4()
		{
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x0005A118 File Offset: 0x00058318
		internal static void m000006(c000068 p0, int p1, c000063 p2)
		{
			if (p0 == null)
			{
				return;
			}
			if (p1 < 0)
			{
				throw new ArgumentOutOfRangeException("gridSpan");
			}
			if (p0.p000006 == 0 && p1 <= 1)
			{
				return;
			}
			c00005f p3 = p2.p000568;
			p3.m000708("w:tcPr");
			if (p0.p000577 != null)
			{
				c00009f p4 = (c00009f)p0.Clone();
				c00009f c00009f = (c00009f)p0.Clone();
				c00009f.m0012b1(true);
				c0002b4.m0000e0(c00009f, p1, p2);
				p2.m00128c("w:tcPrChange", p0.p000577);
				p3.m000708("w:tcPr");
				c0002b4.m0000e0(p4, p1, p2);
				p3.m000709();
				p2.m00128d();
			}
			else
			{
				c0002b4.m0000e0(p0, p1, p2);
			}
			p3.m000709();
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0005A1C8 File Offset: 0x000583C8
		private static void m0000e0(c000212 p0, int p1, c000063 p2)
		{
			c0001b8 p3 = null;
			string text = null;
			string text2 = null;
			Border border = null;
			Border border2 = null;
			Border border3 = null;
			Border border4 = null;
			Border border5 = null;
			Border border6 = null;
			Border border7 = null;
			Border border8 = null;
			Shading p4 = null;
			object p5 = null;
			string p6 = null;
			string p7 = null;
			string p8 = null;
			string p9 = null;
			string p10 = null;
			object p11 = null;
			string p12 = null;
			for (int i = 0; i < p0.p000006; i++)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 3110)
				{
					if (num2 <= 3060)
					{
						if (num2 <= 3030)
						{
							if (num2 != 3020)
							{
								if (num2 == 3030)
								{
									text2 = c00010e.m00036f((CellMerge)obj);
								}
							}
							else
							{
								p3 = (c0001b8)obj;
							}
						}
						else if (num2 != 3040)
						{
							if (num2 != 3050)
							{
								if (num2 == 3060)
								{
									if ((CellVerticalAlignment)obj != CellVerticalAlignment.Top)
									{
										p12 = c00010e.m00036d((CellVerticalAlignment)obj);
									}
								}
							}
							else if ((TextOrientation)obj != TextOrientation.Horizontal)
							{
								p10 = c0001b3.m0005ed((TextOrientation)obj, true);
							}
						}
						else
						{
							text = c00010e.m00036f((CellMerge)obj);
						}
					}
					else if (num2 <= 3080)
					{
						if (num2 != 3070)
						{
							if (num2 == 3080)
							{
								p8 = c000239.m00076b((int)obj);
							}
						}
						else
						{
							p6 = c000239.m00076b((int)obj);
						}
					}
					else if (num2 != 3090)
					{
						if (num2 != 3100)
						{
							if (num2 == 3110)
							{
								border = (Border)obj;
							}
						}
						else
						{
							p9 = c000239.m00076b((int)obj);
						}
					}
					else
					{
						p7 = c000239.m00076b((int)obj);
					}
				}
				else if (num2 <= 3160)
				{
					if (num2 <= 3130)
					{
						if (num2 != 3120)
						{
							if (num2 == 3130)
							{
								border3 = (Border)obj;
							}
						}
						else
						{
							border2 = (Border)obj;
						}
					}
					else if (num2 != 3140)
					{
						if (num2 != 3150)
						{
							if (num2 == 3160)
							{
								border6 = (Border)obj;
							}
						}
						else
						{
							border5 = (Border)obj;
						}
					}
					else
					{
						border4 = (Border)obj;
					}
				}
				else if (num2 <= 3190)
				{
					if (num2 != 3170)
					{
						if (num2 != 3180)
						{
							if (num2 == 3190)
							{
								if ((bool)obj)
								{
									p11 = true;
								}
							}
						}
						else if (!(bool)obj)
						{
							p5 = true;
						}
					}
					else
					{
						p4 = (Shading)obj;
					}
				}
				else if (num2 != 3200)
				{
					if (num2 != 3210)
					{
						if (num2 == 10010)
						{
							c00026c c00026c = (c00026c)obj;
						}
					}
					else
					{
						border8 = (Border)obj;
					}
				}
				else
				{
					border7 = (Border)obj;
				}
			}
			c00005f p13 = p2.p000568;
			p13.m000a41("w:tcW", p3);
			if (p1 > 1 && !c0001c3.m00064e(text))
			{
				p13.m000a33("w:gridSpan", p1);
			}
			if (text == "continue")
			{
				p13.m00070c("w:hMerge");
			}
			else
			{
				p13.m000a33("w:hMerge", text);
			}
			if (text2 == "continue")
			{
				p13.m00070c("w:vMerge");
			}
			else
			{
				p13.m000a33("w:vMerge", text2);
			}
			p13.m000a3e("w:tcBorders", new object[]
			{
				"w:top",
				border,
				"w:left",
				border2,
				"w:bottom",
				border3,
				"w:right",
				border4,
				"w:insideH",
				border7,
				"w:insideV",
				border8,
				"w:tl2br",
				border5,
				"w:tr2bl",
				border6
			});
			p13.m000a40(p4);
			p13.m000a33("w:noWrap", p5);
			p13.m000a42("w:tcMar", p6, p7, p8, p9);
			p13.m000a33("w:textDirection", p10);
			p13.m000a33("w:tcFitText", p11);
			p13.m000a33("w:vAlign", p12);
		}
	}
}
