using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS071
{
	// Token: 0x020005A3 RID: 1443
	internal class c00061a
	{
		// Token: 0x060037B8 RID: 14264 RVA: 0x0012EC1C File Offset: 0x0012CE1C
		internal static PointF[] m00112e(Shape p0, out RectangleF p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException();
			}
			int[] array = c00061a.m001130(p0);
			c0002a3[] p0006cf = p0.p0006cf;
			PointF[] array2 = null;
			if (p0006cf != null)
			{
				array2 = new PointF[p0006cf.Length];
				for (int i = 0; i < p0006cf.Length; i++)
				{
					c0002a3 c0002a = p0006cf[i];
					int x = c0002a.f000cdc.f00075e ? array[c0002a.f000cdc.f00075f] : c0002a.f000cdc.f00075f;
					int y = c0002a.f000cdd.f00075e ? array[c0002a.f000cdd.f00075f] : c0002a.f000cdd.f00075f;
					array2[i] = new Point(x, y);
				}
			}
			p1 = default(RectangleF);
			c000190 p0006d = p0.p0006d4;
			p1.X = c00061a.m00112f(p0006d.f0007d2, array);
			p1.Y = c00061a.m00112f(p0006d.f000098, array);
			p1.Width = c00061a.m00112f(p0006d.f0007d3, array) - p1.X;
			p1.Height = c00061a.m00112f(p0006d.f0007d4, array) - p1.Y;
			return array2;
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x0012ED50 File Offset: 0x0012CF50
		private static float m00112f(c000182 p0, int[] p1)
		{
			return (float)(p0.f00075e ? p1[p0.f00075f] : p0.f00075f);
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x0012ED70 File Offset: 0x0012CF70
		internal static int[] m001130(Shape p0)
		{
			c000193[] p0006d = p0.p0006d0;
			if (p0006d == null)
			{
				return null;
			}
			int[] array = new int[p0006d.Length];
			for (int i = 0; i < p0006d.Length; i++)
			{
				c000193 c = p0006d[i];
				int num = c.p00010d ? c00061a.m001131(p0, array, c.f000898) : c.f000898;
				int num2 = c.p00010e ? c00061a.m001131(p0, array, c.f000899) : c.f000899;
				int num3 = c.p00010f ? c00061a.m001131(p0, array, c.f00089a) : c.f00089a;
				int num4;
				switch (c.f000897)
				{
				case enum000189.f0007ae:
					num4 = num + num2 - num3;
					break;
				case enum000189.f0007af:
					num4 = num * num2;
					if (num3 != 0)
					{
						num4 /= num3;
					}
					break;
				case enum000189.f0007b0:
					num4 = (num + num2) / 2;
					break;
				case enum000189.f0007b1:
					num4 = Math.Abs(num);
					break;
				case enum000189.f0007b2:
					num4 = Math.Min(num, num2);
					break;
				case enum000189.f0007b3:
					num4 = Math.Max(num, num2);
					break;
				case enum000189.f0007b4:
					num4 = ((num > 0) ? num2 : num3);
					break;
				case enum000189.f0007b5:
					num4 = (int)Math.Sqrt((double)(num * num + num2 * num2 + num3 * num3));
					break;
				case enum000189.f0007b6:
					num4 = (int)(c0002c8.m0008f2(Math.Atan2((double)num2, (double)num)) * 65536.0);
					break;
				case enum000189.f0007b7:
					num4 = (int)((double)num * Math.Sin(c0002c8.m0008f1((double)((float)num2 / 65536f))));
					break;
				case enum000189.f0007b8:
					num4 = (int)((double)num * Math.Cos(c0002c8.m0008f1((double)((float)num2 / 65536f))));
					break;
				case enum000189.f0007b9:
					num4 = (int)((double)num * Math.Cos(Math.Atan2((double)num3, (double)num2)));
					break;
				case enum000189.f0007ba:
					num4 = (int)((double)num * Math.Sin(Math.Atan2((double)num3, (double)num2)));
					break;
				case enum000189.f0007bb:
					num4 = (int)Math.Floor(Math.Sqrt((double)num));
					break;
				case enum000189.f0007bc:
					num4 = num + num2 * 65536 - num3 * 65536;
					break;
				case enum000189.f0007bd:
					num4 = (int)((double)num3 * Math.Sqrt(1.0 - Math.Pow((double)num / (double)num2, 2.0)));
					break;
				case enum000189.f0007be:
					num4 = (int)((double)num * Math.Tan(c0002c8.m0008f1((double)((float)num2 / 65536f))));
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				array[i] = num4;
			}
			return array;
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0012F024 File Offset: 0x0012D224
		private static int m001131(Shape p0, int[] p1, int p2)
		{
			if (p2 >= 1024 && p2 <= 1151)
			{
				return p1[p2 - 1024];
			}
			switch (p2)
			{
			case 320:
				return p0.p000629 + p0.p00062b / 2;
			case 321:
				return p0.p00062a + p0.p00062c / 2;
			case 322:
				return p0.p00062b;
			case 323:
				return p0.p00062c;
			case 324:
			case 325:
			case 326:
			case 335:
			case 336:
			case 337:
			case 338:
				break;
			case 327:
				return p0.m00140e(1);
			case 328:
				return p0.m00140e(2);
			case 329:
				return p0.m00140e(3);
			case 330:
				return p0.m00140e(4);
			case 331:
				return p0.m00140e(5);
			case 332:
				return p0.m00140e(6);
			case 333:
				return p0.m00140e(7);
			case 334:
				return p0.m00140e(8);
			case 339:
				return p0.p0006d2;
			case 340:
				return p0.p0006d3;
			default:
				if (p2 == 508)
				{
					return Convert.ToInt32(p0.p0006d1);
				}
				switch (p2)
				{
				case 1271:
					return (int)c00026e.m00080f((int)p0.p00041a);
				case 1272:
					return (int)ConvertUtil.PointToPixel((double)p0.p000631.Width);
				case 1273:
					return (int)ConvertUtil.PointToPixel((double)p0.p000631.Height);
				case 1276:
					return c00026e.m00080c((double)p0.p000631.Width);
				case 1277:
					return c00026e.m00080c((double)p0.p000631.Height);
				case 1278:
					return c00026e.m00080c((double)(p0.p000631.Width * 0.5f));
				case 1279:
					return c00026e.m00080c((double)(p0.p000631.Height * 0.5f));
				}
				break;
			}
			throw new ArgumentOutOfRangeException("param", string.Format(string.Intern("Formula calculated parameter has value of: {0}"), p2));
		}
	}
}
