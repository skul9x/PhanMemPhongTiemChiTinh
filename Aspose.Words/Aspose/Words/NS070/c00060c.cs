using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS012;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x02000592 RID: 1426
	internal class c00060c
	{
		// Token: 0x06003707 RID: 14087 RVA: 0x00128BCC File Offset: 0x00126DCC
		private c00060c()
		{
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x00128BD4 File Offset: 0x00126DD4
		internal static c0005f1 m0010c9(RectangleF p0, Shading p1)
		{
			if (p0.IsEmpty || !p1.p000235)
			{
				return null;
			}
			c0005f1 c0005f = c0005f1.m001076(p0);
			c0005f.p000112 = c00060c.m0010cb(p1);
			return c0005f;
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x00128C08 File Offset: 0x00126E08
		internal static void m0010c9(RectangleF p0, Shading p1, c00060a p2)
		{
			c0005eb c0005eb = c00060c.m0010c9(p0, p1);
			if (c0005eb != null)
			{
				p2.m0010c0(c0005eb);
			}
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x00128C28 File Offset: 0x00126E28
		internal static void m0010ca(RectangleF p0, c00060a p1)
		{
			c00060c.m000994(p0, Brushes.Gray, p1);
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x00128C38 File Offset: 0x00126E38
		private static void m000994(RectangleF p0, Brush p1, c00060a p2)
		{
			c0005f1 c0005f = c0005f1.m001076(p0);
			c0005f.p000112 = p1;
			p2.m0010c0(c0005f);
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x00128C5C File Offset: 0x00126E5C
		private static Brush m0010cb(Shading p0)
		{
			Color color = c000223.m00072c(p0.BackgroundPatternColor);
			Color color2 = c000223.m00072d(p0.ForegroundPatternColor);
			switch (p0.Texture)
			{
			case TextureIndex.TextureNone:
				if (color.ToArgb() == c00019b.f00009e.ToArgb())
				{
					return null;
				}
				return new SolidBrush(color);
			case TextureIndex.TextureSolid:
			case TextureIndex.f0016ed:
				return new SolidBrush(color2);
			case TextureIndex.Texture5Percent:
			case TextureIndex.f0016d0:
				return new HatchBrush(HatchStyle.Percent05, color2, color);
			case TextureIndex.f0016c8:
			case TextureIndex.f0016e5:
			case TextureIndex.f0016c9:
				return new HatchBrush(HatchStyle.Percent10, color2, color);
			case TextureIndex.f0016cc:
			case TextureIndex.f0016ca:
			case TextureIndex.f0016cb:
				return new HatchBrush(HatchStyle.Percent20, color2, color);
			case TextureIndex.f0016ce:
			case TextureIndex.f0016cd:
				return new HatchBrush(HatchStyle.Percent25, color2, color);
			case TextureIndex.f0016d1:
			case TextureIndex.f0016cf:
			case TextureIndex.f0016d2:
			case TextureIndex.f0016d3:
				return new HatchBrush(HatchStyle.Percent30, color2, color);
			case TextureIndex.f0016d5:
			case TextureIndex.f0016d4:
			case TextureIndex.f0016d6:
			case TextureIndex.f0016d7:
				return new HatchBrush(HatchStyle.Percent40, color2, color);
			case TextureIndex.f0016d9:
			case TextureIndex.f0016d8:
			case TextureIndex.f0016da:
			case TextureIndex.f0016db:
				return new HatchBrush(HatchStyle.Percent50, color2, color);
			case TextureIndex.f0016dd:
			case TextureIndex.f0016dc:
			case TextureIndex.f0016de:
			case TextureIndex.f0016df:
				return new HatchBrush(HatchStyle.Percent60, color2, color);
			case TextureIndex.f0016e1:
			case TextureIndex.f0016e0:
				return new HatchBrush(HatchStyle.Percent70, color2, color);
			case TextureIndex.f0016e3:
			case TextureIndex.f0016e2:
				return new HatchBrush(HatchStyle.Percent75, color2, color);
			case TextureIndex.f0016e6:
			case TextureIndex.f0016e4:
			case TextureIndex.f0016e7:
			case TextureIndex.f0016e8:
				return new HatchBrush(HatchStyle.Percent80, color2, color);
			case TextureIndex.f0016ea:
			case TextureIndex.f0016e9:
			case TextureIndex.f0016eb:
			case TextureIndex.f0016ec:
				return new HatchBrush(HatchStyle.Percent90, color2, color);
			case TextureIndex.TextureDarkHorizontal:
				return new HatchBrush(HatchStyle.DarkHorizontal, color2, color);
			case TextureIndex.TextureDarkVertical:
				return new HatchBrush(HatchStyle.DarkVertical, color2, color);
			case TextureIndex.TextureDarkDiagonalDown:
				return new HatchBrush(HatchStyle.DarkDownwardDiagonal, color2, color);
			case TextureIndex.TextureDarkDiagonalUp:
				return new HatchBrush(HatchStyle.DarkUpwardDiagonal, color2, color);
			case TextureIndex.TextureDarkCross:
				return new HatchBrush(HatchStyle.SmallCheckerBoard, color2, color);
			case TextureIndex.TextureDarkDiagonalCross:
				return new HatchBrush(HatchStyle.Trellis, color2, color);
			case TextureIndex.TextureHorizontal:
				return new HatchBrush(HatchStyle.LightHorizontal, color2, color);
			case TextureIndex.TextureVertical:
				return new HatchBrush(HatchStyle.LightVertical, color2, color);
			case TextureIndex.TextureDiagonalDown:
				return new HatchBrush(HatchStyle.LightDownwardDiagonal, color2, color);
			case TextureIndex.TextureDiagonalUp:
				return new HatchBrush(HatchStyle.LightUpwardDiagonal, color2, color);
			case TextureIndex.TextureCross:
				return new HatchBrush(HatchStyle.SmallGrid, color2, color);
			case TextureIndex.TextureDiagonalCross:
				return new HatchBrush(HatchStyle.OutlinedDiamond, color2, color);
			}
			throw new InvalidOperationException(string.Intern("Uknown texture."));
		}
	}
}
