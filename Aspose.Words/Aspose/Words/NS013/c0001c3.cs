using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B4 RID: 436
	internal class c0001c3
	{
		// Token: 0x06000FBD RID: 4029 RVA: 0x0003C2A8 File Offset: 0x0003A4A8
		private c0001c3()
		{
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0003C2B0 File Offset: 0x0003A4B0
		public static string[] m000634(string p0, params char[] p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return new string[0];
			}
			ArrayList arrayList = new ArrayList();
			int i = 0;
			while (i < p0.Length)
			{
				int num = p0.IndexOfAny(p1, i);
				if (num == i)
				{
					arrayList.Add(p0.Substring(i, 1));
					i++;
				}
				else
				{
					if (0 > num)
					{
						arrayList.Add(p0.Substring(i));
						break;
					}
					arrayList.Add(p0.Substring(i, num - i));
					arrayList.Add(p0.Substring(num, 1));
					i = num + 1;
				}
			}
			return arrayList.ToArray(typeof(string)) as string[];
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0003C350 File Offset: 0x0003A550
		public static int m000635(string p0)
		{
			int result;
			using (Stream stream = File.OpenRead(p0))
			{
				result = (int)stream.Length;
			}
			return result;
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0003C38C File Offset: 0x0003A58C
		public static int m000636(int p0)
		{
			return (int)c0001c3.m000637((uint)p0);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0003C394 File Offset: 0x0003A594
		public static uint m000637(uint p0)
		{
			return (p0 & 255U) << 24 | (p0 & 65280U) << 8 | (p0 & 16711680U) >> 8 | (p0 & 4278190080U) >> 24;
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0003C3C0 File Offset: 0x0003A5C0
		public static short m000638(short p0)
		{
			return (short)c0001c3.m000639((ushort)p0);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0003C3CC File Offset: 0x0003A5CC
		public static ushort m000639(ushort p0)
		{
			return (ushort)((int)(p0 & 255) << 8 | (p0 & 65280) >> 8);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0003C3E4 File Offset: 0x0003A5E4
		public static void m00063a(int p0, byte[] p1, int p2)
		{
			for (int i = 0; i < 4; i++)
			{
				p1[p2 + i] = (byte)p0;
				p0 >>= 8;
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0003C40C File Offset: 0x0003A60C
		public static void m00063b(uint p0, Stream p1)
		{
			for (int i = 0; i < 4; i++)
			{
				p1.WriteByte((byte)p0);
				p0 >>= 8;
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0003C434 File Offset: 0x0003A634
		public static void m00063c(string p0, byte[] p1, int p2)
		{
			int num = 0;
			foreach (char c in p0)
			{
				p1[p2 + num] = (byte)c;
				num++;
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0003C46C File Offset: 0x0003A66C
		public static void m00063d(string p0, Stream p1)
		{
			foreach (char c in p0)
			{
				p1.WriteByte((byte)c);
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0003C49C File Offset: 0x0003A69C
		public static int m000178(int p0, int p1, bool p2)
		{
			if (p2)
			{
				return p0 | p1;
			}
			return p0 & ~p1;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0003C4AC File Offset: 0x0003A6AC
		public static int m00063e(uint p0)
		{
			p0 = (p0 & 1431655765U) + (p0 >> 1 & 1431655765U);
			p0 = (p0 & 858993459U) + (p0 >> 2 & 858993459U);
			p0 = (p0 & 252645135U) + (p0 >> 4 & 252645135U);
			p0 = (p0 & 16711935U) + (p0 >> 8 & 16711935U);
			p0 = (p0 & 65535U) + (p0 >> 16 & 65535U);
			return (int)p0;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0003C51C File Offset: 0x0003A71C
		public static int m00063e(ulong p0)
		{
			p0 = (p0 & 6148914691236517205UL) + (p0 >> 1 & 6148914691236517205UL);
			p0 = (p0 & 3689348814741910323UL) + (p0 >> 2 & 3689348814741910323UL);
			p0 = (p0 & 1085102592571150095UL) + (p0 >> 4 & 1085102592571150095UL);
			p0 = (p0 & 71777214294589695UL) + (p0 >> 8 & 71777214294589695UL);
			p0 = (p0 & 281470681808895UL) + (p0 >> 16 & 281470681808895UL);
			p0 = (p0 & (ulong)-1) + (p0 >> 32 & (ulong)-1);
			return (int)p0;
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0003C5C4 File Offset: 0x0003A7C4
		public static bool m00063f(long p0)
		{
			return (p0 & 1L) != 0L;
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0003C5D4 File Offset: 0x0003A7D4
		public static int m000640(long p0, int p1)
		{
			long num = p0 / (long)p1;
			if (p0 % (long)p1 != 0L)
			{
				num += 1L;
			}
			return (int)num;
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		public static int m000641(long p0, int p1)
		{
			return c0001c3.m000640(p0, p1) * p1;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0003C604 File Offset: 0x0003A804
		public static void m000642(Stream p0, int p1)
		{
			int num = c0001c3.m000641(p0.Position, p1);
			if (p0.Length < (long)num)
			{
				p0.SetLength((long)num);
			}
			p0.Position = (long)num;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0003C638 File Offset: 0x0003A838
		public static bool m000643(string p0, string p1)
		{
			if (!File.Exists(p0))
			{
				throw new InvalidOperationException(string.Format(string.Intern("File is not found: {0}"), p0));
			}
			if (!File.Exists(p1))
			{
				return false;
			}
			bool result;
			using (FileStream fileStream = new FileStream(p0, FileMode.Open, FileAccess.Read))
			{
				using (FileStream fileStream2 = new FileStream(p1, FileMode.Open, FileAccess.Read))
				{
					result = c0001c3.m000644(fileStream, fileStream2);
				}
			}
			return result;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0003C6BC File Offset: 0x0003A8BC
		public static bool m000644(Stream p0, Stream p1)
		{
			if (p0.Length == p1.Length)
			{
				p0.Position = 0L;
				p1.Position = 0L;
				while (p0.Position < p0.Length)
				{
					if (p0.ReadByte() != p1.ReadByte())
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0003C70C File Offset: 0x0003A90C
		public static byte[] m000645(Stream p0, int p1)
		{
			long position = p0.Position;
			byte[] array = new byte[p1];
			p0.Read(array, 0, array.Length);
			p0.Position = position;
			return array;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0003C73C File Offset: 0x0003A93C
		public static void m000646(Stream p0, Stream p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("srcStream");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("dstStream");
			}
			byte[] array = new byte[4096];
			for (;;)
			{
				int num = p0.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				p1.Write(array, 0, num);
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0003C78C File Offset: 0x0003A98C
		public static byte[] m000647(Stream p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("srcStream");
			}
			byte[] array = new byte[p0.Length];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				p0.Position = 0L;
				c0001c3.m000646(p0, memoryStream);
				result = array;
			}
			return result;
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0003C7EC File Offset: 0x0003A9EC
		public static Stream m000648(Assembly p0, string p1)
		{
			Stream manifestResourceStream = p0.GetManifestResourceStream(p1);
			if (manifestResourceStream == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find resource '{0}'."), p1));
			}
			return manifestResourceStream;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0003C820 File Offset: 0x0003AA20
		public static Stream m000649()
		{
			return c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Foundation.Resources.NoImage.png");
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0003C834 File Offset: 0x0003AA34
		public static byte[] m00064a()
		{
			byte[] result;
			using (Stream stream = c0001c3.m000649())
			{
				result = c0001c3.m000647(stream);
			}
			return result;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0003C86C File Offset: 0x0003AA6C
		public static DateTime m00064b(long p0)
		{
			if (p0 < 0L)
			{
				throw new ArgumentOutOfRangeException("fileTime");
			}
			long ticks = p0 + 504911232000000000L;
			return new DateTime(ticks);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0003C89C File Offset: 0x0003AA9C
		public static long m00064c(DateTime p0)
		{
			long num = p0.Ticks - 504911232000000000L;
			if (num < 0L)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			return num;
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0003C8CC File Offset: 0x0003AACC
		public static string m00064d(object p0, string p1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} Start\n", p1);
			Type type = p0.GetType();
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				stringBuilder.AppendFormat("{0}:{1}, 0x{2:X}\n", fieldInfo.Name, fieldInfo.GetValue(p0), fieldInfo.GetValue(p0));
			}
			stringBuilder.AppendFormat("{0} End", p1);
			return stringBuilder.ToString();
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0003C94C File Offset: 0x0003AB4C
		public static bool m00064e(string p0)
		{
			return p0 != null && p0.Length > 0;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0003C95C File Offset: 0x0003AB5C
		public static bool m00064f(string p0)
		{
			double num;
			return double.TryParse(p0, NumberStyles.None, CultureInfo.InvariantCulture, out num);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0003C978 File Offset: 0x0003AB78
		public static void m000650(object p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException(p1);
			}
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0003C984 File Offset: 0x0003AB84
		public static void m000651(string p0, string p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				throw new ArgumentException(string.Intern("The argument cannot be null or empty string."), p1);
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0003C9A4 File Offset: 0x0003ABA4
		public static void m000652(string p0, string p1)
		{
			c0001c3.m000651(p0, p1);
			char c = p0[0];
			if (!char.IsLetter(c))
			{
				throw new ArgumentException("The argument must represent a single word and must not start with a digit.", p1);
			}
			for (int i = 1; i < p0.Length; i++)
			{
				c = p0[i];
				if (!char.IsLetterOrDigit(c) && '_' != c)
				{
					throw new ArgumentException("The argument must represent a single word and must not start with a digit.", p1);
				}
			}
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0003CA08 File Offset: 0x0003AC08
		public static double m000653(double p0, double p1, double p2, double p3, double p4, bool p5)
		{
			double result;
			if (p0 < p1)
			{
				if (p5)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				result = p2;
			}
			else if (p0 > p3)
			{
				if (p5)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				result = p4;
			}
			else
			{
				result = p0;
			}
			return result;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0003CA48 File Offset: 0x0003AC48
		public static bool m000654(string p0, out double p1)
		{
			return c0001c3.m000656(p0, CultureInfo.InvariantCulture, out p1);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0003CA58 File Offset: 0x0003AC58
		public static bool m000655(string p0, out double p1)
		{
			return c0001c3.m000656(p0, CultureInfo.CurrentCulture, out p1);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0003CA68 File Offset: 0x0003AC68
		public static bool m000656(string p0, CultureInfo p1, out double p2)
		{
			return double.TryParse(p0, NumberStyles.Float, p1, out p2);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0003CA78 File Offset: 0x0003AC78
		public static bool m000657(string p0, out int p1)
		{
			p1 = 0;
			double num;
			if (double.TryParse(p0, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				p1 = (int)num;
				return true;
			}
			return false;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0003CAA0 File Offset: 0x0003ACA0
		public static bool m000658(string p0, out float p1)
		{
			p1 = 0f;
			double num;
			if (!double.TryParse(p0, NumberStyles.Float, CultureInfo.InvariantCulture, out num))
			{
				return false;
			}
			if (-3.4028235E+38f > p1 || p1 > 3.4028235E+38f)
			{
				return false;
			}
			p1 = (float)num;
			return true;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0003CAE4 File Offset: 0x0003ACE4
		public static bool m000659(string p0, out DateTime p1)
		{
			return c0001c3.m00065b(p0, CultureInfo.InvariantCulture, out p1);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0003CAF4 File Offset: 0x0003ACF4
		public static bool m00065a(string p0, out DateTime p1)
		{
			return c0001c3.m00065b(p0, CultureInfo.CurrentCulture, out p1);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0003CB04 File Offset: 0x0003AD04
		public static bool m00065b(string p0, CultureInfo p1, out DateTime p2)
		{
			bool result;
			try
			{
				p2 = DateTime.Parse(p0, p1, DateTimeStyles.AdjustToUniversal);
				result = true;
			}
			catch (Exception)
			{
				p2 = DateTime.MinValue;
				result = false;
			}
			return result;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0003CB48 File Offset: 0x0003AD48
		public static string m00065c(double p0)
		{
			return p0.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0003CB58 File Offset: 0x0003AD58
		public static string m00065d(double p0)
		{
			return p0.ToString("0.##", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0003CB6C File Offset: 0x0003AD6C
		public static string m00065e(float p0)
		{
			return p0.ToString("0.##", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0003CB80 File Offset: 0x0003AD80
		public static int m00065f(double p0)
		{
			return (int)Math.Round(p0);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0003CB8C File Offset: 0x0003AD8C
		public static bool m000660(string p0)
		{
			for (int i = 0; i < p0.Length; i++)
			{
				if (p0[i] > '\u007f')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		public static bool m000661(char p0)
		{
			return p0 > '\u007f' && p0 < 'Ā';
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0003CBCC File Offset: 0x0003ADCC
		public static bool m000066(string p0, string p1, bool p2)
		{
			if (p2)
			{
				p0 = p0.ToUpper();
				p1 = p1.ToUpper();
			}
			return p0.IndexOf(p1) >= 0;
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0003CBF0 File Offset: 0x0003ADF0
		public static bool m000662(string p0)
		{
			int length = p0.Length;
			for (int i = 0; i < length; i++)
			{
				if (p0[i] != ' ')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0003CC20 File Offset: 0x0003AE20
		public static bool m000663(string p0, int p1)
		{
			int length = p0.Length;
			for (int i = p1; i < length; i++)
			{
				char c = p0[i];
				if (c != ' ' && c != '\t' && c != '\r' && c != '\n')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0003CC60 File Offset: 0x0003AE60
		public static int m000664(char p0)
		{
			if (p0 > '9')
			{
				return (int)(((p0 <= 'F') ? (p0 - 'A') : (p0 - 'a')) + '\n');
			}
			return (int)(p0 - '0');
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0003CC80 File Offset: 0x0003AE80
		public static bool m000665(char p0)
		{
			return (p0 >= '0' && p0 <= '9') || (p0 >= 'A' && p0 <= 'F') || (p0 >= 'a' && p0 <= 'f');
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0003CCA8 File Offset: 0x0003AEA8
		public static bool m000666(string p0, string p1)
		{
			return string.Compare(p0, p1, true) == 0;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0003CCB8 File Offset: 0x0003AEB8
		public static bool m000667()
		{
			return IntPtr.Size == 8;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0003CCC4 File Offset: 0x0003AEC4
		public static bool m000668()
		{
			return Type.GetType("Mono.Runtime") != null;
		}

		// Token: 0x04000ECF RID: 3791
		private const long f00093c = 504911232000000000L;
	}
}
