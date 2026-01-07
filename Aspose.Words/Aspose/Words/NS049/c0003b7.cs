using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;
using Aspose.Words.NS047;

namespace Aspose.Words.NS049
{
	// Token: 0x0200041A RID: 1050
	internal class c0003b7
	{
		// Token: 0x060025A3 RID: 9635 RVA: 0x000CDD9C File Offset: 0x000CBF9C
		private c0003b7()
		{
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000CDDA4 File Offset: 0x000CBFA4
		internal static void m000b1d(i0001dc p0, c0002a7 p1, bool p2, double p3, bool p4, bool p5, bool p6)
		{
			int num = 0;
			double num2 = 0.0;
			bool flag = false;
			double num3 = 0.0;
			bool flag2 = false;
			double num4 = 0.0;
			bool flag3 = false;
			double p7 = 0.0;
			bool flag4 = false;
			double num5 = 0.0;
			bool flag5 = false;
			double num6 = 0.0;
			LineSpacingRule lineSpacingRule = LineSpacingRule.AtLeast;
			bool flag6 = false;
			int p00014e = p0.p00014e;
			for (int i = 0; i < p00014e; i++)
			{
				int num7;
				object obj;
				p0.m0006a4(i, out num7, out obj);
				int num8 = num7;
				if (num8 <= 1180)
				{
					if (num8 <= 1060)
					{
						if (num8 <= 1040)
						{
							if (num8 != 1020)
							{
								if (num8 == 1040)
								{
									bool flag7 = (bool)obj;
									if (flag7 || !p2)
									{
										p1.m0008a2("page-break-inside", flag7 ? "avoid" : "auto");
									}
								}
							}
							else
							{
								ParagraphAlignment paragraphAlignment = (ParagraphAlignment)obj;
								if (paragraphAlignment != ParagraphAlignment.Left || !p2)
								{
									p1.m0008a2("text-align", c0003bf.m000b34(paragraphAlignment));
								}
							}
						}
						else if (num8 != 1050)
						{
							if (num8 == 1060)
							{
								bool flag8 = (bool)obj;
								if (flag8 || !p2)
								{
									p1.m0008a2("page-break-before", flag8 ? "always" : "auto");
								}
							}
						}
						else
						{
							bool flag9 = (bool)obj;
							if (flag9 || !p2)
							{
								p1.m0008a2("page-break-after", flag9 ? "avoid" : "auto");
							}
						}
					}
					else if (num8 <= 1150)
					{
						if (num8 != 1120)
						{
							if (num8 == 1150)
							{
								num2 = c00026e.m000806((int)obj);
								flag = true;
							}
						}
						else
						{
							num = (int)obj;
						}
					}
					else if (num8 != 1160)
					{
						if (num8 != 1170)
						{
							if (num8 == 1180)
							{
								num6 = c00026e.m000806((int)obj);
							}
						}
						else
						{
							num4 = c00026e.m000806((int)obj);
							flag3 = true;
						}
					}
					else
					{
						num3 = c00026e.m000806((int)obj);
						flag2 = true;
					}
				}
				else if (num8 <= 1360)
				{
					if (num8 <= 1200)
					{
						if (num8 != 1190)
						{
							if (num8 == 1200)
							{
								p7 = c00026e.m000806((int)obj);
								flag4 = true;
							}
						}
						else
						{
							lineSpacingRule = (LineSpacingRule)obj;
							flag6 = true;
						}
					}
					else if (num8 != 1220)
					{
						if (num8 != 1350)
						{
							if (num8 == 1360)
							{
								Border border = (Border)obj;
								if (!border.p0002cc)
								{
									c0003b3.m000afe(border, BorderType.Left, true, p1);
								}
							}
						}
						else
						{
							Border border2 = (Border)obj;
							if (!border2.p0002cc)
							{
								c0003b3.m000afe(border2, BorderType.Top, true, p1);
							}
						}
					}
					else
					{
						num5 = c00026e.m000806((int)obj);
						flag5 = true;
					}
				}
				else if (num8 <= 1380)
				{
					if (num8 != 1370)
					{
						if (num8 == 1380)
						{
							Border border3 = (Border)obj;
							if (!border3.p0002cc)
							{
								c0003b3.m000afe(border3, BorderType.Right, true, p1);
							}
						}
					}
					else
					{
						Border border4 = (Border)obj;
						if (!border4.p0002cc)
						{
							c0003b3.m000afe(border4, BorderType.Bottom, true, p1);
						}
					}
				}
				else if (num8 != 1460)
				{
					if (num8 != 1470)
					{
						if (num8 == 1480)
						{
							TextOrientation textOrientation = (TextOrientation)obj;
							if (textOrientation != TextOrientation.Horizontal || !p2)
							{
								p1.m0008a2("writing-mode", c0003c2.m000b49(textOrientation));
							}
						}
					}
					else
					{
						bool flag10 = (bool)obj;
						if (!flag10 || !p2)
						{
							int num9 = flag10 ? 2 : 0;
							p1.m000718("widows", (double)num9);
							p1.m000718("orphans", (double)num9);
						}
					}
				}
				else
				{
					Shading shading = (Shading)obj;
					if (!shading.p0002cc)
					{
						c0003b2.m000af5(shading, p1);
					}
				}
			}
			double num10 = 0.0;
			bool flag11 = false;
			double num11 = 0.0;
			bool flag12 = false;
			if (!p5)
			{
				if (flag2)
				{
					flag11 = true;
					if (p6)
					{
						num10 = num3;
					}
					else
					{
						double num12 = num4;
						if (!flag3)
						{
							num12 = c00026e.m000806((int)p0.m0006a6(1170));
						}
						num10 = ((num3 + num12 >= 0.0) ? num3 : Math.Abs(num4));
					}
				}
				flag12 = flag;
				num11 = num2;
				if (num != 0)
				{
					if (!flag2)
					{
						double num13 = c00026e.m000806((int)p0.m0006a6(1160));
						if (num13 != 0.0)
						{
							flag11 = true;
							num10 = num13;
						}
					}
					if (!flag)
					{
						double num14 = c00026e.m000806((int)p0.m0006a6(1150));
						if (num14 != 0.0)
						{
							flag12 = true;
							num11 = num14;
						}
					}
					if (!flag3)
					{
						double num15 = c00026e.m000806((int)p0.m0006a6(1170));
						if (num15 != 0.0)
						{
							flag3 = true;
							num4 = num15;
						}
					}
				}
				if (flag3 && (num4 != 0.0 || !p2))
				{
					p1.m0008a7("text-indent", num4, enum0002be.f000ec5);
				}
			}
			else
			{
				double num16 = num3;
				double num17 = num2;
				if (!flag2)
				{
					num16 = c00026e.m000806((int)p0.m0006a6(1160));
				}
				if (!flag)
				{
					num17 = c00026e.m000806((int)p0.m0006a6(1150));
				}
				if (num16 != 0.0)
				{
					flag11 = true;
					num10 = 0.0;
				}
				if (num17 != 0.0)
				{
					flag12 = true;
					num11 = 0.0;
				}
			}
			if (flag4 && flag12 && flag5 && flag11)
			{
				p1.m0008a5("margin", p7, num11, num5, num10, enum0002be.f000ec5);
			}
			else
			{
				if (flag4)
				{
					p1.m0008a7("margin-top", p7, enum0002be.f000ec5);
				}
				if (flag12)
				{
					p1.m0008a7("margin-right", num11, enum0002be.f000ec5);
				}
				if (flag5)
				{
					p1.m0008a7("margin-bottom", num5, enum0002be.f000ec5);
				}
				if (flag11)
				{
					p1.m0008a7("margin-left", num10, enum0002be.f000ec5);
				}
			}
			if (flag6)
			{
				switch (lineSpacingRule)
				{
				case LineSpacingRule.AtLeast:
				{
					double num18 = Math.Max(num6, p3);
					if (num18 != 0.0)
					{
						p1.m0008a7("line-height", num18, enum0002be.f000ec5);
						return;
					}
					break;
				}
				case LineSpacingRule.Exactly:
					p1.m0008a7("line-height", num6, enum0002be.f000ec5);
					return;
				case LineSpacingRule.Multiple:
				{
					double num19 = c00026e.m000801(num6);
					if (num19 != 1.0 || !p2)
					{
						c0003b7.m000b1f(p1, num19, p3);
						return;
					}
					break;
				}
				default:
					throw new InvalidOperationException(string.Intern("Unknown line spacing rule."));
				}
			}
			else if (p4)
			{
				lineSpacingRule = (LineSpacingRule)p0.m0006a6(1190);
				if (lineSpacingRule == LineSpacingRule.Multiple)
				{
					double num20 = c00026e.m000808((int)p0.m0006a6(1180));
					if (num20 != 1.0)
					{
						c0003b7.m000b1f(p1, num20, p3);
					}
				}
			}
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x000CE4D0 File Offset: 0x000CC6D0
		internal static void m000b1e(i0001ff p0, c0002a7 p1, enum0001bd p2, bool p3, bool p4, bool p5)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			double num = 0.0;
			bool flag = false;
			enum000061 @enum = enum000061.f0000e8;
			bool flag2 = false;
			c0003b7.c0003b8 c0003b = default(c0003b7.c0003b8);
			c0003b7.c0003b8 c0003b2 = default(c0003b7.c0003b8);
			c0003b7.c0003b8 c0003b3 = default(c0003b7.c0003b8);
			c0003b7.c0003b8 c0003b4 = default(c0003b7.c0003b8);
			c0003b7.c0003b8 c0003b5 = default(c0003b7.c0003b8);
			c0003b7.c0003b8 c0003b6 = default(c0003b7.c0003b8);
			Underline underline = Underline.None;
			bool flag3 = false;
			double num2 = 0.0;
			bool flag4 = false;
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			Shading shading = null;
			c0003b7.c0003b8 c0003b7 = default(c0003b7.c0003b8);
			int p6 = p0.p000170;
			for (int i = 0; i < p6; i++)
			{
				int num3;
				object obj;
				p0.m0006ce(i, out num3, out obj);
				int num4 = num3;
				if (num4 <= 160)
				{
					if (num4 <= 90)
					{
						if (num4 <= 60)
						{
							if (num4 != 20)
							{
								if (num4 == 60)
								{
									c0003b.m000b20(obj, p0, num3, p3);
								}
							}
							else
							{
								color2 = (Color)obj;
							}
						}
						else if (num4 != 70)
						{
							if (num4 != 80)
							{
								if (num4 == 90)
								{
									c0003b2.m000b20(obj, p0, num3, p3);
								}
							}
							else
							{
								c0003b5.m000b20(obj, p0, num3, p3);
							}
						}
						else
						{
							c0003b7.m000b20(obj, p0, num3, p3);
							if (c0003b7.f001478)
							{
								p1.m0008a2("font-style", c0003b7.f00075f ? "italic" : "normal");
							}
						}
					}
					else if (num4 <= 130)
					{
						if (num4 != 110)
						{
							if (num4 != 120)
							{
								if (num4 == 130)
								{
									c0003b7.m000b20(obj, p0, num3, p3);
									if (c0003b7.f001478)
									{
										p1.m0008a2("display", c0003b7.f00075f ? "none" : "block");
									}
								}
							}
							else
							{
								c0003b7.m000b20(obj, p0, num3, p3);
								if (c0003b7.f001478)
								{
									p1.m0008a2("text-transform", c0003b7.f00075f ? "uppercase" : "none");
								}
							}
						}
						else
						{
							c0003b7.m000b20(obj, p0, num3, p3);
							if (c0003b7.f001478)
							{
								p1.m0008a2("font-variant", c0003b7.f00075f ? "small-caps" : "normal");
							}
						}
					}
					else if (num4 != 140)
					{
						if (num4 != 150)
						{
							if (num4 == 160)
							{
								color = (Color)obj;
							}
						}
						else
						{
							double num5 = c00026e.m000806((int)obj);
							if (num5 != 0.0 || !p3)
							{
								p1.m0008a7("letter-spacing", num5, enum0002be.f000ec5);
							}
						}
					}
					else
					{
						underline = (Underline)obj;
						flag3 = true;
					}
				}
				else if (num4 <= 230)
				{
					if (num4 <= 190)
					{
						if (num4 != 170)
						{
							if (num4 != 180)
							{
								if (num4 == 190)
								{
									num = c00026e.m000803((int)obj);
									flag = true;
								}
							}
							else
							{
								c0003b4.m000b20(obj, p0, num3, p3);
							}
						}
						else
						{
							c0003b3.m000b20(obj, p0, num3, p3);
						}
					}
					else if (num4 != 200)
					{
						if (num4 != 210)
						{
							if (num4 == 230)
							{
								text = (string)obj;
							}
						}
						else
						{
							@enum = (enum000061)obj;
							flag2 = true;
						}
					}
					else
					{
						num2 = c00026e.m000803((int)obj);
						flag4 = true;
					}
				}
				else if (num4 <= 270)
				{
					if (num4 != 235)
					{
						if (num4 != 240)
						{
							if (num4 == 270)
							{
								text2 = (string)obj;
							}
						}
						else
						{
							text4 = (string)obj;
						}
					}
					else
					{
						text3 = (string)obj;
					}
				}
				else if (num4 != 300)
				{
					if (num4 != 360)
					{
						if (num4 == 370)
						{
							shading = (Shading)obj;
						}
					}
					else
					{
						Border border = (Border)obj;
						if (!border.p0002cc)
						{
							c0003b3.m000afe(border, p1);
						}
					}
				}
				else
				{
					c0003b6.m000b20(obj, p0, num3, p3);
				}
			}
			string p7;
			switch (p2)
			{
			case enum0001bd.f00092e:
				p7 = text3;
				break;
			case enum0001bd.f00092f:
				p7 = text2;
				break;
			case enum0001bd.f000930:
				p7 = text;
				break;
			default:
				p7 = text4;
				break;
			}
			p1.m0008a3("font-family", p7);
			bool flag5 = false;
			if (flag || p4)
			{
				flag5 = (@enum != enum000061.f0000e8);
				if (!flag2)
				{
					enum000061 enum2 = (enum000061)p0.m0006cf(210);
					flag5 = (enum2 != enum000061.f0000e8);
				}
			}
			if (flag || flag5)
			{
				double num6 = num;
				if (!flag)
				{
					num6 = c00026e.m000803((int)p0.m0006cf(190));
				}
				if (flag5)
				{
					num6 /= 1.5;
				}
				p1.m0008a7("font-size", num6, enum0002be.f000ec5);
			}
			if (c0003b.f001478 || c0003b2.f001478 || c0003b3.f001478 || c0003b4.f001478)
			{
				bool flag6 = c0003b.f00075f || c0003b2.f00075f || c0003b3.f00075f || c0003b4.f00075f;
				p1.m0008a2("font-weight", flag6 ? "bold" : "normal");
			}
			bool flag7 = c0003b5.f001478 || c0003b6.f001478;
			if (p5 && (flag3 || flag7))
			{
				c0002c2 c0002c = new c0002c2();
				if (underline != Underline.None)
				{
					c0002c.Add(c0002c3.m0008cc("underline"));
				}
				if (flag7 && (c0003b5.f00075f || c0003b6.f00075f))
				{
					c0002c.Add(c0002c3.m0008cc("line-through"));
				}
				if (c0002c.Count == 0 && !p3)
				{
					c0002c.Add(c0002c3.m0008cc("none"));
				}
				p1.m0008a4("text-decoration", c0002c);
			}
			if (flag4)
			{
				if (num2 != 0.0 || !p3)
				{
					p1.m0008a7("vertical-align", num2, enum0002be.f000ec5);
				}
			}
			else if (flag2)
			{
				if (@enum == enum000061.f0000ea)
				{
					p1.m0008a2("vertical-align", "sub");
				}
				else if (@enum == enum000061.f0000e9)
				{
					p1.m0008a2("vertical-align", "super");
				}
				else if (!p3)
				{
					p1.m0008a2("vertical-align", "baseline");
				}
			}
			if (!color.IsEmpty)
			{
				bool flag8 = color.ToArgb() == c00019b.f00009e.ToArgb();
				if (!flag8 || !p3)
				{
					if (flag8)
					{
						Shading shading2 = shading;
						if (shading2 == null)
						{
							shading2 = (Shading)p0.m0006cf(370);
						}
						color = ((shading2 == null) ? Color.Black : c000223.m00072a(shading2));
					}
					if (color != Color.Black || !p3)
					{
						p1.m0008a8("color", color);
					}
				}
			}
			if (!color2.IsEmpty && color2.ToArgb() != c00019b.f00009e.ToArgb())
			{
				if (color2 != Color.White || !p3)
				{
					p1.m0008a8("background-color", color2);
					return;
				}
			}
			else if (shading != null && !shading.p0002cc)
			{
				c0003b2.m000af5(shading, p1);
			}
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000CEC2C File Offset: 0x000CCE2C
		private static void m000b1f(c0002a7 p0, double p1, double p2)
		{
			if (p1 == 1.0)
			{
				p0.m0008a2("line-height", "normal");
			}
			else
			{
				p0.m0008a6("line-height", p1 * 100.0);
			}
			if (p2 != 0.0)
			{
				p0.m0008a7("font-size", p2, enum0002be.f000ec5);
			}
		}

		// Token: 0x0200041B RID: 1051
		private struct c0003b8
		{
			// Token: 0x060025A7 RID: 9639 RVA: 0x000CEC88 File Offset: 0x000CCE88
			internal void m000b20(object p0, i0001ff p1, int p2, bool p3)
			{
				enum000165 @enum = (enum000165)p0;
				bool flag = @enum == enum000165.f000724;
				bool flag2 = @enum == enum000165.f000726;
				this.f001478 = (flag || flag2 || !p3);
				this.f00075f = flag;
				if (flag2)
				{
					if (p1 == null)
					{
						this.f00075f = true;
						return;
					}
					object obj = p1.m0006cf(p2);
					this.f00075f = (obj == null || (enum000165)obj == enum000165.f000723);
				}
			}

			// Token: 0x04001F72 RID: 8050
			internal bool f001478;

			// Token: 0x04001F73 RID: 8051
			internal bool f00075f;
		}
	}
}
