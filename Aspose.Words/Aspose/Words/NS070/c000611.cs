using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x02000597 RID: 1431
	internal class c000611
	{
		// Token: 0x06003743 RID: 14147 RVA: 0x0012A434 File Offset: 0x00128634
		internal c000611(c00060f underline, Font font, Color color, float start, float end)
		{
			this.f000a1b = underline;
			this.f000a0a = font;
			this.f000105 = color;
			this.f000b9f = start;
			this.f001a23 = end;
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x0012A464 File Offset: 0x00128664
		static c000611()
		{
			c000611.f00153c.Add(Underline.Dotted, new float[]
			{
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.DottedHeavy, new float[]
			{
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.Dash, new float[]
			{
				6f,
				3f
			});
			c000611.f00153c.Add(Underline.DashHeavy, new float[]
			{
				6f,
				3f
			});
			c000611.f00153c.Add(Underline.DotDash, new float[]
			{
				6f,
				1.5f,
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.DotDashHeavy, new float[]
			{
				6f,
				1.5f,
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.DotDotDash, new float[]
			{
				4.5f,
				1.5f,
				1.5f,
				1.5f,
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.DotDotDashHeavy, new float[]
			{
				4.5f,
				1.5f,
				1.5f,
				1.5f,
				1.5f,
				1.5f
			});
			c000611.f00153c.Add(Underline.DashLong, new float[]
			{
				12f,
				6f
			});
			c000611.f00153c.Add(Underline.DashLongHeavy, new float[]
			{
				12f,
				6f
			});
			c000611.f00153d = new Hashtable();
			c000611.f00153d.Add(Underline.Dotted, 3f);
			c000611.f00153d.Add(Underline.DottedHeavy, 3f);
			c000611.f00153d.Add(Underline.Dash, 9f);
			c000611.f00153d.Add(Underline.DashHeavy, 9f);
			c000611.f00153d.Add(Underline.DotDash, 10.5f);
			c000611.f00153d.Add(Underline.DotDashHeavy, 10.5f);
			c000611.f00153d.Add(Underline.DotDotDash, 12f);
			c000611.f00153d.Add(Underline.DotDotDashHeavy, 12f);
			c000611.f00153d.Add(Underline.DashLong, 18f);
			c000611.f00153d.Add(Underline.DashLongHeavy, 18f);
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x0012A718 File Offset: 0x00128918
		internal void m000931(c00060a p0)
		{
			if (this.f000a0a.Hidden || !c00060e.m0010ea(this.f000a0a.Underline))
			{
				this.m0010f6(this.f000a1b.p00023e + this.f000a1b.p0004c7.p0004c9, p0);
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				this.m0010f6(this.f000a1b.p00023e + this.f000a1b.p0004c7.p0004ca[i], p0);
			}
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x0012A79C File Offset: 0x0012899C
		private void m0010f6(float p0, c00060a p1)
		{
			PointF p2 = new PointF(this.f000b9f, p0);
			PointF p3 = new PointF(this.f001a23, p0);
			if (this.f000a0a.Hidden || !c00060e.m0010ec(this.f000a0a.Underline))
			{
				this.m0010f7(p2, p3, this.f000105, p1);
				return;
			}
			this.m0010f8(p2, p3, this.f000105, p1, this.f000a0a.Underline);
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x0012A810 File Offset: 0x00128A10
		private void m0010f7(PointF p0, PointF p1, Color p2, c00060a p3)
		{
			float num;
			if (this.f000a0a.Hidden)
			{
				num = 1f;
			}
			else
			{
				num = this.f000a1b.p0004c7.p0004c8;
			}
			Pen pen = new Pen(p2, num);
			float[] array = this.m000bd1(num);
			if (array != null)
			{
				pen.DashPattern = array;
				pen.DashOffset = this.m0010f9(p0.X, num);
			}
			c0005f1 c0005f = c0005f1.m001077(p3.m000600(p0), p3.m000600(p1));
			c0005f.p000111 = pen;
			p3.m0010c0(c0005f);
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x0012A898 File Offset: 0x00128A98
		private void m0010f8(PointF p0, PointF p1, Color p2, c00060a p3, Underline p4)
		{
			p0 = p3.m000600(p0);
			p1 = p3.m000600(p1);
			float width = (p4 == Underline.WavyHeavy) ? 1.5f : 1f;
			Pen pen = new Pen(p2, width);
			c0005f1 c0005f = new c0005f1(pen);
			p3.m0010c0(c0005f);
			c0005f2 c0005f2 = new c0005f2();
			c0005f2.p00048c = false;
			c0005f.m000063(c0005f2);
			int num = (int)((p1.X - p0.X) / 2f) + 1;
			float[] array = new float[num * 2];
			array[0] = p0.X;
			array[1] = p0.Y;
			float p0004c = this.f000a1b.p0004c7.p0004c8;
			for (int i = 0; i < num - 1; i++)
			{
				array[i * 2 + 2] = p0.X + (float)i * 2f;
				if (c0001c3.m00063f((long)i))
				{
					array[i * 2 + 3] = p0.Y - p0004c / 2f;
				}
				else
				{
					array[i * 2 + 3] = p0.Y + p0004c / 2f;
				}
			}
			c0005f3 p5 = new c0005f3(array);
			c0005f2.m000063(p5);
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x0012A9C4 File Offset: 0x00128BC4
		private float[] m000bd1(float p0)
		{
			if (this.f000a0a.Hidden)
			{
				return new float[]
				{
					1f,
					2f
				};
			}
			float[] array = c000611.f00153c[this.f000a0a.Underline] as float[];
			if (array == null)
			{
				return null;
			}
			array = (array.Clone() as float[]);
			if (p0 > 1f)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] /= p0;
				}
			}
			return array;
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x0012AA4C File Offset: 0x00128C4C
		private float m0010f9(float p0, float p1)
		{
			if (this.f000a0a.Hidden)
			{
				return 0f;
			}
			float num = (float)c000611.f00153d[this.f000a0a.Underline];
			return p0 % num / p1;
		}

		// Token: 0x04002803 RID: 10243
		private const float f001b5f = 2f;

		// Token: 0x04002804 RID: 10244
		private const float f001b60 = 1f;

		// Token: 0x04002805 RID: 10245
		private const float f001b61 = 1.5f;

		// Token: 0x04002806 RID: 10246
		private readonly c00060f f000a1b;

		// Token: 0x04002807 RID: 10247
		private readonly Font f000a0a;

		// Token: 0x04002808 RID: 10248
		private readonly Color f000105;

		// Token: 0x04002809 RID: 10249
		private readonly float f000b9f;

		// Token: 0x0400280A RID: 10250
		private readonly float f001a23;

		// Token: 0x0400280B RID: 10251
		private static readonly Hashtable f00153c = new Hashtable();

		// Token: 0x0400280C RID: 10252
		private static readonly Hashtable f00153d;
	}
}
