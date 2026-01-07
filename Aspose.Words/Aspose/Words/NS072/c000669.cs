using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E7 RID: 1511
	internal class c000669 : c00063f
	{
		// Token: 0x06003A48 RID: 14920 RVA: 0x00138048 File Offset: 0x00136248
		internal c000669(c000624 context, LinearGradientBrush brush) : base(context)
		{
			this.f0008ce = brush;
			this.f001cc1 = this.m0011cc();
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x001380B4 File Offset: 0x001362B4
		internal override void m001162(c000621 p0)
		{
			base.m001162(p0);
			p0.m000006(c000669.f001cc2);
			p0.m001138();
			p0.m00113a(c000669.f001cc5, c000669.f001cca);
			PointF[] array = this.m0011cb();
			p0.m00113a(c000669.f001cc7, new bool[]
			{
				this.f001cc8,
				this.f001cc9
			});
			p0.m00113a(c000669.f001cc4, "/" + c000627.p0004fd.p000500);
			p0.m00113a(c000669.f001cc3, new float[]
			{
				array[0].X,
				array[0].Y,
				array[1].X,
				array[1].Y
			});
			p0.m00113a(c000669.f001cc6, this.f001cc1.p0004e4);
			p0.m001139();
			base.m0007c1(p0);
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x001381A8 File Offset: 0x001363A8
		private PointF[] m0011cb()
		{
			float left = this.f0008ce.Rectangle.Left;
			float right = this.f0008ce.Rectangle.Right;
			float num = (this.f0008ce.Rectangle.Bottom - this.f0008ce.Rectangle.Top) / 2f;
			float y = num;
			this.f001cc9 = true;
			this.f001cc8 = true;
			return new PointF[]
			{
				new PointF(left, num),
				new PointF(right, y)
			};
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x00138258 File Offset: 0x00136458
		private c00066a m0011cc()
		{
			int num;
			float[,] array;
			if (this.f0008ce.Blend != null)
			{
				num = this.f0008ce.Blend.Positions.Length + 1;
				array = new float[num, 4];
				array[num - 1, 0] = 1f;
				for (byte b = 0; b < 3; b += 1)
				{
					array[num - 1, (int)(b + 1)] = c000669.m0011cd(this.f0008ce.LinearColors[1], b);
				}
				for (int i = 0; i < num - 1; i++)
				{
					float num2 = this.f0008ce.Blend.Positions[i];
					if (num2 <= 1f)
					{
						array[i, 0] = num2;
					}
					for (byte b2 = 0; b2 < 3; b2 += 1)
					{
						array[i, (int)(b2 + 1)] = this.f0008ce.Blend.Factors[i] * c000669.m0011cd(this.f0008ce.LinearColors[0], b2) + (1f - this.f0008ce.Blend.Factors[i]) * c000669.m0011cd(this.f0008ce.LinearColors[1], b2);
					}
				}
			}
			else
			{
				if (this.f0008ce.InterpolationColors == null)
				{
					throw new ArgumentException("Invalid color gradient");
				}
				num = this.f0008ce.InterpolationColors.Positions.Length;
				array = new float[num, 4];
				for (int j = 0; j < num; j++)
				{
					array[j, 0] = this.f0008ce.InterpolationColors.Positions[j];
					for (byte b3 = 0; b3 < 3; b3 += 1)
					{
						array[j, (int)(b3 + 1)] = c000669.m0011cd(this.f0008ce.InterpolationColors.Colors[j], b3);
					}
				}
			}
			return c00066b.m0011cf(this.f000129, array, num, 1, 3);
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x00138450 File Offset: 0x00136650
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			this.m001162(writer);
			writer.m001139();
			writer.m0013e5();
			this.f001cc1.WriteToPdf(writer);
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x00138480 File Offset: 0x00136680
		private static float m0011cd(Color p0, byte p1)
		{
			byte b;
			switch (p1)
			{
			case 0:
				b = p0.R;
				break;
			case 1:
				b = p0.G;
				break;
			case 2:
				b = p0.B;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return (float)Math.Round((double)b / 255.0);
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003A4F RID: 14927 RVA: 0x001384DC File Offset: 0x001366DC
		protected override int PatternType
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06003A50 RID: 14928 RVA: 0x001384E0 File Offset: 0x001366E0
		protected override Matrix BrushTransform
		{
			get
			{
				return this.f0008ce.Transform;
			}
		}

		// Token: 0x040029BE RID: 10686
		private readonly LinearGradientBrush f0008ce;

		// Token: 0x040029BF RID: 10687
		private c00066a f001cc1;

		// Token: 0x040029C0 RID: 10688
		private static readonly string f001cc2 = "/Shading";

		// Token: 0x040029C1 RID: 10689
		private static readonly string f001cc3 = "/Coords";

		// Token: 0x040029C2 RID: 10690
		private static readonly string f001cc4 = "/ColorSpace";

		// Token: 0x040029C3 RID: 10691
		private static readonly string f001cc5 = "/ShadingType";

		// Token: 0x040029C4 RID: 10692
		private static readonly string f001cc6 = "/Function";

		// Token: 0x040029C5 RID: 10693
		private static readonly string f001cc7 = "/Extend";

		// Token: 0x040029C6 RID: 10694
		private bool f001cc8;

		// Token: 0x040029C7 RID: 10695
		private bool f001cc9;

		// Token: 0x040029C8 RID: 10696
		private static readonly int f001cca = 2;
	}
}
