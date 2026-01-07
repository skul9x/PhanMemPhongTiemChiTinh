using System;

// Token: 0x02000041 RID: 65
internal class t
{
	// Token: 0x06000283 RID: 643 RVA: 0x00010163 File Offset: 0x0000F163
	public static int a(int A_0, int A_1)
	{
		if (A_0 >= 0)
		{
			return A_0 >> A_1;
		}
		return (A_0 >> A_1) + (2 << ~A_1);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0001017E File Offset: 0x0000F17E
	public static int a(int A_0, long A_1)
	{
		return t.a(A_0, (int)A_1);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00010188 File Offset: 0x0000F188
	public static long a(long A_0, int A_1)
	{
		if (A_0 >= 0L)
		{
			return A_0 >> A_1;
		}
		return (A_0 >> A_1) + (2L << ~A_1);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x000101A5 File Offset: 0x0000F1A5
	public static long a(long A_0, long A_1)
	{
		return t.a(A_0, (int)A_1);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x000101AF File Offset: 0x0000F1AF
	public static long a(long A_0)
	{
		return A_0;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x000101B2 File Offset: 0x0000F1B2
	public static ulong a(ulong A_0)
	{
		return A_0;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x000101B5 File Offset: 0x0000F1B5
	public static float a(float A_0)
	{
		return A_0;
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000101B8 File Offset: 0x0000F1B8
	public static double a(double A_0)
	{
		return A_0;
	}
}
