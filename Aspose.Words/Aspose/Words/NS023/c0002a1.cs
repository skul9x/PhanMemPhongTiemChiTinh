using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;
using Aspose.Words.NS042;
using Aspose.Words.NS058;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B1 RID: 689
	internal class c0002a1
	{
		// Token: 0x06001817 RID: 6167 RVA: 0x0006D7F0 File Offset: 0x0006B9F0
		internal static string m000884(object p0, enum0002a6 p1)
		{
			if (!(p0 is int))
			{
				return "";
			}
			int num = (int)p0;
			if (num == 0)
			{
				return "0";
			}
			switch (p1)
			{
			case enum0002a6.f0000e3:
				return c000239.m00076b(num);
			case enum0002a6.f000923:
				return c0002a1.m00088b(num);
			case enum0002a6.f000ce3:
				return c0002a1.m000890(c00026e.m00080d(num));
			case enum0002a6.f000ce4:
				return c0002a1.m000891(c00026e.m000810(num));
			case enum0002a6.f000922:
				return c0002a1.m000892(num) + "%";
			default:
				return c000239.m00076b(num);
			}
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x0006D878 File Offset: 0x0006BA78
		internal static string m000885(object p0)
		{
			return c000239.m00076b((int)p0);
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x0006D888 File Offset: 0x0006BA88
		internal static string m000886(object p0)
		{
			return c0002a1.m000886((int)p0);
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x0006D898 File Offset: 0x0006BA98
		internal static string m000886(int p0)
		{
			return c0002a1.m000890(c00026e.m00080d(p0));
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x0006D8A8 File Offset: 0x0006BAA8
		internal static string m000887(object p0)
		{
			return c0002a1.m000887((int)p0);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0006D8B8 File Offset: 0x0006BAB8
		internal static string m000887(int p0)
		{
			return c0002a1.m000891(c00026e.m000810(p0));
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x0006D8C8 File Offset: 0x0006BAC8
		internal static string m000888(c0002a7 p0)
		{
			return p0.m0008a9(false).Replace("; ", ";");
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x0006D8E0 File Offset: 0x0006BAE0
		internal static string m000889(ShapeBase p0)
		{
			return string.Format("_x{0}_{1}{2}", p0.p0001ad.ToString("d4"), p0.IsInline ? "i" : "s", p0.p0000a6.ToString("d4"));
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0006D934 File Offset: 0x0006BB34
		internal static string m00088a(Hashtable p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 129; i <= 132; i++)
			{
				if (p0[i] != null)
				{
					stringBuilder.Append(c0002a1.m000890(c00026e.m00080d((int)p0[i])));
				}
				stringBuilder.Append(',');
			}
			return stringBuilder.ToString().TrimEnd(new char[]
			{
				','
			});
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x0006D9AC File Offset: 0x0006BBAC
		internal static string m00088b(object p0)
		{
			if (p0 is int)
			{
				return c0002a1.m00088b((int)p0);
			}
			return "";
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0006D9C8 File Offset: 0x0006BBC8
		internal static string m00088b(int p0)
		{
			if (p0 == 0)
			{
				return "0";
			}
			if (p0 % 16384 == 0)
			{
				return c0001c3.m00065d((double)p0 / 65536.0);
			}
			return p0.ToString("d1") + "f";
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0006DA04 File Offset: 0x0006BC04
		internal static string m00088c(object p0, bool p1)
		{
			bool flag = (bool)p0;
			if (flag != p1)
			{
				return c0002a1.m00088c(flag);
			}
			return null;
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0006DA24 File Offset: 0x0006BC24
		internal static string m00088c(object p0)
		{
			if (p0 is bool)
			{
				return c0002a1.m00088c((bool)p0);
			}
			return null;
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0006DA3C File Offset: 0x0006BC3C
		internal static string m00088c(bool p0)
		{
			if (!p0)
			{
				return "f";
			}
			return "t";
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0006DA4C File Offset: 0x0006BC4C
		internal static string m00088d(int p0)
		{
			double num = c00026e.m000811(p0);
			if (num == Math.Round(num))
			{
				return c000239.m00076b((int)num);
			}
			return c000239.m00076b(p0) + "fd";
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0006DA84 File Offset: 0x0006BC84
		internal static string m00088e(c0002a4[] p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < p0.Length; i++)
			{
				if (i == 0)
				{
					stringBuilder.Append(string.Format("{0} {1};", 0, c000183.m0004ec(p0[i].f0008dd)));
				}
				else if (i == p0.Length - 1)
				{
					stringBuilder.Append(string.Format("{0} {1};", 1, c000183.m0004ec(p0[i].f0008dd)));
				}
				else
				{
					stringBuilder.Append(string.Format("{0} {1};", c0002a1.m00088b(p0[i].f000cde), c000183.m0004ec(p0[i].f0008dd)));
				}
			}
			if (stringBuilder.Length > 0)
			{
				return stringBuilder.ToString(0, stringBuilder.Length - 1);
			}
			return "";
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0006DB5C File Offset: 0x0006BD5C
		internal static string m00088f(Point p0)
		{
			return string.Format("{0},{1}", c000239.m00076b(p0.X), c000239.m00076b(p0.Y));
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0006DB80 File Offset: 0x0006BD80
		internal static string m00088f(double p0, double p1, bool p2)
		{
			return string.Format("{0},{1}", c0002a1.m000890(p0, p2), c0002a1.m000890(p1, p2));
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0006DB9C File Offset: 0x0006BD9C
		internal static string m000890(object p0, bool p1)
		{
			if (p0 is double)
			{
				return c0002a1.m000890((double)p0, p1);
			}
			return null;
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0006DBB4 File Offset: 0x0006BDB4
		internal static string m000890(double p0, bool p1)
		{
			if (p1)
			{
				return c0002a1.m000890(p0);
			}
			return c000239.m00076e(p0);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0006DBC8 File Offset: 0x0006BDC8
		internal static string m000890(double p0)
		{
			if (p0 == 0.0)
			{
				return "0";
			}
			if (p0 % 72.0 == 0.0)
			{
				return c000239.m00076e(p0 / 72.0) + "in";
			}
			return c000239.m00076e(p0) + "pt";
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0006DC28 File Offset: 0x0006BE28
		internal static string m000891(double p0)
		{
			if (p0 == 0.0)
			{
				return "0";
			}
			if (Math.Abs(p0) > 1.0)
			{
				return ((float)p0).ToString("g", CultureInfo.InvariantCulture) + "mm";
			}
			return p0.ToString("##e0", CultureInfo.InvariantCulture) + "mm";
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0006DC94 File Offset: 0x0006BE94
		internal static string m000892(object p0)
		{
			return c0002a1.m000892((int)p0);
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x0006DCA4 File Offset: 0x0006BEA4
		internal static string m000892(int p0)
		{
			if (p0 == 0)
			{
				return "0";
			}
			return c000239.m00076b(p0) + "%";
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x0006DCC0 File Offset: 0x0006BEC0
		internal static string m000893(object p0)
		{
			if (p0 is Border && ((Border)p0).IsVisible)
			{
				Color color = ((Border)p0).Color;
				return c000183.m0004ec(color);
			}
			return "";
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0006DCFC File Offset: 0x0006BEFC
		internal static string m000894(int p0)
		{
			return ((double)p0 / 16777216.0).ToString("###########e0");
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0006DD24 File Offset: 0x0006BF24
		internal static int m000895(string p0)
		{
			return c0001c3.m00065f(c000239.m00076f(p0) * 16777216.0);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0006DD3C File Offset: 0x0006BF3C
		internal static int m000896(string p0)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(p0.Trim(new char[]
			{
				'#'
			}));
			c000527 c = new c000527();
			return c.m000da9(bytes);
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0006DD74 File Offset: 0x0006BF74
		internal static byte[] m000897(byte[] p0)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			string text = "MSOFFICE9.0";
			for (int i = 0; i < text.Length; i++)
			{
				binaryWriter.Write((byte)text[i]);
			}
			binaryWriter.Write((uint)p0.Length);
			c000202 c = c0001c1.m00062d(p0);
			binaryWriter.Write(c.p000171);
			binaryWriter.Write(c.p000172);
			binaryWriter.Write(c.p000173);
			binaryWriter.Write(c.p000174);
			binaryWriter.Write(c.p000177);
			binaryWriter.Write(c.p000178);
			binaryWriter.Write(0U);
			binaryWriter.Write(65024);
			for (int j = 0; j < 467; j++)
			{
				binaryWriter.Write(0);
			}
			binaryWriter.Write(p0);
			return c0002a1.m000899(memoryStream.ToArray());
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0006DE54 File Offset: 0x0006C054
		internal static byte[] m000898(byte[] p0)
		{
			byte[] array = c0002a1.m00089a(p0);
			byte[] array2 = new byte[array.Length - 512];
			Array.Copy(array, 512, array2, 0, array2.Length);
			return array2;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0006DE88 File Offset: 0x0006C088
		internal static byte[] m000899(byte[] p0)
		{
			p0 = c0002c0.m0007a7(p0);
			byte[] array = new byte[p0.Length + 8];
			p0.CopyTo(array, 8);
			array[0] = 31;
			array[1] = 139;
			array[2] = 8;
			array[3] = 0;
			array[4] = 0;
			array[5] = 0;
			array[6] = 0;
			array[7] = 0;
			array[8] = 2;
			array[9] = 11;
			return array;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
		internal static byte[] m00089a(byte[] p0)
		{
			if (c0002a1.m00089b(p0))
			{
				MemoryStream p = new MemoryStream(p0, 10, p0.Length - 10);
				return c0002c0.m0008c6(p, 0, true);
			}
			return p0;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0006DF10 File Offset: 0x0006C110
		private static bool m00089b(byte[] p0)
		{
			byte[] array = new byte[]
			{
				31,
				139,
				8,
				0,
				0,
				0,
				0,
				0,
				2,
				11
			};
			for (int i = 0; i < 4; i++)
			{
				if (p0[i] != array[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040016DC RID: 5852
		private const double f000cd9 = 16777216.0;
	}
}
