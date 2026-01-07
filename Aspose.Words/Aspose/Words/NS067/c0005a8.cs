using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS027;
using Aspose.Words.NS068;
using Aspose.Words.NS069;
using Aspose.Words.NS070;

namespace Aspose.Words.NS067
{
	// Token: 0x02000528 RID: 1320
	internal class c0005a8
	{
		// Token: 0x0600325C RID: 12892 RVA: 0x00118AC4 File Offset: 0x00116CC4
		internal static void m000600(c0005f9 p0, int p1, int p2)
		{
			if (p0.p000489 == null)
			{
				p0.p000489 = new Matrix();
			}
			p0.p000489.Translate(c000603.m00109b(p1), c000603.m00109b(p2));
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x00118AF0 File Offset: 0x00116CF0
		internal static ArrayList m000fa8(c000584 p0)
		{
			ArrayList arrayList = new ArrayList();
			for (c00057e c00057e = p0.f001a3f; c00057e != null; c00057e = c00057e.m000f29())
			{
				if (c00057e.p0003f6 != null)
				{
					arrayList.Add(c00057e.p0003f6);
				}
			}
			return arrayList;
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x00118B2C File Offset: 0x00116D2C
		internal static void m000fa9(c000584 p0, out ArrayList p1, out ArrayList p2)
		{
			p1 = new ArrayList();
			p2 = new ArrayList();
			enum000580 p0003e = p0.p0003e7;
			if (p0003e != enum000580.f000f31 && p0003e != enum000580.f000f2e)
			{
				switch (p0003e)
				{
				case enum000580.f001a39:
				case enum000580.f001a3a:
					break;
				default:
					return;
				}
			}
			c00057e c00057e = p0.f001a3f;
			while (c00057e != null)
			{
				if (c00057e.p0003e7 == enum000580.f000f32)
				{
					c00057e = c0005a8.m000faa(c00057e, p1, p2);
				}
				else
				{
					if (c00057e.p0003e7 != enum000580.f000f2d)
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Invalid part '",
							c00057e.GetType().Name,
							"' in container '",
							p0.GetType().Name,
							"'."
						}));
					}
					c00057e = c0005a8.m000fab(c00057e, p1, false);
				}
			}
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x00118BEC File Offset: 0x00116DEC
		private static c00057e m000faa(c00057e p0, IList p1, IList p2)
		{
			c000604 c = new c000604(enum000605.f000a31);
			bool flag = false;
			while (!flag)
			{
				c0002ce c0002ce = new c0002ce(p0);
				if (c0002ce.p000218.p000235)
				{
					c00058a p3 = ((c0005a0)p0).p00042f.p000238;
					if (!p3.p0001f4 || !p3.p0001fa)
					{
						p2.Add(c00060c.m0010c9(c0002ce.p000226, c0002ce.p000218));
					}
				}
				float[] barTabPositions = c0002ce.p00021c.GetBarTabPositions();
				if (0 < barTabPositions.Length)
				{
					float p4 = c0002ce.p000224;
					float p5 = c0002ce.p000222;
					for (int i = 0; i < barTabPositions.Length; i++)
					{
						p1.Add(c000612.m0010fd(barTabPositions[i], p4, p5));
					}
				}
				bool flag2 = true;
				if (c0002ce.p00021a)
				{
					c.m0010a8();
					c.m0009e2(c0002ce.p000221, c0002ce.p00021d, c0002ce.p00021e, c0002ce.p00021f, c0002ce.p000220);
					flag2 = !c0002ce.p00021b;
				}
				p0 = c0005a0.m000f81((c0005a0)p0).m000f29();
				flag = (p0 == null || p0.p0003e7 != enum000580.f000f32);
				if (c.p0004a7 && (flag2 || flag))
				{
					p1.Add(c.m0010a9());
				}
			}
			return p0;
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x00118D2C File Offset: 0x00116F2C
		private static c00057e m000fab(c00057e p0, IList p1, bool p2)
		{
			c000604 c = new c000604(enum000605.f000f2c);
			for (;;)
			{
				c0005ce c0005ce = (c0005ce)p0;
				c0005cd c0005cd = c0005ce.p0003fb;
				while (c0005cd != null && !c0005cd.p0003ea)
				{
					c0005a8.m000fac(c0005cd, c, p2);
					c0005cd = (c0005cd)c0005cd.m000f29();
				}
				p0 = p0.m000f29();
				if (p0 == null || p0.p0003e7 != enum000580.f000f2d)
				{
					break;
				}
				c.m0010a8();
			}
			c0005eb c0005eb = c.m0010a9();
			if (c0005eb != null)
			{
				if (p2)
				{
					c0005f5 c0005f = new c0005f5();
					c0005f.p00048d = c0005a9.f001a83;
					c0005f.m000063(c0005eb);
					c0005eb = c0005f;
				}
				p1.Add(c0005eb);
			}
			return p0;
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x00118DC8 File Offset: 0x00116FC8
		private static void m000fac(c0005cd p0, c000604 p1, bool p2)
		{
			c000599 p3 = p0.p000212.p00022b.p000452;
			Rectangle p0003f = p0.p0003f2;
			p0003f.Offset(p0.p000288.p0003ed, p0.p000288.p0003ee);
			p0003f.Height = c0005d2.m001013(p0);
			int num = p0003f.X;
			int[] p4 = p0.p000212.p000212.p000212.p000464;
			int p00034e = p0.p000212.p00022b.p00034e;
			int num2 = p0.p000212.m000fcd();
			for (int i = 0; i < p00034e; i++)
			{
				c000598 p5 = (i == 0) ? (p2 ? c000598.f001a83 : p3.get_p000013(BorderType.Left)) : c000598.f0014c8;
				c000598 p6 = (i == p00034e - 1) ? (p2 ? c000598.f001a83 : p3.get_p000013(BorderType.Right)) : c000598.f0014c8;
				c000598 p7 = p2 ? c000598.f001a83 : p3.get_p000013(BorderType.Top);
				c000598 p8 = p2 ? c000598.f001a83 : p3.get_p000013(BorderType.Bottom);
				if (num2 + i >= p4.Length)
				{
					return;
				}
				int num3 = p4[num2 + i];
				Rectangle p9 = new Rectangle(num, p0003f.Y, num3, p0003f.Height);
				num += num3;
				p1.m0009e2(c000603.m00109b(p9), c0005a8.m00039f(p5), c0005a8.m00039f(p6), c0005a8.m00039f(p7), c0005a8.m00039f(p8));
			}
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x00118F2C File Offset: 0x0011712C
		internal static void m000fad(c0005f9 p0, Rectangle p1)
		{
			p0.p00048a = c0005f1.m001076(c000603.m00109b(p1));
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x00118F40 File Offset: 0x00117140
		internal static c0002d2 m000fae(c0005a6 p0)
		{
			c000585 p = p0.p000212;
			c0005aa p00022b = p.p00022b;
			bool flag = p00022b.p000451 == PageBorderAppliesTo.AllPages || (p00022b.p000451 == PageBorderAppliesTo.FirstPage && p.p000436 == p0) || (p00022b.p000451 == PageBorderAppliesTo.OtherPages && p.p000436 != p0);
			c0005aa p2 = p00022b;
			BorderType[] array = new BorderType[4];
			array[0] = BorderType.Left;
			array[1] = BorderType.Top;
			array[2] = BorderType.Right;
			c0002d2 c0002d = new c0002d2(c0002d3.m00092f(p2, array));
			if (flag && c0002d.p000235)
			{
				c0002d.p000234 = p00022b.p000453;
				switch (p00022b.p000450)
				{
				case PageBorderDistanceFrom.Text:
				{
					float num = c000603.m00109b(p.p000304 - p00022b.p000452.get_p000013(BorderType.Left).p0000e9);
					float num2 = c000603.m00109b(p.p000305 + p00022b.p000452.get_p000013(BorderType.Right).p0000e9);
					int num3 = (c00058f.m0013d2(p) && !p0.p00043b) ? p0.p000017.p0003ee : c0005a8.m000fb0(p0);
					float num4 = c000603.m00109b(num3 - p00022b.p000452.get_p000013(BorderType.Top).p0000e9);
					int num5 = (c00058f.m0013d3(p) && !p0.p00043d) ? p0.p00043c.p000174 : c0005a8.m000fb1(p0);
					float num6 = c000603.m00109b(num5 + p00022b.p000452.get_p000013(BorderType.Bottom).p0000e9);
					c0002d.p000221 = new RectangleF(num, num4, num2 - num, num6 - num4);
					return c0002d;
				}
				}
				float p0000d = p00022b.p000452.get_p000013(BorderType.Left).p0000d3;
				float num7 = c000603.m00109b(p00022b.p000444) - p00022b.p000452.get_p000013(BorderType.Right).p0000d3;
				float p0000d2 = p00022b.p000452.get_p000013(BorderType.Top).p0000d3;
				float num8 = c000603.m00109b(p00022b.p000445) - p00022b.p000452.get_p000013(BorderType.Bottom).p0000d3;
				c0002d.p000221 = new RectangleF(p0000d, p0000d2, num7 - p0000d, num8 - p0000d2);
				return c0002d;
			}
			return null;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x00119160 File Offset: 0x00117360
		internal static c0005f9 m000faf(c0002d2 p0)
		{
			c000604 c = new c000604(enum000605.f000f30);
			c.m0010a8();
			c.m0009e2(p0.p000221, p0.p00021d, p0.p00021e, p0.p00021f, p0.p000220);
			return c.m0010a9();
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x001191A4 File Offset: 0x001173A4
		internal static int m000fb0(c0005a6 p0)
		{
			return p0.p000306;
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x001191AC File Offset: 0x001173AC
		internal static int m000fb1(c0005a6 p0)
		{
			return p0.p000307;
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x001191B4 File Offset: 0x001173B4
		internal static c0005f9 m000fb2(c000584 p0, bool p1)
		{
			c0005f9 c0005f = c0005a8.m000fb4(p0, p1);
			ArrayList c = c0005a8.m000fa8(p0);
			ArrayList c2;
			ArrayList arrayList;
			c0005a8.m000fa9(p0, out c2, out arrayList);
			arrayList.AddRange(c);
			arrayList.AddRange(c2);
			c0005f.m001073(arrayList.ToArray(typeof(c0005eb)) as c0005eb[]);
			return c0005f;
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x00119204 File Offset: 0x00117404
		internal static Shading m000fb3(c000597 p0)
		{
			Shading shading = new Shading();
			if (p0 != null)
			{
				shading.ForegroundPatternColor = p0.p000419;
				shading.BackgroundPatternColor = p0.p000116;
				shading.Texture = p0.p000418;
			}
			return shading;
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x00119240 File Offset: 0x00117440
		internal static Border m00039f(c000598 p0)
		{
			Border border = new Border();
			if (p0 != null)
			{
				border.LineStyle = p0.p0000e7;
				border.LineWidth = (double)p0.p00041a;
				border.Color = p0.p0000e8;
				border.DistanceFromText = (double)p0.p0000d3;
				border.p0002c6 = p0.p00041c;
				border.Shadow = p0.p00041b;
			}
			return border;
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x001192A4 File Offset: 0x001174A4
		internal static c0005f9 m000fb4(c00057e p0, bool p1)
		{
			c0005f9 c0005f = new c0005f9();
			c0005a8.m000600(c0005f, p0.p0003ed, p0.p0003ee);
			if (p1)
			{
				c0005a8.m000fad(c0005f, new Rectangle(0, 0, p0.p0000e9, p0.p0000b3));
			}
			return c0005f;
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x001192E8 File Offset: 0x001174E8
		internal static c0005f5 m000fb5(c00057e p0)
		{
			c0005f5 c0005f = new c0005f5();
			c0005a9 c0005a = c0005a8.m000fb6(p0);
			if (!c0005a.p000442)
			{
				c0005f.p00048d = c0005a;
			}
			return c0005f;
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x00119318 File Offset: 0x00117518
		internal static c0005a9 m000fb6(c00057e p0)
		{
			c00057a c00057a = p0 as c00057a;
			if (c00057a != null)
			{
				if (c00057a.p000238 == 10754)
				{
					return c0005a9.f0015a1;
				}
				if (c00057a.p000238 == 12803)
				{
					return c0005a9.f001a5e;
				}
				if (c00057a.p000238.p0001f0)
				{
					return c0005a9.f001a9d;
				}
				if (c00057a is c0005d7)
				{
					return c0005a9.f001471;
				}
			}
			return c0005a9.f0000e3;
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x00119394 File Offset: 0x00117594
		internal static c00060a m000fb7(c00057e p0, c0005ec p1)
		{
			c00060a c00060a = new c00060a(p1, p0.p0003f9.p000434.p00043a);
			c0005a8.m000fb8(p0, c00060a);
			return c00060a;
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x001193C0 File Offset: 0x001175C0
		internal static void m000fb8(c00057e p0, c00060a p1)
		{
			bool flag = true;
			c00057a c00057a = p0 as c00057a;
			if (c00057a != null && !c00057a.p00022b.p000218.p00003f)
			{
				p1.m000726(c0005a8.m000fb3(c00057a.p00022b.p000218));
				flag = false;
			}
			if (flag)
			{
				for (c000581 f000a = p0.f000a35; f000a != null; f000a = f000a.f000a35)
				{
					c00059f c00059f = f000a as c00059f;
					if (c00059f != null)
					{
						if (!c00059f.p00022b.p000218.p00003f)
						{
							p1.m000726(c0005a8.m000fb3(c00059f.p00022b.p000218));
							return;
						}
					}
					else
					{
						c0005c1 c0005c = f000a as c0005c1;
						if (c0005c != null && c0005c.p00022b != null && !c0005c.p00022b.p000218.p00003f)
						{
							p1.m000726(c0005a8.m000fb3(c0005c.p00022b.p000218));
							return;
						}
					}
				}
			}
		}
	}
}
