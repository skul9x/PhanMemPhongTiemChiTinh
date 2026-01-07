using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS019;
using Aspose.Words.NS051;
using Aspose.Words.Tables;

namespace Aspose.Words.NS047
{
	// Token: 0x02000405 RID: 1029
	internal class c0003bf
	{
		// Token: 0x060024D7 RID: 9431 RVA: 0x000C9798 File Offset: 0x000C7998
		internal static string m000b2f(string p0, bool p1)
		{
			StringBuilder stringBuilder = new StringBuilder(p0.Length);
			bool flag = p1;
			bool flag2 = true;
			for (int i = 0; i < p0.Length; i++)
			{
				if (c0003d4.m000bb1((int)p0[i]))
				{
					if (!flag && flag2)
					{
						stringBuilder.Append(' ');
					}
					flag2 = false;
				}
				else
				{
					stringBuilder.Append(p0[i]);
					flag = false;
					flag2 = true;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000C9800 File Offset: 0x000C7A00
		internal static double m000b30(int p0)
		{
			p0 = Math.Min(p0, 7);
			p0 = Math.Max(p0, 1);
			return c0003bf.f001483[p0 - 1];
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000C9820 File Offset: 0x000C7A20
		internal static Color m000b31(string p0)
		{
			if (p0.IndexOf('#') == -1)
			{
				return Color.FromName(p0);
			}
			Color result;
			try
			{
				int red = int.Parse(p0.Substring(1, 2), NumberStyles.AllowHexSpecifier);
				int green = int.Parse(p0.Substring(3, 2), NumberStyles.AllowHexSpecifier);
				int blue = int.Parse(p0.Substring(5, 2), NumberStyles.AllowHexSpecifier);
				result = Color.FromArgb(red, green, blue);
			}
			catch
			{
				result = Color.Empty;
			}
			return result;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000C98A0 File Offset: 0x000C7AA0
		internal static string m000b32(Color p0)
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", p0.R, p0.G, p0.B);
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000C98D0 File Offset: 0x000C7AD0
		internal static ParagraphAlignment m000b33(string p0)
		{
			string a;
			if ((a = p0.ToLower()) != null)
			{
				if (a == "left")
				{
					return ParagraphAlignment.Left;
				}
				if (a == "right")
				{
					return ParagraphAlignment.Right;
				}
				if (a == "center")
				{
					return ParagraphAlignment.Center;
				}
				if (a == "justify")
				{
					return ParagraphAlignment.Justify;
				}
			}
			return ParagraphAlignment.Left;
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000C9928 File Offset: 0x000C7B28
		internal static string m000b34(ParagraphAlignment p0)
		{
			switch (p0)
			{
			case ParagraphAlignment.Left:
				return "left";
			case ParagraphAlignment.Center:
				return "center";
			case ParagraphAlignment.Right:
				return "right";
			case ParagraphAlignment.Justify:
				return "justify";
			case ParagraphAlignment.Distributed:
				return "justify";
			default:
				return "left";
			}
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000C9978 File Offset: 0x000C7B78
		internal static CellVerticalAlignment m000b35(string p0)
		{
			string a;
			if ((a = p0.ToLower()) != null)
			{
				if (a == "top")
				{
					return CellVerticalAlignment.Top;
				}
				if (a == "middle")
				{
					return CellVerticalAlignment.Center;
				}
				if (a == "bottom")
				{
					return CellVerticalAlignment.Bottom;
				}
			}
			return CellVerticalAlignment.Center;
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000C99C0 File Offset: 0x000C7BC0
		internal static string m000b36(CellVerticalAlignment p0)
		{
			switch (p0)
			{
			case CellVerticalAlignment.Top:
				return "top";
			case CellVerticalAlignment.Center:
				return "middle";
			case CellVerticalAlignment.Bottom:
				return "bottom";
			default:
				return "middle";
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000C99FC File Offset: 0x000C7BFC
		internal static enum000233 m000b37(string p0)
		{
			string a;
			if ((a = p0.ToLower()) != null)
			{
				if (a == "left")
				{
					return enum000233.f0007d2;
				}
				if (a == "center")
				{
					return enum000233.f000931;
				}
				if (a == "right")
				{
					return enum000233.f0007d3;
				}
			}
			return enum000233.f000931;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000C9A44 File Offset: 0x000C7C44
		internal static string m000b38(enum000233 p0)
		{
			switch (p0)
			{
			case enum000233.f0007d2:
				return "left";
			case enum000233.f000931:
				return "center";
			case enum000233.f0007d3:
				return "right";
			default:
				return "center";
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000C9A80 File Offset: 0x000C7C80
		internal static bool m000b39(c0003d3 p0, ref CellVerticalAlignment p1)
		{
			if (p0 != null)
			{
				string p2 = p0.m000b8f("valign", "");
				if (c0001c3.m00064e(p2))
				{
					p1 = c0003bf.m000b35(p2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x000C9AB4 File Offset: 0x000C7CB4
		internal static bool m000b3a(c0003d3 p0, ref ParagraphAlignment p1)
		{
			if (p0 != null)
			{
				string p2 = p0.m000b8f("align", "");
				if (c0001c3.m00064e(p2))
				{
					p1 = c0003bf.m000b33(p2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x000C9AE8 File Offset: 0x000C7CE8
		internal static bool m000b10(c0003d3 p0, string p1, ref Color p2)
		{
			if (p0 != null)
			{
				string p3 = p0.m000b8f(p1, "");
				if (c0001c3.m00064e(p3))
				{
					p2 = c0003bf.m000b31(p3);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x000C9B1C File Offset: 0x000C7D1C
		internal static string m000b3b(ListLevel p0)
		{
			string text = c0003bf.m000b3c(p0);
			if (text != null)
			{
				return text;
			}
			NumberStyle numberStyle = p0.NumberStyle;
			switch (numberStyle)
			{
			case NumberStyle.Arabic:
				return "1";
			case NumberStyle.UppercaseRoman:
				return "I";
			case NumberStyle.LowercaseRoman:
				return "i";
			case NumberStyle.UppercaseLetter:
				return "A";
			case NumberStyle.LowercaseLetter:
				return "a";
			case NumberStyle.Ordinal:
				return "1";
			case NumberStyle.Number:
				return "1";
			case NumberStyle.OrdinalText:
				return "1";
			default:
				if (numberStyle != NumberStyle.LeadingZero)
				{
					return "1";
				}
				return "1";
			}
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000C9BA4 File Offset: 0x000C7DA4
		internal static string m000b3c(ListLevel p0)
		{
			string numberFormat;
			if ((numberFormat = p0.NumberFormat) != null)
			{
				if (numberFormat == "")
				{
					return "disc";
				}
				if (numberFormat == "o")
				{
					return "circle";
				}
				if (numberFormat == "" || numberFormat == "")
				{
					return "square";
				}
			}
			NumberStyle numberStyle = p0.NumberStyle;
			if (numberStyle == NumberStyle.Bullet || numberStyle == NumberStyle.None)
			{
				int num = p0.p0002fb % 3;
				return c0003bf.f001484[num];
			}
			return null;
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000C9C2C File Offset: 0x000C7E2C
		internal static bool m000ae8(ListLevel p0, bool p1)
		{
			if (p1 && (p0.p0002fb != 0 || p0.StartAt != 1))
			{
				return false;
			}
			string numberFormat = p0.NumberFormat;
			bool flag = numberFormat == "" || numberFormat == "o" || numberFormat == "" || numberFormat == "";
			if (!flag)
			{
				switch (p0.NumberStyle)
				{
				case NumberStyle.Arabic:
				case NumberStyle.UppercaseRoman:
				case NumberStyle.LowercaseRoman:
				case NumberStyle.UppercaseLetter:
				case NumberStyle.LowercaseLetter:
					flag = (numberFormat.Length == 2 && (int)numberFormat[0] == p0.p0002fb && numberFormat[1] == '.');
					break;
				}
			}
			return flag;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000C9CDC File Offset: 0x000C7EDC
		internal static c0001b8 m000b3d(string p0)
		{
			double num2;
			if (p0.EndsWith("%"))
			{
				double num;
				if (c0001c3.m000654(p0.Substring(0, p0.Length - 1), out num) && num >= 0.0)
				{
					return c0001b8.m001084(num);
				}
			}
			else if (c0001c3.m000654(p0, out num2) && num2 >= 0.0)
			{
				return c0001b8.m001085(ConvertUtil.PixelToPoint(num2));
			}
			return null;
		}

		// Token: 0x04001EFA RID: 7930
		private const int f00147d = 1;

		// Token: 0x04001EFB RID: 7931
		private const int f00147e = 7;

		// Token: 0x04001EFC RID: 7932
		private const string f00147f = "";

		// Token: 0x04001EFD RID: 7933
		private const string f001480 = "o";

		// Token: 0x04001EFE RID: 7934
		private const string f001481 = "";

		// Token: 0x04001EFF RID: 7935
		private const string f001482 = "";

		// Token: 0x04001F00 RID: 7936
		private static readonly double[] f001483 = new double[]
		{
			7.5,
			10.0,
			12.0,
			13.5,
			18.0,
			24.0,
			36.0
		};

		// Token: 0x04001F01 RID: 7937
		private static readonly string[] f001484 = new string[]
		{
			"disc",
			"circle",
			"square"
		};
	}
}
