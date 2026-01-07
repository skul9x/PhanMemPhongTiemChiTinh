using System;
using System.Drawing;
using System.Globalization;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS015;

namespace Aspose.Words.NS034
{
	// Token: 0x02000348 RID: 840
	internal class c000158
	{
		// Token: 0x06001D18 RID: 7448 RVA: 0x000980BC File Offset: 0x000962BC
		internal static string m0003f7(string p0, string p1, char p2)
		{
			if (c0001c3.m00064e(p0))
			{
				int num = p0.IndexOf(p1);
				if (num != -1)
				{
					string[] array = p0.Substring(num).Split(new char[]
					{
						p2
					});
					if (array.Length > 1)
					{
						return array[1];
					}
				}
			}
			return "";
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x00098108 File Offset: 0x00096308
		internal static string m0003f8(string p0)
		{
			if (p0.IndexOf("\\*") == -1)
			{
				return null;
			}
			if (p0.IndexOf("ROMAN") != -1)
			{
				return "I";
			}
			if (p0.IndexOf("roman") != -1)
			{
				return "i";
			}
			if (p0.IndexOf("ALPHABETIC") != -1)
			{
				return "A";
			}
			if (p0.IndexOf("alphabetic") != -1)
			{
				return "a";
			}
			return null;
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x00098178 File Offset: 0x00096378
		internal static string m0003f9(string p0)
		{
			if (p0.IndexOf(" \\p ") != -1)
			{
				return "full";
			}
			return "name-and-extension";
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x00098194 File Offset: 0x00096394
		internal static string m0003fa(string p0)
		{
			string text;
			if (p0 != null && (p0 == "path" || p0 == "full"))
			{
				text = "p";
			}
			else
			{
				text = null;
			}
			if (text == null)
			{
				return "FILENAME";
			}
			return string.Format("FILENAME \\* \\{0} \\*", text);
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000981E0 File Offset: 0x000963E0
		internal static string m0003fb(string p0)
		{
			int num = p0.IndexOf("\\@");
			if (num != -1)
			{
				num = p0.IndexOf("\"", num) + 1;
				if (num != -1)
				{
					int num2 = p0.IndexOf("\"", num);
					if (num2 != -1)
					{
						return p0.Substring(num, num2 - num);
					}
				}
			}
			return null;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x00098230 File Offset: 0x00096430
		internal static string m0003fc(int p0)
		{
			double num = ImageData.m000c00(c00026e.m000811(p0));
			return c000158.m0003fe(num - 0.5);
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x0009825C File Offset: 0x0009645C
		internal static string m0003fd(int p0)
		{
			return c000158.m0003fe(c00026e.m000811(p0));
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0009826C File Offset: 0x0009646C
		internal static string m0003fe(double p0)
		{
			return string.Format("{0}%", Math.Round(p0 * 2.0 * 100.0).ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x000982AC File Offset: 0x000964AC
		internal static string m0003ff(int p0, double p1)
		{
			return c000158.m00040d(c000158.m000400(p0, p1));
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000982BC File Offset: 0x000964BC
		internal static double m000400(int p0, double p1)
		{
			return c000158.m000409(p0) - c000158.m000408(p1);
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000982CC File Offset: 0x000964CC
		internal static int m000401(double p0)
		{
			return (int)Math.Round(p0 * 1440.0 / 2.54);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000982EC File Offset: 0x000964EC
		internal static int m000402(double p0)
		{
			return (int)Math.Round(p0 * 1440.0);
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00098300 File Offset: 0x00096500
		internal static string m000403(object p0)
		{
			return c000158.m00040d(c000158.m000409((int)p0));
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x00098314 File Offset: 0x00096514
		internal static int m000404(string p0)
		{
			if (p0.EndsWith("%"))
			{
				return 0;
			}
			double num = c000158.m00040f(p0.Substring(0, p0.Length - 2));
			string text = p0.Substring(p0.Length - 2, 2);
			string a;
			if ((a = text) != null)
			{
				if (a == "in")
				{
					return c000158.m000402(num);
				}
				if (a == "mm")
				{
					return c000158.m000401(num / 10.0);
				}
				if (a == "pt")
				{
					return c00026e.m00040b(num);
				}
				if (a == "cm")
				{
					return c000158.m000401(num);
				}
			}
			return 0;
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x000983B8 File Offset: 0x000965B8
		internal static double m000405(string p0)
		{
			double num = c000158.m00040f(p0.Substring(0, p0.Length - 2));
			string text = p0.Substring(p0.Length - 2, 2);
			string a;
			if ((a = text) != null)
			{
				if (a == "in")
				{
					return c00026e.m0007fb(num);
				}
				if (a == "mm")
				{
					return c00026e.m0007fd(num);
				}
				if (a == "pt")
				{
					return num;
				}
			}
			return c000158.m00040a(num);
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x00098430 File Offset: 0x00096630
		internal static string m000406(double p0)
		{
			return p0.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x00098440 File Offset: 0x00096640
		internal static string m000407(double p0)
		{
			return c000158.m00040d(c000158.m000408(p0));
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00098450 File Offset: 0x00096650
		internal static double m000408(double p0)
		{
			return Math.Round(p0 * 2.54 / 72.0, 3);
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00098470 File Offset: 0x00096670
		internal static double m000409(int p0)
		{
			return Math.Round((double)p0 * 2.54 / 1440.0, 3);
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00098490 File Offset: 0x00096690
		internal static double m00040a(double p0)
		{
			return p0 * 72.0 / 2.54;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x000984A8 File Offset: 0x000966A8
		public static int m00040b(double p0)
		{
			return (int)Math.Round(p0 * 20.0);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x000984BC File Offset: 0x000966BC
		internal static int m00040c(string p0)
		{
			if (p0.EndsWith("%"))
			{
				return c00026e.m00040b(c00026e.m0007ff(c000158.m00040f(p0.Replace("%", "")) / 100.0));
			}
			return c000158.m000404(p0);
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000984FC File Offset: 0x000966FC
		internal static string m00040d(double p0)
		{
			return string.Format("{0}cm", c000158.m000406(p0));
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x00098510 File Offset: 0x00096710
		internal static string m000406(object p0)
		{
			return ((double)p0).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x00098530 File Offset: 0x00096730
		internal static string m00040e(object p0)
		{
			return ((int)p0).ToString();
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0009854C File Offset: 0x0009674C
		internal static double m00040f(string p0)
		{
			return double.Parse(p0, CultureInfo.InvariantCulture);
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x0009855C File Offset: 0x0009675C
		internal static int m000410(string p0)
		{
			return c00026e.m00080c(c000158.m000405(p0));
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x0009856C File Offset: 0x0009676C
		internal static string m000411(int p0)
		{
			return c000158.m000403(c00026e.m00080a(p0));
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x00098580 File Offset: 0x00096780
		internal static string m000412(int p0, Border p1)
		{
			double num = c000158.m000409(p0);
			double num2 = 0.0;
			double num3 = 0.0;
			if (p1 != null)
			{
				num2 = c000158.m000400(p0, (double)p1.p0002cb);
				num3 = c000158.m000408(p1.LineWidth);
			}
			return c000158.m00040d(num - num2 - num3);
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000985D0 File Offset: 0x000967D0
		internal static string m000413(Border p0)
		{
			if (p0 == null || !p0.IsVisible)
			{
				return null;
			}
			string text = c000158.m000420(p0.Color);
			return string.Format("{0}{1}{2} {3}", new object[]
			{
				text,
				(text != "") ? " " : "",
				p0.p0002c4 ? "0.002cm" : c000158.m000407((double)p0.p0000e6),
				c000159.m000442(p0)
			});
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x00098650 File Offset: 0x00096850
		internal static Border m000414(string p0, Border p1)
		{
			if (p1 == null)
			{
				p1 = new Border();
			}
			p1.p0002cb = (int)Math.Round(c000158.m000405(p0) * 8.0);
			return p1;
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x0009867C File Offset: 0x0009687C
		internal static Shading m000415(string p0, Shading p1)
		{
			if (p1 == null)
			{
				p1 = new Shading();
			}
			p1.BackgroundPatternColor = c000158.m000421(p0);
			return p1;
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00098698 File Offset: 0x00096898
		internal static c000155 m000416(Shape p0, ArrowType p1, bool p2)
		{
			ArrowLength arrowLength = ArrowLength.Medium;
			if (p0.p00027b.m000066(p2 ? 467 : 469))
			{
				arrowLength = (ArrowLength)p0.p00027b.m0006ed(p2 ? 467 : 469);
			}
			string text = string.Format("{0}{1}", c000159.m000455(p1), arrowLength);
			string key;
			switch (key = text)
			{
			case "ArrowShortNarrow":
				return c000158.m000417("msArrowEnd_20_1", "msArrowEnd 1", "0 0 140 140", "m70 0 70 140h-140z");
			case "ArrowMediumNarrow":
				return c000158.m000417("msArrowEnd_20_2", "msArrowEnd 2", "0 0 140 210", "m70 0 70 210h-140z");
			case "ArrowLongNarrow":
				return c000158.m000417("msArrowEnd_20_3", "msArrowEnd 3", "0 0 140 350", "m70 0 70 350h-140z");
			case "ArrowShortMedium":
				return c000158.m000417("msArrowEnd_20_4", "msArrowEnd 4", "0 0 210 140", "m105 0 105 140h-210z");
			case "ArrowMediumMedium":
				return c000158.m000417("msArrowEnd_20_5", "msArrowEnd 5", "0 0 210 210", "m105 0 105 210h-210z");
			case "ArrowLongMedium":
				return c000158.m000417("msArrowEnd_20_6", "msArrowEnd 6", "0 0 210 350", "m105 0 105 350h-210z");
			case "ArrowShortWide":
				return c000158.m000417("msArrowEnd_20_7", "msArrowEnd 7", "0 0 350 140", "m175 0 175 140h-350z");
			case "ArrowMediumWide":
				return c000158.m000417("msArrowEnd_20_8", "msArrowEnd 8", "0 0 350 210", "m175 0 175 210h-350z");
			case "ArrowLongWide":
				return c000158.m000417("msArrowEnd_20_9", "msArrowEnd 9", "0 0 350 350", "m175 0 175 350h-350z");
			case "DiamondShortMedium":
				return c000158.m000417("msArrowDiamondEnd_20_1", "msArrowDiamondEnd 1", "0 0 140 140", "m70 0 70 70-70 70-70-70z");
			case "DiamondMediumMedium":
				return c000158.m000417("msArrowDiamondEnd_20_2", "msArrowDiamondEnd 2", "0 0 140 210", "m70 0 70 105-70 105-70-105z");
			case "DiamondLongNarrow":
				return c000158.m000417("msArrowDiamondEnd_20_3", "msArrowDiamondEnd 3", "0 0 140 350", "m70 0 70 175-70 175-70-175z");
			case "DiamondShortNarrow":
				return c000158.m000417("msArrowDiamondEnd_20_4", "msArrowDiamondEnd 4", "0 0 210 140", "m105 0 105 70-105 70-105-70z");
			case "DiamondMediumNarrow":
				return c000158.m000417("msArrowDiamondEnd_20_5", "msArrowDiamondEnd 5", "0 0 210 210", "m105 0 105 105-105 105-105-105z");
			case "DiamondMediumWide":
				return c000158.m000417("msArrowDiamondEnd_20_6", "msArrowDiamondEnd 6", "0 0 210 350", "m105 0 105 175-105 175-105-175z");
			case "DiamondShortWide":
				return c000158.m000417("msArrowDiamondEnd_20_7", "msArrowDiamondEnd 7", "0 0 350 140", "m175 0 175 70-175 70-175-70z");
			case "DiamondLongMedium":
				return c000158.m000417("msArrowDiamondEnd_20_8", "msArrowDiamondEnd 8", "0 0 350 210", "m175 0 175 105-175 105-175-105z");
			case "DiamondLongWide":
				return c000158.m000417("msArrowDiamondEnd_20_9", "msArrowDiamondEnd 9", "0 0 350 350", "m175 0 175 175-175 175-175-175z");
			case "OpenShortMedium":
				return c000158.m000417("msArrowOpenEnd_20_1", "msArrowOpenEnd 1", "0 0 245 245", "m123 0 122 223-37 22-85-157-86 157-37-22z");
			case "OpenMediumMedium":
				return c000158.m000417("msArrowOpenEnd_20_2", "msArrowOpenEnd 2", "0 0 245 315", "m123 0 122 287-37 28-85-202-86 202-37-28z");
			case "OpenLongNarrow":
				return c000158.m000417("msArrowOpenEnd_20_3", "msArrowOpenEnd 3", "0 0 245 420", "m123 0 122 382-37 38-85-269-86 269-37-38z");
			case "OpenShortNarrow":
				return c000158.m000417("msArrowOpenEnd_20_4", "msArrowOpenEnd 4", "0 0 315 245", "m158 0 157 223-47 22-110-157-111 157-47-22z");
			case "OpenMediumNarrow":
				return c000158.m000417("msArrowOpenEnd_20_5", "msArrowOpenEnd 5", "0 0 315 315", "m158 0 157 287-47 28-110-202-111 202-47-28z");
			case "OpenMediumWide":
				return c000158.m000417("msArrowOpenEnd_20_6", "msArrowOpenEnd 6", "0 0 315 420", "m158 0 157 382-47 38-110-269-111 269-47-38z");
			case "OpenShortWide":
				return c000158.m000417("msArrowOpenEnd_20_7", "msArrowOpenEnd 7", "0 0 420 245", "m210 0 210 223-63 22-147-157-147 157-63-22z");
			case "OpenLongMedium":
				return c000158.m000417("msArrowOpenEnd_20_8", "msArrowOpenEnd 8", "0 0 420 315", "m210 0 210 287-63 28-147-202-147 202-63-28z");
			case "OpenLongWide":
				return c000158.m000417("msArrowOpenEnd_20_9", "msArrowOpenEnd 9", "0 0 420 420", "m210 0 210 382-63 38-147-269-147 269-63-38z");
			case "OvalShortMedium":
				return c000158.m000417("msArrowOvalEnd_20_1", "msArrowOvalEnd 1", "0 0 140 140", "m140 0c0-38-32-70-70-70s-70 32-70 70 32 70 70 70 70-32 70-70z");
			case "OvalMediumMedium":
				return c000158.m000417("msArrowOvalEnd_20_2", "msArrowOvalEnd 2", "0 0 140 210", "m140 0c0-57-32-105-70-105s-70 48-70 105 32 105 70 105 70-48 70-105z");
			case "OvalLongNarrow":
				return c000158.m000417("msArrowOvalEnd_20_3", "msArrowOvalEnd 3", "0 0 140 350", "m140 0c0-96-32-175-70-175s-70 79-70 175 32 175 70 175 70-79 70-175z");
			case "OvalShortNarrow":
				return c000158.m000417("msArrowOvalEnd_20_4", "msArrowOvalEnd 4", "0 0 210 140", "m210 0c0-38-48-70-105-70s-105 32-105 70 48 70 105 70 105-32 105-70z");
			case "OvalMediumNarrow":
				return c000158.m000417("msArrowOvalEnd_20_5", "msArrowOvalEnd 5", "0 0 210 210", "m210 0c0-57-48-105-105-105s-105 48-105 105 48 105 105 105 105-48 105-105z");
			case "OvalMediumWide":
				return c000158.m000417("msArrowOvalEnd_20_6", "msArrowOvalEnd 6", "0 0 210 350", "m210 0c0-96-48-175-105-175s-105 79-105 175 48 175 105 175 105-79 105-175z");
			case "OvalShortWide":
				return c000158.m000417("msArrowOvalEnd_20_7", "msArrowOvalEnd 7", "0 0 350 140", "m350 0c0-38-79-70-175-70s-175 32-175 70 79 70 175 70 175-32 175-70z");
			case "OvalLongMedium":
				return c000158.m000417("msArrowOvalEnd_20_8", "msArrowOvalEnd 8", "0 0 350 210", "m350 0c0-57-79-105-175-105s-175 48-175 105 79 105 175 105 175-48 175-105z");
			case "OvalLongWide":
				return c000158.m000417("msArrowOvalEnd_20_9", "msArrowOvalEnd 9", "0 0 350 350", "m350 0c0-96-79-175-175-175s-175 79-175 175 79 175 175 175 175-79 175-175z");
			case "BlockShortMedium":
				return c000158.m000417("msArrowStealthEnd_20_1", "msArrowStealthEnd 1", "0 0 140 140", "m70 0 70 140-70-56-70 56z");
			case "BlockMediumMedium":
				return c000158.m000417("msArrowStealthEnd_20_2", "msArrowStealthEnd 2", "0 0 140 210", "m70 0 70 210-70-84-70 84z");
			case "BlockLongNarrow":
				return c000158.m000417("msArrowStealthEnd_20_3", "msArrowStealthEnd 3", "0 0 140 350", "m70 0 70 350-70-140-70 140z");
			case "BlockShortNarrow":
				return c000158.m000417("msArrowStealthEnd_20_4", "msArrowStealthEnd 4", "0 0 210 140", "m105 0 105 140-105-56-105 56z");
			case "BlockMediumNarrow":
				return c000158.m000417("msArrowStealthEnd_20_5", "msArrowStealthEnd 5", "0 0 210 210", "m105 0 105 210-105-84-105 84z");
			case "BlockMediumWide":
				return c000158.m000417("msArrowStealthEnd_20_6", "msArrowStealthEnd 6", "0 0 210 350", "m105 0 105 350-105-140-105 140z");
			case "BlockShortWide":
				return c000158.m000417("msArrowStealthEnd_20_7", "msArrowStealthEnd 7", "0 0 350 140", "m175 0 175 140-175-56-175 56z");
			case "BlockLongMedium":
				return c000158.m000417("msArrowStealthEnd_20_8", "msArrowStealthEnd 8", "0 0 350 210", "m175 0 175 210-175-84-175 84z");
			case "BlockLongWide":
				return c000158.m000417("msArrowStealthEnd_20_9", "msArrowStealthEnd 9", "0 0 350 350", "m175 0 175 350-175-140-175 140z");
			}
			return c000158.m000417("msArrowEnd_20_5", "msArrowEnd 5", "0 0 210 210", "m105 0 105 210h-210z");
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00098EDC File Offset: 0x000970DC
		private static c000155 m000417(string p0, string p1, string p2, string p3)
		{
			return new c000155
			{
				p0000a1 = p0,
				p0000a2 = p1,
				p0000cc = p2,
				p0000cd = p3
			};
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00098F0C File Offset: 0x0009710C
		internal static string m000418(object p0)
		{
			return string.Format("{0}pt", c000158.m000406((double)((int)p0) / 2.0));
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00098F30 File Offset: 0x00097130
		internal static void m000419(string p0, c000156 p1, c0001fe p2, int p3)
		{
			if (p0.EndsWith("%"))
			{
				p1.p000579 = double.Parse(p0.Replace("%", ""));
				return;
			}
			p2.SetAttr(p3, c000158.m000419(p0));
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00098F70 File Offset: 0x00097170
		internal static int m000419(string p0)
		{
			string s = p0.Replace("pt", "");
			return (int)(double.Parse(s, CultureInfo.InvariantCulture) * 2.0);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00098FA4 File Offset: 0x000971A4
		internal static enum000165 m00041a(string p0)
		{
			if (p0 == "italic")
			{
				return enum000165.f000724;
			}
			return enum000165.f000723;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00098FB8 File Offset: 0x000971B8
		internal static enum000165 m00041b(string p0)
		{
			switch (p0)
			{
			case "normal":
				return enum000165.f000723;
			case "bold":
			case "100":
			case "200":
			case "300":
			case "400":
			case "500":
			case "600":
			case "700":
			case "800":
			case "900":
				return enum000165.f000724;
			}
			return enum000165.f000723;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000990B8 File Offset: 0x000972B8
		internal static string m00041c(object p0, object p1)
		{
			int num = (int)Math.Round((double)((int)p0) * 100.0 / (double)((int)p1));
			if (Math.Abs(num) > 100)
			{
				num = Math.Sign(num) * 100;
			}
			return string.Format("{0}% 100%", c000158.m000406((double)num));
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0009910C File Offset: 0x0009730C
		internal static int m00041d(string p0, int p1)
		{
			if (!p0.StartsWith("super") && !p0.StartsWith("sub"))
			{
				int num = p0.IndexOf("%");
				if (num != -1)
				{
					int num2 = int.Parse(p0.Substring(0, num));
					return (int)Math.Round((double)(num2 * p1) / 100.0);
				}
			}
			return 0;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00099168 File Offset: 0x00097368
		internal static string m00041e(DateTime p0)
		{
			return p0.ToString("yyyy-MM-ddTHH:mm:ss");
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00099178 File Offset: 0x00097378
		internal static DateTime m00041f(string p0)
		{
			return DateTime.Parse(p0, new DateTimeFormatInfo
			{
				FullDateTimePattern = "yyyy-MM-ddTHH:mm:ss"
			}, DateTimeStyles.AdjustToUniversal);
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000991A0 File Offset: 0x000973A0
		internal static string m000420(Color p0)
		{
			if (p0.IsEmpty)
			{
				return "";
			}
			if (p0 == Color.Transparent)
			{
				return "transparent";
			}
			return string.Format("#{0}{1}{2}{3}", new object[]
			{
				(p0.A == byte.MaxValue || p0.A == 0) ? "" : p0.A.ToString("X2"),
				p0.R.ToString("X2"),
				p0.G.ToString("X2"),
				p0.B.ToString("X2")
			}).ToLower();
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00099264 File Offset: 0x00097464
		internal static Color m000421(string p0)
		{
			if (p0 == "transparent")
			{
				return Color.Transparent;
			}
			if (p0[0] == '#')
			{
				p0 = p0.TrimStart(new char[]
				{
					'#'
				});
				if (p0.Length == 6)
				{
					return Color.FromArgb(int.Parse(p0.Substring(0, 2), NumberStyles.HexNumber), int.Parse(p0.Substring(2, 2), NumberStyles.HexNumber), int.Parse(p0.Substring(4, 2), NumberStyles.HexNumber));
				}
				if (p0.Length == 8)
				{
					return Color.FromArgb(int.Parse(p0.Substring(0, 2), NumberStyles.HexNumber), int.Parse(p0.Substring(2, 2), NumberStyles.HexNumber), int.Parse(p0.Substring(4, 2), NumberStyles.HexNumber), int.Parse(p0.Substring(6, 2), NumberStyles.HexNumber));
				}
			}
			return c00019b.f00009e;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00099348 File Offset: 0x00097548
		internal static int m000422(string p0, bool p1)
		{
			double num;
			if (p0.EndsWith("%"))
			{
				num = c000158.m00040f(p0.Replace("%", "")) / 100.0;
			}
			else
			{
				num = c000158.m00040f(p0);
			}
			return c00026e.m000812(p1 ? (1.0 - num) : num);
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x000993A4 File Offset: 0x000975A4
		internal static int m000422(string p0)
		{
			return c000158.m000422(p0, false);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000993B0 File Offset: 0x000975B0
		internal static int m000423(string p0)
		{
			return c000158.m000422(p0, true);
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000993BC File Offset: 0x000975BC
		internal static string m000424(int p0, bool p1)
		{
			double num = c00026e.m000811(p0) * 100.0;
			return string.Format("{0}%", c000158.m000406(p1 ? (100.0 - num) : num));
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x000993FC File Offset: 0x000975FC
		internal static string m000424(int p0)
		{
			return c000158.m000424(p0, false);
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x00099408 File Offset: 0x00097608
		internal static string m000425(int p0)
		{
			return c000158.m000424(p0, true);
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00099414 File Offset: 0x00097614
		internal static string m000426(Shading p0)
		{
			Color foregroundPatternColor = p0.ForegroundPatternColor;
			Color backgroundPatternColor = p0.BackgroundPatternColor;
			if (p0.Texture != TextureIndex.TextureNone)
			{
				double p = c000159.m000444(p0.Texture);
				string text = (foregroundPatternColor.A == byte.MaxValue || foregroundPatternColor.A == 0) ? "" : c000158.m000427(foregroundPatternColor.A, backgroundPatternColor.A, p);
				string text2 = c000158.m000427(foregroundPatternColor.R, backgroundPatternColor.R, p);
				string text3 = c000158.m000427(foregroundPatternColor.G, backgroundPatternColor.G, p);
				string text4 = c000158.m000427(foregroundPatternColor.B, backgroundPatternColor.B, p);
				return string.Format("#{0}{1}{2}{3}", new object[]
				{
					text,
					text2,
					text3,
					text4
				});
			}
			if (backgroundPatternColor.IsEmpty || backgroundPatternColor.ToArgb() == 0)
			{
				return null;
			}
			return c000158.m000420(backgroundPatternColor);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00099500 File Offset: 0x00097700
		private static string m000427(byte p0, byte p1, double p2)
		{
			if (p0 == 0 && p1 == 0)
			{
				return ((byte)(255.0 - 255.0 * p2)).ToString("X2").ToLower();
			}
			if (p0 == 255)
			{
				return p1.ToString("X2").ToLower();
			}
			return ((byte)((double)Math.Max(p0, p1) - (double)Math.Abs((int)(p0 - p1)) * p2)).ToString("X2").ToLower();
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00099580 File Offset: 0x00097780
		internal static string m000428(enum000165 p0, i0001ff p1, int p2, string p3)
		{
			return c000158.m000428(p0, p1, p2, p3, null);
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0009958C File Offset: 0x0009778C
		internal static string m000428(enum000165 p0, i0001ff p1, int p2, string p3, string p4)
		{
			switch (p0)
			{
			case enum000165.f000723:
				return p4;
			case enum000165.f000724:
				return p3;
			default:
				switch (p0)
				{
				case enum000165.f000725:
					return null;
				case enum000165.f000726:
					if (p1 == null)
					{
						return null;
					}
					if (!c000272.m000817(c000272.m000815((enum000165)p1.m0006cf(p2))))
					{
						return p4;
					}
					return p3;
				default:
					throw new InvalidOperationException(string.Intern("Unknown BoolEx value."));
				}
				break;
			}
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x000995FC File Offset: 0x000977FC
		internal static c00016f m000429(c00016f p0, string p1)
		{
			if (p0 == null)
			{
				p0 = new c00016f();
			}
			if (p1 != null)
			{
				if (p1 == "0.088cm 0.088cm 0.088cm")
				{
					p0.p0000e7 = LineStyle.Double;
					return p0;
				}
				if (p1 == "0.002cm 0.088cm 0.002cm")
				{
					p0.p0000e7 = LineStyle.Inset;
					return p0;
				}
				if (p1 == "0.088cm 0.088cm 0.141cm")
				{
					p0.p0000e7 = LineStyle.ThinThickLargeGap;
					return p0;
				}
				if (p1 == "0.141cm 0.088cm 0.088cm")
				{
					p0.p0000e7 = LineStyle.ThickThinLargeGap;
					return p0;
				}
			}
			p0.p0000e7 = LineStyle.None;
			return p0;
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00099680 File Offset: 0x00097880
		internal static string m00042a(string p0)
		{
			if (p0 != null)
			{
				return p0.Replace(" ", "_20_");
			}
			return null;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x00099698 File Offset: 0x00097898
		internal static string m00042b(string p0)
		{
			if (p0 != null)
			{
				return p0.Replace("_20_", " ");
			}
			return null;
		}

		// Token: 0x04001957 RID: 6487
		private const string f0006fa = "yyyy-MM-ddTHH:mm:ss";

		// Token: 0x04001958 RID: 6488
		private const int f0006fb = 3;

		// Token: 0x04001959 RID: 6489
		private const double f0006fc = 20.0;

		// Token: 0x0400195A RID: 6490
		private const double f0006fd = 72.0;

		// Token: 0x0400195B RID: 6491
		private const double f0006fe = 2.54;

		// Token: 0x0400195C RID: 6492
		private const double f0006ff = 1440.0;
	}
}
