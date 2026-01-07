using System;
using System.IO;
using System.Text;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x02000091 RID: 145
	public class SupportClass
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x00020CA9 File Offset: 0x0001FCA9
		public static long Identity(long literal)
		{
			return literal;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00020CAC File Offset: 0x0001FCAC
		public static ulong Identity(ulong literal)
		{
			return literal;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00020CAF File Offset: 0x0001FCAF
		public static float Identity(float literal)
		{
			return literal;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00020CB2 File Offset: 0x0001FCB2
		public static double Identity(double literal)
		{
			return literal;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00020CB5 File Offset: 0x0001FCB5
		public static int URShift(int number, int bits)
		{
			if (number >= 0)
			{
				return number >> bits;
			}
			return (number >> bits) + (2 << ~bits);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00020CD0 File Offset: 0x0001FCD0
		public static int URShift(int number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00020CDA File Offset: 0x0001FCDA
		public static long URShift(long number, int bits)
		{
			if (number >= 0L)
			{
				return number >> bits;
			}
			return (number >> bits) + (2L << ~bits);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00020CF7 File Offset: 0x0001FCF7
		public static long URShift(long number, long bits)
		{
			return SupportClass.URShift(number, (int)bits);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00020D04 File Offset: 0x0001FD04
		public static int ReadInput(Stream sourceStream, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			byte[] array = new byte[target.Length];
			int num = sourceStream.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = array[i];
			}
			return num;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00020D48 File Offset: 0x0001FD48
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00020D8A File Offset: 0x0001FD8A
		public static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00020D97 File Offset: 0x0001FD97
		public static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
