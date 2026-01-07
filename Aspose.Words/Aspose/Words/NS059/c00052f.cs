using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.Tables;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B8 RID: 1208
	internal class c00052f
	{
		// Token: 0x06002BB2 RID: 11186 RVA: 0x000F958C File Offset: 0x000F778C
		private c00052f()
		{
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000F9594 File Offset: 0x000F7794
		internal static void m0008b2(c000066 p0, c000082 p1, c000528 p2)
		{
			c00052f.m000006(p0, p1, p2, true);
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000F95A0 File Offset: 0x000F77A0
		internal static void m0008b3(c000066 p0, c000082 p1, c000528 p2)
		{
			c00052f.m000006(p0, p1, p2, false);
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000F95AC File Offset: 0x000F77AC
		private static void m000006(c000066 p0, c000082 p1, c000528 p2, bool p3)
		{
			if (p0 == null)
			{
				return;
			}
			string p4 = null;
			string p5 = null;
			string p6 = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			string text7 = null;
			string text8 = null;
			string text9 = null;
			string text10 = null;
			bool flag = true;
			bool flag2 = false;
			c0001b8 p7 = null;
			string p8 = null;
			string p9 = null;
			string p10 = null;
			Border border = null;
			Border border2 = null;
			Border border3 = null;
			Border border4 = null;
			Border border5 = null;
			Border border6 = null;
			Shading p11 = null;
			object obj = null;
			string p12 = null;
			string p13 = null;
			string p14 = null;
			string p15 = null;
			string p16 = null;
			string text11 = null;
			string text12 = null;
			bool flag3 = false;
			bool flag4 = true;
			int num = 0;
			int num2 = 0;
			if (p1 != null)
			{
				if (p1.p000045 > 0)
				{
					num++;
				}
				if (p1.p000047 > 0)
				{
					num++;
				}
			}
			for (int i = 0; i < p0.p000006; i++)
			{
				int num3 = p0.m00006c(i);
				object obj2 = p0.m00006b(i);
				int num4 = num3;
				if (num4 <= 4190)
				{
					if (num4 <= 4090)
					{
						if (num4 <= 4040)
						{
							if (num4 <= 4010)
							{
								if (num4 != 4005)
								{
									if (num4 == 4010)
									{
										p8 = c0000bd.m0001e3((RowAlignment)obj2);
										num++;
										num2++;
									}
								}
								else if ((int)obj2 != 0)
								{
									p4 = p2.m000a47((int)obj2);
								}
							}
							else if (num4 != 4020)
							{
								if (num4 == 4040)
								{
									if ((bool)obj2)
									{
										flag3 = (bool)obj2;
										num++;
									}
								}
							}
							else
							{
								p13 = c000239.m00076b((int)obj2);
								num2++;
							}
						}
						else if (num4 <= 4060)
						{
							if (num4 != 4050)
							{
								if (num4 == 4060)
								{
									border3 = (Border)obj2;
									num2++;
								}
							}
							else
							{
								border5 = (Border)obj2;
								num2++;
							}
						}
						else if (num4 != 4070)
						{
							if (num4 != 4080)
							{
								if (num4 == 4090)
								{
									border2 = (Border)obj2;
									num2++;
								}
							}
							else
							{
								border4 = (Border)obj2;
								num2++;
							}
						}
						else
						{
							border = (Border)obj2;
							num2++;
						}
					}
					else if (num4 <= 4140)
					{
						if (num4 <= 4110)
						{
							if (num4 != 4100)
							{
								if (num4 == 4110)
								{
									text12 = c0000bd.m0001e1((HeightRule)obj2);
									if (text12 == "at-least")
									{
										text12 = "";
									}
									else
									{
										num++;
									}
								}
							}
							else
							{
								border6 = (Border)obj2;
								num2++;
							}
						}
						else if (num4 != 4120)
						{
							if (num4 == 4140)
							{
								p16 = ((int)((enum000067)obj2)).ToString("X4");
								num2++;
							}
						}
						else
						{
							text11 = c000239.m00076b((int)obj2);
							num++;
						}
					}
					else if (num4 <= 4160)
					{
						if (num4 != 4150)
						{
							if (num4 == 4160)
							{
								text5 = c0001b3.m00031c((RelativeVerticalPosition)obj2);
							}
						}
						else
						{
							text6 = c0001b3.m00031a((RelativeHorizontalPosition)obj2);
						}
					}
					else if (num4 != 4170)
					{
						if (num4 != 4180)
						{
							if (num4 == 4190)
							{
								text10 = c000239.m00076b((int)obj2);
							}
						}
						else
						{
							text7 = c0001b3.m000318((HorizontalAlignment)obj2);
						}
					}
					else
					{
						text8 = c000239.m00076b((int)obj2);
					}
				}
				else if (num4 <= 4300)
				{
					if (num4 <= 4230)
					{
						if (num4 <= 4210)
						{
							if (num4 != 4200)
							{
								if (num4 == 4210)
								{
									text2 = c000239.m00076b((int)obj2);
								}
							}
							else
							{
								text9 = c0001b3.m000316((VerticalAlignment)obj2);
							}
						}
						else if (num4 != 4220)
						{
							if (num4 == 4230)
							{
								p7 = (c0001b8)obj2;
							}
						}
						else
						{
							text = c000239.m00076b((int)obj2);
						}
					}
					else if (num4 <= 4270)
					{
						if (num4 != 4240)
						{
							if (num4 == 4270)
							{
								text4 = c000239.m00076b((int)obj2);
							}
						}
						else
						{
							obj = obj2;
							num2++;
						}
					}
					else if (num4 != 4280)
					{
						if (num4 != 4290)
						{
							if (num4 == 4300)
							{
								p12 = c000239.m00076b((int)obj2);
								num2++;
							}
						}
						else
						{
							p9 = c000239.m00076b((int)obj2);
							num++;
							num2++;
						}
					}
					else
					{
						text3 = c000239.m00076b((int)obj2);
					}
				}
				else if (num4 <= 4350)
				{
					if (num4 <= 4320)
					{
						if (num4 != 4310)
						{
							if (num4 == 4320)
							{
								p15 = c000239.m00076b((int)obj2);
								num2++;
							}
						}
						else
						{
							p14 = c000239.m00076b((int)obj2);
							num2++;
						}
					}
					else if (num4 != 4330)
					{
						if (num4 != 4340)
						{
							if (num4 == 4350)
							{
								flag = (bool)obj2;
							}
						}
						else
						{
							p10 = c000239.m00076b((int)obj2);
							num2++;
						}
					}
					else
					{
						p11 = (Shading)obj2;
						num2++;
					}
				}
				else if (num4 <= 4380)
				{
					if (num4 != 4360)
					{
						if (num4 == 4380)
						{
							flag2 = (bool)obj2;
						}
					}
					else if (!(bool)obj2)
					{
						flag4 = (bool)obj2;
						num++;
					}
				}
				else if (num4 != 4400)
				{
					if (num4 != 4500)
					{
						if (num4 == 4510)
						{
							p6 = c000239.m00076b((int)obj2);
						}
					}
					else
					{
						p5 = c000239.m00076b((int)obj2);
					}
				}
			}
			c000529 p17 = p2.p000277;
			if (p3)
			{
				p17.m000708("w:tblPr");
				p17.m000a33("w:tblStyle", p4);
				p17.m000a33("w:tblStyleRowBandSize", p5);
				p17.m000a33("w:tblStyleColBandSize", p6);
				p17.m000a37("w:tblpPr", new object[]
				{
					"w:leftFromText",
					text2,
					"w:rightFromText",
					text4,
					"w:topFromText",
					text,
					"w:bottomFromText",
					text3,
					"w:vertAnchor",
					text5,
					"w:horzAnchor",
					text6,
					"w:tblpXSpec",
					text7,
					"w:tblpX",
					text8,
					"w:tblpYSpec",
					text9,
					"w:tblpY",
					text10
				});
				if (!flag)
				{
					p17.m000a33("w:tblOverlap", "Never");
				}
				if (flag2)
				{
					p17.m00070c("w:bidiVisual");
				}
			}
			else if (num2 > 0)
			{
				p17.m000708("w:tblPrEx");
			}
			if (num2 > 0)
			{
				p17.m000a41("w:tblW", p7);
				p17.m000a33("w:jc", p8);
				p17.m000a41("w:tblCellSpacing", p9);
				p17.m000a41("w:tblInd", p10);
				p17.m000a3e("w:tblBorders", new object[]
				{
					"w:top",
					border5,
					"w:left",
					border3,
					"w:bottom",
					border,
					"w:right",
					border4,
					"w:insideH",
					border2,
					"w:insideV",
					border6
				});
				p17.m000a40(p11);
				if (obj != null && !(bool)obj)
				{
					p17.m000a37("w:tblLayout", new object[]
					{
						"w:type",
						"Fixed"
					});
				}
				p17.m000a42("w:tblCellMar", p12, p13, p14, p15);
				p17.m000a33("w:tblLook", p16);
			}
			if (p3 || num2 > 0)
			{
				p17.m000709();
			}
			if (!p3 && num > 0)
			{
				p17.m000708("w:trPr");
				if (p1 != null)
				{
					if (p1.p000045 > 0)
					{
						p17.m000a33("w:gridBefore", c000239.m00076b(p1.p000044));
					}
					if (p1.p000047 > 0)
					{
						p17.m000a33("w:gridAfter", c000239.m00076b(p1.p000046));
					}
					if (p1.p000045 > 0)
					{
						p17.m000a41("w:wBefore", c000239.m00076b(p1.p000045));
					}
					if (p1.p000047 > 0)
					{
						p17.m000a41("w:wAfter", c000239.m00076b(p1.p000047));
					}
				}
				if (!flag4)
				{
					p17.m00070c("w:cantSplit");
				}
				p17.m000a37("w:trHeight", new object[]
				{
					"w:h-rule",
					text12,
					"w:val",
					text11
				});
				if (flag3)
				{
					p17.m00070c("w:tblHeader");
				}
				p17.m000a41("w:tblCellSpacing", p9);
				p17.m000a33("w:jc", p8);
				p17.m000709();
			}
		}
	}
}
