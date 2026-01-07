using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS074
{
	// Token: 0x0200060F RID: 1551
	internal class c000686
	{
		// Token: 0x06003B4F RID: 15183 RVA: 0x0013CD3C File Offset: 0x0013AF3C
		internal static string m001144(float p0)
		{
			return p0.ToString("0.#########", CultureInfo.InvariantCulture);
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x0013CD50 File Offset: 0x0013AF50
		internal static string m000406(double p0)
		{
			return p0.ToString("0.#########", CultureInfo.InvariantCulture);
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x0013CD64 File Offset: 0x0013AF64
		internal static double m001219(double p0)
		{
			return c00026e.m0007fc(p0 * 96.0);
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x0013CD78 File Offset: 0x0013AF78
		internal static string m00121a(double p0)
		{
			return c000686.m000406(c000686.m001219(p0));
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x0013CD88 File Offset: 0x0013AF88
		internal static string m001146(Color p0)
		{
			return string.Format("#{0:X8}", p0.ToArgb());
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x0013CDA0 File Offset: 0x0013AFA0
		internal static string m00121b(Matrix p0)
		{
			return string.Format("{0},{1},{2},{3},{4},{5}", new object[]
			{
				c000686.m001144(p0.Elements[0]),
				c000686.m001144(p0.Elements[1]),
				c000686.m001144(p0.Elements[2]),
				c000686.m001144(p0.Elements[3]),
				c000686.m001144(p0.Elements[4]),
				c000686.m001144(p0.Elements[5])
			});
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x0013CE20 File Offset: 0x0013B020
		internal static string m001141(PointF p0)
		{
			return string.Format("{0},{1}", c000686.m001144(p0.X), c000686.m001144(p0.Y));
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x0013CE44 File Offset: 0x0013B044
		public static string m001142(PointF[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000686.m001141(p0[i]));
				if (i < p0.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x0013CE98 File Offset: 0x0013B098
		internal static string m00121c(LineJoin p0)
		{
			string result;
			switch (p0)
			{
			case LineJoin.Miter:
			case LineJoin.MiterClipped:
				result = "Miter";
				break;
			case LineJoin.Bevel:
				result = "Bevel";
				break;
			case LineJoin.Round:
				result = "Round";
				break;
			default:
				result = "Bevel";
				break;
			}
			return result;
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x0013CEE0 File Offset: 0x0013B0E0
		internal static string m00121d(LineCap p0)
		{
			if (p0 <= LineCap.ArrowAnchor)
			{
				switch (p0)
				{
				case LineCap.Flat:
					goto IL_4C;
				case LineCap.Square:
					goto IL_5C;
				case LineCap.Round:
					break;
				case LineCap.Triangle:
					return "Triangle";
				default:
					switch (p0)
					{
					case LineCap.NoAnchor:
					case LineCap.DiamondAnchor:
					case LineCap.ArrowAnchor:
						goto IL_4C;
					case LineCap.SquareAnchor:
						goto IL_5C;
					case LineCap.RoundAnchor:
						break;
					default:
						goto IL_6C;
					}
					break;
				}
				return "Round";
				IL_5C:
				return "Square";
			}
			if (p0 != LineCap.AnchorMask && p0 != LineCap.Custom)
			{
				goto IL_6C;
			}
			IL_4C:
			return "Flat";
			IL_6C:
			return "Square";
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x0013CF60 File Offset: 0x0013B160
		internal static string m00121e(DashCap p0)
		{
			switch (p0)
			{
			case DashCap.Flat:
				return "Flat";
			case DashCap.Round:
				return "Round";
			case DashCap.Triangle:
				return "Triangle";
			}
			return "Square";
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x0013CFA8 File Offset: 0x0013B1A8
		internal static string m00121f(float[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000686.m001144(p0[i]));
				if (i < p0.Length - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x0013CFF4 File Offset: 0x0013B1F4
		internal static string m001220(WrapMode p0)
		{
			string result;
			switch (p0)
			{
			case WrapMode.Tile:
				result = "Tile";
				break;
			case WrapMode.TileFlipX:
				result = "FlipX";
				break;
			case WrapMode.TileFlipY:
				result = "FlipY";
				break;
			case WrapMode.TileFlipXY:
				result = "FlipXY";
				break;
			case WrapMode.Clamp:
				result = "None";
				break;
			default:
				result = "None";
				break;
			}
			return result;
		}
	}
}
