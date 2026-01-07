using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS065
{
	// Token: 0x020004F3 RID: 1267
	internal class c00056a
	{
		// Token: 0x06002E92 RID: 11922 RVA: 0x0010DD38 File Offset: 0x0010BF38
		private c00056a(double[] polylineCoordTemplate, double[] inscribingTextboxPaddingTemplate)
		{
			this.f001a0a = polylineCoordTemplate;
			this.f001a0b = inscribingTextboxPaddingTemplate;
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x0010DD50 File Offset: 0x0010BF50
		static c00056a()
		{
			double[] array = new double[4];
			array[1] = 1.0;
			array[2] = 1.0;
			c00056a.f001a0d = array;
			c00056a.f001a0e = new double[]
			{
				0.0,
				0.0,
				0.5,
				1.0,
				1.0,
				0.0,
				0.0,
				0.0
			};
			double[] array2 = new double[8];
			array2[3] = 1.0;
			array2[4] = 1.0;
			c00056a.f001a0f = array2;
			c00056a.f001a10 = new double[]
			{
				0.0,
				0.5,
				0.5,
				1.0,
				1.0,
				0.5,
				0.5,
				0.0,
				0.0,
				0.5
			};
			c00056a.f001a11 = new double[]
			{
				0.0,
				0.25,
				0.75,
				0.25,
				0.75,
				0.0,
				1.0,
				0.5,
				0.75,
				1.0,
				0.75,
				0.75,
				0.0,
				0.75,
				0.0,
				0.25
			};
			c00056a.f001a12 = new double[]
			{
				1.0,
				0.25,
				0.25,
				0.25,
				0.25,
				0.0,
				0.0,
				0.5,
				0.25,
				1.0,
				0.25,
				0.75,
				1.0,
				0.75,
				1.0,
				0.25
			};
			c00056a.f001a13 = new double[]
			{
				0.25,
				0.0,
				0.25,
				0.75,
				0.0,
				0.75,
				0.5,
				1.0,
				1.0,
				0.75,
				0.75,
				0.75,
				0.75,
				0.0,
				0.25,
				0.0
			};
			c00056a.f001a14 = new double[]
			{
				0.25,
				1.0,
				0.25,
				0.25,
				0.0,
				0.25,
				0.5,
				0.0,
				1.0,
				0.25,
				0.75,
				0.25,
				0.75,
				1.0,
				0.25,
				1.0
			};
			c00056a.f001a15 = new double[]
			{
				0.0,
				0.5,
				0.2,
				0.0,
				0.2,
				0.25,
				0.8,
				0.25,
				0.8,
				0.0,
				1.0,
				0.5,
				0.8,
				1.0,
				0.8,
				0.75,
				0.2,
				0.75,
				0.2,
				1.0,
				0.0,
				0.5
			};
			c00056a.f001a16 = new double[]
			{
				0.5,
				0.0,
				0.0,
				0.2,
				0.25,
				0.2,
				0.25,
				0.8,
				0.0,
				0.8,
				0.5,
				1.0,
				1.0,
				0.8,
				0.75,
				0.8,
				0.75,
				0.2,
				1.0,
				0.2,
				0.5,
				0.0
			};
			c00056a.f001a17 = new double[]
			{
				0.25,
				0.16,
				0.75,
				0.52
			};
			c00056a.f001a18 = new double[]
			{
				0.08,
				0.08,
				0.62,
				0.42
			};
			c00056a.f001a19 = new double[]
			{
				0.24,
				0.24,
				0.76,
				0.76
			};
			c00056a.f001a1a = new double[]
			{
				0.0,
				0.2,
				0.9,
				0.8
			};
			c00056a.f001a1b = new double[]
			{
				0.1,
				0.2,
				1.0,
				0.8
			};
			c00056a.f001a1c = new double[]
			{
				0.2,
				0.0,
				0.8,
				0.9
			};
			c00056a.f001a1d = new double[]
			{
				0.2,
				0.1,
				0.8,
				1.0
			};
			c00056a.f001a1e = new double[]
			{
				0.2,
				0.2,
				0.8,
				0.8
			};
			c00056a.f001a1f = new double[]
			{
				0.2,
				0.2,
				0.8,
				0.8
			};
			c00056a.f001a20 = new double[]
			{
				0.1364466094067262,
				0.1364466094067262,
				0.8635533905932737,
				0.8635533905932737
			};
			c00056a.f001a0c = new Hashtable(32);
			c00056a value = new c00056a(c00056a.f001a0d, null);
			c00056a.f001a0c.Add(ShapeType.Line, value);
			c00056a.f001a0c.Add(ShapeType.f0015b4, value);
			c00056a.f001a0c.Add(ShapeType.BentConnector2, value);
			c00056a.f001a0c.Add(ShapeType.BentConnector3, value);
			c00056a.f001a0c.Add(ShapeType.BentConnector4, value);
			c00056a.f001a0c.Add(ShapeType.BentConnector5, value);
			c00056a.f001a0c.Add(ShapeType.f0015b5, value);
			c00056a.f001a0c.Add(ShapeType.f0015b6, value);
			c00056a.f001a0c.Add(ShapeType.f0015b7, value);
			c00056a.f001a0c.Add(ShapeType.f0015b8, value);
			c00056a.f001a0c.Add(ShapeType.Triangle, new c00056a(c00056a.f001a0e, c00056a.f001a17));
			c00056a.f001a0c.Add(ShapeType.RightTriangle, new c00056a(c00056a.f001a0f, c00056a.f001a18));
			c00056a.f001a0c.Add(ShapeType.Diamond, new c00056a(c00056a.f001a10, c00056a.f001a19));
			c00056a.f001a0c.Add(ShapeType.Arrow, new c00056a(c00056a.f001a11, c00056a.f001a1a));
			c00056a.f001a0c.Add(ShapeType.LeftArrow, new c00056a(c00056a.f001a12, c00056a.f001a1b));
			c00056a.f001a0c.Add(ShapeType.UpArrow, new c00056a(c00056a.f001a13, c00056a.f001a1c));
			c00056a.f001a0c.Add(ShapeType.DownArrow, new c00056a(c00056a.f001a14, c00056a.f001a1d));
			c00056a.f001a0c.Add(ShapeType.LeftRightArrow, new c00056a(c00056a.f001a15, c00056a.f001a1e));
			c00056a.f001a0c.Add(ShapeType.UpDownArrow, new c00056a(c00056a.f001a16, c00056a.f001a1f));
			c00056a.f001a0c.Add(ShapeType.Ellipse, new c00056a(null, c00056a.f001a20));
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x0010E140 File Offset: 0x0010C340
		internal static c00056a m000f17(ShapeType p0)
		{
			return (c00056a)c00056a.f001a0c[p0];
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x0010E158 File Offset: 0x0010C358
		internal bool p0003e4
		{
			get
			{
				return this.f001a0a != null;
			}
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x0010E168 File Offset: 0x0010C368
		internal double[] m000f18(double p0, double p1, FlipOrientation p2)
		{
			double[] array = c00056a.m000f1a(this.f001a0a, p0, p1);
			c00056a.m000f1b(array, p0, p1, p2);
			return array;
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x0010E190 File Offset: 0x0010C390
		internal bool p0003e5
		{
			get
			{
				return this.f001a0b != null;
			}
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x0010E1A0 File Offset: 0x0010C3A0
		internal RectangleF m000f19(RectangleF p0, FlipOrientation p1)
		{
			double[] array = c00056a.m000f1a(this.f001a0b, (double)p0.Width, (double)p0.Height);
			c00056a.m000f1b(array, (double)p0.Width, (double)p0.Height, p1);
			return new RectangleF(p0.Left + (float)Math.Min(array[0], array[2]), p0.Bottom - (float)Math.Max(array[1], array[3]), (float)Math.Abs(array[2] - array[0]), (float)Math.Abs(array[3] - array[1]));
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x0010E228 File Offset: 0x0010C428
		private static double[] m000f1a(double[] p0, double p1, double p2)
		{
			int num = p0.Length;
			double[] array = new double[num];
			for (int i = 1; i < num; i += 2)
			{
				array[i - 1] = p0[i - 1] * p1;
				array[i] = p0[i] * p2;
			}
			return array;
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x0010E264 File Offset: 0x0010C464
		private static void m000f1b(double[] p0, double p1, double p2, FlipOrientation p3)
		{
			int num = p0.Length;
			if (p3 == FlipOrientation.Horizontal || p3 == FlipOrientation.Both)
			{
				for (int i = 0; i < num; i += 2)
				{
					p0[i] = p1 - p0[i];
				}
			}
			if (p3 == FlipOrientation.Vertical || p3 == FlipOrientation.Both)
			{
				for (int j = 1; j < num; j += 2)
				{
					p0[j] = p2 - p0[j];
				}
			}
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0010E2B0 File Offset: 0x0010C4B0
		internal static RectangleF m000f1c(RectangleF p0, object p1)
		{
			double num = 0.16666666666666666;
			if (p1 != null)
			{
				int num2 = (int)p1;
				if (num2 != 0)
				{
					num = c00026e.m000811(num2) * 3.0;
				}
			}
			double num3 = (double)p0.Width;
			double num4 = (double)p0.Height;
			double num5 = num * Math.Min(num3, num4);
			double num6 = 0.2928932188134524 * num5;
			return new RectangleF((float)((double)p0.Left + num6), (float)((double)p0.Top + num6), (float)(num3 - 2.0 * num6), (float)(num4 - 2.0 * num6));
		}

		// Token: 0x04002516 RID: 9494
		private const double f001a07 = 1.4142135623730951;

		// Token: 0x04002517 RID: 9495
		private const double f001a08 = 0.1364466094067262;

		// Token: 0x04002518 RID: 9496
		private const double f001a09 = 0.8635533905932737;

		// Token: 0x04002519 RID: 9497
		private readonly double[] f001a0a;

		// Token: 0x0400251A RID: 9498
		private readonly double[] f001a0b;

		// Token: 0x0400251B RID: 9499
		private static readonly Hashtable f001a0c;

		// Token: 0x0400251C RID: 9500
		private static readonly double[] f001a0d;

		// Token: 0x0400251D RID: 9501
		private static readonly double[] f001a0e;

		// Token: 0x0400251E RID: 9502
		private static readonly double[] f001a0f;

		// Token: 0x0400251F RID: 9503
		private static readonly double[] f001a10;

		// Token: 0x04002520 RID: 9504
		private static readonly double[] f001a11;

		// Token: 0x04002521 RID: 9505
		private static readonly double[] f001a12;

		// Token: 0x04002522 RID: 9506
		private static readonly double[] f001a13;

		// Token: 0x04002523 RID: 9507
		private static readonly double[] f001a14;

		// Token: 0x04002524 RID: 9508
		private static readonly double[] f001a15;

		// Token: 0x04002525 RID: 9509
		private static readonly double[] f001a16;

		// Token: 0x04002526 RID: 9510
		private static readonly double[] f001a17;

		// Token: 0x04002527 RID: 9511
		private static readonly double[] f001a18;

		// Token: 0x04002528 RID: 9512
		private static readonly double[] f001a19;

		// Token: 0x04002529 RID: 9513
		private static readonly double[] f001a1a;

		// Token: 0x0400252A RID: 9514
		private static readonly double[] f001a1b;

		// Token: 0x0400252B RID: 9515
		private static readonly double[] f001a1c;

		// Token: 0x0400252C RID: 9516
		private static readonly double[] f001a1d;

		// Token: 0x0400252D RID: 9517
		private static readonly double[] f001a1e;

		// Token: 0x0400252E RID: 9518
		private static readonly double[] f001a1f;

		// Token: 0x0400252F RID: 9519
		private static readonly double[] f001a20;
	}
}
