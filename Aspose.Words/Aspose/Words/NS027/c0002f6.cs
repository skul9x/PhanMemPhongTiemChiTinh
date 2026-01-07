using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS067;
using Aspose.Words.NS069;
using Aspose.Words.Tables;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E8 RID: 744
	internal class c0002f6
	{
		// Token: 0x06001A49 RID: 6729 RVA: 0x0007A214 File Offset: 0x00078414
		internal c0002f6(Document document)
		{
			this.f0000cf = document;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x0007A224 File Offset: 0x00078424
		internal string m000982(string p0)
		{
			object obj = this.p00025a[p0];
			if (obj != null)
			{
				return (string)obj;
			}
			return "";
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x0007A250 File Offset: 0x00078450
		internal static Color m000983(Color p0)
		{
			if (p0.IsEmpty || p0.ToArgb() == 0)
			{
				return c00019b.f00009e;
			}
			if (p0.A == 0)
			{
				return Color.FromArgb(255, (int)p0.R, (int)p0.G, (int)p0.B);
			}
			return p0;
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x0007A2A0 File Offset: 0x000784A0
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x0007A2BC File Offset: 0x000784BC
		internal c000589 p000252
		{
			get
			{
				if (this.f000faa == null)
				{
					this.f000faa = new c000589();
				}
				return this.f000faa;
			}
			set
			{
				this.f000faa = value;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x0007A2C8 File Offset: 0x000784C8
		// (set) Token: 0x06001A4F RID: 6735 RVA: 0x0007A2E4 File Offset: 0x000784E4
		internal c000591 p000253
		{
			get
			{
				if (this.f000fa9 == null)
				{
					this.f000fa9 = new c000591();
				}
				return this.f000fa9;
			}
			set
			{
				this.f000fa9 = value;
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x0007A2F0 File Offset: 0x000784F0
		internal c000590 m000984(Node p0, int p1)
		{
			c000590 c = c0002f6.m000984(p0, p1, this.p000252, this.p000253);
			c.p00068a = this.m000982(c.p0000a1);
			return c;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0007A324 File Offset: 0x00078524
		internal c000590 m000984(Node p0, enum0001bd p1, bool p2)
		{
			c000590 c = c0002f6.m000984(p0, c0002f6.m00098f(p0), p1, p2, this.p000252, this.p000253);
			c.p00068a = this.m000982(c.p0000a1);
			return c;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0007A360 File Offset: 0x00078560
		internal c000590 m000985(Paragraph p0)
		{
			return c0002f6.m000985(p0, this.p000252, this.p000253);
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x0007A374 File Offset: 0x00078574
		internal c000578 m000986(ShapeBase p0)
		{
			return c0002f6.m000986(p0, this.p000252);
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x0007A384 File Offset: 0x00078584
		internal c00058e m000987(Node p0)
		{
			return c0002f6.m000987(p0, this.p000252);
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0007A394 File Offset: 0x00078594
		internal c00057b m000988(Node p0)
		{
			return c0002f6.m000988(p0, this.p000252);
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0007A3A4 File Offset: 0x000785A4
		internal c00057c m000989(Row p0)
		{
			return c0002f6.m000989(p0, this.p000252);
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x0007A3B4 File Offset: 0x000785B4
		internal c000579 m00098a(Table p0)
		{
			return c0002f6.m00098a(p0, this.p000252);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x0007A3C4 File Offset: 0x000785C4
		internal c0005aa m00098b(Section p0)
		{
			return c0002f6.m00098b(p0, this.p000252);
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x0007A3D4 File Offset: 0x000785D4
		internal c00058f m00098c(Document p0)
		{
			return c0002f6.m00098c(p0, this.p000252);
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0007A3E4 File Offset: 0x000785E4
		internal static c000590 m000984(Node p0, int p1, c000589 p2, c000591 p3)
		{
			c0001fe c0001fe = c0002f6.m00098f(p0);
			char c = (NodeType.Run == p0.NodeType || NodeType.SpecialChar == p0.NodeType) ? p0.GetText()[p1] : 'A';
			return c0002f6.m000984(p0, c0001fe, c00007f.m000137(c), c0001fe.p00059e && (' ' == c || char.IsLower(c)), p2, p3);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x0007A448 File Offset: 0x00078648
		internal static c000590 m000984(Node p0, c0001fe p1, enum0001bd p2, bool p3, c000589 p4, c000591 p5)
		{
			c000597 c = new c000597(p4);
			if (p1.p000218 != null)
			{
				c.p000419 = c0002f6.m000983(p1.p000218.ForegroundPatternColor);
				c.p000116 = c0002f6.m000983(p1.p000218.BackgroundPatternColor);
				c.p000418 = p1.p000218.Texture;
			}
			c = c000597.m000f62(c);
			c000598 c2 = new c000598(p4);
			if (p1.p0005b3 != null)
			{
				c2.p00041a = (float)p1.p0005b3.LineWidth;
				c2.p0000e7 = p1.p0005b3.LineStyle;
				c2.p0000e8 = c0002f6.m000983(p1.p0005b3.Color);
				c2.p0000d3 = (float)p1.p0005b3.DistanceFromText;
				c2.p00041b = p1.p0005b3.Shadow;
				c2.p00041c = p1.p0005b3.p0002c6;
			}
			c2 = c000598.m000f62(c2);
			FontStyle p0000ce = (p1.p00059b ? FontStyle.Italic : FontStyle.Regular) | (p1.p00059a ? FontStyle.Bold : FontStyle.Regular);
			enum00059a p00068b = p1.p00059f ? enum00059a.f00172f : (p3 ? enum00059a.f001a84 : enum00059a.f0000e3);
			enum00059b p00068c = (p1.p0002ef == enum000061.f0000ea) ? enum00059b.f0000ea : ((p1.p0002ef == enum000061.f0000e9) ? enum00059b.f0000e9 : enum00059b.f0000e3);
			enum00059c p00068d = p1.p0005a3 ? enum00059c.f0010a0 : (p1.p0005a4 ? enum00059c.f0010a1 : ((p1.p0004e1 && p1.p00059d) ? enum00059c.f001a85 : (p1.p0004e1 ? enum00059c.f00109c : (p1.p00059d ? enum00059c.f000a3d : enum00059c.f0000e3))));
			enum00059d p00068e = p1.p00059c ? enum00059d.f001a86 : (p1.p0005ae ? enum00059d.f000c97 : enum00059d.f0000e3);
			c000590 c3 = new c000590(p4, p5);
			switch (p2)
			{
			case enum0001bd.f00092d:
				c3.p0000a1 = p1.p0005a8;
				break;
			case enum0001bd.f00092e:
				c3.p0000a1 = p1.p0005a7;
				break;
			case enum0001bd.f00092f:
				c3.p0000a1 = p1.p0005a9;
				break;
			case enum0001bd.f000930:
				c3.p0000a1 = p1.p0000a1;
				break;
			default:
				throw new Exception("Unrecognized character category.");
			}
			c3.p00013c = c000603.m00109e((float)p1.p00013c);
			c3.p0000ce = p0000ce;
			c3.p0000e8 = c0002f6.m000983(p1.p0000e8);
			c3.p00068b = p00068b;
			c3.p00068c = p00068c;
			c3.p00068d = p00068d;
			c3.p00068e = p00068e;
			c3.p00068f = p1.p000341;
			c3.p000250 = -c000603.m00109e((float)p1.p000250);
			c3.p0005a1 = p1.p0005a1;
			c3.p0005b7 = c0002f6.m000983(p1.p0005b7);
			c3.p000597 = c0002f6.m000983(p1.p000597);
			c3.p000218 = c;
			c3.p0005b3 = c2;
			return c3;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0007A6F4 File Offset: 0x000788F4
		internal static c000590 m000985(Paragraph p0, c000589 p1, c000591 p2)
		{
			return new c000590(p1, p2)
			{
				p0000a1 = p0.p000643,
				p00013c = c000603.m00109a((float)p0.p000644),
				p0000ce = ((p0.p000646 ? FontStyle.Bold : FontStyle.Regular) | (p0.p000649 ? FontStyle.Italic : FontStyle.Regular)),
				p0000e8 = p0.p000645,
				p000597 = c00019b.f00009e,
				p00068d = (p0.p000647 ? enum00059c.f0010a0 : (p0.p000648 ? enum00059c.f0010a1 : enum00059c.f0000e3)),
				p0005a1 = p0.p00064a
			};
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x0007A788 File Offset: 0x00078988
		internal static c000578 m000986(ShapeBase p0, c000589 p1)
		{
			c000578 c = new c000578(p1);
			c.p000326 = p0.WrapType;
			c.p000322 = p0.HorizontalAlignment;
			c.p0002ef = p0.VerticalAlignment;
			c.p000324 = p0.RelativeHorizontalPosition;
			c.p000325 = p0.RelativeVerticalPosition;
			c.p000171 = (float)p0.Left;
			c.p000172 = (float)p0.Top;
			if (p0.WrapType != WrapType.Inline)
			{
				if (p0.BehindText)
				{
					c.p000659 = -Math.Max(1, int.MaxValue - p0.ZOrder);
				}
				else
				{
					c.p000659 = Math.Max(1, p0.ZOrder);
				}
			}
			else
			{
				c.p000659 = 0;
			}
			return c;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0007A83C File Offset: 0x00078A3C
		internal static c00058e m000987(Node p0, c000589 p1)
		{
			c00028a c00028a = c0002f6.m00098d(p0);
			c00058e c00058e = new c00058e(p1);
			c000597 p2 = c000597.m000f62(new c000597(p1)
			{
				p000419 = c0002f6.m000983(c00028a.p000218.ForegroundPatternColor),
				p000116 = c0002f6.m000983(c00028a.p000218.BackgroundPatternColor),
				p000418 = c00028a.p000218.Texture
			});
			c000599 c = new c000599(p1);
			if (c00028a.p0000c6 != null)
			{
				c.set_p000013(BorderType.Left, c000598.m000f62(p1, (float)c00028a.p0000c6.LineWidth, c00028a.p0000c6.LineStyle, c00028a.p0000c6.Color, (float)c00028a.p0000c6.DistanceFromText, c00028a.p0000c6.Shadow, c00028a.p0000c6.p0002c6));
			}
			if (c00028a.p0000c4 != null)
			{
				c.set_p000013(BorderType.Top, c000598.m000f62(p1, (float)c00028a.p0000c4.LineWidth, c00028a.p0000c4.LineStyle, c00028a.p0000c4.Color, (float)c00028a.p0000c4.DistanceFromText, c00028a.p0000c4.Shadow, c00028a.p0000c4.p0002c6));
			}
			if (c00028a.p0000c7 != null)
			{
				c.set_p000013(BorderType.Right, c000598.m000f62(p1, (float)c00028a.p0000c7.LineWidth, c00028a.p0000c7.LineStyle, c00028a.p0000c7.Color, (float)c00028a.p0000c7.DistanceFromText, c00028a.p0000c7.Shadow, c00028a.p0000c7.p0002c6));
			}
			if (c00028a.p0000c5 != null)
			{
				c.set_p000013(BorderType.Bottom, c000598.m000f62(p1, (float)c00028a.p0000c5.LineWidth, c00028a.p0000c5.LineStyle, c00028a.p0000c5.Color, (float)c00028a.p0000c5.DistanceFromText, c00028a.p0000c5.Shadow, c00028a.p0000c5.p0002c6));
			}
			if (c00028a.p0005e3 != null)
			{
				c.set_p000013(BorderType.Horizontal, c000598.m000f62(p1, (float)c00028a.p0005e3.LineWidth, c00028a.p0005e3.LineStyle, c00028a.p0005e3.Color, (float)c00028a.p0005e3.DistanceFromText, c00028a.p0005e3.Shadow, c00028a.p0005e3.p0002c6));
			}
			int num = (c00028a.p00021c == null) ? 0 : c00028a.p00021c.Count;
			int[] array = new int[num];
			TabAlignment[] array2 = new TabAlignment[num];
			TabLeader[] array3 = new TabLeader[num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = c000603.m00109c((float)c00028a.p00021c[i].PositionTwips);
				array2[i] = c00028a.p00021c[i].Alignment;
				array3[i] = c00028a.p00021c[i].Leader;
			}
			int num2 = c000603.m00109c((float)c00028a.p0005d3);
			int num3 = c000603.m00109c((float)c00028a.p0005d4);
			if (0 > num3)
			{
				num2 += num3;
			}
			c00058e.p0005d4 = num3;
			c00058e.p0005d3 = num2;
			c00058e.p0005d5 = c000603.m00109c((float)c00028a.p0005d5);
			c00058e.p0005d7 = (c00028a.p0005d8 ? -1 : c000603.m00109c((float)c00028a.p0005d7));
			c00058e.p0005d9 = (c00028a.p0005da ? -1 : c000603.m00109c((float)c00028a.p0005d9));
			c00058e.p00013f = c000603.m00109c((float)c00028a.p00013f);
			c00058e.p0005cb = c00028a.p0005cb;
			c00058e.p0005d6 = c00028a.p0005d6;
			c00058e.p00067a = c00028a.p0005cd;
			c00058e.p00067b = c00028a.p0005ce;
			c00058e.p00057d = c00028a.p0005cf;
			c00058e.p00067c = c00028a.p0005e6;
			c00058e.p00067d = c00028a.p0005cc;
			c00058e.p00067e = c00028a.p0002ee;
			c00058e.p0005db = c00028a.p0005db;
			if (c00028a.p0005d0)
			{
				c00058e.p000683 = p0.Document.Lists.m000c1e(c00028a.p0002f2, c00028a.p000093).Alignment;
			}
			c00058e.p000218 = p2;
			c00058e.p000452 = c;
			c00058e.p00067f = array;
			c00058e.p000680 = array2;
			c00058e.p000681 = array3;
			return c00058e;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x0007AC50 File Offset: 0x00078E50
		private static c00028a m00098d(Node p0)
		{
			if (p0.NodeType != NodeType.Paragraph)
			{
				return ((Row)p0).LastCell.LastParagraph.m000c26(true);
			}
			return ((Paragraph)p0).m000c26(true);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x0007AC80 File Offset: 0x00078E80
		internal static c00057b m000988(Node p0, c000589 p1)
		{
			c000068 c = (p0.NodeType == NodeType.Row) ? ((Row)p0).LastCell.m0012e6() : ((Paragraph)p0).p00063c.m0012e6();
			c00057b c00057b = new c00057b(p1);
			c000597 c2 = new c000597(p1);
			if (c.p000218 != null)
			{
				c2.p000419 = c0002f6.m000983(c.p000218.ForegroundPatternColor);
				c2.p000116 = c0002f6.m000983(c.p000218.BackgroundPatternColor);
				c2.p000418 = c.p000218.Texture;
			}
			c2 = c000597.m000f62(c2);
			c000599 c3 = new c000599(p1);
			if (c.p0000c6 != null)
			{
				c3.set_p000013(BorderType.Left, c000598.m000f62(p1, (float)c.p0000c6.LineWidth, c.p0000c6.LineStyle, c.p0000c6.Color, (float)c.p0000c6.DistanceFromText, c.p0000c6.Shadow, c.p0000c6.p0002c6));
			}
			if (c.p0000c4 != null)
			{
				c3.set_p000013(BorderType.Top, c000598.m000f62(p1, (float)c.p0000c4.LineWidth, c.p0000c4.LineStyle, c.p0000c4.Color, (float)c.p0000c4.DistanceFromText, c.p0000c4.Shadow, c.p0000c4.p0002c6));
			}
			if (c.p0000c7 != null)
			{
				c3.set_p000013(BorderType.Right, c000598.m000f62(p1, (float)c.p0000c7.LineWidth, c.p0000c7.LineStyle, c.p0000c7.Color, (float)c.p0000c7.DistanceFromText, c.p0000c7.Shadow, c.p0000c7.p0002c6));
			}
			if (c.p0000c5 != null)
			{
				c3.set_p000013(BorderType.Bottom, c000598.m000f62(p1, (float)c.p0000c5.LineWidth, c.p0000c5.LineStyle, c.p0000c5.Color, (float)c.p0000c5.DistanceFromText, c.p0000c5.Shadow, c.p0000c5.p0002c6));
			}
			if (c.p0006b5 != null)
			{
				c3.set_p000013(BorderType.DiagonalDown, c000598.m000f62(p1, (float)c.p0006b5.LineWidth, c.p0006b5.LineStyle, c.p0006b5.Color, (float)c.p0006b5.DistanceFromText, c.p0006b5.Shadow, c.p0006b5.p0002c6));
			}
			if (c.p0006b6 != null)
			{
				c3.set_p000013(BorderType.DiagonalUp, c000598.m000f62(p1, (float)c.p0006b6.LineWidth, c.p0006b6.LineStyle, c.p0006b6.Color, (float)c.p0006b6.DistanceFromText, c.p0006b6.Shadow, c.p0006b6.p0002c6));
			}
			c00057b.p000672 = (c.p0000b8 == CellMerge.Previous);
			c00057b.p000673 = c.p0006b3;
			c00057b.p0002ef = c.p0002ef;
			c00057b.p000670 = c000603.m00109c((float)c.p000670);
			c00057b.p00066d = c000603.m00109c((float)c.p00066d);
			c00057b.p00066f = c000603.m00109c((float)c.p00066f);
			c00057b.p00066e = c000603.m00109c((float)c.p00066e);
			c00057b.p000671 = c000602.m001087(c.p000030.p0004a5, c.p000030.p00000a);
			c0002f6.m00098e(p0, c, c00057b);
			c00057b.p000218 = c2;
			c00057b.p000452 = c3;
			return c00057b;
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x0007AFD8 File Offset: 0x000791D8
		internal static c00057c m000989(Row p0, c000589 p1)
		{
			c000066 p0000ba = p0.p0000ba;
			return new c00057c(p1)
			{
				p000674 = p0000ba.p000674,
				p0000b3 = c000603.m00109c((float)p0000ba.p0000b3),
				p000675 = p0000ba.p0006aa,
				p000676 = p0000ba.p0006a9,
				p0005d3 = c000603.m00109c((float)p0000ba.p0005d3),
				p0005cb = p0000ba.p0005cb
			};
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0007B048 File Offset: 0x00079248
		internal static c000579 m00098a(Table p0, c000589 p1)
		{
			c000066 p0000ba = p0.FirstRow.p0000ba;
			return new c000579(p1)
			{
				f0010da = c000603.m00109c((float)p0000ba.p0005d3),
				p00044f = new int[0],
				f001f35 = p0000ba.p0006a8,
				f001ad2 = c000602.m001087(p0000ba.p000030.p0004a5, p0000ba.p000030.p00000a)
			};
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x0007B0B4 File Offset: 0x000792B4
		internal static c0005aa m00098b(Section p0, c000589 p1)
		{
			c0001d1 p2 = p0.Document.p000619;
			c0001e0 p0000ae = p0.p0000ae;
			c0005aa c0005aa = new c0005aa(p1);
			int num = p0000ae.p00034e;
			if (num == 0)
			{
				num = 1;
			}
			int[] array = new int[num];
			int[] array2 = new int[num];
			if (p0000ae.p00058c)
			{
				for (int i = 0; i < num; i++)
				{
					array2[i] = c000603.m00109c((float)p0000ae.p00058d);
				}
				int num2 = c000603.m00109c((float)(p0000ae.p000444 - p0000ae.p000446 - p0000ae.p000447 - ((p2.p00013a && !p2.f0009aa) ? p0000ae.p000454 : 0) - (num - 1) * p0000ae.p00058d));
				int num3 = num2 / num;
				for (int j = 0; j < num; j++)
				{
					array[j] = num3;
				}
				num3 = num2 - num3 * num;
				for (int k = 0; k < num3; k++)
				{
					array[k]++;
				}
			}
			else
			{
				for (int l = 0; l < num; l++)
				{
					array2[l] = c000603.m00109c((float)p0000ae.p00034f.get_p000013(l).p00034d);
				}
				for (int m = 0; m < num; m++)
				{
					array[m] = c000603.m00109c((float)p0000ae.p00034f.get_p000013(m).p00034c);
				}
			}
			c0005aa.p000443 = p0000ae.p000443;
			c0005aa.p000444 = c000603.m00109c((float)p0000ae.p000444);
			c0005aa.p000445 = c000603.m00109c((float)p0000ae.p000445);
			c0005aa.p000446 = c000603.m00109c((float)p0000ae.p000446);
			c0005aa.p000447 = c000603.m00109c((float)p0000ae.p000447);
			c0005aa.p000448 = c000603.m00109c((float)p0000ae.p000448);
			c0005aa.p000449 = c000603.m00109c((float)p0000ae.p000449);
			c0005aa.p00044a = c000603.m00109c((float)p0000ae.p00044a);
			c0005aa.p00044b = c000603.m00109c((float)p0000ae.p00044b);
			c0005aa.p00044c = p0000ae.p00058c;
			c0005aa.p00044d = p0000ae.p000585;
			c0005aa.p00044f = array;
			c0005aa.p00044e = array2;
			c0005aa.p000455 = p0000ae.p000583;
			c0005aa.p000454 = c000603.m00109c((float)p0000ae.p000454);
			c0005aa.p000451 = p0000ae.p000451;
			c0005aa.p000450 = p0000ae.p000450;
			c0005aa.p000453 = p0000ae.p00058b;
			c0005aa.p000456 = (p0000ae.p000584 ? p0000ae.p000456 : -1);
			c0005aa.p000457 = p0000ae.p000457;
			c0005aa.p000458 = p0000ae.p000458;
			c000599 c = new c000599(p1);
			if (p0000ae.p0000c6 != null)
			{
				c.set_p000013(BorderType.Left, c000598.m000f62(p1, (float)p0000ae.p0000c6.LineWidth, p0000ae.p0000c6.LineStyle, p0000ae.p0000c6.Color, (float)p0000ae.p0000c6.DistanceFromText, p0000ae.p0000c6.Shadow, p0000ae.p0000c6.p0002c6));
			}
			if (p0000ae.p0000c4 != null)
			{
				c.set_p000013(BorderType.Top, c000598.m000f62(p1, (float)p0000ae.p0000c4.LineWidth, p0000ae.p0000c4.LineStyle, p0000ae.p0000c4.Color, (float)p0000ae.p0000c4.DistanceFromText, p0000ae.p0000c4.Shadow, p0000ae.p0000c4.p0002c6));
			}
			if (p0000ae.p0000c7 != null)
			{
				c.set_p000013(BorderType.Right, c000598.m000f62(p1, (float)p0000ae.p0000c7.LineWidth, p0000ae.p0000c7.LineStyle, p0000ae.p0000c7.Color, (float)p0000ae.p0000c7.DistanceFromText, p0000ae.p0000c7.Shadow, p0000ae.p0000c7.p0002c6));
			}
			if (p0000ae.p0000c5 != null)
			{
				c.set_p000013(BorderType.Bottom, c000598.m000f62(p1, (float)p0000ae.p0000c5.LineWidth, p0000ae.p0000c5.LineStyle, p0000ae.p0000c5.Color, (float)p0000ae.p0000c5.DistanceFromText, p0000ae.p0000c5.Shadow, p0000ae.p0000c5.p0002c6));
			}
			c0005aa.p000452 = c000599.m000f62(c);
			return c0005aa;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x0007B4B8 File Offset: 0x000796B8
		internal static c00058f m00098c(Document p0, c000589 p1)
		{
			return new c00058f(p1)
			{
				p000688 = c000603.m00109a((float)p0.DefaultTabStop),
				p000686 = !p0.CompatibilityOptions.NoColumnBalance,
				p000685 = !p0.p000619.f0009a9,
				p000684 = !p0.p000619.f0009a8,
				p000689 = p0.p000619.f0009ca,
				p000301 = (p0.p000619.p00013a && !p0.p000619.f0009aa),
				p000687 = !p0.CompatibilityOptions.DoNotUseHTMLParagraphAutoSpacing
			};
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x0007B564 File Offset: 0x00079764
		private Hashtable p00025a
		{
			get
			{
				if (this.f000fa8 == null)
				{
					this.f000fa8 = new Hashtable();
					foreach (object obj in this.f0000cf.FontInfos)
					{
						FontInfo fontInfo = (FontInfo)obj;
						if (c0001c3.m00064e(fontInfo.Name) && c0001c3.m00064e(fontInfo.AltName))
						{
							this.f000fa8[fontInfo.Name] = fontInfo.AltName;
						}
					}
				}
				return this.f000fa8;
			}
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x0007B608 File Offset: 0x00079808
		private static void m00098e(Node p0, c000068 p1, c00057b p2)
		{
			if (!p2.p000671.p0004a0)
			{
				return;
			}
			Row row = null;
			switch (p0.NodeType)
			{
			case NodeType.Row:
				row = (Row)p0.ParentNode.FirstChild;
				break;
			case NodeType.Paragraph:
				row = (Row)p0.ParentNode.ParentNode.ParentNode.FirstChild;
				break;
			}
			if (!row.p0000ba.p0006a8 && 0 < p1.p0000e9)
			{
				p2.p000671 = c000602.m001087(p1.p0000e9, enum0001bb.f000923);
			}
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x0007B69C File Offset: 0x0007989C
		internal static c0001fe m00098f(Node p0)
		{
			c0001fe c0001fe = null;
			NodeType nodeType = p0.NodeType;
			switch (nodeType)
			{
			case NodeType.Row:
			{
				Row row = (Row)p0;
				c0001fe = row.LastCell.LastParagraph.m001388(true);
				goto IL_A5;
			}
			case NodeType.Cell:
			case NodeType.BookmarkStart:
			case NodeType.BookmarkEnd:
				break;
			case NodeType.Paragraph:
			{
				Paragraph paragraph = (Paragraph)p0;
				c0001fe = paragraph.m001388(true);
				goto IL_A5;
			}
			case NodeType.GroupShape:
			case NodeType.Shape:
			{
				ShapeBase shapeBase = (ShapeBase)p0;
				c0001fe = shapeBase.m000875(true);
				goto IL_A5;
			}
			default:
				if (nodeType == NodeType.FieldStart)
				{
					throw new InvalidOperationException();
				}
				break;
			}
			Footnote footnote = p0 as Footnote;
			if (footnote != null)
			{
				c0001fe = footnote.m000875(true);
			}
			else
			{
				Inline inline = p0 as Inline;
				if (inline != null)
				{
					c0001fe = inline.m000875(true);
				}
			}
			IL_A5:
			if (c0001fe == null)
			{
				c0001fe = new c0001fe();
			}
			return c0001fe;
		}

		// Token: 0x04001800 RID: 6144
		private Hashtable f000fa8;

		// Token: 0x04001801 RID: 6145
		private readonly Document f0000cf;

		// Token: 0x04001802 RID: 6146
		private c000591 f000fa9;

		// Token: 0x04001803 RID: 6147
		private c000589 f000faa;
	}
}
