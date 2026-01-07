using System;
using System.IO;
using System.Text;

// Token: 0x0200006B RID: 107
internal class ak
{
	// Token: 0x060003E3 RID: 995 RVA: 0x00024050 File Offset: 0x00023050
	private ak()
	{
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x00024058 File Offset: 0x00023058
	public static DateTime b(DateTime A_0)
	{
		if (A_0.Second % 2 == 1)
		{
			A_0 += new TimeSpan(0, 0, 1);
		}
		DateTime result = new DateTime(A_0.Year, A_0.Month, A_0.Day, A_0.Hour, A_0.Minute, A_0.Second);
		return result;
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x000240B4 File Offset: 0x000230B4
	public static string b(string A_0)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			return A_0;
		}
		if (A_0.Length < 2)
		{
			return A_0.Replace('\\', '/');
		}
		return ((A_0[1] == ':' && A_0[2] == '\\') ? A_0.Substring(3) : A_0).Replace('\\', '/');
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00024108 File Offset: 0x00023108
	internal static byte[] a(string A_0, Encoding A_1)
	{
		return A_1.GetBytes(A_0);
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x0002411E File Offset: 0x0002311E
	internal static byte[] a(string A_0)
	{
		return ak.a(A_0, ak.a);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0002412B File Offset: 0x0002312B
	internal static string a(byte[] A_0, int A_1)
	{
		return ak.a(A_0, A_1, ak.b);
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x0002413C File Offset: 0x0002313C
	internal static string a(byte[] A_0, int A_1, Encoding A_2)
	{
		return A_2.GetString(A_0, 0, A_0.Length);
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x00024156 File Offset: 0x00023156
	internal static int b(Stream A_0)
	{
		return ak.a(A_0, "Could not read signature - no data!  (position 0x{0:X8})");
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00024163 File Offset: 0x00023163
	internal static int a(Stream A_0)
	{
		return ak.a(A_0, "Could not read block - no data!  (position 0x{0:X8})");
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00024170 File Offset: 0x00023170
	private static int a(Stream A_0, string A_1)
	{
		byte[] array = new byte[4];
		int num = A_0.Read(array, 0, array.Length);
		if (num != array.Length)
		{
			throw new dx(string.Format(A_1, A_0.Position));
		}
		return (((int)array[3] * 256 + (int)array[2]) * 256 + (int)array[1]) * 256 + (int)array[0];
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x000241D4 File Offset: 0x000231D4
	protected internal static long a(Stream A_0, int A_1)
	{
		long position = A_0.Position;
		int num = 65536;
		byte[] array = new byte[]
		{
			(byte)(A_1 >> 24),
			(byte)((A_1 & 16711680) >> 16),
			(byte)((A_1 & 65280) >> 8),
			(byte)(A_1 & 255)
		};
		byte[] array2 = new byte[num];
		bool flag = false;
		do
		{
			int num2 = A_0.Read(array2, 0, array2.Length);
			if (num2 == 0)
			{
				break;
			}
			for (int i = 0; i < num2; i++)
			{
				if (array2[i] == array[3])
				{
					long position2 = A_0.Position;
					A_0.Seek((long)(i - num2), SeekOrigin.Current);
					int num3 = ak.b(A_0);
					flag = (num3 == A_1);
					if (flag)
					{
						break;
					}
					A_0.Seek(position2, SeekOrigin.Begin);
				}
			}
		}
		while (!flag);
		if (!flag)
		{
			A_0.Seek(position, SeekOrigin.Begin);
			return -1L;
		}
		return A_0.Position - position - 4L;
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x000242B4 File Offset: 0x000232B4
	internal static DateTime b(int A_0)
	{
		if (A_0 == 65535 || A_0 == 0)
		{
			return new DateTime(1995, 1, 1, 0, 0, 0, 0);
		}
		short num = (short)(A_0 & 65535);
		short num2 = (short)(((long)A_0 & (long)((ulong)-65536)) >> 16);
		int num3 = 1980 + (((int)num2 & 65024) >> 9);
		int num4 = (num2 & 480) >> 5;
		int num5 = (int)(num2 & 31);
		int num6 = ((int)num & 63488) >> 11;
		int num7 = (num & 2016) >> 5;
		int num8 = (int)((num & 31) * 2);
		if (num8 >= 60)
		{
			num7++;
			num8 = 0;
		}
		if (num7 >= 60)
		{
			num6++;
			num7 = 0;
		}
		if (num6 >= 24)
		{
			num5++;
			num6 = 0;
		}
		DateTime result = DateTime.Now;
		try
		{
			result = new DateTime(num3, num4, num5, num6, num7, num8, 0);
		}
		catch (ArgumentOutOfRangeException a_)
		{
			string arg = string.Format("y({0}) m({1}) d({2}) h({3}) m({4}) s({5})", new object[]
			{
				num3,
				num4,
				num5,
				num6,
				num7,
				num8
			});
			throw new ey(string.Format("Bad date/time format in the zip file. ({0})", arg), a_);
		}
		return result;
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x000243FC File Offset: 0x000233FC
	internal static int a(DateTime A_0)
	{
		ushort num = (ushort)((A_0.Day & 31) | (A_0.Month << 5 & 480) | (A_0.Year - 1980 << 9 & 65024));
		ushort num2 = (ushort)((A_0.Second / 2 & 31) | (A_0.Minute << 5 & 2016) | (A_0.Hour << 11 & 63488));
		return (int)num << 16 | (int)num2;
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x00024474 File Offset: 0x00023474
	public static string a()
	{
		string text;
		do
		{
			text = "DotNetZip-" + ak.a(8, 97) + ".tmp";
		}
		while (File.Exists(text));
		return text;
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x000244A4 File Offset: 0x000234A4
	private static string a(int A_0, int A_1)
	{
		bool flag = A_1 == 0;
		char[] array = new char[A_0];
		for (int i = 0; i < A_0; i++)
		{
			if (flag)
			{
				A_1 = ((ak.c.Next(2) == 0) ? 65 : 97);
			}
			array[i] = ak.a(A_1);
		}
		return new string(array);
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x000244F8 File Offset: 0x000234F8
	private static char a(int A_0)
	{
		return (char)(ak.c.Next(26) + A_0);
	}

	// Token: 0x0400034D RID: 845
	private static Encoding a = Encoding.GetEncoding("IBM437");

	// Token: 0x0400034E RID: 846
	private static Encoding b = Encoding.GetEncoding("UTF-8");

	// Token: 0x0400034F RID: 847
	private static Random c = new Random();
}
