using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;
using Aspose.Words.NS038;
using Aspose.Words.NS068;

namespace Aspose.Words.NS074
{
	// Token: 0x02000612 RID: 1554
	internal class c000689
	{
		// Token: 0x06003B6B RID: 15211 RVA: 0x0013D3F4 File Offset: 0x0013B5F4
		internal static void m001187(c00021c p0, c000683 p1, Brush p2)
		{
			SolidBrush solidBrush = p2 as SolidBrush;
			if (solidBrush != null)
			{
				c000689.m001224(p0, solidBrush);
				return;
			}
			TextureBrush textureBrush = p2 as TextureBrush;
			if (textureBrush != null)
			{
				c000689.m001227(p0, p1, textureBrush);
				return;
			}
			HatchBrush hatchBrush = p2 as HatchBrush;
			if (hatchBrush != null)
			{
				c000689.m001226(p0, p1, hatchBrush);
				return;
			}
			LinearGradientBrush linearGradientBrush = p2 as LinearGradientBrush;
			if (linearGradientBrush != null)
			{
				c000689.m001225(p0, linearGradientBrush);
				return;
			}
			throw new NotSupportedException(string.Intern("Unsupported brush type."));
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x0013D45C File Offset: 0x0013B65C
		internal static void m001223(c00021c p0, c000683 p1, c0005fa p2)
		{
			c000689.m001223(p0, p1, p2.p00003d, p2.p0001ed.X, p2.p0001ed.Y, p2.p00013c.Width, p2.p00013c.Height, WrapMode.Clamp, null);
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x0013D4B0 File Offset: 0x0013B6B0
		private static void m001223(c00021c p0, c000683 p1, byte[] p2, float p3, float p4, float p5, float p6, WrapMode p7, Matrix p8)
		{
			p2 = c00068a.m001228(p2);
			string p9 = p1.m00120f(p2);
			c000202 c = c0001c1.m00060e(p2);
			double num = Math.Abs(c.p000175);
			double num2 = Math.Abs(c.p000176);
			double p10 = (p5 > 0f) ? ((double)p5) : num;
			double p11 = (p6 > 0f) ? ((double)p6) : num2;
			p0.m000708("ImageBrush");
			p0.m000710("ImageSource", p9);
			string p12 = string.Format("{0},{1},{2},{3}", new object[]
			{
				0,
				0,
				c000686.m00121a(num),
				c000686.m00121a(num2)
			});
			p0.m000710("Viewbox", p12);
			string p13 = string.Format("{0},{1},{2},{3}", new object[]
			{
				c000686.m001144(p3),
				c000686.m001144(p4),
				c000686.m000406(p10),
				c000686.m000406(p11)
			});
			p0.m000710("Viewport", p13);
			p0.m000710("ViewboxUnits", "Absolute");
			p0.m000710("ViewportUnits", "Absolute");
			if (p8 != null)
			{
				p0.m000710("Transform", c000686.m00121b(p8));
			}
			p0.m000710("TileMode", c000686.m001220(p7));
			p0.m000709();
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x0013D60C File Offset: 0x0013B80C
		private static void m001224(c00021c p0, SolidBrush p1)
		{
			p0.m000708("SolidColorBrush");
			p0.m000710("Color", c000686.m001146(p1.Color));
			p0.m000709();
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x0013D638 File Offset: 0x0013B838
		private static void m001225(c00021c p0, LinearGradientBrush p1)
		{
			p0.m000708("LinearGradientBrush");
			p0.m000710("MappingMode", "Absolute");
			p0.m000710("StartPoint", string.Format("{0},{1}", c000686.m001144(p1.Rectangle.X), c000686.m001144(p1.Rectangle.Y)));
			p0.m000710("EndPoint", string.Format("{0},{1}", c000686.m001144(p1.Rectangle.Right), c000686.m001144(p1.Rectangle.Top)));
			p0.m000710("SpreadMethod", "Repeat");
			if (p1.Transform != null)
			{
				p0.m000710("Transform", c000686.m00121b(p1.Transform));
			}
			p0.m000708("LinearGradientBrush.GradientStops");
			if (p1.Blend != null)
			{
				for (int i = 0; i < p1.LinearColors.Length; i++)
				{
					p0.m000708("GradientStop");
					p0.m000710("Color", c000686.m001146(p1.LinearColors[i]));
					p0.m000710("Offset", i.ToString());
					p0.m000709();
				}
			}
			else if (p1.InterpolationColors != null)
			{
				for (int j = 0; j < p1.InterpolationColors.Colors.Length; j++)
				{
					p0.m000708("GradientStop");
					p0.m000710("Color", c000686.m001146(p1.InterpolationColors.Colors[j]));
					p0.m000710("Offset", c000686.m001144(p1.InterpolationColors.Positions[j]));
					p0.m000709();
				}
			}
			p0.m000709();
			p0.m000709();
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x0013D800 File Offset: 0x0013BA00
		private static void m001226(c00021c p0, c000683 p1, HatchBrush p2)
		{
			c000689.m001223(p0, p1, c00068b.m00122b(p2), 0f, 0f, 0f, 0f, WrapMode.Tile, null);
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x0013D830 File Offset: 0x0013BA30
		private static void m001227(c00021c p0, c000683 p1, TextureBrush p2)
		{
			c000689.m001223(p0, p1, c00068a.m001228(p2.Image), 0f, 0f, 0f, 0f, p2.WrapMode, p2.Transform);
		}
	}
}
