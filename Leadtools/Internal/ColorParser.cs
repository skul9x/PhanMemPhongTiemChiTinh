using System;
using System.Runtime.InteropServices;
using <CppImplementationDetails>;

namespace Leadtools.Internal
{
	// Token: 0x0200028B RID: 651
	internal static class ColorParser
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x0000DB8C File Offset: 0x0000CF8C
		public static RasterColor ParseColor(string color)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = KnownColors.MatchColor(color, ref flag2, ref flag, ref flag3, ref flag4);
			if (!flag3 && !flag4)
			{
				if (!flag2)
				{
					if (!flag)
					{
						throw new FormatException("Invalid color format");
					}
				}
				else if (!flag)
				{
					RasterKnownColor rasterKnownColor = KnownColors.ColorStringToKnownColor(text);
					if (rasterKnownColor == RasterKnownColor.UnknownColor)
					{
						throw new FormatException("Invalid color format");
					}
					return RasterColor.FromKnownColor(rasterKnownColor);
				}
				return ColorParser.a(text);
			}
			return ColorParser.a(text, flag3);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0000DD6C File Offset: 0x0000D16C
		private static RasterColor a(string A_0)
		{
			int num = 255;
			int num4;
			int num6;
			int num8;
			if (A_0.Length > 7)
			{
				int num2 = ColorParser.a(A_0[1]) * 16;
				num = ColorParser.a(A_0[2]) + num2;
				int num3 = ColorParser.a(A_0[3]) * 16;
				num4 = ColorParser.a(A_0[4]) + num3;
				int num5 = ColorParser.a(A_0[5]) * 16;
				num6 = ColorParser.a(A_0[6]) + num5;
				int num7 = ColorParser.a(A_0[7]) * 16;
				num8 = ColorParser.a(A_0[8]) + num7;
			}
			else if (A_0.Length > 5)
			{
				int num9 = ColorParser.a(A_0[1]) * 16;
				num4 = ColorParser.a(A_0[2]) + num9;
				int num10 = ColorParser.a(A_0[3]) * 16;
				num6 = ColorParser.a(A_0[4]) + num10;
				int num11 = ColorParser.a(A_0[5]) * 16;
				num8 = ColorParser.a(A_0[6]) + num11;
			}
			else if (A_0.Length > 4)
			{
				num = ColorParser.a(A_0[1]) * 17;
				num4 = ColorParser.a(A_0[2]) * 17;
				num6 = ColorParser.a(A_0[3]) * 17;
				num8 = ColorParser.a(A_0[4]) * 17;
			}
			else
			{
				num4 = ColorParser.a(A_0[1]) * 17;
				num6 = ColorParser.a(A_0[2]) * 17;
				num8 = ColorParser.a(A_0[3]) * 17;
			}
			RasterColor result = new RasterColor((int)((byte)num), (int)((byte)num4), (int)((byte)num6), (int)((byte)num8));
			return result;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0000DF14 File Offset: 0x0000D314
		private static int a([MarshalAs(UnmanagedType.U2)] char A_0)
		{
			if (A_0 - '0' <= '\t')
			{
				return (int)(A_0 - '0');
			}
			if (A_0 - 'a' <= '\u0005')
			{
				return (int)(A_0 - 'W');
			}
			if (A_0 - 'A' <= '\u0005')
			{
				return (int)(A_0 - '7');
			}
			throw new FormatException("Invalid color format");
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0000DBFC File Offset: 0x0000CFFC
		private unsafe static RasterColor a(string A_0, [MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			A_0 = A_0.Replace(" ", string.Empty);
			int length = A_0.Length;
			int num = A_1 ? 3 : 4;
			if (A_0[num] == '(' && A_0[length - 1] == ')')
			{
				int num2 = num + 1;
				if (num2 < length)
				{
					int num3 = length - num - 2;
					if (num3 >= 1)
					{
						A_0 = A_0.Substring(num2, num3);
						string[] array = A_0.Split(new char[]
						{
							','
						});
						if (array != null && array.Length == num)
						{
							$ArrayType$$$BY02H red = 0;
							*(ref red + 4) = 0;
							*(ref red + 8) = 0;
							double num4 = 1.0;
							int num5 = 0;
							$ArrayType$$$BY02H* ptr = &red;
							while (int.TryParse(array[num5], (long)num5 * 4L + ref red) && *(int*)ptr >= 0)
							{
								num5++;
								ptr += 4L / (long)sizeof($ArrayType$$$BY02H);
								if (num5 >= 3)
								{
									if ((A_1 || double.TryParse(array[3], out num4)) && num4 >= 0.0 && num4 <= 1.0)
									{
										return RasterColor.Create((int)(num4 * 255.0 + 0.5), red, *(ref red + 4), *(ref red + 8));
									}
									throw new FormatException("Invalid color format");
								}
							}
							throw new FormatException("Invalid color format");
						}
						throw new FormatException("Invalid color format");
					}
				}
				throw new FormatException("Invalid color format");
			}
			throw new FormatException("Invalid color format");
		}
	}
}
