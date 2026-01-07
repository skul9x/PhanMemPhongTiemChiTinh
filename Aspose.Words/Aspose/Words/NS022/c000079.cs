using System;
using System.IO;
using Aspose.Words.NS058;

namespace Aspose.Words.NS022
{
	// Token: 0x0200029D RID: 669
	internal class c000079
	{
		// Token: 0x0600170A RID: 5898 RVA: 0x00064784 File Offset: 0x00062984
		internal static byte[] m00012c(byte[] p0)
		{
			int num = 0;
			while (p0[num++] == 0 && num < p0.Length)
			{
			}
			num--;
			if (num > 0)
			{
				byte[] array = new byte[p0.Length - num];
				Buffer.BlockCopy(p0, num, array, 0, array.Length);
				return array;
			}
			return p0;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000647C4 File Offset: 0x000629C4
		internal static byte[] m00012d(byte[] p0, int p1)
		{
			byte[] array = new byte[p1];
			Buffer.BlockCopy(p0, 0, array, array.Length - p0.Length, p0.Length);
			return array;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x000647EC File Offset: 0x000629EC
		internal static byte[] m00012e(c000081 p0, byte[] p1)
		{
			return p0.m00014c(p1);
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000647F8 File Offset: 0x000629F8
		internal static void m00012f(byte[] p0, byte[] p1, byte[] p2, byte[] p3)
		{
			if (p3.Length != p0.Length)
			{
				c000088.p00004a = 1;
			}
			byte[] array = c000079.m00012c(p3);
			c000081 c = new c000081(p0, p1);
			byte[] array2 = c000079.m00012e(c, array);
			byte[] array3 = c000079.m00012d(array2, c.p000041.m000176() >> 3);
			byte[] array4 = c000079.m000130(p2, array3.Length);
			c00008a c00008a = new c00008a(array2);
			c00008a.m000181(array.Length, array4.Length, false);
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(array2, 0, array2.Length);
			c00008a.m000183(memoryStream, array4, array.Length);
			if (c00008a.p00004e)
			{
				array[0] = 0;
				array[1] = 17;
			}
			c00008c c00008c = new c00008c(c00008a, array3, true, c00008a.p00004e);
			int[] array5 = new int[array2.Length];
			Array.Copy(array2, 0, array5, 0, array2.Length);
			c00008c.m000185(array5, c00008a);
			c00008c.m000187(null, true);
			c00008c.m000186(true);
			c00008a.p00004e = true;
			string p4 = string.Intern("1234567890ABCDEF");
			c00008c.m000187(p4, false);
			c00008c.m000182(array2, string.Intern("Aspose.Words"));
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00064910 File Offset: 0x00062B10
		internal static byte[] m000130(byte[] p0, int p1)
		{
			c000525 c = new c000525();
			byte[] array = c.m000da1(p0);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array2 = new byte[]
			{
				48,
				33,
				48,
				9,
				6,
				5,
				43,
				14,
				3,
				2,
				26,
				5,
				0,
				4,
				20
			};
			memoryStream.Write(array2, 0, array2.Length);
			memoryStream.Write(array, 0, array.Length);
			if ((long)p1 < memoryStream.Length + 11L)
			{
				c000088.p00004a = 11;
			}
			MemoryStream memoryStream2 = new MemoryStream();
			memoryStream2.WriteByte(0);
			memoryStream2.WriteByte(1);
			int num = p1 - (int)memoryStream.Length - 3;
			for (int i = 0; i < num; i++)
			{
				memoryStream2.WriteByte(byte.MaxValue);
			}
			memoryStream2.WriteByte(0);
			memoryStream.WriteTo(memoryStream2);
			return memoryStream2.ToArray();
		}
	}
}
