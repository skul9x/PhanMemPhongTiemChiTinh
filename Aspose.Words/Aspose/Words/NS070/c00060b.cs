using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x02000591 RID: 1425
	internal class c00060b
	{
		// Token: 0x060036FE RID: 14078 RVA: 0x0012866C File Offset: 0x0012686C
		internal static c0005f1 m0010c3(PointF p0, PointF p1, float p2, Color p3)
		{
			return c00060b.m0010c3(p0, p1, new Pen(p3, p2));
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x0012867C File Offset: 0x0012687C
		internal static c0005f1 m0010c3(PointF p0, PointF p1, Pen p2)
		{
			c0005f1 c0005f = c0005f1.m001077(p0, p1);
			c0005f.p000111 = p2;
			return c0005f;
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x0012869C File Offset: 0x0012689C
		internal static c0005f1 m0010c4(PointF p0, PointF p1, float p2, Color p3, bool p4)
		{
			c0005f1 c0005f = new c0005f1(new Pen(p3));
			float num = c00060b.m000031(p0, p1, p4);
			c0005f.m000063(c00060b.m0010c6(p0, num, p2, p4));
			c00060b.m000fad(c0005f, p0, num, p2 + 1.5f, p4);
			return c0005f;
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x001286E4 File Offset: 0x001268E4
		internal static c0005f1 m0010c5(PointF p0, PointF p1, float p2, Color p3, bool p4)
		{
			c0005f1 c0005f = new c0005f1(new Pen(p3));
			float num = c00060b.m000031(p0, p1, p4);
			PointF p5;
			PointF p6;
			if (p4)
			{
				p5 = new PointF(p0.X, p0.Y - p2 * 0.25f);
				p6 = new PointF(p0.X, p0.Y + p2 * 0.25f);
			}
			else
			{
				p5 = new PointF(p0.X - p2 * 0.25f, p0.Y);
				p6 = new PointF(p0.X + p2 * 0.25f, p0.Y);
			}
			c0005f.m000063(c00060b.m0010c6(p5, num, p2 * 0.5f, p4));
			c0005f.m000063(c00060b.m0010c6(p6, num, p2 * 0.5f, p4));
			c00060b.m000fad(c0005f, p0, num, p2 + 1.5f, p4);
			return c0005f;
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x001287C4 File Offset: 0x001269C4
		private static c0005f2 m0010c6(PointF p0, float p1, float p2, bool p3)
		{
			c0005f2 c0005f = new c0005f2();
			int num = (int)(p1 / p2) + 2;
			float[] array = new float[num * 2];
			array[0] = p0.X;
			array[1] = p0.Y;
			if (p3)
			{
				for (int i = 0; i < num - 1; i++)
				{
					array[i * 2 + 2] = p0.X + (float)i * p2 + p2 / 2f;
					if (c0001c3.m00063f((long)i))
					{
						array[i * 2 + 3] = p0.Y + p2 / 2f;
					}
					else
					{
						array[i * 2 + 3] = p0.Y - p2 / 2f;
					}
				}
			}
			else
			{
				for (int j = 0; j < num - 1; j++)
				{
					if (c0001c3.m00063f((long)j))
					{
						array[j * 2 + 2] = p0.X + p2 / 2f;
					}
					else
					{
						array[j * 2 + 2] = p0.X - p2 / 2f;
					}
					array[j * 2 + 3] = p0.Y + (float)j * p2 + p2 / 2f;
				}
			}
			c0005f3 p4 = new c0005f3(array);
			c0005f.m000063(p4);
			return c0005f;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x001288E8 File Offset: 0x00126AE8
		internal static c0005f1 m0010c7(PointF p0, PointF p1, float p2, Color p3, bool p4)
		{
			c0005f1 c0005f = new c0005f1(new Pen(p3));
			float num = p2 + 3f;
			PointF pointF;
			if (p4)
			{
				pointF = new PointF(p0.X - num, p0.Y + num / 2f);
			}
			else
			{
				pointF = new PointF(p0.X + num / 2f, p0.Y - num);
			}
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			float num2 = c00060b.m000031(p0, p1, p4);
			float num3 = num2 + num * 2f;
			int num4 = (int)(num3 * 2f) + 1;
			float[] array = new float[num4 * 2];
			array[0] = pointF.X;
			array[1] = pointF.Y;
			int num5 = 0;
			if (p4)
			{
				float num6 = pointF.X;
				float num7 = num6 + num;
				for (int i = 0; i < num4 - 1; i++)
				{
					if ((i & 2) == 2)
					{
						if ((i & 1) == 1)
						{
							num7 += c00060b.m0010c8(ref num5);
							num6 = num7 - num;
						}
						array[i * 2 + 2] = num7;
						array[i * 2 + 3] = p0.Y - num / 2f;
					}
					else
					{
						if ((i & 1) == 1)
						{
							num6 += c00060b.m0010c8(ref num5);
							num7 = num6 + num;
						}
						array[i * 2 + 2] = num6;
						array[i * 2 + 3] = p0.Y + num / 2f;
					}
				}
			}
			else
			{
				float num8 = pointF.Y;
				float num9 = num8 + num;
				for (int j = 0; j < num4 - 1; j++)
				{
					if ((j & 2) == 2)
					{
						if ((j & 1) == 1)
						{
							num9 += c00060b.m0010c8(ref num5);
							num8 = num9 - num;
						}
						array[j * 2 + 2] = p0.X - num / 2f;
						array[j * 2 + 3] = num9;
					}
					else
					{
						if ((j & 1) == 1)
						{
							num8 += c00060b.m0010c8(ref num5);
							num9 = num8 + num;
						}
						array[j * 2 + 2] = p0.X + num / 2f;
						array[j * 2 + 3] = num8;
					}
				}
			}
			c0005f3 p5 = new c0005f3(array);
			c0005f2.m000063(p5);
			c00060b.m000fad(c0005f, p0, num2, p2, p4);
			return c0005f;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x00128B20 File Offset: 0x00126D20
		private static float m0010c8(ref int p0)
		{
			p0++;
			if (p0 % 5 == 0)
			{
				return 2.25f;
			}
			if (p0 % 6 == 0)
			{
				p0 = 0;
				return 2.25f;
			}
			return 0.75f;
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x00128B48 File Offset: 0x00126D48
		private static void m000fad(c0005f1 p0, PointF p1, float p2, float p3, bool p4)
		{
			RectangleF p5;
			if (p4)
			{
				p5 = new RectangleF(p1.X, p1.Y - p3 / 2f, p2, p3);
			}
			else
			{
				p5 = new RectangleF(p1.X - p3 / 2f, p1.Y, p3, p2);
			}
			p0.p00048a = c0005f1.m001076(p5);
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x00128BA8 File Offset: 0x00126DA8
		private static float m000031(PointF p0, PointF p1, bool p2)
		{
			if (p2)
			{
				return p1.X - p0.X;
			}
			return p1.Y - p0.Y;
		}
	}
}
