using System;
using System.IO;
using System.Text;

// Token: 0x020000E2 RID: 226
internal class c9
{
	// Token: 0x0600078C RID: 1932 RVA: 0x000384FF File Offset: 0x000374FF
	public static int a(int A_0, int A_1)
	{
		if (A_0 >= 0)
		{
			return A_0 >> A_1;
		}
		return (A_0 >> A_1) + (2 << ~A_1);
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0003851A File Offset: 0x0003751A
	public static int a(int A_0, long A_1)
	{
		return c9.a(A_0, (int)A_1);
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x00038524 File Offset: 0x00037524
	public static long a(long A_0, int A_1)
	{
		if (A_0 >= 0L)
		{
			return A_0 >> A_1;
		}
		return (A_0 >> A_1) + (2L << ~A_1);
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00038541 File Offset: 0x00037541
	public static long a(long A_0, long A_1)
	{
		return c9.a(A_0, (int)A_1);
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x0003854C File Offset: 0x0003754C
	public static int a(Stream A_0, byte[] A_1, int A_2, int A_3)
	{
		if (A_1.Length == 0)
		{
			return 0;
		}
		if (A_3 == 0)
		{
			return 0;
		}
		return A_0.Read(A_1, A_2, A_3);
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00038570 File Offset: 0x00037570
	public static int a(TextReader A_0, byte[] A_1, int A_2, int A_3)
	{
		if (A_1.Length == 0)
		{
			return 0;
		}
		char[] array = new char[A_1.Length];
		int num = A_0.Read(array, A_2, A_3);
		if (num == 0)
		{
			return -1;
		}
		for (int i = A_2; i < A_2 + num; i++)
		{
			A_1[i] = (byte)array[i];
		}
		return num;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x000385B2 File Offset: 0x000375B2
	internal static byte[] a(string A_0)
	{
		return Encoding.UTF8.GetBytes(A_0);
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x000385BF File Offset: 0x000375BF
	internal static char[] a(byte[] A_0)
	{
		return Encoding.UTF8.GetChars(A_0);
	}
}
