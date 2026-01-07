using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS037
{
	// Token: 0x02000355 RID: 853
	internal class c0001b6
	{
		// Token: 0x06001E34 RID: 7732 RVA: 0x000A3CDC File Offset: 0x000A1EDC
		private c0001b6()
		{
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000A3D00 File Offset: 0x000A1F00
		internal static string m0005ee(string p0)
		{
			for (int i = 0; i < 9; i++)
			{
				p0 = p0.Replace(((char)i).ToString(), c0001b6.m0005f0(i));
			}
			return p0;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x000A3D34 File Offset: 0x000A1F34
		internal static string m0005ef(c00023b p0)
		{
			string p00035f = p0.p00035f;
			int[] p0005c = p0.p0005c4;
			NumberStyle[] p0005c2 = p0.p0005c3;
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			int num = 0;
			while (i < p00035f.Length)
			{
				stringBuilder.Append(c0001b6.m0005f0((int)p00035f[i++]));
				stringBuilder.Append(":");
				stringBuilder.Append(c000239.m00076b(p0005c[num]));
				stringBuilder.Append(":");
				stringBuilder.Append(c000239.m00076b((int)p0005c2[num]));
				stringBuilder.Append(":");
				if (i < p00035f.Length)
				{
					char c = p00035f[i];
					if (c > '\b')
					{
						stringBuilder.Append(c);
						i++;
					}
				}
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x000A3E08 File Offset: 0x000A2008
		internal static string m0005f0(int p0)
		{
			return string.Format("%{0}", p0 + 1);
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x000A3E1C File Offset: 0x000A201C
		internal static bool m0005f1(string p0)
		{
			if (p0 == "on" || p0 == "1" || p0 == "true")
			{
				return true;
			}
			if (p0 == "off" || p0 == "0" || p0 == "false")
			{
				return false;
			}
			throw new InvalidOperationException(string.Intern("Unknown value for an 'onOffType' attribute."));
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000A3E8C File Offset: 0x000A208C
		internal static enum000165 m0005f2(string p0)
		{
			return c000272.m000816(c0001b6.m0005f1(p0));
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000A3E9C File Offset: 0x000A209C
		internal static string m0005f3(int[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				stringBuilder.Append(c000239.m00076b(p0[i]));
				stringBuilder.Append(',');
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Length--;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000A3EF4 File Offset: 0x000A20F4
		internal static string m0005f4(byte[] p0, int p1, int p2, bool p3)
		{
			char[] array = new char[p2 * 2];
			int num = 0;
			if (p3)
			{
				for (int i = p1 + p2 - 1; i >= p1; i--)
				{
					int num2 = (int)p0[i];
					array[num++] = c0001b6.f000915[num2 >> 4];
					array[num++] = c0001b6.f000915[num2 & 15];
				}
			}
			else
			{
				for (int j = p1; j < p1 + p2; j++)
				{
					int num3 = (int)p0[j];
					array[num++] = c0001b6.f000915[num3 >> 4];
					array[num++] = c0001b6.f000915[num3 & 15];
				}
			}
			return new string(array);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000A3F88 File Offset: 0x000A2188
		internal static string m0005f4(byte[] p0)
		{
			return c0001b6.m0005f4(p0, 0, p0.Length, false);
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000A3F98 File Offset: 0x000A2198
		internal static string m0005f5(byte[] p0, int p1)
		{
			return c0001b6.m0005f4(p0, p1, 4, true);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000A3FA4 File Offset: 0x000A21A4
		internal static string m0005f5(int p0)
		{
			return p0.ToString("X8", CultureInfo.InvariantCulture);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000A3FB8 File Offset: 0x000A21B8
		internal static string m0005f5(object p0)
		{
			if (p0 is int)
			{
				return ((int)p0).ToString("X8", CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000A3FE8 File Offset: 0x000A21E8
		internal static int m0005f6(string p0)
		{
			return int.Parse(p0, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000A3FFC File Offset: 0x000A21FC
		internal static void m0005f7(string p0, byte[] p1, int p2)
		{
			for (int i = 0; i < p0.Length; i += 2)
			{
				p1[p2++] = byte.Parse(p0.Substring(i, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000A403C File Offset: 0x000A223C
		internal static void m0005f8(string p0, byte[] p1, int p2)
		{
			p2 = p2 + p0.Length / 2 - 1;
			for (int i = 0; i < p0.Length; i += 2)
			{
				p1[p2--] = byte.Parse(p0.Substring(i, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000A4088 File Offset: 0x000A2288
		internal static string m0005f9(Color p0)
		{
			if (p0.ToArgb() == c00019b.f00009e.ToArgb())
			{
				return "auto";
			}
			return p0.ToArgb().ToString("X8", CultureInfo.InvariantCulture).Substring(2);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000A40D0 File Offset: 0x000A22D0
		internal static Color m0005fa(string p0)
		{
			p0 = p0.ToLower();
			if (p0 == "auto")
			{
				return c00019b.f00009e;
			}
			if (c0001b6.m0005fc(p0))
			{
				return c0001b6.m0005fb(p0);
			}
			if (c0001b6.p00012f.Contains(p0))
			{
				return Color.FromArgb((int)c0001b6.p00012f[p0]);
			}
			return c00019b.f00009e;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000A4130 File Offset: 0x000A2330
		private static Color m0005fb(string p0)
		{
			int num = c0001b6.m0005f6(p0);
			int red = (num & 16711680) >> 16;
			int green = (num & 65280) >> 8;
			int blue = num & 255;
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000A416C File Offset: 0x000A236C
		private static bool m0005fc(string p0)
		{
			if (p0.Length != 6)
			{
				return false;
			}
			for (int i = 0; i < p0.Length; i++)
			{
				if (!c0001c3.m000665(p0[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000A41A8 File Offset: 0x000A23A8
		private static Hashtable p00012f
		{
			get
			{
				if (c0001b6.f000914 == null)
				{
					c0001b6.f000914 = new Hashtable();
					foreach (object obj in Enum.GetValues(typeof(KnownColor)))
					{
						KnownColor knownColor = (KnownColor)obj;
						Color color = Color.FromKnownColor(knownColor);
						if (!color.IsSystemColor)
						{
							string key = knownColor.ToString().ToLower();
							int num = color.ToArgb();
							c0001b6.f000914.Add(key, num);
						}
					}
				}
				return c0001b6.f000914;
			}
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000A425C File Offset: 0x000A245C
		internal static string m0005fd(int p0)
		{
			int p = p0 >> 16;
			int num = p0 % 65536;
			string arg = c000239.m00076b(p);
			return string.Format("{0}.{1}", arg, num.ToString("d4", CultureInfo.InvariantCulture));
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000A429C File Offset: 0x000A249C
		internal static int m0005fe(string p0)
		{
			int result = 0;
			if (c0001c3.m00064e(p0))
			{
				string[] array = p0.Split(new char[]
				{
					'.'
				});
				int num = c000239.m00076c(array[0]);
				int num2 = 0;
				if (array.Length > 1)
				{
					num2 = c000239.m00076c(array[1]);
				}
				result = (num << 16 | num2);
			}
			return result;
		}

		// Token: 0x040019BC RID: 6588
		private static Hashtable f000914;

		// Token: 0x040019BD RID: 6589
		private static readonly char[] f000915 = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};
	}
}
