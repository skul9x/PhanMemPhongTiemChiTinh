using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C4 RID: 1476
	internal class c000640
	{
		// Token: 0x06003921 RID: 14625 RVA: 0x00132F64 File Offset: 0x00131164
		internal c000640(c000624 context, c00062a resources, c00062f stream)
		{
			this.f000129 = context;
			this.f001c15 = resources;
			this.f000560 = stream;
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x00133004 File Offset: 0x00131204
		internal void m001186(Pen p0)
		{
			if (p0.PenType == PenType.SolidColor)
			{
				this.f000129.p0004e9.m000169(p0.Color, true, this.f000560);
			}
			else
			{
				this.m001187(p0.Brush, true);
			}
			this.f000129.p0004e9.m001154(p0.Width, this.f000560);
			int num = c000640.m001188(p0);
			this.f000129.p0004e9.m001155(num, this.f000560);
			int p = c000640.m001189(p0);
			this.f000129.p0004e9.m001156(p, this.f000560);
			if (p0.LineJoin == LineJoin.MiterClipped)
			{
				this.f000129.p0004e9.m001157(p0.MiterLimit, this.f000560);
			}
			if (p0.DashStyle != DashStyle.Solid)
			{
				int num2 = 0;
				if (num == 0)
				{
					num2 = c000640.m00118a(p0);
					this.f000129.p0004e9.m001155(num2, this.f000560);
				}
				float[] p2 = c000640.m00118b(p0, num != 0 || num2 != 0);
				c000625.m001158(p2, p0.DashOffset, this.f000560);
			}
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x00133114 File Offset: 0x00131314
		internal void m001187(Brush p0, bool p1)
		{
			SolidBrush solidBrush = p0 as SolidBrush;
			if (solidBrush != null)
			{
				this.f000129.p0004e9.m000169(solidBrush.Color, p1, this.f000560);
				return;
			}
			c00063f c00063f = this.f001c15.m00115f(p0);
			this.f000129.p0004e9.m00114f(c000627.p00000e, p1, this.f000560);
			this.f000560.m001137("/{0} {1}", c00063f.p0004e6, p1 ? "SCN" : "scn");
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x00133198 File Offset: 0x00131398
		internal void m0007c5(c000659 p0, PointF p1, SizeF p2)
		{
			this.f000129.p0004e9.m00114c(this.f000560);
			Matrix p3 = new Matrix(p2.Width, 0f, 0f, -p2.Height, p1.X, p1.Y + p2.Height);
			this.f000129.p0004e9.m00114e(p3, this.f000560);
			c00065b c00065b = this.f001c15.m001161(p0);
			this.f000560.m001137("/{0} Do", c00065b.p0004e6);
			this.f000129.p0004e9.m00114d(this.f000560);
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x00133240 File Offset: 0x00131440
		private static int m001188(Pen p0)
		{
			switch (p0.StartCap)
			{
			case LineCap.Square:
				return 2;
			case LineCap.Round:
				return 1;
			default:
				switch (p0.EndCap)
				{
				case LineCap.Square:
					return 2;
				case LineCap.Round:
					return 1;
				default:
					return 0;
				}
				break;
			}
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x00133288 File Offset: 0x00131488
		private static int m001189(Pen p0)
		{
			switch (p0.LineJoin)
			{
			case LineJoin.Bevel:
				return 2;
			case LineJoin.Round:
				return 1;
			default:
				return 0;
			}
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x001332B4 File Offset: 0x001314B4
		private static int m00118a(Pen p0)
		{
			DashCap dashCap = p0.DashCap;
			if (dashCap == DashCap.Round)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x001332D0 File Offset: 0x001314D0
		private static float[] m00118b(Pen p0, bool p1)
		{
			float[] array;
			switch (p0.DashStyle)
			{
			case DashStyle.Solid:
				array = c000640.f001c18;
				break;
			case DashStyle.Dash:
				array = c000640.f001c19;
				break;
			case DashStyle.Dot:
				array = c000640.f001c1a;
				break;
			case DashStyle.DashDot:
				array = c000640.f001c1b;
				break;
			case DashStyle.DashDotDot:
				array = c000640.f001c1c;
				break;
			case DashStyle.Custom:
				array = p0.DashPattern;
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown dash style."));
			}
			array = (array.Clone() as float[]);
			c000640.m00118c(p0, array, p1);
			return array;
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x0013335C File Offset: 0x0013155C
		private static void m00118c(Pen p0, float[] p1, bool p2)
		{
			float num = Math.Max(p0.Width, 1f);
			for (int i = 0; i < p1.Length; i++)
			{
				if (c0001c3.m00063f((long)i))
				{
					float num2 = p1[i];
					if (p2)
					{
						num2 += 1f;
					}
					p1[i] = num2 * num;
				}
				else
				{
					float num3 = p1[i];
					if (p2)
					{
						num3 -= 1f;
					}
					p1[i] = num3 * num;
				}
			}
		}

		// Token: 0x040028ED RID: 10477
		private readonly c000624 f000129;

		// Token: 0x040028EE RID: 10478
		private readonly c00062f f000560;

		// Token: 0x040028EF RID: 10479
		private readonly c00062a f001c15;

		// Token: 0x040028F0 RID: 10480
		private static readonly float[] f001c18 = new float[0];

		// Token: 0x040028F1 RID: 10481
		private static readonly float[] f001c19 = new float[]
		{
			3f,
			1f
		};

		// Token: 0x040028F2 RID: 10482
		private static readonly float[] f001c1a = new float[]
		{
			1f,
			1f
		};

		// Token: 0x040028F3 RID: 10483
		private static readonly float[] f001c1b = new float[]
		{
			3f,
			1f,
			1f,
			1f
		};

		// Token: 0x040028F4 RID: 10484
		private static readonly float[] f001c1c = new float[]
		{
			3f,
			1f,
			1f,
			1f,
			1f,
			1f
		};
	}
}
