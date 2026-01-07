using System;

// Token: 0x020000E5 RID: 229
internal sealed class ag
{
	// Token: 0x0600079A RID: 1946 RVA: 0x000388AE File Offset: 0x000378AE
	internal static int a(int A_0)
	{
		if (A_0 >= 256)
		{
			return (int)ag.s[256 + c9.a(A_0, 7)];
		}
		return (int)ag.s[A_0];
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x000388D4 File Offset: 0x000378D4
	internal void a(db A_0)
	{
		short[] array = this.w;
		short[] array2 = this.y.m;
		int[] array3 = this.y.n;
		int num = this.y.o;
		int num2 = this.y.q;
		int num3 = 0;
		for (int i = 0; i <= 15; i++)
		{
			A_0.bp[i] = 0;
		}
		array[A_0.bq[A_0.bs] * 2 + 1] = 0;
		int j;
		for (j = A_0.bs + 1; j < ag.n; j++)
		{
			int num4 = A_0.bq[j];
			int i = (int)(array[(int)(array[num4 * 2 + 1] * 2 + 1)] + 1);
			if (i > num2)
			{
				i = num2;
				num3++;
			}
			array[num4 * 2 + 1] = (short)i;
			if (num4 <= this.x)
			{
				short[] bp = A_0.bp;
				int num5 = i;
				bp[num5] += 1;
				int num6 = 0;
				if (num4 >= num)
				{
					num6 = array3[num4 - num];
				}
				short num7 = array[num4 * 2];
				A_0.by += (int)num7 * (i + num6);
				if (array2 != null)
				{
					A_0.bz += (int)num7 * ((int)array2[num4 * 2 + 1] + num6);
				}
			}
		}
		if (num3 == 0)
		{
			return;
		}
		do
		{
			int i = num2 - 1;
			while (A_0.bp[i] == 0)
			{
				i--;
			}
			short[] bp2 = A_0.bp;
			int num8 = i;
			bp2[num8] -= 1;
			A_0.bp[i + 1] = A_0.bp[i + 1] + 2;
			short[] bp3 = A_0.bp;
			int num9 = num2;
			bp3[num9] -= 1;
			num3 -= 2;
		}
		while (num3 > 0);
		for (int i = num2; i != 0; i--)
		{
			int num4 = (int)A_0.bp[i];
			while (num4 != 0)
			{
				int num10 = A_0.bq[--j];
				if (num10 <= this.x)
				{
					if ((int)array[num10 * 2 + 1] != i)
					{
						A_0.by = (int)((long)A_0.by + ((long)i - (long)array[num10 * 2 + 1]) * (long)array[num10 * 2]);
						array[num10 * 2 + 1] = (short)i;
					}
					num4--;
				}
			}
		}
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00038B08 File Offset: 0x00037B08
	internal void b(db A_0)
	{
		short[] array = this.w;
		short[] array2 = this.y.m;
		int num = this.y.p;
		int num2 = -1;
		A_0.br = 0;
		A_0.bs = ag.n;
		for (int i = 0; i < num; i++)
		{
			if (array[i * 2] != 0)
			{
				num2 = (A_0.bq[++A_0.br] = i);
				A_0.bt[i] = 0;
			}
			else
			{
				array[i * 2 + 1] = 0;
			}
		}
		int num3;
		while (A_0.br < 2)
		{
			num3 = (A_0.bq[++A_0.br] = ((num2 < 2) ? (++num2) : 0));
			array[num3 * 2] = 1;
			A_0.bt[num3] = 0;
			A_0.by--;
			if (array2 != null)
			{
				A_0.bz -= (int)array2[num3 * 2 + 1];
			}
		}
		this.x = num2;
		for (int i = A_0.br / 2; i >= 1; i--)
		{
			A_0.c(array, i);
		}
		num3 = num;
		do
		{
			int i = A_0.bq[1];
			A_0.bq[1] = A_0.bq[A_0.br--];
			A_0.c(array, 1);
			int num4 = A_0.bq[1];
			A_0.bq[--A_0.bs] = i;
			A_0.bq[--A_0.bs] = num4;
			array[num3 * 2] = array[i * 2] + array[num4 * 2];
			A_0.bt[num3] = (sbyte)(Math.Max((byte)A_0.bt[i], (byte)A_0.bt[num4]) + 1);
			array[i * 2 + 1] = (array[num4 * 2 + 1] = (short)num3);
			A_0.bq[1] = num3++;
			A_0.c(array, 1);
		}
		while (A_0.br >= 2);
		A_0.bq[--A_0.bs] = A_0.bq[1];
		this.a(A_0);
		ag.a(array, num2, A_0.bp);
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00038D44 File Offset: 0x00037D44
	internal static void a(short[] A_0, int A_1, short[] A_2)
	{
		short[] array = new short[16];
		short num = 0;
		for (int i = 1; i <= 15; i++)
		{
			num = (array[i] = (short)(num + A_2[i - 1] << 1));
		}
		for (int j = 0; j <= A_1; j++)
		{
			int num2 = (int)A_0[j * 2 + 1];
			if (num2 != 0)
			{
				int num3 = j * 2;
				short[] array2 = array;
				int num4 = num2;
				short a_;
				array2[num4] = (a_ = array2[num4]) + 1;
				A_0[num3] = (short)ag.a((int)a_, num2);
			}
		}
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x00038DB8 File Offset: 0x00037DB8
	internal static int a(int A_0, int A_1)
	{
		int num = 0;
		do
		{
			num |= (A_0 & 1);
			A_0 = c9.a(A_0, 1);
			num <<= 1;
		}
		while (--A_1 > 0);
		return c9.a(num, 1);
	}

	// Token: 0x04000540 RID: 1344
	private const int a = 15;

	// Token: 0x04000541 RID: 1345
	private const int b = 19;

	// Token: 0x04000542 RID: 1346
	private const int c = 30;

	// Token: 0x04000543 RID: 1347
	private const int d = 256;

	// Token: 0x04000544 RID: 1348
	private const int e = 29;

	// Token: 0x04000545 RID: 1349
	internal const int f = 7;

	// Token: 0x04000546 RID: 1350
	internal const int g = 256;

	// Token: 0x04000547 RID: 1351
	internal const int h = 16;

	// Token: 0x04000548 RID: 1352
	internal const int i = 17;

	// Token: 0x04000549 RID: 1353
	internal const int j = 18;

	// Token: 0x0400054A RID: 1354
	internal const int k = 16;

	// Token: 0x0400054B RID: 1355
	internal const int l = 512;

	// Token: 0x0400054C RID: 1356
	private static readonly int m = 286;

	// Token: 0x0400054D RID: 1357
	private static readonly int n = 2 * ag.m + 1;

	// Token: 0x0400054E RID: 1358
	internal static readonly int[] o = new int[]
	{
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		1,
		1,
		1,
		1,
		2,
		2,
		2,
		2,
		3,
		3,
		3,
		3,
		4,
		4,
		4,
		4,
		5,
		5,
		5,
		5,
		0
	};

	// Token: 0x0400054F RID: 1359
	internal static readonly int[] p = new int[]
	{
		0,
		0,
		0,
		0,
		1,
		1,
		2,
		2,
		3,
		3,
		4,
		4,
		5,
		5,
		6,
		6,
		7,
		7,
		8,
		8,
		9,
		9,
		10,
		10,
		11,
		11,
		12,
		12,
		13,
		13
	};

	// Token: 0x04000550 RID: 1360
	internal static readonly int[] q = new int[]
	{
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		2,
		3,
		7
	};

	// Token: 0x04000551 RID: 1361
	internal static readonly sbyte[] r = new sbyte[]
	{
		16,
		17,
		18,
		0,
		8,
		7,
		9,
		6,
		10,
		5,
		11,
		4,
		12,
		3,
		13,
		2,
		14,
		1,
		15
	};

	// Token: 0x04000552 RID: 1362
	internal static readonly sbyte[] s = new sbyte[]
	{
		0,
		1,
		2,
		3,
		4,
		4,
		5,
		5,
		6,
		6,
		6,
		6,
		7,
		7,
		7,
		7,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		9,
		9,
		9,
		9,
		9,
		9,
		9,
		9,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		10,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		11,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		12,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		13,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		14,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		15,
		0,
		0,
		16,
		17,
		18,
		18,
		19,
		19,
		20,
		20,
		20,
		20,
		21,
		21,
		21,
		21,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		28,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29,
		29
	};

	// Token: 0x04000553 RID: 1363
	internal static readonly sbyte[] t = new sbyte[]
	{
		0,
		1,
		2,
		3,
		4,
		5,
		6,
		7,
		8,
		8,
		9,
		9,
		10,
		10,
		11,
		11,
		12,
		12,
		12,
		12,
		13,
		13,
		13,
		13,
		14,
		14,
		14,
		14,
		15,
		15,
		15,
		15,
		16,
		16,
		16,
		16,
		16,
		16,
		16,
		16,
		17,
		17,
		17,
		17,
		17,
		17,
		17,
		17,
		18,
		18,
		18,
		18,
		18,
		18,
		18,
		18,
		19,
		19,
		19,
		19,
		19,
		19,
		19,
		19,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		20,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		21,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		22,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		23,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		24,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		25,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		26,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		27,
		28
	};

	// Token: 0x04000554 RID: 1364
	internal static readonly int[] u = new int[]
	{
		0,
		1,
		2,
		3,
		4,
		5,
		6,
		7,
		8,
		10,
		12,
		14,
		16,
		20,
		24,
		28,
		32,
		40,
		48,
		56,
		64,
		80,
		96,
		112,
		128,
		160,
		192,
		224,
		0
	};

	// Token: 0x04000555 RID: 1365
	internal static readonly int[] v = new int[]
	{
		0,
		1,
		2,
		3,
		4,
		6,
		8,
		12,
		16,
		24,
		32,
		48,
		64,
		96,
		128,
		192,
		256,
		384,
		512,
		768,
		1024,
		1536,
		2048,
		3072,
		4096,
		6144,
		8192,
		12288,
		16384,
		24576
	};

	// Token: 0x04000556 RID: 1366
	internal short[] w;

	// Token: 0x04000557 RID: 1367
	internal int x;

	// Token: 0x04000558 RID: 1368
	internal i y;
}
