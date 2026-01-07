using System;

// Token: 0x02000066 RID: 102
internal sealed class ao
{
	// Token: 0x06000464 RID: 1124 RVA: 0x00019750 File Offset: 0x00018750
	internal long a(long A_0, byte[] A_1, int A_2, int A_3)
	{
		if (A_1 == null)
		{
			return 1L;
		}
		long num = A_0 & 65535L;
		long num2 = A_0 >> 16 & 65535L;
		while (A_3 > 0)
		{
			int i = (A_3 < 5552) ? A_3 : 5552;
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
			num %= 65521L;
			num2 %= 65521L;
		}
		return num2 << 16 | num;
	}

	// Token: 0x04000367 RID: 871
	private const int a = 65521;

	// Token: 0x04000368 RID: 872
	private const int b = 5552;
}
