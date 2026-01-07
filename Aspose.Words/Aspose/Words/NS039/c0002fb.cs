using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS068;

namespace Aspose.Words.NS039
{
	// Token: 0x02000377 RID: 887
	internal class c0002fb
	{
		// Token: 0x060020AF RID: 8367 RVA: 0x000AD0F8 File Offset: 0x000AB2F8
		internal static c0005f1 m0009aa(PointF[] p0, bool p1)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 p2 = c0005f2.m001075(p0, p1);
			c0005f.m000063(p2);
			return c0005f;
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x000AD11C File Offset: 0x000AB31C
		internal static c0005f1 m0009ab(PointF[][] p0, bool p1)
		{
			c0005f1 c0005f = new c0005f1();
			for (int i = 0; i < p0.GetLength(0); i++)
			{
				c0005f2 p2 = c0005f2.m001075(p0[i], p1);
				c0005f.m000063(p2);
			}
			return c0005f;
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000AD154 File Offset: 0x000AB354
		internal static c0005f1 m0009ac(PointF[] p0)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 p = c0005f2.m001078(p0);
			c0005f.m000063(p);
			return c0005f;
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000AD178 File Offset: 0x000AB378
		internal static c0005f1 m0009ad(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea p3 = new c0005ea(p0, p1, p2);
			c0005f2.m00107d(p3);
			return c0005f;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000AD1AC File Offset: 0x000AB3AC
		internal static c0005f1 m0009ad(RectangleF p0, float p1, float p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea p3 = new c0005ea(p0, p1, p2);
			c0005f2.m00107d(p3);
			return c0005f;
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x000AD1E0 File Offset: 0x000AB3E0
		internal static c0005f1 m0009ae(RectangleF p0)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea p = new c0005ea(p0, PointF.Empty, PointF.Empty);
			c0005f2.m00107d(p);
			return c0005f;
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000AD21C File Offset: 0x000AB41C
		internal static c0005f1 m0009af(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea c0005ea = new c0005ea(p0, p1, p2);
			c0005f2.m00107d(c0005ea);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					c0005ea.p000486,
					c0005ea.m00106d()
				}
			});
			return c0005f;
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x000AD28C File Offset: 0x000AB48C
		internal static c0005f1 m0009af(RectangleF p0, float p1, float p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea c0005ea = new c0005ea(p0, p1, p2);
			c0005f2.m00107d(c0005ea);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					c0005ea.p000486,
					c0005ea.m00106d()
				}
			});
			return c0005f;
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000AD2FC File Offset: 0x000AB4FC
		internal static c0005f1 m0009b0(RectangleF p0, PointF p1, PointF p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005ea c0005ea = new c0005ea(p0, p1, p2);
			c0005f2.m00107d(c0005ea);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					c0005ea.m00106d()
				}
			});
			return c0005f;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000AD354 File Offset: 0x000AB554
		internal static c0005f1 m0009b1(RectangleF p0, SizeF p1)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			SizeF sizeF = new SizeF(p1.Width / 2f, p1.Height / 2f);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					new PointF(p0.Left + sizeF.Width, p0.Top),
					new PointF(p0.Right - sizeF.Width, p0.Top)
				}
			});
			c0005ea p2 = new c0005ea(new RectangleF(p0.Right - p1.Width, p0.Top, p1.Width, p1.Height), new PointF(p0.Right - sizeF.Width, p0.Top), new PointF(p0.Right, p0.Top + sizeF.Height));
			c0005f2.m00107d(p2);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					new PointF(p0.Right, p0.Bottom - sizeF.Height)
				}
			});
			c0005ea p3 = new c0005ea(new RectangleF(p0.Right - p1.Width, p0.Bottom - p1.Height, p1.Width, p1.Height), new PointF(p0.Right, p0.Bottom - sizeF.Height), new PointF(p0.Right - sizeF.Width, p0.Bottom));
			c0005f2.m00107d(p3);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					new PointF(p0.Left + sizeF.Width, p0.Bottom)
				}
			});
			c0005ea p4 = new c0005ea(new RectangleF(p0.Left, p0.Bottom - p1.Height, p1.Width, p1.Height), new PointF(p0.Left + sizeF.Width, p0.Bottom), new PointF(p0.Left, p0.Bottom - sizeF.Height));
			c0005f2.m00107d(p4);
			c0005f2.m000063(new c0005f3
			{
				p000101 = 
				{
					new PointF(p0.Left, p0.Top + sizeF.Height)
				}
			});
			c0005ea p5 = new c0005ea(new RectangleF(p0.Left, p0.Top, p1.Width, p1.Height), new PointF(p0.Left, p0.Top + sizeF.Height), new PointF(p0.Left + sizeF.Width, p0.Top));
			c0005f2.m00107d(p5);
			return c0005f;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000AD66C File Offset: 0x000AB86C
		private static PointF[] m0009b2(PointF[] p0, int p1, float p2)
		{
			PointF[] array = new PointF[4];
			int num = p1 - 1;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = p1 + 1;
			int num3 = p1 + 2;
			if (num3 > p0.Length - 1)
			{
				num3 = num2;
			}
			PointF pointF = p0[p1];
			PointF pointF2 = p0[num2];
			PointF pointF3 = new PointF(p2 * (p0[num2].X - p0[num].X), p2 * (p0[num2].Y - p0[num].Y));
			PointF pointF4 = new PointF(p2 * (p0[num3].X - p0[p1].X), p2 * (p0[num3].Y - p0[p1].Y));
			PointF pointF5 = new PointF((pointF3.X + 3f * pointF.X) / 3f, (pointF3.Y + 3f * pointF.Y) / 3f);
			PointF pointF6 = new PointF((3f * pointF2.X - pointF4.X) / 3f, (3f * pointF2.Y - pointF4.Y) / 3f);
			array[0] = pointF;
			array[1] = pointF5;
			array[2] = pointF6;
			array[3] = pointF2;
			return array;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000AD7EC File Offset: 0x000AB9EC
		internal static PointF[] m0009b3(PointF[] p0, bool p1, float p2)
		{
			int num = p0.Length - 1;
			if (p1)
			{
				num++;
			}
			PointF[] array = new PointF[num * 3 + 1];
			PointF[] array2;
			if (p1)
			{
				array2 = new PointF[p0.Length + 3];
				p0.CopyTo(array2, 1);
				array2[0] = p0[p0.Length - 1];
				array2[p0.Length + 1] = array2[1];
				array2[p0.Length + 2] = array2[2];
			}
			else
			{
				array2 = p0;
			}
			for (int i = 0; i < num; i++)
			{
				int p3 = p1 ? (i + 1) : i;
				PointF[] array3 = c0002fb.m0009b2(array2, p3, p2);
				array[i * 3] = array3[0];
				array[i * 3 + 1] = array3[1];
				array[i * 3 + 2] = array3[2];
				array[i * 3 + 3] = array3[3];
			}
			return array;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000AD91C File Offset: 0x000ABB1C
		internal static c0005f1 m0009b4(PointF[] p0, enum0002fc[] p1, bool p2)
		{
			c0005f1 c0005f = new c0005f1();
			c0005f2 c0005f2 = new c0005f2();
			c0005f.m000063(c0005f2);
			c0005f2.p00048c = p2;
			ArrayList arrayList = null;
			enum0002fc enum0002fc = enum0002fc.f000cde;
			for (int i = 0; i < p0.Length; i++)
			{
				if (p1[i] == enum0002fc.f000cde)
				{
					arrayList = new ArrayList();
				}
				if (enum0002fc != enum0002fc.f000cde && enum0002fc != p1[i])
				{
					c0002fb.m0009b5(c0005f2, arrayList, enum0002fc);
					arrayList = new ArrayList();
					if (i > 0)
					{
						arrayList.Add(p0[i - 1]);
					}
				}
				if (arrayList != null)
				{
					arrayList.Add(p0[i]);
				}
				enum0002fc = p1[i];
				if (i == p0.Length - 1)
				{
					c0002fb.m0009b5(c0005f2, arrayList, enum0002fc);
				}
			}
			return c0005f;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000AD9D8 File Offset: 0x000ABBD8
		private static void m0009b5(c0005f2 p0, ArrayList p1, enum0002fc p2)
		{
			if (p1 != null)
			{
				switch (p2)
				{
				case enum0002fc.f000f32:
					p0.m001079((PointF[])p1.ToArray(typeof(PointF)));
					break;
				case (enum0002fc)2:
					break;
				case enum0002fc.f000fb3:
					p0.m00107c((PointF[])p1.ToArray(typeof(PointF)));
					return;
				default:
					return;
				}
			}
		}
	}
}
