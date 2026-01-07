using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS071
{
	// Token: 0x020005A2 RID: 1442
	internal class c000619 : c0005ed
	{
		// Token: 0x060037AC RID: 14252 RVA: 0x0012E2AC File Offset: 0x0012C4AC
		internal c0005f1[] m001125(c0005f1 p0, Stroke p1)
		{
			this.f001b94 = p1.EndCap;
			this.f001b95 = p1.EndArrowType;
			this.f001b96 = p1.EndArrowWidth;
			this.f001b97 = p1.EndArrowLength;
			this.f001b98 = p1.StartArrowType;
			this.f001b99 = p1.StartArrowWidth;
			this.f001b9a = p1.StartArrowLength;
			this.f001b9b = (float)p1.Weight;
			if (this.f001b94 == EndCap.Flat && this.f001b98 == ArrowType.None && this.f001b95 == ArrowType.None)
			{
				return null;
			}
			this.f001b9d = new c0005f1();
			this.f001b9d.p000112 = p0.p000111.Brush;
			this.f001b9e = new c0005f1((Pen)p0.p000111.Clone());
			this.f001b9e.p000111.Width = ((this.f001b9b <= 0.75f) ? 0.75f : this.f001b9b);
			this.f001b9e.p000111.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
			this.f001b9e.p000111.LineJoin = LineJoin.Miter;
			this.f001b9e.p000111.EndCap = LineCap.Round;
			this.f001b9e.p000111.StartCap = LineCap.Round;
			foreach (object obj in p0)
			{
				c0005f2 c0005f = (c0005f2)obj;
				if (!c0005f.p00048c && c0005f.p000006 != 0)
				{
					this.f001b9c = true;
					c0005f.get_p000013(0).Accept(this);
					this.f001b9c = false;
					c0005f.get_p000013(c0005f.p000006 - 1).Accept(this);
				}
			}
			return new c0005f1[]
			{
				this.f001b9d,
				this.f001b9e
			};
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x0012E478 File Offset: 0x0012C678
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			ArrowType arrowType = this.m001129();
			ArrowWidth arrowWidth = this.m00112b();
			ArrowLength arrowLength = this.m00112a();
			float num;
			switch (arrowType)
			{
			case ArrowType.Arrow:
			case ArrowType.Stealth:
				num = 1.5f * this.f001b9b * c000619.f001b92[(int)arrowLength];
				break;
			case ArrowType.Diamond:
			case ArrowType.Oval:
				num = 0f;
				break;
			case ArrowType.Open:
			{
				SizeF sizeF = c000619.f001b93[(int)arrowWidth][(int)arrowLength];
				num = this.f001b9b * sizeF.Height;
				if (arrowLength == ArrowLength.Long && arrowWidth == ArrowWidth.Narrow)
				{
					num *= 2.5f;
				}
				else
				{
					num *= 1.3f;
				}
				break;
			}
			default:
				return;
			}
			int num2;
			int index;
			ArrowWidth p;
			ArrowLength p2;
			if (this.f001b9c)
			{
				num2 = 0;
				index = 1;
				p = this.f001b99;
				p2 = this.f001b9a;
			}
			else
			{
				num2 = segment.p000101.Count - 1;
				index = num2 - 1;
				p = this.f001b96;
				p2 = this.f001b97;
			}
			PointF p3 = (PointF)segment.p000101[num2];
			PointF p4 = (PointF)segment.p000101[index];
			if (num > 0f)
			{
				segment.p000101[num2] = c000619.m001126(p3, p4, num);
			}
			PointF pointF = new PointF(p3.X - p4.X, p3.Y - p4.Y);
			if (pointF.X == 0f && pointF.Y == 0f)
			{
				throw new InvalidOperationException("Document graphics description contains line segment of zero length.");
			}
			float num3 = -pointF.Y;
			float num4 = (float)((double)num3 / Math.Sqrt((double)(pointF.X * pointF.X + pointF.Y * pointF.Y)));
			float num5 = (float)c0002c8.m0008f2(Math.Acos((double)num4));
			if (pointF.X < 0f)
			{
				num5 = 360f - num5;
			}
			this.m001127(p3, num5, p, p2);
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x0012E668 File Offset: 0x0012C868
		public override void VisitBezierSegment(c0005f6 segment)
		{
			float num;
			switch (this.m001129())
			{
			case ArrowType.Arrow:
			case ArrowType.Stealth:
			case ArrowType.Open:
				num = this.f001b9b;
				break;
			case ArrowType.Diamond:
			case ArrowType.Oval:
				num = 0f;
				break;
			default:
				return;
			}
			PointF p;
			PointF p2;
			ArrowWidth p3;
			ArrowLength p4;
			if (this.f001b9c)
			{
				p = segment.p00048e.p00048f;
				p2 = segment.p00048e.p000490;
				if (num > 0f)
				{
					segment.p00048e = new c0005f7
					{
						p00048f = c000619.m001126(p, p2, num),
						p000490 = segment.p00048e.p000490,
						p000491 = segment.p00048e.p000491,
						p000492 = segment.p00048e.p000492
					};
				}
				p3 = this.f001b99;
				p4 = this.f001b9a;
			}
			else
			{
				p = segment.p00048e.p000492;
				p2 = segment.p00048e.p000491;
				if (num > 0f)
				{
					segment.p00048e = new c0005f7
					{
						p000492 = c000619.m001126(p, p2, num),
						p000490 = segment.p00048e.p000490,
						p000491 = segment.p00048e.p000491,
						p00048f = segment.p00048e.p00048f
					};
				}
				p3 = this.f001b96;
				p4 = this.f001b97;
			}
			PointF pointF = new PointF(p.X - p2.X, p.Y - p2.Y);
			float num2 = -pointF.Y;
			float num3 = (float)((double)num2 / Math.Sqrt((double)(pointF.X * pointF.X + pointF.Y * pointF.Y)));
			float num4 = (float)c0002c8.m0008f2(Math.Acos((double)num3));
			if (pointF.X < 0f)
			{
				num4 = 360f - num4;
			}
			this.m001127(p, num4, p3, p4);
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x0012E884 File Offset: 0x0012CA84
		private static PointF m001126(PointF p0, PointF p1, float p2)
		{
			float num = p1.X - p0.X;
			float num2 = p1.Y - p0.Y;
			float num3 = (float)Math.Sqrt((double)(c000619.m00112d(num) + c000619.m00112d(num2)));
			float num4 = p2 / num3;
			return new PointF
			{
				X = p0.X + num * num4,
				Y = p0.Y + num2 * num4
			};
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x0012E8F8 File Offset: 0x0012CAF8
		private void m001127(PointF p0, float p1, ArrowWidth p2, ArrowLength p3)
		{
			ArrowType p4 = this.m001129();
			c0005f2 c0005f = new c0005f2();
			ArrayList arrayList = new ArrayList();
			float num = ((double)this.f001b9b <= 2.0) ? 2f : this.f001b9b;
			c0005f.p00048c = true;
			float num2 = c000619.f001b92[(int)p2];
			float num3 = c000619.f001b92[(int)p3];
			switch (p4)
			{
			case ArrowType.Arrow:
				arrayList.Add(new c0005f3(c000619.f001b8e));
				break;
			case ArrowType.Stealth:
				arrayList.Add(new c0005f3(c000619.f001b8f));
				break;
			case ArrowType.Diamond:
				arrayList.Add(new c0005f3(c000619.f001b91));
				break;
			case ArrowType.Oval:
			{
				c0005f7[] array = new c0005ea
				{
					p0003f1 = new PointF(-1.5f, -1.5f),
					p00013c = new SizeF(3f, 3f),
					p000483 = 0f,
					p000484 = 360f
				}.m00106f();
				for (int i = 0; i < array.Length; i++)
				{
					arrayList.Add(new c0005f6
					{
						p00048e = array[i]
					});
				}
				break;
			}
			case ArrowType.Open:
			{
				c0005f3 value = new c0005f3(c000619.f001b90);
				arrayList.Add(value);
				c0005f.p00048c = false;
				num = this.f001b9e.p000111.Width;
				SizeF sizeF = c000619.f001b93[(int)p2][(int)p3];
				num2 = sizeF.Width;
				num3 = sizeF.Height;
				break;
			}
			}
			if (arrayList.Count == 0)
			{
				return;
			}
			num2 *= num;
			num3 *= num;
			Matrix matrix = new Matrix();
			matrix.Scale(num2, num3);
			matrix.Translate(0f, this.m001128(p4, p2, p3), MatrixOrder.Append);
			matrix.Rotate(p1, MatrixOrder.Append);
			matrix.Translate(p0.X, p0.Y, MatrixOrder.Append);
			for (int j = 0; j < arrayList.Count; j++)
			{
				i0005f4 i0005f = (i0005f4)arrayList[j];
				i0005f.m000027(matrix);
				c0005f.m000063(i0005f as c0005eb);
			}
			if (c0005f.p00048c)
			{
				this.f001b9d.m000063(c0005f);
				return;
			}
			this.f001b9e.m000063(c0005f);
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x0012EB5C File Offset: 0x0012CD5C
		private float m001128(ArrowType p0, ArrowWidth p1, ArrowLength p2)
		{
			if (p0 != ArrowType.Open)
			{
				return 0f;
			}
			if (p1 == ArrowWidth.Narrow && p2 == ArrowLength.Long)
			{
				return this.f001b9e.p000111.Width * 2.5f;
			}
			return this.f001b9e.p000111.Width;
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x0012EBA4 File Offset: 0x0012CDA4
		private ArrowType m001129()
		{
			if (!this.f001b9c)
			{
				return this.f001b95;
			}
			return this.f001b98;
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x0012EBBC File Offset: 0x0012CDBC
		private ArrowLength m00112a()
		{
			if (!this.f001b9c)
			{
				return this.f001b97;
			}
			return this.f001b9a;
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x0012EBD4 File Offset: 0x0012CDD4
		private ArrowWidth m00112b()
		{
			if (!this.f001b9c)
			{
				return this.f001b96;
			}
			return this.f001b99;
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x0012EBEC File Offset: 0x0012CDEC
		private static float m00112c(float p0, float p1)
		{
			return (float)Math.Sqrt((double)(c000619.m00112d(p0 * 0.5f) + c000619.m00112d(p1))) / p0;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x0012EC0C File Offset: 0x0012CE0C
		private static float m00112d(float p0)
		{
			return p0 * p0;
		}

		// Token: 0x04002849 RID: 10313
		private const float f001b85 = 3f;

		// Token: 0x0400284A RID: 10314
		private const float f001b86 = 3f;

		// Token: 0x0400284B RID: 10315
		private const float f001b87 = 3f;

		// Token: 0x0400284C RID: 10316
		private const float f001b88 = 3f;

		// Token: 0x0400284D RID: 10317
		private const float f001b89 = 1.8000001f;

		// Token: 0x0400284E RID: 10318
		private const float f001b8a = 3.5f;

		// Token: 0x0400284F RID: 10319
		private const float f001b8b = 3f;

		// Token: 0x04002850 RID: 10320
		private const float f001b8c = 1.5f;

		// Token: 0x04002851 RID: 10321
		private const float f001b8d = 1.5f;

		// Token: 0x04002852 RID: 10322
		private static readonly float[] f001b8e = new float[]
		{
			-1.5f,
			3f,
			0f,
			0f,
			1.5f,
			3f
		};

		// Token: 0x04002853 RID: 10323
		private static readonly float[] f001b8f = new float[]
		{
			-1.5f,
			3f,
			0f,
			0f,
			1.5f,
			3f,
			0f,
			1.8000001f
		};

		// Token: 0x04002854 RID: 10324
		private static readonly float[] f001b90 = new float[]
		{
			-1.75f,
			3f,
			0f,
			0f,
			1.75f,
			3f
		};

		// Token: 0x04002855 RID: 10325
		private static readonly float[] f001b91 = new float[]
		{
			0f,
			-1.5f,
			1.5f,
			0f,
			0f,
			1.5f,
			-1.5f,
			0f
		};

		// Token: 0x04002856 RID: 10326
		private static readonly float[] f001b92 = new float[]
		{
			0.65f,
			1f,
			1.68f
		};

		// Token: 0x04002857 RID: 10327
		private static readonly SizeF[][] f001b93 = new SizeF[][]
		{
			new SizeF[]
			{
				new SizeF(0.7f, 0.65f),
				new SizeF(0.7f, 1f),
				new SizeF(0.7f, 1.5f)
			},
			new SizeF[]
			{
				new SizeF(1f, 0.65f),
				new SizeF(1f, 1f),
				new SizeF(1f, 1.5f)
			},
			new SizeF[]
			{
				new SizeF(1.42f, 0.65f),
				new SizeF(1.42f, 1f),
				new SizeF(1.42f, 1.5f)
			}
		};

		// Token: 0x04002858 RID: 10328
		private EndCap f001b94;

		// Token: 0x04002859 RID: 10329
		private ArrowType f001b95;

		// Token: 0x0400285A RID: 10330
		private ArrowWidth f001b96;

		// Token: 0x0400285B RID: 10331
		private ArrowLength f001b97;

		// Token: 0x0400285C RID: 10332
		private ArrowType f001b98;

		// Token: 0x0400285D RID: 10333
		private ArrowWidth f001b99;

		// Token: 0x0400285E RID: 10334
		private ArrowLength f001b9a;

		// Token: 0x0400285F RID: 10335
		private float f001b9b;

		// Token: 0x04002860 RID: 10336
		private bool f001b9c;

		// Token: 0x04002861 RID: 10337
		private c0005f1 f001b9d;

		// Token: 0x04002862 RID: 10338
		private c0005f1 f001b9e;
	}
}
