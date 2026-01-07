using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS027;
using Aspose.Words.NS068;

namespace Aspose.Words.NS071
{
	// Token: 0x0200059E RID: 1438
	internal class c000615
	{
		// Token: 0x06003779 RID: 14201 RVA: 0x0012B780 File Offset: 0x00129980
		internal c0005f9 m000931(ShapeBase p0, c000617 p1, c0000ba p2)
		{
			this.f001b7f = p1;
			this.f001b80 = p2;
			return this.m000931(p0);
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x0012B798 File Offset: 0x00129998
		private c0005f9 m001106(Shape p0, SizeF p1)
		{
			if (p1.Width <= 0f)
			{
				p1.Width = 0f;
			}
			if (p1.Height <= 0f)
			{
				p1.Height = 0f;
			}
			if (this.f001b7f == null)
			{
				return null;
			}
			return this.f001b7f(p0, p1, this.f001b80);
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x0012B7F8 File Offset: 0x001299F8
		internal c0005f9 m000931(ShapeBase p0)
		{
			if (p0.ShapeType != ShapeType.Group)
			{
				return this.m00110b(p0 as Shape, new Matrix(), 1f, 1f, 0f);
			}
			return this.m001107(p0 as GroupShape, new Matrix(), 1f, 1f, 0f);
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x0012B850 File Offset: 0x00129A50
		private c0005f9 m000931(ShapeBase p0, Matrix p1, float p2, float p3, float p4)
		{
			if (p0.ShapeType != ShapeType.Group)
			{
				return this.m00110b(p0 as Shape, p1, p2, p3, p4);
			}
			return this.m001107(p0 as GroupShape, p1, p2, p3, p4);
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x0012B880 File Offset: 0x00129A80
		private c0005f9 m001107(GroupShape p0, Matrix p1, float p2, float p3, float p4)
		{
			c0005f9 c0005f = new c0005f9();
			Matrix matrix = c000615.m00110a(p0);
			matrix.Multiply(p1, MatrixOrder.Append);
			SizeF p5 = p0.p000631;
			float p6 = p5.Width / (float)p0.p00062b * p2;
			float p7 = p5.Height / (float)p0.p00062c * p3;
			float p8 = (float)(p0.Rotation + (double)p4);
			for (int i = 0; i < p0.ChildNodes.Count; i++)
			{
				ShapeBase p9 = p0.ChildNodes[i] as ShapeBase;
				c0005f.m000063(this.m000931(p9, matrix, p6, p7, p8));
			}
			return c0005f;
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x0012B920 File Offset: 0x00129B20
		private Matrix m001108(Shape p0, Matrix p1, float p2, float p3, float p4, out Matrix p5)
		{
			int p6 = p0.p000629;
			int p00062a = p0.p00062a;
			int p00062b = p0.p00062b;
			int p00062c = p0.p00062c;
			float num = (float)p00062b * 0.5f;
			float num2 = (float)p00062c * 0.5f;
			SizeF p7 = p0.p000631;
			float num3 = p7.Width / (float)p00062b;
			float num4 = p7.Height / (float)p00062c;
			PointF p8 = p0.p000635;
			if (this.f001b7b != 0 || this.f001b7c != 0)
			{
				if (num3 > num4)
				{
					this.f001b7e = c000615.enum000616.f001b81;
					this.f001b7d = (float)p00062b * (num3 / num4 - 1f);
					num += this.f001b7d * 0.5f;
				}
				else
				{
					this.f001b7e = c000615.enum000616.f001b82;
					this.f001b7d = (float)p00062c * (num4 / num3 - 1f);
					num2 += this.f001b7d * 0.5f;
				}
				float num5 = Math.Min(num3, num4);
				num3 = num5;
				num4 = num5;
			}
			PointF[] array = new PointF[]
			{
				new PointF(num * num3, num2 * num4)
			};
			Matrix matrix = p1.Clone();
			if (!p0.IsTopLevel)
			{
				matrix.Translate(p8.X, p8.Y, MatrixOrder.Prepend);
			}
			matrix.TransformPoints(array);
			Matrix matrix2 = new Matrix();
			matrix2.Translate((float)(-(float)p6), (float)(-(float)p00062a), MatrixOrder.Append);
			matrix2.Translate(-num, -num2, MatrixOrder.Append);
			p5 = matrix2.Clone();
			switch (p0.FlipOrientation)
			{
			case FlipOrientation.Horizontal:
				matrix2.Scale(-1f, 1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Vertical:
				matrix2.Scale(1f, -1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Both:
				matrix2.Scale(-1f, -1f, MatrixOrder.Append);
				break;
			}
			float num6 = (float)p0.Rotation;
			matrix2.Scale(num3 * p2, num4 * p3, MatrixOrder.Append);
			p5.Scale(num3 * p2, num4 * p3, MatrixOrder.Append);
			matrix2.Rotate(num6 + p4, MatrixOrder.Append);
			matrix2.Translate(array[0].X, array[0].Y, MatrixOrder.Append);
			p5.Translate(array[0].X, array[0].Y, MatrixOrder.Append);
			return matrix2;
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x0012BB68 File Offset: 0x00129D68
		private static Matrix m001109(Shape p0, Matrix p1, float p2, float p3, float p4)
		{
			int p5 = p0.p000629;
			int p00062a = p0.p00062a;
			SizeF p6 = p0.p000631;
			float width = p6.Width;
			float height = p6.Height;
			float num = width * 0.5f;
			float num2 = height * 0.5f;
			float num3 = p6.Width / width;
			float num4 = p6.Height / height;
			PointF p7 = p0.p000635;
			PointF[] array = new PointF[]
			{
				new PointF(num * num3, num2 * num4)
			};
			Matrix matrix = p1.Clone();
			if (!p0.IsTopLevel)
			{
				matrix.Translate(p7.X, p7.Y, MatrixOrder.Prepend);
			}
			matrix.TransformPoints(array);
			Matrix matrix2 = new Matrix();
			matrix2.Translate((float)(-(float)p5), (float)(-(float)p00062a), MatrixOrder.Append);
			matrix2.Translate(-num, -num2, MatrixOrder.Append);
			switch (p0.FlipOrientation)
			{
			case FlipOrientation.Horizontal:
				matrix2.Scale(-1f, 1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Vertical:
				matrix2.Scale(1f, -1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Both:
				matrix2.Scale(-1f, -1f, MatrixOrder.Append);
				break;
			}
			float num5 = (float)p0.Rotation;
			matrix2.Scale(num3 * p2, num4 * p3, MatrixOrder.Append);
			matrix2.Rotate(num5 + p4, MatrixOrder.Append);
			matrix2.Translate(array[0].X, array[0].Y, MatrixOrder.Append);
			return matrix2;
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x0012BCEC File Offset: 0x00129EEC
		private static Matrix m00110a(ShapeBase p0)
		{
			int p = p0.p000629;
			int p00062a = p0.p00062a;
			int p00062b = p0.p00062b;
			int p00062c = p0.p00062c;
			float num = (float)p00062b * 0.5f;
			float num2 = (float)p00062c * 0.5f;
			SizeF p2 = p0.p000631;
			float num3 = p2.Width / (float)p00062b;
			float num4 = p2.Height / (float)p00062c;
			PointF p3 = p0.p000635;
			Matrix matrix = new Matrix();
			matrix.Translate((float)(-(float)p), (float)(-(float)p00062a), MatrixOrder.Append);
			matrix.Translate(-num, -num2, MatrixOrder.Append);
			switch (p0.FlipOrientation)
			{
			case FlipOrientation.Horizontal:
				matrix.Scale(-1f, 1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Vertical:
				matrix.Scale(1f, -1f, MatrixOrder.Append);
				break;
			case FlipOrientation.Both:
				matrix.Scale(-1f, -1f, MatrixOrder.Append);
				break;
			}
			matrix.Scale(num3, num4, MatrixOrder.Append);
			matrix.Rotate((float)p0.Rotation, MatrixOrder.Append);
			matrix.Translate(num * num3, num2 * num4, MatrixOrder.Append);
			if (!p0.IsTopLevel)
			{
				matrix.Translate(p3.X, p3.Y, MatrixOrder.Append);
			}
			return matrix;
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x0012BE1C File Offset: 0x0012A01C
		private c0005f9 m00110b(Shape p0, Matrix p1, float p2, float p3, float p4)
		{
			this.m00110f();
			this.f000fb1 = new c0005f9();
			this.f00012c = p0;
			SizeF p5 = p0.p000631;
			if (p0.HasImage)
			{
				c0005fa p6 = new c0005fa(new PointF(0f, 0f), p5, p0.ImageData.ToByteArray());
				this.f000fb1.m000063(p6);
				this.f000fb1.p000489 = c000615.m001109(p0, p1, p2, p3, p4);
				return this.f000fb1;
			}
			this.f001b7b = p0.p0006d2;
			this.f001b7c = p0.p0006d3;
			Matrix p7;
			this.f001b75 = this.m001108(p0, p1, p2, p3, p4, out p7);
			RectangleF p8;
			PointF[] array = c00061a.m00112e(this.f00012c, out p8);
			ShapeType shapeType = p0.ShapeType;
			switch (shapeType)
			{
			case ShapeType.Rectangle:
				break;
			case ShapeType.RoundRectangle:
			{
				SizeF sizeF = p0.CoordSize;
				int num = p0.m00140e(1);
				if (num != 0)
				{
					int num2;
					int num3;
					if (p5.Width > p5.Height)
					{
						num2 = num;
						num3 = (int)(p5.Height / p5.Width * (float)num);
					}
					else
					{
						num3 = num;
						num2 = (int)(p5.Width / p5.Height * (float)num);
					}
					this.f001b6e = new c0002a2[10];
					this.f001b6f = new PointF[8];
					this.f001b6e[0] = new c0002a2(enum000186.f000792, 0);
					this.f001b6f[0] = new PointF(0f, (float)num2);
					this.f001b6e[1] = new c0002a2(enum000186.f00079e, 1);
					this.f001b6f[1] = new PointF((float)num3, 0f);
					this.f001b6e[2] = new c0002a2(enum000186.f000790, 1);
					this.f001b6f[2] = new PointF(sizeF.Width - (float)num3, 0f);
					this.f001b6e[3] = new c0002a2(enum000186.f00079d, 1);
					this.f001b6f[3] = new PointF(sizeF.Width, (float)num2);
					this.f001b6e[4] = new c0002a2(enum000186.f000790, 1);
					this.f001b6f[4] = new PointF(sizeF.Width, sizeF.Height - (float)num2);
					this.f001b6e[5] = new c0002a2(enum000186.f00079e, 1);
					this.f001b6f[5] = new PointF(sizeF.Width - (float)num3, sizeF.Height);
					this.f001b6e[6] = new c0002a2(enum000186.f000790, 1);
					this.f001b6f[6] = new PointF((float)num3, sizeF.Height);
					this.f001b6e[7] = new c0002a2(enum000186.f00079d, 1);
					this.f001b6f[7] = new PointF(0f, sizeF.Height - (float)num2);
					this.f001b6e[8] = new c0002a2(enum000186.f000793, 1);
					this.f001b6e[9] = new c0002a2(enum000186.f000794, 0);
					goto IL_5D6;
				}
				break;
			}
			case ShapeType.Ellipse:
			{
				SizeF p9 = p0.CoordSize;
				this.f001b6e = new c0002a2[2];
				this.f001b6e[0] = new c0002a2(enum000186.f000798, 3);
				this.f001b6f = new PointF[3];
				float x = p9.Width * 0.5f;
				float y = p9.Height * 0.5f;
				this.f001b6f[0] = new PointF(x, y);
				this.f001b6f[1] = new PointF(x, y);
				this.f001b6f[2] = new PointF(0f, -23592960f);
				this.f001b6e[1] = new c0002a2(enum000186.f000793, 0);
				p8 = c000615.m00110c(p9);
				goto IL_5D6;
			}
			default:
			{
				if (shapeType != ShapeType.Line)
				{
					this.f001b6e = this.f00012c.p0006ce;
					this.f001b6f = array;
					goto IL_5D6;
				}
				SizeF sizeF2 = p0.CoordSize;
				this.f001b6e = new c0002a2[1];
				this.f001b6e[0] = new c0002a2(enum000186.f000790, 1);
				this.f001b6f = new PointF[1];
				this.f001b6f[0] = new PointF(sizeF2.Width, sizeF2.Height);
				float width = p0.p000631.Width;
				float height = p0.p000631.Height;
				if (width == 0f)
				{
					p0.p000633 = this.p00041a;
				}
				if (height == 0f)
				{
					p0.p000634 = this.p00041a;
					goto IL_5D6;
				}
				goto IL_5D6;
			}
			}
			SizeF sizeF3 = p0.CoordSize;
			this.f001b6e = new c0002a2[2];
			this.f001b6e[0] = new c0002a2(enum000186.f000790, 3);
			this.f001b6f = new PointF[3];
			this.f001b6f[0] = new PointF(sizeF3.Width, 0f);
			this.f001b6f[1] = new PointF(sizeF3.Width, sizeF3.Height);
			this.f001b6f[2] = new PointF(0f, sizeF3.Height);
			this.f001b6e[1] = new c0002a2(enum000186.f000793, 0);
			IL_5D6:
			c000615.f001b73 = new PointF(0f, 0f);
			this.f001b74 = true;
			int num4 = 0;
			for (int i = 0; i < this.f001b6e.Length; i++)
			{
				c0002a2 p10 = this.f001b6e[i];
				this.m001110(p10, ref num4);
			}
			c0005f9 c0005f = new c0005f9();
			c000618 c = new c000618();
			c000619 c2 = new c000619();
			int p11 = this.f000fb1.p000006;
			for (int j = 0; j < p11; j++)
			{
				c0005f1 c0005f2 = (c0005f1)this.f000fb1.get_p000013(j);
				if (c0005f2.p000112 != null)
				{
					c0005f.m000063(c.m001124(c0005f2, false, true));
				}
			}
			for (int k = 0; k < p11; k++)
			{
				c0005f1 c0005f3 = (c0005f1)this.f000fb1.get_p000013(k);
				if (c0005f3.p000111 != null)
				{
					c0005f1[] array2 = c2.m001125(c0005f3, this.f00012c.Stroke);
					if (array2 != null)
					{
						if (array2[0].p000006 > 0)
						{
							c0005f.m000063(array2[0]);
						}
						if (array2[1].p000006 > 0)
						{
							c0005f.m000063(array2[1]);
						}
					}
					c0005f.m000063(c.m001124(c0005f3, true, false));
				}
			}
			this.m00110d(p0, p8, p7, c0005f);
			return c0005f;
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x0012C554 File Offset: 0x0012A754
		private static RectangleF m00110c(SizeF p0)
		{
			float num = p0.Height / p0.Width;
			float num2 = p0.Width * 0.5f;
			float num3 = p0.Height * 0.5f;
			float num4 = num3 * num3;
			float num5 = num2 * num2;
			float num6 = (float)Math.Sqrt((double)(num5 * num4 / (num4 + num * num * num5)));
			float num7 = num * num6;
			float num8 = -num6;
			float num9 = num * num8;
			PointF location = new PointF(num8 + num2, num9 + num3);
			PointF pointF = new PointF(num6 + num2, num7 + num3);
			SizeF size = new SizeF(pointF.X - location.X, pointF.Y - location.Y);
			return new RectangleF(location, size);
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x0012C60C File Offset: 0x0012A80C
		private void m00110d(Shape p0, RectangleF p1, Matrix p2, c0005f9 p3)
		{
			if (!p0.HasChildNodes)
			{
				return;
			}
			PointF[] array = new PointF[]
			{
				new PointF(p1.X, p1.Y),
				new PointF(p1.Right, p1.Bottom)
			};
			p2.TransformPoints(array);
			p1.Location = new PointF((float)((double)array[0].X + p0.TextBox.InternalMarginLeft), (float)((double)array[0].Y + p0.TextBox.InternalMarginTop));
			float num = (float)(p0.TextBox.InternalMarginLeft + p0.TextBox.InternalMarginRight);
			float num2 = (float)(p0.TextBox.InternalMarginTop + p0.TextBox.InternalMarginBottom);
			p1.Size = new SizeF(array[1].X - array[0].X - num, array[1].Y - array[0].Y - num2);
			float num3;
			switch (p0.TextBox.LayoutFlow)
			{
			case LayoutFlow.BottomToTop:
				num3 = -90f;
				break;
			case LayoutFlow.TopToBottom:
				num3 = 90f;
				break;
			default:
				num3 = 0f;
				break;
			}
			SizeF p4 = (num3 != 0f) ? new SizeF(p1.Size.Height, p1.Size.Width) : new SizeF(p1.Size.Width, p1.Size.Height);
			c0005f9 c0005f = this.m001106(p0, p4);
			if (c0005f == null)
			{
				return;
			}
			p2 = new Matrix();
			p2.Rotate(num3, MatrixOrder.Append);
			switch (p0.TextBox.LayoutFlow)
			{
			case LayoutFlow.BottomToTop:
				p2.Translate(0f, p4.Width, MatrixOrder.Append);
				break;
			case LayoutFlow.TopToBottom:
				p2.Translate(p4.Height, 0f, MatrixOrder.Append);
				break;
			}
			p2.Translate(p1.Left, p1.Top, MatrixOrder.Append);
			c0005f.p000489 = p2;
			c0005f.p00048a = c0005f1.m001076(new RectangleF(new PointF(0f, 0f), p1.Size));
			if (this.f001b80.p000085)
			{
				c0005f1 c0005f2 = new c0005f1(new Pen(Color.Green));
				c0005f2 c0005f3 = new c0005f2();
				c0005f2.m000063(c0005f3);
				c0005f3 p5 = new c0005f3(new float[]
				{
					0f,
					0f,
					p1.Width,
					0f,
					p1.Width,
					p1.Height,
					0f,
					p1.Height
				});
				c0005f3.p00048c = true;
				c0005f3.m000063(p5);
				c0005f.m000063(c0005f2);
			}
			p3.m000063(c0005f);
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x0012C8F4 File Offset: 0x0012AAF4
		private static void m00110e(Shape p0, ref SizeF p1, out int p2)
		{
			p1 = new SizeF((float)Math.Max(0.0, (double)p1.Width - p0.TextBox.InternalMarginLeft - p0.TextBox.InternalMarginRight), (float)Math.Max(0.0, (double)p1.Height - p0.TextBox.InternalMarginTop - p0.TextBox.InternalMarginBottom));
			if (p0.TextBox.LayoutFlow == LayoutFlow.BottomToTop)
			{
				p2 = -90;
			}
			else if (p0.TextBox.LayoutFlow == LayoutFlow.TopToBottom)
			{
				p2 = 90;
			}
			else
			{
				p2 = 0;
			}
			if (p2 != 0)
			{
				p1 = new SizeF(p1.Height, p1.Width);
			}
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x0012C9B0 File Offset: 0x0012ABB0
		private void m00110f()
		{
			this.f001b6e = null;
			this.f001b6f = null;
			this.f001b70 = null;
			this.f001b71 = null;
			this.f001b72 = null;
			c000615.f001b73 = new PointF(0f, 0f);
			this.f001b74 = true;
			this.f000fb1 = null;
			this.f001b75 = null;
			this.f00012c = null;
			this.f001b76 = null;
			this.f001b77 = null;
			this.f001b78 = null;
			this.f001b79 = null;
			this.f001b7a = null;
			this.f001b7b = 0;
			this.f001b7c = 0;
			this.f001b7e = c000615.enum000616.f0000e3;
			this.f001b7d = 0f;
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06003786 RID: 14214 RVA: 0x0012CA54 File Offset: 0x0012AC54
		private float p00041a
		{
			get
			{
				if (this.f001b76 == null)
				{
					this.f001b76 = this.f00012c.p00041a;
				}
				return (float)this.f001b76;
			}
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x0012CA80 File Offset: 0x0012AC80
		private void m001110(c0002a2 p0, ref int p1)
		{
			enum000186 f000cda = p0.f000cda;
			switch (f000cda)
			{
			case enum000186.f00078f:
				break;
			case enum000186.f000790:
				p1 = this.m001114(p0, p1);
				return;
			case enum000186.f000791:
				p1 = this.m00111a(p0, p1, false);
				return;
			case enum000186.f000792:
				this.m001120();
				c000615.f001b73 = this.f001b6f[p1];
				this.f001b74 = true;
				p1++;
				return;
			case enum000186.f000793:
				this.m00111b();
				return;
			case enum000186.f000794:
				this.m00111f();
				return;
			default:
				switch (f000cda)
				{
				case enum000186.f000795:
				case enum000186.f00079f:
				case enum000186.f0007a2:
				case enum000186.f0007a3:
				case enum000186.f0007a4:
				case enum000186.f0007a5:
				case enum000186.f0007a6:
				case enum000186.f0007a7:
				case enum000186.f0007a8:
				case enum000186.f0007a9:
				case enum000186.f0007aa:
				case enum000186.f0007ac:
					break;
				case enum000186.f000797:
					this.f001b71 = null;
					p1 = this.m001118(p0, p1, true);
					return;
				case enum000186.f000798:
					this.m001120();
					p1 = this.m001118(p0, p1, false);
					return;
				case enum000186.f000799:
					this.f001b71 = null;
					p1 = this.m001115(p0, p1, false, true);
					return;
				case enum000186.f00079a:
					this.m001120();
					p1 = this.m001115(p0, p1, false, false);
					return;
				case enum000186.f00079b:
					this.f001b71 = null;
					p1 = this.m001115(p0, p1, true, true);
					return;
				case enum000186.f00079c:
					this.m001120();
					p1 = this.m001115(p0, p1, true, false);
					return;
				case enum000186.f00079d:
					this.f001b71 = null;
					p1 = this.m001112(p0, p1, true);
					return;
				case enum000186.f00079e:
					this.f001b71 = null;
					p1 = this.m001112(p0, p1, false);
					return;
				case enum000186.f0007a0:
					this.p0004cc.p000112 = null;
					return;
				case enum000186.f0007a1:
					this.p0004cc.p000111 = null;
					return;
				case enum000186.f0007ab:
					this.f001b79 = c000615.m001111((int)this.f001b6f[p1].X);
					p1++;
					this.p0004cc.p000112 = this.p0004ce;
					return;
				default:
					throw new ArgumentOutOfRangeException("pathInfo");
				}
				break;
			}
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x0012CC78 File Offset: 0x0012AE78
		private static Color m001111(int p0)
		{
			int red = p0 & 255;
			int green = p0 & 65280;
			int blue = p0 & 16711680;
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x0012CCA8 File Offset: 0x0012AEA8
		private int m001112(c0002a2 p0, int p1, bool p2)
		{
			for (int i = 0; i < p0.f000cdb; i++)
			{
				this.m001117(this.m001113(ref p1, p2));
				p2 = !p2;
			}
			this.f001b74 = false;
			return p1;
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x0012CCE4 File Offset: 0x0012AEE4
		private c0005f7[] m001113(ref int p0, bool p1)
		{
			PointF[] array = new PointF[]
			{
				c000615.f001b73,
				this.f001b6f[p0]
			};
			c000615.f001b73 = this.f001b6f[p0];
			p0++;
			float num = Math.Abs(array[1].X - array[0].X);
			float num2 = Math.Abs(array[1].Y - array[0].Y);
			PointF p0003f = p1 ? new PointF(array[0].X - num, array[1].Y - num2) : new PointF(array[1].X - num, array[0].Y - num2);
			SizeF p00013c = new SizeF(num * 2f, num2 * 2f);
			float p2;
			float p3;
			if (array[0].X < array[1].X && array[0].Y < array[1].Y)
			{
				if (p1)
				{
					p2 = 270f;
					p3 = 90f;
				}
				else
				{
					p2 = 180f;
					p3 = -90f;
				}
			}
			else if (array[0].X < array[1].X && array[0].Y > array[1].Y)
			{
				if (p1)
				{
					p2 = 90f;
					p3 = -90f;
				}
				else
				{
					p2 = 180f;
					p3 = 90f;
				}
			}
			else if (array[0].X > array[1].X && array[0].Y > array[1].Y)
			{
				if (p1)
				{
					p2 = 90f;
					p3 = 90f;
				}
				else
				{
					p2 = 0f;
					p3 = -90f;
				}
			}
			else if (p1)
			{
				p2 = 270f;
				p3 = -90f;
			}
			else
			{
				p2 = 0f;
				p3 = 90f;
			}
			return this.m00111d(new c0005ea
			{
				p0003f1 = p0003f,
				p00013c = p00013c,
				p000483 = p2,
				p000484 = p3
			});
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x0012CF44 File Offset: 0x0012B144
		private int m001114(c0002a2 p0, int p1)
		{
			PointF[] array = new PointF[1];
			c0005f3 c0005f = this.f001b71 as c0005f3;
			if (c0005f == null)
			{
				c0005f = new c0005f3();
				this.p0004d0.m000063(c0005f);
				this.f001b71 = c0005f;
				if (this.f001b74)
				{
					array[0] = c000615.f001b73;
					this.m00111e(array);
					c0005f.p000101.Add(array[0]);
				}
			}
			int f000cdb = p0.f000cdb;
			for (int i = 0; i < f000cdb; i++)
			{
				c000615.f001b73 = this.f001b6f[p1];
				array[0] = c000615.f001b73;
				this.m00111e(array);
				c0005f.p000101.Add(array[0]);
				p1++;
			}
			return p1;
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x0012D024 File Offset: 0x0012B224
		private int m001115(c0002a2 p0, int p1, bool p2, bool p3)
		{
			int num = p0.f000cdb / 4;
			for (int i = 0; i < num; i++)
			{
				c0005f7[] p4 = this.m00111c(ref p1, p2);
				if (p3)
				{
					this.m001116(p4);
					p3 = false;
				}
				this.m001117(p4);
			}
			this.f001b74 = false;
			return p1;
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x0012D070 File Offset: 0x0012B270
		private void m001116(c0005f7[] p0)
		{
			if (this.p0004d0.p000006 == 0)
			{
				PointF p00048f = p0[0].p00048f;
				if (p00048f.X != c000615.f001b73.X || p00048f.Y != c000615.f001b73.Y)
				{
					PointF[] array = new PointF[]
					{
						c000615.f001b73
					};
					this.m00111e(array);
					c0005f3 c0005f = new c0005f3();
					c0005f.p000101.Add(array[0]);
					c0005f.p000101.Add(p00048f);
					this.p0004d0.m000063(c0005f);
				}
			}
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x0012D124 File Offset: 0x0012B324
		private void m001117(c0005f7[] p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				c0005f6 c0005f = new c0005f6();
				c0005f.p00048e = p0[i];
				this.p0004d0.m000063(c0005f);
			}
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x0012D164 File Offset: 0x0012B364
		private int m001118(c0002a2 p0, int p1, bool p2)
		{
			int num = p0.f000cdb / 3;
			for (int i = 0; i < num; i++)
			{
				c0005f7[] p3 = this.m001119(ref p1);
				if (p2)
				{
					this.m001116(p3);
					p2 = false;
				}
				this.m001117(p3);
			}
			this.f001b74 = false;
			return p1;
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x0012D1AC File Offset: 0x0012B3AC
		private c0005f7[] m001119(ref int p0)
		{
			PointF[] array = new PointF[]
			{
				this.f001b6f[p0]
			};
			PointF pointF = array[0];
			p0++;
			array[0] = this.f001b6f[p0];
			PointF pointF2 = array[0];
			p0++;
			PointF pointF3 = this.f001b6f[p0];
			p0++;
			return this.m00111d(new c0005ea
			{
				p000483 = 360f - pointF3.X / 65536f,
				p000484 = -pointF3.Y / 65536f,
				p00013c = new SizeF(pointF2.X * 2f, pointF2.Y * 2f),
				p0003f1 = new PointF(pointF.X - pointF2.X, pointF.Y - pointF2.Y)
			});
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x0012D2CC File Offset: 0x0012B4CC
		private int m00111a(c0002a2 p0, int p1, bool p2)
		{
			for (int i = 0; i < p0.f000cdb; i++)
			{
				PointF[] array = new PointF[4];
				Array.Copy(this.f001b6f, p1, array, 1, 3);
				PointF pointF = c000615.f001b73;
				array[0] = pointF;
				if (p2)
				{
					for (int j = 1; j < 4; j++)
					{
						PointF[] array2 = array;
						int num = j;
						array2[num].X = array2[num].X + pointF.X;
						PointF[] array3 = array;
						int num2 = j;
						array3[num2].Y = array3[num2].Y + pointF.Y;
					}
				}
				p1 += 3;
				c000615.f001b73 = array[3];
				this.m00111e(array);
				this.p0004d0.m000063(new c0005f6(array));
			}
			this.f001b71 = null;
			return p1;
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x0012D394 File Offset: 0x0012B594
		private void m00111b()
		{
			this.p0004d0.p00048c = true;
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x0012D3A4 File Offset: 0x0012B5A4
		private c0005f7[] m00111c(ref int p0, bool p1)
		{
			PointF[] array = new PointF[4];
			Array.Copy(this.f001b6f, p0, array, 0, 4);
			p0 += 4;
			PointF pointF = array[0];
			PointF pointF2 = array[1];
			float x = pointF.X;
			float y = pointF.Y;
			float x2 = pointF2.X;
			float y2 = pointF2.Y;
			if (pointF.X > pointF2.X)
			{
				x = pointF2.X;
				x2 = pointF.X;
			}
			if (pointF.Y > pointF2.Y)
			{
				y = pointF2.Y;
				y2 = pointF.Y;
			}
			float num = (x2 - x) * 0.5f;
			float num2 = (y2 - y) * 0.5f;
			float num3 = x + num;
			float num4 = y + num2;
			PointF pointF3 = array[2];
			pointF3.X -= num3;
			pointF3.Y -= num4;
			PointF pointF4 = array[3];
			pointF4.X -= num3;
			pointF4.Y -= num4;
			float x3 = pointF3.X;
			float num5 = (float)((double)x3 / Math.Sqrt((double)(pointF3.X * pointF3.X + pointF3.Y * pointF3.Y)));
			float num6 = (float)c0002c8.m0008f2(Math.Acos((double)num5));
			if (pointF3.Y < 0f)
			{
				num6 = 360f - num6;
			}
			float x4 = pointF4.X;
			float num7 = (float)((double)x4 / Math.Sqrt((double)(pointF4.X * pointF4.X + pointF4.Y * pointF4.Y)));
			float num8 = (float)c0002c8.m0008f2(Math.Acos((double)num7));
			if (pointF4.Y < 0f)
			{
				num8 = 360f - num8;
			}
			float p2 = num6;
			float p3;
			if (p1)
			{
				p3 = ((num8 > num6) ? (num8 - num6) : (360f - num6 + num8));
			}
			else
			{
				p3 = ((num8 > num6) ? (num8 - 360f - num6) : (num8 - num6));
			}
			return this.m00111d(new c0005ea
			{
				p000483 = p2,
				p000484 = p3,
				p00013c = new SizeF(x2 - x, y2 - y),
				p0003f1 = new PointF(x, y)
			});
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x0012D60C File Offset: 0x0012B80C
		private c0005f7[] m00111d(c0005ea p0)
		{
			c0005f7[] array = p0.m00106f();
			PointF[] array2 = new PointF[array.Length * 4];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array2[num] = array[i].p00048f;
				num++;
				array2[num] = array[i].p000490;
				num++;
				array2[num] = array[i].p000491;
				num++;
				array2[num] = array[i].p000492;
				num++;
			}
			this.m00111e(array2);
			num = 0;
			for (int j = 0; j < array.Length; j++)
			{
				c0005f7 c0005f = default(c0005f7);
				c0005f.p00048f = array2[num];
				num++;
				c0005f.p000490 = array2[num];
				num++;
				c0005f.p000491 = array2[num];
				num++;
				c0005f.p000492 = array2[num];
				num++;
				array[j] = c0005f;
			}
			return array;
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x0012D740 File Offset: 0x0012B940
		private void m00111e(PointF[] p0)
		{
			if (this.f001b7e != c000615.enum000616.f0000e3)
			{
				for (int i = 0; i < p0.Length; i++)
				{
					PointF pointF = p0[i];
					if (this.f001b7e == c000615.enum000616.f001b81)
					{
						if (pointF.X > (float)this.f001b7b)
						{
							pointF.X += this.f001b7d;
						}
					}
					else if (pointF.Y > (float)this.f001b7c)
					{
						pointF.Y += this.f001b7d;
					}
					p0[i] = pointF;
				}
			}
			this.f001b75.TransformPoints(p0);
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x0012D7E4 File Offset: 0x0012B9E4
		private void m00111f()
		{
			this.f001b70 = null;
			this.f001b77 = null;
			this.f001b76 = null;
			this.f001b79 = null;
			this.f001b78 = null;
			this.m001120();
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x0012D810 File Offset: 0x0012BA10
		private void m001120()
		{
			this.f001b72 = null;
			c000615.f001b73 = new PointF(0f, 0f);
			this.f001b74 = true;
			this.f001b71 = null;
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06003798 RID: 14232 RVA: 0x0012D83C File Offset: 0x0012BA3C
		private c0005f1 p0004cc
		{
			get
			{
				if (this.f001b70 == null)
				{
					this.f001b70 = new c0005f1();
					this.f001b70.p000111 = this.p0004cd;
					this.f001b70.p000112 = this.p0004ce;
					this.f000fb1.m000063(this.f001b70);
				}
				return this.f001b70;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x0012D898 File Offset: 0x0012BA98
		private Pen p0004cd
		{
			get
			{
				if (this.f001b77 == null)
				{
					if (!this.f00012c.Stroked)
					{
						return null;
					}
					Stroke stroke = this.f00012c.Stroke;
					switch (stroke.p0002eb)
					{
					case enum000295.f0008e9:
					{
						MemoryStream stream = new MemoryStream(stroke.ImageBytes);
						Image image = Image.FromStream(stream);
						ImageAttributes imageAttributes = new ImageAttributes();
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							new ColorMap
							{
								OldColor = Color.FromArgb(255, 255, 255),
								NewColor = stroke.Color
							},
							new ColorMap
							{
								OldColor = Color.FromArgb(0, 0, 0),
								NewColor = stroke.Color2
							}
						});
						this.f001b77 = new Pen(new TextureBrush(image, new Rectangle(0, 0, image.Width, image.Height), imageAttributes)
						{
							WrapMode = WrapMode.Tile
						});
						break;
					}
					case enum000295.f0008ea:
					case enum000295.f0008eb:
					{
						MemoryStream stream2 = new MemoryStream(stroke.ImageBytes);
						Image bitmap = Image.FromStream(stream2);
						this.f001b77 = new Pen(new TextureBrush(bitmap)
						{
							WrapMode = WrapMode.Tile
						});
						break;
					}
					default:
					{
						Color color = stroke.Color;
						int alpha = (color.A != byte.MaxValue) ? ((int)color.A) : ((int)(255.0 * stroke.Opacity));
						this.f001b77 = new Pen(Color.FromArgb(alpha, color));
						break;
					}
					}
					this.f001b77.LineJoin = c000615.m001121(stroke.JoinStyle);
					this.f001b77.Width = this.p00041a;
					switch (stroke.LineStyle)
					{
					case ShapeLineStyle.Single:
						this.f001b77.CompoundArray = new float[]
						{
							0f,
							1f
						};
						break;
					case ShapeLineStyle.Double:
						this.f001b77.CompoundArray = new float[]
						{
							0f,
							0.33333334f,
							0.6666667f,
							1f
						};
						break;
					case ShapeLineStyle.ThickThin:
						this.f001b77.CompoundArray = new float[]
						{
							0f,
							0.6f,
							0.8f,
							1f
						};
						break;
					case ShapeLineStyle.ThinThick:
						this.f001b77.CompoundArray = new float[]
						{
							0f,
							0.2f,
							0.4f,
							1f
						};
						break;
					case ShapeLineStyle.Triple:
						this.f001b77.CompoundArray = new float[]
						{
							0f,
							0.16666667f,
							0.33333334f,
							0.6666667f,
							0.8333333f,
							1f
						};
						break;
					}
					switch (stroke.DashStyle)
					{
					case Aspose.Words.Drawing.DashStyle.Solid:
						this.f001b77.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
						break;
					case Aspose.Words.Drawing.DashStyle.ShortDash:
						this.f001b77.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
						break;
					case Aspose.Words.Drawing.DashStyle.ShortDot:
						this.f001b77.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
						break;
					case Aspose.Words.Drawing.DashStyle.ShortDashDot:
						this.f001b77.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
						break;
					case Aspose.Words.Drawing.DashStyle.ShortDashDotDot:
						this.f001b77.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
						break;
					case Aspose.Words.Drawing.DashStyle.Dash:
						this.f001b77.DashPattern = new float[]
						{
							4f,
							3f
						};
						break;
					case Aspose.Words.Drawing.DashStyle.LongDash:
						this.f001b77.DashPattern = new float[]
						{
							8f,
							3f
						};
						break;
					case Aspose.Words.Drawing.DashStyle.DashDot:
						this.f001b77.DashPattern = new float[]
						{
							4f,
							3f,
							1f,
							3f
						};
						break;
					case Aspose.Words.Drawing.DashStyle.LongDashDot:
						this.f001b77.DashPattern = new float[]
						{
							8f,
							3f,
							1f,
							3f
						};
						break;
					case Aspose.Words.Drawing.DashStyle.LongDashDotDot:
						this.f001b77.DashPattern = new float[]
						{
							8f,
							3f,
							1f,
							3f,
							1f,
							3f
						};
						break;
					}
					LineCap lineCap = c000615.m001122(stroke.EndCap);
					this.f001b77.DashCap = c000615.m001123(stroke.EndCap);
					this.f001b77.StartCap = lineCap;
					this.f001b77.EndCap = lineCap;
				}
				return this.f001b77;
			}
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x0012DC8C File Offset: 0x0012BE8C
		private static LineJoin m001121(JoinStyle p0)
		{
			switch (p0)
			{
			case JoinStyle.Bevel:
				return LineJoin.Bevel;
			case JoinStyle.Miter:
				return LineJoin.Miter;
			case JoinStyle.Round:
				return LineJoin.Round;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x0012DCBC File Offset: 0x0012BEBC
		private static LineCap m001122(EndCap p0)
		{
			switch (p0)
			{
			case EndCap.Round:
				return LineCap.Round;
			case EndCap.Square:
				return LineCap.Square;
			case EndCap.Flat:
				return LineCap.Flat;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x0012DCEC File Offset: 0x0012BEEC
		private static DashCap m001123(EndCap p0)
		{
			switch (p0)
			{
			case EndCap.Round:
				return DashCap.Round;
			case EndCap.Square:
			case EndCap.Flat:
				return DashCap.Flat;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x0600379D RID: 14237 RVA: 0x0012DD18 File Offset: 0x0012BF18
		private Brush p0004ce
		{
			get
			{
				if (this.f001b78 == null)
				{
					Fill p0004d = this.p0004d1;
					if (!p0004d.On)
					{
						return null;
					}
					c0002a4[] p0002e = p0004d.p0002e1;
					switch (p0004d.p0002db)
					{
					case enum0001a9.f0008e8:
					{
						Color p0004cf = this.p0004cf;
						int alpha = (p0004cf.A != byte.MaxValue) ? ((int)p0004cf.A) : ((int)(255.0 * p0004d.Opacity));
						this.f001b78 = new SolidBrush(Color.FromArgb(alpha, p0004cf));
						break;
					}
					case enum0001a9.f0008e9:
					{
						MemoryStream stream = new MemoryStream(p0004d.ImageBytes);
						Image image = Image.FromStream(stream);
						ImageAttributes imageAttributes = new ImageAttributes();
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							new ColorMap
							{
								OldColor = Color.FromArgb(255, 255, 255),
								NewColor = p0004d.Color
							},
							new ColorMap
							{
								OldColor = Color.FromArgb(0, 0, 0),
								NewColor = p0004d.p0002dc
							}
						});
						TextureBrush textureBrush = new TextureBrush(image, new Rectangle(0, 0, image.Width, image.Height), imageAttributes);
						textureBrush.WrapMode = WrapMode.Tile;
						this.f001b78 = textureBrush;
						textureBrush.ResetTransform();
						break;
					}
					case enum0001a9.f0008ea:
					{
						MemoryStream stream2 = new MemoryStream(p0004d.ImageBytes);
						Image bitmap = Image.FromStream(stream2);
						TextureBrush textureBrush2 = new TextureBrush(bitmap);
						this.f001b78 = textureBrush2;
						if (this.f00012c.p0006d5)
						{
							textureBrush2.RotateTransform((float)this.f00012c.Rotation);
						}
						break;
					}
					case enum0001a9.f0008ef:
						this.f001b78 = new LinearGradientBrush(new RectangleF(new PointF(0f, 0f), this.f00012c.p000631), p0004d.Color, p0004d.p0002dc, (float)p0004d.p0002e2 + 90f);
						break;
					}
				}
				return this.f001b78;
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x0012DF28 File Offset: 0x0012C128
		private Color p0004cf
		{
			get
			{
				if (this.f001b79 == null)
				{
					this.f001b79 = this.f00012c.FillColor;
				}
				return (Color)this.f001b79;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x0600379F RID: 14239 RVA: 0x0012DF54 File Offset: 0x0012C154
		private c0005f2 p0004d0
		{
			get
			{
				if (this.f001b72 == null)
				{
					this.f001b72 = new c0005f2();
					this.f001b72.p00048c = false;
					this.p0004cc.m000063(this.f001b72);
				}
				return this.f001b72;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x0012DF90 File Offset: 0x0012C190
		private Fill p0004d1
		{
			get
			{
				if (this.f001b7a == null)
				{
					this.f001b7a = new Fill(this.f00012c);
				}
				return this.f001b7a;
			}
		}

		// Token: 0x0400282E RID: 10286
		private c0002a2[] f001b6e;

		// Token: 0x0400282F RID: 10287
		private PointF[] f001b6f;

		// Token: 0x04002830 RID: 10288
		private c0005f1 f001b70;

		// Token: 0x04002831 RID: 10289
		private c0005eb f001b71;

		// Token: 0x04002832 RID: 10290
		private c0005f2 f001b72;

		// Token: 0x04002833 RID: 10291
		private static PointF f001b73;

		// Token: 0x04002834 RID: 10292
		private bool f001b74;

		// Token: 0x04002835 RID: 10293
		private c0005f9 f000fb1;

		// Token: 0x04002836 RID: 10294
		private Matrix f001b75;

		// Token: 0x04002837 RID: 10295
		private Shape f00012c;

		// Token: 0x04002838 RID: 10296
		private object f001b76;

		// Token: 0x04002839 RID: 10297
		private Pen f001b77;

		// Token: 0x0400283A RID: 10298
		private Brush f001b78;

		// Token: 0x0400283B RID: 10299
		private object f001b79;

		// Token: 0x0400283C RID: 10300
		private Fill f001b7a;

		// Token: 0x0400283D RID: 10301
		private int f001b7b;

		// Token: 0x0400283E RID: 10302
		private int f001b7c;

		// Token: 0x0400283F RID: 10303
		private float f001b7d;

		// Token: 0x04002840 RID: 10304
		private c000615.enum000616 f001b7e;

		// Token: 0x04002841 RID: 10305
		private c000617 f001b7f;

		// Token: 0x04002842 RID: 10306
		private c0000ba f001b80;

		// Token: 0x0200059F RID: 1439
		private enum enum000616
		{
			// Token: 0x04002844 RID: 10308
			f001b81,
			// Token: 0x04002845 RID: 10309
			f001b82,
			// Token: 0x04002846 RID: 10310
			f0000e3
		}
	}
}
