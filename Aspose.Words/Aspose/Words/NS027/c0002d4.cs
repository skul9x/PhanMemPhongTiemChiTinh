using System;
using System.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS013;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D6 RID: 726
	internal class c0002d4 : c0002c7
	{
		// Token: 0x06001991 RID: 6545 RVA: 0x000767A4 File Offset: 0x000749A4
		internal c0002d4(c00057e part) : base(part)
		{
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x000767B0 File Offset: 0x000749B0
		// (set) Token: 0x06001993 RID: 6547 RVA: 0x000767CC File Offset: 0x000749CC
		internal string p00007c
		{
			get
			{
				if (this.f0004ff != null)
				{
					return this.f0004ff;
				}
				return this.p000027.p00007c;
			}
			set
			{
				this.f0004ff = value;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x000767D8 File Offset: 0x000749D8
		internal string p000236
		{
			get
			{
				if (this.f000f65 == null)
				{
					if (this.p000027.p000238 == 25604)
					{
						c0005ac c0005ac = (c0005ac)this.p000027;
						if (c0005ac.p000364 != null && 0 < c0005ac.p000364.Length)
						{
							this.f000f65 = c0005ac.p000364;
						}
					}
					if (this.f000f65 == null)
					{
						c0005d5 c0005d = c0002d4.m000930(this.p000027, FieldType.FieldHyperlink);
						if (c0005d != null)
						{
							this.f000f65 = c0005d.p000495;
						}
					}
				}
				return this.f000f65;
			}
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00076864 File Offset: 0x00074A64
		internal static c0005d5 m000930(c00057a p0, FieldType p1)
		{
			c0005d5 c0005d = null;
			while (p0 != null)
			{
				c0005d = (p0 as c0005d5);
				if (c0005d != null && (p1 == FieldType.FieldNone || c0005d.p00037b == p1))
				{
					break;
				}
				p0 = p0.p00065c;
			}
			if (c0005d != null && c0005d.p00037b != p1)
			{
				c0005d = null;
			}
			return c0005d;
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x000768A8 File Offset: 0x00074AA8
		internal c0001d4 p000237
		{
			get
			{
				if (this.f000f66 == null)
				{
					Font f0007c = this.p000027.p00022b.p000690.f0007c4.f0007c4;
					this.f000f66 = c0001d4.m000694(f0007c.Name, f0007c.SizeInPoints, f0007c.Style);
				}
				return this.f000f66;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x000768FC File Offset: 0x00074AFC
		internal c00058a p000238
		{
			get
			{
				return this.p000027.p000238;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x0007690C File Offset: 0x00074B0C
		internal float p000239
		{
			get
			{
				return c000603.m00109b(this.p000027.p000239);
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x00076920 File Offset: 0x00074B20
		internal RectangleF p000226
		{
			get
			{
				return c000603.m00109b(this.p000027.p000668);
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x00076934 File Offset: 0x00074B34
		internal RectangleF p000221
		{
			get
			{
				return new RectangleF(this.p000171, this.p000224, this.p0000e9, this.p000222);
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x00076954 File Offset: 0x00074B54
		private float p000224
		{
			get
			{
				return c000603.m00109b(this.p000027.p0003ee);
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x00076968 File Offset: 0x00074B68
		private float p000222
		{
			get
			{
				return c000603.m00109b(this.p000027.p0000b3);
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x0007697C File Offset: 0x00074B7C
		internal Font p000142
		{
			get
			{
				if (this.f000a0a == null)
				{
					c000590 p00022b = this.p000027.p00022b;
					this.f000a0a = new Font();
					this.f000a0a.Name = p00022b.p0000a1;
					this.f000a0a.Size = (double)c000603.m00109b(p00022b.p00013c);
					this.f000a0a.Color = p00022b.p0000e8;
					this.f000a0a.Bold = p00022b.p00013d;
					this.f000a0a.Italic = p00022b.p00013e;
					this.f000a0a.Hidden = p00022b.p00068f;
					this.f000a0a.Underline = p00022b.p0005a1;
					this.f000a0a.UnderlineColor = p00022b.p0005b7;
					this.f000a0a.Position = (double)c000603.m00109b(p00022b.p000250);
					this.f000a0a.AllCaps = (p00022b.p00068b == enum00059a.f00172f);
					this.f000a0a.SmallCaps = (p00022b.p00068b == enum00059a.f001a84);
					this.f000a0a.Superscript = (p00022b.p00068c == enum00059b.f0000e9);
					this.f000a0a.Subscript = (p00022b.p00068c == enum00059b.f0000ea);
					this.f000a0a.StrikeThrough = (p00022b.p00068e == enum00059d.f001a86);
					this.f000a0a.DoubleStrikeThrough = (p00022b.p00068e == enum00059d.f000c97);
					this.f000a0a.Emboss = (p00022b.p00068d == enum00059c.f0010a0);
					this.f000a0a.Engrave = (p00022b.p00068d == enum00059c.f0010a1);
					this.f000a0a.Outline = (p00022b.p00068d == enum00059c.f00109c || p00022b.p00068d == enum00059c.f001a85);
					this.f000a0a.Shadow = (p00022b.p00068d == enum00059c.f000a3d || p00022b.p00068d == enum00059c.f001a85);
					this.f000a0a.HighlightColor = p00022b.p000597;
					if (!this.p000027.p000288.p00042b && !this.p000027.p00066c)
					{
						this.f000a0a.Shading.ForegroundPatternColor = p00022b.p000218.p000419;
						this.f000a0a.Shading.BackgroundPatternColor = p00022b.p000218.p000116;
						this.f000a0a.Shading.Texture = p00022b.p000218.p000418;
						this.f000a0a.Border.LineWidth = (double)p00022b.p0005b3.p00041a;
						this.f000a0a.Border.LineStyle = p00022b.p0005b3.p0000e7;
						this.f000a0a.Border.Color = p00022b.p0005b3.p0000e8;
						this.f000a0a.Border.DistanceFromText = (double)p00022b.p0005b3.p0000d3;
						this.f000a0a.Border.Shadow = p00022b.p0005b3.p00041b;
						this.f000a0a.Border.p0002c6 = p00022b.p0005b3.p00041c;
					}
				}
				return this.f000a0a;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00076C64 File Offset: 0x00074E64
		internal bool p00023a
		{
			get
			{
				return this.p000027.p00023a;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x00076C74 File Offset: 0x00074E74
		internal bool p00023b
		{
			get
			{
				return this.p000027.p00023b;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x00076C84 File Offset: 0x00074E84
		internal bool p00023c
		{
			get
			{
				return this.p000027.p00022b.p0005a1 != Underline.None;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x00076C9C File Offset: 0x00074E9C
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x00076CDC File Offset: 0x00074EDC
		internal override PointF p0001ed
		{
			get
			{
				if (this.f000f67 == null)
				{
					this.f000f67 = c000603.m00109b(new Point(this.p000027.p000666, this.p000027.p00023e));
				}
				return (PointF)this.f000f67;
			}
			set
			{
				this.f000f67 = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x00076CEC File Offset: 0x00074EEC
		internal override float p0000e9
		{
			get
			{
				if (this.f000f20 != null)
				{
					return base.p0000e9;
				}
				return 0f;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x00076D04 File Offset: 0x00074F04
		internal override float p0000b3
		{
			get
			{
				if (this.f000f20 != null)
				{
					return base.p0000b3;
				}
				return 0f;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x00076D1C File Offset: 0x00074F1C
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x00076D24 File Offset: 0x00074F24
		internal virtual c0005a9 p00023d
		{
			get
			{
				return this.f000f68;
			}
			set
			{
				this.f000f68 = value;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x00076D30 File Offset: 0x00074F30
		protected c00057a p000027
		{
			get
			{
				return this.f000f20 as c00057a;
			}
		}

		// Token: 0x040017CB RID: 6091
		private string f0004ff;

		// Token: 0x040017CC RID: 6092
		private string f000f65;

		// Token: 0x040017CD RID: 6093
		private c0001d4 f000f66;

		// Token: 0x040017CE RID: 6094
		private Font f000a0a;

		// Token: 0x040017CF RID: 6095
		protected object f000f67;

		// Token: 0x040017D0 RID: 6096
		private c0005a9 f000f68;
	}
}
