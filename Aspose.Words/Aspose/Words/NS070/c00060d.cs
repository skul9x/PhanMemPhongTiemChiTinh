using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS027;
using Aspose.Words.NS067;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x02000593 RID: 1427
	internal class c00060d
	{
		// Token: 0x0600370D RID: 14093 RVA: 0x00128EB0 File Offset: 0x001270B0
		internal c00060d(c00060a context)
		{
			this.f000129 = context;
			this.f001b3c = new c000604(enum000605.f001a37);
			this.f001b3b = new c00060e(context);
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x00128F10 File Offset: 0x00127110
		internal void m0010cc(c0002d5 p0)
		{
			this.f001aed = p0;
			if (this.f001aed.p00023f > this.f001aed.p00023e)
			{
				this.f001b3d = true;
				c0005f9 c0005f = this.f000129.m0010bd(this.f001aed.p0001ed);
				c0005f.p00048a = c0005f1.m001076(new RectangleF(0f, 0f, this.f001aed.p0000e9, this.f001aed.p0000b3));
				return;
			}
			this.f001b3d = false;
			this.f000129.m0010c2(this.f001aed.p0001ed);
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x00128FA8 File Offset: 0x001271A8
		internal void m0010cd()
		{
			this.f001b3b.m0010e8();
			if (this.f001b3d)
			{
				this.f000129.m000abd();
			}
			else
			{
				this.f000129.m0010c2(PointF.Empty);
			}
			if (this.f000129.p00043a.p000082)
			{
				this.f000129.m0010c1(new RectangleF(this.f001aed.p000171, this.f001aed.p000172, this.f001aed.p0000e9, this.f001aed.p0000b3), Color.Blue);
			}
			this.f001aed = null;
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x00129040 File Offset: 0x00127240
		internal void m0010ce(c0002d6 p0)
		{
			this.m0010de(p0);
			this.m0010d4(p0);
			this.m0010df(p0);
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x00129058 File Offset: 0x00127258
		internal void m0010cf(c0002dc p0)
		{
			this.m0010de(p0);
			if (!this.f000129.p00043a.p00007e)
			{
				this.m0010d4(p0);
			}
			else
			{
				int num = p0.p000238;
				if (num != 9747)
				{
					if (num == 10754)
					{
						this.m0010d6(p0, c0002dd.f000f82, p0.p000237);
						goto IL_87;
					}
					switch (num)
					{
					case 10768:
					case 10769:
					case 10770:
						break;
					default:
						this.m0010d4(p0);
						goto IL_87;
					}
				}
				this.m0010d6(p0, c0002dd.f000f83, p0.p000237);
			}
			IL_87:
			this.m0010df(p0);
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x001290F4 File Offset: 0x001272F4
		internal void m0010d0(c0002d7 p0)
		{
			this.m0010de(p0);
			if (this.f000129.p00043a.p000080)
			{
				c0001d4 p = c0001d4.m000694("Wingdings 3", 12f, FontStyle.Regular);
				this.m0010d6(p0, "", p);
			}
			this.m0010dc(p0);
			this.m0010df(p0);
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x00129148 File Offset: 0x00127348
		internal void m0010d1(c0002da p0)
		{
			if (!this.f000129.p00043a.p00007f)
			{
				return;
			}
			this.f000129.m000726(p0.p000142.Shading);
			switch (p0.p000246)
			{
			case enum0002db.f000f32:
				this.m0010da(p0.p0001ed);
				break;
			case enum0002db.f000f30:
				this.m0010d9(p0.p0001ed, ".....Page Break.....");
				break;
			case enum0002db.f000f31:
				this.m0010d9(p0.p0001ed, ".....Column Break.....");
				break;
			case enum0002db.f000a31:
			case enum0002db.f000f2a:
				this.m0010d8(p0, "¶");
				break;
			case enum0002db.f000f2e:
				this.m0010d8(p0, "¤");
				break;
			case enum0002db.f000f6c:
				this.m0010d9(p0.p0001ed, ":::::Section Break (Next Page):::::");
				break;
			case enum0002db.f000f6d:
				this.m0010d9(p0.p0001ed, ":::::Section Break (Continuous):::::");
				break;
			case enum0002db.f000f6e:
				this.m0010d9(p0.p0001ed, ":::::Section Break (Even Page):::::");
				break;
			case enum0002db.f000f6f:
				this.m0010d9(p0.p0001ed, ":::::Section Break (Odd Page):::::");
				break;
			case enum0002db.f000f70:
				this.m0010d9(p0.p0001ed, ":::::End of Section:::::");
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown end of line type."));
			}
			c0005ef c0005ef = (c0005ef)this.f000129.p000288.get_p000013(this.f000129.p000288.p000006 - 1);
			c0005ef.p00048d = p0.p000238;
			this.f000129.m000727(p0.p000142.Shading);
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x001292DC File Offset: 0x001274DC
		internal void m0010d2(c0002d8 p0)
		{
			this.m0010de(p0);
			PointF p = new PointF(p0.p0001ed.X, p0.p0001ed.Y - p0.p000241.Height);
			p = this.f000129.m000600(p);
			c0005f9 c0005f = p0.m000931(this.f000129.p00043a);
			if (c0005f.p000489 == null)
			{
				c0005f.p000489 = new Matrix();
			}
			c0005f.p000489.Translate(p.X, p.Y, MatrixOrder.Append);
			c0005f.p000495 = this.m0010d7(p0);
			c0005eb p2 = c0005f;
			this.f000129.m0010c0(p2);
			this.m0010df(p0);
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x00129398 File Offset: 0x00127598
		internal virtual void m0010d3(c0002d9 p0)
		{
			c0005fb p = new c0005fb(this.f000129.m000600(p0.p0001ed), p0.p0000a1);
			this.f000129.m0010c0(p);
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x001293D0 File Offset: 0x001275D0
		private void m0010d4(c0002d4 p0)
		{
			Font p = p0.p000142;
			Color color = Color.Empty;
			Color outlineColor = Color.Empty;
			Color color2 = this.f000129.m000729(p0.p000142.Color);
			if (p.Outline)
			{
				outlineColor = color2;
			}
			else
			{
				color = color2;
			}
			if (p.Emboss || p.Engrave || p.Shadow)
			{
				outlineColor = Color.Gray;
			}
			c0005ef c0005ef = new c0005ef(p0.p000237, color, outlineColor, this.f000129.m000600(p0.p0001ed), this.m0010d5(p0.p00007c), new SizeF(p0.p000239, p0.p0000b3), 0f);
			c0005ef.p00048d = p0.p000238;
			c0005ef.p000495 = this.m0010d7(p0);
			this.f000129.m0010c0(c0005ef);
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x001294A4 File Offset: 0x001276A4
		private string m0010d5(string p0)
		{
			if (!this.f000129.p00043a.p00007e)
			{
				return p0;
			}
			if (p0 == ControlChar.f0015a1)
			{
				return c0002dd.f000f82;
			}
			return p0.Replace(ControlChar.f0015a1, c0002dd.f000f82);
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x001294E0 File Offset: 0x001276E0
		private void m0010d6(c0002d4 p0, string p1, c0001d4 p2)
		{
			SizeF size = this.f000160.m000559(p1, p2.p000142);
			PointF p3 = new PointF(p0.p0001ed.X + (p0.p000239 - size.Width) / 2f, p0.p0001ed.Y);
			c0005ef c0005ef = new c0005ef(p2, Color.Black, Color.Empty, this.f000129.m000600(p3), p1, size, 0f);
			c0005ef.p00048d = p0.p000238;
			c0005ef.p000495 = this.m0010d7(p0);
			this.f000129.m0010c0(c0005ef);
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x0012958C File Offset: 0x0012778C
		private c0005f8 m0010d7(c0002d4 p0)
		{
			if (p0.p000236 != null)
			{
				return new c0005f8(this.f000129.m000600(p0.p000221), p0.p000236);
			}
			return null;
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x001295B4 File Offset: 0x001277B4
		private void m0010d8(c0002d4 p0, string p1)
		{
			c0001d4 p2;
			if (c000286.m000861(p0.p000142.Name))
			{
				p2 = c0001d4.m000694("Times New Roman", (float)p0.p000142.Size, p0.p000142.Bold, p0.p000142.Italic);
			}
			else
			{
				p2 = p0.p000237;
			}
			Color p3 = this.f000129.m000729(p0.p000142.Color);
			this.m0010db(p0.p0001ed, p1, p2, p3);
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x00129630 File Offset: 0x00127830
		private void m0010d9(PointF p0, string p1)
		{
			c0001d4 p2 = c0001d4.m000694("Arial", 8f, FontStyle.Regular);
			this.m0010db(p0, p1, p2, Color.Black);
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x0012965C File Offset: 0x0012785C
		private void m0010da(PointF p0)
		{
			c0001d4 p = c0001d4.m000694("Wingdings 3", 12f, FontStyle.Regular);
			this.m0010db(p0, "", p, Color.Black);
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x0012968C File Offset: 0x0012788C
		private void m0010db(PointF p0, string p1, c0001d4 p2, Color p3)
		{
			SizeF size = this.f000160.m000559(p1, p2.p000142);
			c0005ef p4 = new c0005ef(p2, p3, Color.Empty, this.f000129.m000600(p0), p1, size, 0f);
			this.f000129.m0010c0(p4);
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x001296DC File Offset: 0x001278DC
		private void m0010dc(c0002d7 p0)
		{
			char c = c00060d.m0010dd(p0.p000240);
			if (c == '\0')
			{
				return;
			}
			float num = this.f000160.m000696(c, p0.p000237.p000142);
			int count = (int)(p0.p000239 / num);
			float num2 = p0.p000239 % num;
			string text = new string(c, count);
			this.m0010d4(new c0002d6(p0, text)
			{
				p0001ed = new PointF(p0.p0001ed.X + num2, p0.p0001ed.Y)
			});
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x0012976C File Offset: 0x0012796C
		private static char m0010dd(TabLeader p0)
		{
			switch (p0)
			{
			case TabLeader.Dots:
				return '.';
			case TabLeader.Dashes:
				return '-';
			case TabLeader.Line:
				return '_';
			case TabLeader.Heavy:
				return '_';
			case TabLeader.MiddleDot:
				return '∙';
			default:
				return '\0';
			}
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x001297AC File Offset: 0x001279AC
		private void m0010de(c0002d4 p0)
		{
			this.f000129.m000726(p0.p000142.Shading);
			this.m0010e1(p0);
			this.m0010e2(p0);
			this.m0010e0(p0);
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x001297DC File Offset: 0x001279DC
		private void m0010df(c0002d4 p0)
		{
			this.m0010e3(p0);
			this.f001b3b.m0010e7(p0);
			this.m0010e5(p0);
			this.f000129.m000727(p0.p000142.Shading);
			if (this.f000129.p00043a.p000082)
			{
				this.f000129.m0010c1(this.f000129.m000600(p0.p000221), Color.Green);
			}
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x0012984C File Offset: 0x00127A4C
		private void m0010e0(c0002d4 p0)
		{
			if (c0002d4.m000930((c00057a)p0.f000f20, FieldType.FieldNone) != null)
			{
				this.f000129.m0010be(c0005a9.f001aa4);
				c00060c.m0010ca(p0.p000226, this.f000129);
				this.f000129.m000abd();
			}
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x0012989C File Offset: 0x00127A9C
		private void m0010e1(c0002d4 p0)
		{
			c00060c.m0010c9(this.f000129.m000600(p0.p000226), p0.p000142.Shading, this.f000129);
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x001298C8 File Offset: 0x00127AC8
		private void m0010e2(c0002d4 p0)
		{
			if (p0.p000142.HighlightColor.ToArgb() != c00019b.f00009e.ToArgb())
			{
				this.f000129.m0010be(c0005a9.f001a9e);
				c0005f1 c0005f = c0005f1.m001076(this.f000129.m000600(p0.p000226));
				c0005f.p000112 = new SolidBrush(p0.p000142.HighlightColor);
				this.f000129.m0010c0(c0005f);
				this.f000129.m000abd();
			}
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x0012994C File Offset: 0x00127B4C
		private void m0010e3(c0002d4 p0)
		{
			if (p0.p000142.StrikeThrough)
			{
				float num = p0.p000142.m000c09(true) * 0.23f;
				float p = p0.p0001ed.Y - num;
				this.m0010e4(p0, p);
				return;
			}
			if (p0.p000142.DoubleStrikeThrough)
			{
				for (int i = 0; i < 2; i++)
				{
					float num2 = p0.p000142.m000c09(true) * c00060d.f001b3e[i];
					float p2 = p0.p0001ed.Y - num2;
					this.m0010e4(p0, p2);
				}
			}
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x001299E0 File Offset: 0x00127BE0
		private void m0010e4(c0002d4 p0, float p1)
		{
			PointF p2 = new PointF(p0.p0001ed.X, p1);
			PointF p3 = new PointF(p0.p0001ed.X + p0.p000239, p1);
			float width = p0.p000142.m000c09(true) * 0.05f;
			c0005f1 c0005f = c0005f1.m001077(this.f000129.m000600(p2), this.f000129.m000600(p3));
			c0005f.p000111 = new Pen(this.f000129.m000729(p0.p000142.Color), width);
			this.f000129.m0010c0(c0005f);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x00129A84 File Offset: 0x00127C84
		private void m0010e5(c0002d4 p0)
		{
			Border border = p0.p000142.Border;
			if (border.IsVisible)
			{
				if (!this.f001b3c.p0004a7)
				{
					this.f001b3c.m0010a8();
				}
				this.f001b3c.m0009e2(this.f000129.m000600(p0.p000221), p0.p00023a ? border : Border.f0014c8, p0.p00023b ? border : Border.f0014c8, border, border);
				if (p0.p00023b)
				{
					this.f001b3c.m0010a9(this.f000129);
				}
			}
		}

		// Token: 0x040027D7 RID: 10199
		private const float f001b39 = 0.05f;

		// Token: 0x040027D8 RID: 10200
		private const float f001b3a = 0.23f;

		// Token: 0x040027D9 RID: 10201
		private readonly c00060a f000129;

		// Token: 0x040027DA RID: 10202
		private readonly c00060e f001b3b;

		// Token: 0x040027DB RID: 10203
		private readonly c000604 f001b3c;

		// Token: 0x040027DC RID: 10204
		private c0002d5 f001aed;

		// Token: 0x040027DD RID: 10205
		private bool f001b3d;

		// Token: 0x040027DE RID: 10206
		private readonly c0001d5 f000160 = new c0001d5();

		// Token: 0x040027DF RID: 10207
		private static readonly float[] f001b3e = new float[]
		{
			0.18f,
			0.28f
		};
	}
}
