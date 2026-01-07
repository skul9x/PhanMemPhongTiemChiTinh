using System;

// Token: 0x020000E4 RID: 228
internal sealed class m
{
	// Token: 0x06000797 RID: 1943 RVA: 0x0003869C File Offset: 0x0003769C
	internal static long a(long A_0, byte[] A_1, int A_2, int A_3)
	{
		if (A_1 == null)
		{
			return 1L;
		}
		long num = A_0 & 65535L;
		long num2 = A_0 >> 16 & 65535L;
		while (A_3 > 0)
		{
			int i = (A_3 < m.b) ? A_3 : m.b;
			A_3 -= i;
			while (i >= 16)
			{
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				num += (long)(A_1[A_2++] & byte.MaxValue);
				num2 += num;
				i -= 16;
			}
			if (i != 0)
			{
				do
				{
					num += (long)(A_1[A_2++] & byte.MaxValue);
					num2 += num;
				}
				while (--i != 0);
			}
			num %= (long)m.a;
			num2 %= (long)m.a;
		}
		return num2 << 16 | num;
	}

	// Token: 0x0400053E RID: 1342
	private static int a = 65521;

	// Token: 0x0400053F RID: 1343
	private static int b = 5552;
}
