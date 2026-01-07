using System;
using System.Globalization;
using System.Text;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000067 RID: 103
	internal class Crypt
	{
		// Token: 0x0600053E RID: 1342 RVA: 0x0001F560 File Offset: 0x0001E560
		private Crypt()
		{
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001F568 File Offset: 0x0001E568
		private static void XorScramble(byte[] from, int fromIndex, byte[] to, int toIndex, byte[] password, int length)
		{
			if (fromIndex < 0 || fromIndex >= from.Length)
			{
				throw new ArgumentException(Resources.IndexMustBeValid, "fromIndex");
			}
			if (fromIndex + length > from.Length)
			{
				throw new ArgumentException(Resources.FromAndLengthTooBig, "fromIndex");
			}
			if (from == null)
			{
				throw new ArgumentException(Resources.BufferCannotBeNull, "from");
			}
			if (to == null)
			{
				throw new ArgumentException(Resources.BufferCannotBeNull, "to");
			}
			if (toIndex < 0 || toIndex >= to.Length)
			{
				throw new ArgumentException(Resources.IndexMustBeValid, "toIndex");
			}
			if (toIndex + length > to.Length)
			{
				throw new ArgumentException(Resources.IndexAndLengthTooBig, "toIndex");
			}
			if (password == null || password.Length < length)
			{
				throw new ArgumentException(Resources.PasswordMustHaveLegalChars, "password");
			}
			if (length < 0)
			{
				throw new ArgumentException(Resources.ParameterCannotBeNegative, "count");
			}
			for (int i = 0; i < length; i++)
			{
				to[toIndex++] = (from[fromIndex++] ^ password[i]);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001F658 File Offset: 0x0001E658
		public static byte[] Get410Password(string password, byte[] seedBytes)
		{
			SHA1Hash sha1Hash = new SHA1Hash();
			password = password.Replace(" ", "").Replace("\t", "");
			byte[] bytes = Encoding.Default.GetBytes(password);
			byte[] array = sha1Hash.ComputeHash(bytes);
			byte[] array2 = new byte[24];
			Array.Copy(seedBytes, 0, array2, 0, 4);
			Array.Copy(array, 0, array2, 4, 20);
			byte[] password2 = sha1Hash.ComputeHash(array2);
			byte[] array3 = new byte[20];
			Crypt.XorScramble(seedBytes, 4, array3, 0, password2, 20);
			byte[] array4 = new byte[20];
			Crypt.XorScramble(array3, 0, array4, 0, array, 20);
			return array4;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001F6F8 File Offset: 0x0001E6F8
		public static byte[] GetOld410Password(string password, byte[] seedBytes)
		{
			long[] array = Crypt.Hash(password);
			string password2 = string.Format(CultureInfo.InvariantCulture, "{0,8:X}{1,8:X}", new object[]
			{
				array[0],
				array[1]
			});
			int[] saltFromPassword = Crypt.getSaltFromPassword(password2);
			byte[] array2 = new byte[20];
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				int num2 = saltFromPassword[i];
				for (int j = 3; j >= 0; j--)
				{
					array2[j + num] = (byte)(num2 % 256);
					num2 >>= 8;
				}
				num += 4;
			}
			SHA1Hash sha1Hash = new SHA1Hash();
			byte[] array3 = new byte[8];
			Buffer.BlockCopy(array2, 0, array3, 0, 8);
			byte[] password3 = sha1Hash.ComputeHash(array3);
			byte[] array4 = new byte[20];
			Crypt.XorScramble(seedBytes, 4, array4, 0, password3, 20);
			string text = Encoding.Default.GetString(array4, 0, array4.Length).Substring(0, 8);
			long[] array5 = Crypt.Hash(password);
			long[] array6 = Crypt.Hash(text);
			long num3 = 1073741823L;
			byte[] array7 = new byte[20];
			int num4 = 0;
			int length = text.Length;
			int num5 = 0;
			long num6 = (array5[0] ^ array6[0]) % num3;
			long num7 = (array5[1] ^ array6[1]) % num3;
			while (num4++ < length)
			{
				array7[num5++] = (byte)(Math.Floor(Crypt.rand(ref num6, ref num7, num3) * 31.0) + 64.0);
			}
			byte b = (byte)Math.Floor(Crypt.rand(ref num6, ref num7, num3) * 31.0);
			for (int k = 0; k < 8; k++)
			{
				byte[] array8 = array7;
				int num8 = k;
				array8[num8] ^= b;
			}
			return array7;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001F8B8 File Offset: 0x0001E8B8
		public static byte[] Get411Password(string password, string seed)
		{
			if (password.Length == 0)
			{
				return new byte[1];
			}
			SHA1Hash sha1Hash = new SHA1Hash();
			byte[] array = sha1Hash.ComputeHash(Encoding.Default.GetBytes(password));
			byte[] array2 = sha1Hash.ComputeHash(array);
			byte[] bytes = Encoding.Default.GetBytes(seed);
			byte[] array3 = new byte[bytes.Length + array2.Length];
			Array.Copy(bytes, 0, array3, 0, bytes.Length);
			Array.Copy(array2, 0, array3, bytes.Length, array2.Length);
			byte[] array4 = sha1Hash.ComputeHash(array3);
			byte[] array5 = new byte[array4.Length + 1];
			array5[0] = 20;
			Array.Copy(array4, 0, array5, 1, array4.Length);
			for (int i = 1; i < array5.Length; i++)
			{
				array5[i] ^= array[i - 1];
			}
			return array5;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001F980 File Offset: 0x0001E980
		private static int[] getSaltFromPassword(string password)
		{
			int[] array = new int[6];
			if (password == null || password.Length == 0)
			{
				return array;
			}
			int num = 0;
			int i = 0;
			while (i < password.Length)
			{
				int num2 = 0;
				for (int j = 0; j < 8; j++)
				{
					num2 = (num2 << 4) + Crypt.HexValue(password[i++]);
				}
				array[num++] = num2;
			}
			return array;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001F9E0 File Offset: 0x0001E9E0
		private static int HexValue(char c)
		{
			if (c >= 'A' && c <= 'Z')
			{
				return (int)(c - 'A' + '\n');
			}
			if (c >= 'a' && c <= 'z')
			{
				return (int)(c - 'a' + '\n');
			}
			return (int)(c - '0');
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001FA0A File Offset: 0x0001EA0A
		private static double rand(ref long seed1, ref long seed2, long max)
		{
			seed1 = seed1 * 3L + seed2;
			seed1 %= max;
			seed2 = (seed1 + seed2 + 33L) % max;
			return (double)seed1 / (double)max;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001FA30 File Offset: 0x0001EA30
		public static string EncryptPassword(string password, string seed, bool new_ver)
		{
			long num = 1073741823L;
			if (!new_ver)
			{
				num = 33554431L;
			}
			if (password == null || password.Length == 0)
			{
				return password;
			}
			long[] array = Crypt.Hash(seed);
			long[] array2 = Crypt.Hash(password);
			long num2 = (array[0] ^ array2[0]) % num;
			long num3 = (array[1] ^ array2[1]) % num;
			if (!new_ver)
			{
				num3 = num2 / 2L;
			}
			char[] array3 = new char[seed.Length];
			for (int i = 0; i < seed.Length; i++)
			{
				double num4 = Crypt.rand(ref num2, ref num3, num);
				array3[i] = (char)(Math.Floor(num4 * 31.0) + 64.0);
			}
			if (new_ver)
			{
				char c = (char)Math.Floor(Crypt.rand(ref num2, ref num3, num) * 31.0);
				for (int j = 0; j < array3.Length; j++)
				{
					char[] array4 = array3;
					int num5 = j;
					array4[num5] ^= c;
				}
			}
			return new string(array3);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001FB28 File Offset: 0x0001EB28
		private static long[] Hash(string P)
		{
			long num = 1345345333L;
			long num2 = 305419889L;
			long num3 = 7L;
			for (int i = 0; i < P.Length; i++)
			{
				if (P[i] != ' ' && P[i] != '\t')
				{
					long num4 = (long)('ÿ' & P[i]);
					num ^= ((num & 63L) + num3) * num4 + (num << 8);
					num2 += (num2 << 8 ^ num);
					num3 += num4;
				}
			}
			return new long[]
			{
				num & 2147483647L,
				num2 & 2147483647L
			};
		}
	}
}
