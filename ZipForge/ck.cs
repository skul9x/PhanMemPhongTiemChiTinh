using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x02000057 RID: 87
internal sealed class ck
{
	// Token: 0x0600034B RID: 843 RVA: 0x00013AD6 File Offset: 0x00012AD6
	internal static int a(int A_0)
	{
		if (A_0 >= 256)
		{
			return (int)ck.s[256 + SupportClass.URShift(A_0, 7)];
		}
		return (int)ck.s[A_0];
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00013AFC File Offset: 0x00012AFC
	internal void b(Deflate A_0)
	{
		short[] array = this.w;
		short[] array2 = this.y.m;
		int[] array3 = this.y.n;
		int num = this.y.o;
		int num2 = this.y.q;
		int num3 = 0;
		for (int i = 0; i <= 15; i++)
		{
			A_0.ca[i] = 0;
		}
		array[A_0.cb[A_0.cd] * 2 + 1] = 0;
		int j;
		for (j = A_0.cd + 1; j < ck.n; j++)
		{
			int num4 = A_0.cb[j];
			int i = (int)(array[(int)(array[num4 * 2 + 1] * 2 + 1)] + 1);
			if (i > num2)
			{
				i = num2;
				num3++;
			}
			array[num4 * 2 + 1] = (short)i;
			if (num4 <= this.x)
			{
				short[] ca = A_0.ca;
				int num5 = i;
				ca[num5] += 1;
				int num6 = 0;
				if (num4 >= num)
				{
					num6 = array3[num4 - num];
				}
				short num7 = array[num4 * 2];
				A_0.cj += (int)num7 * (i + num6);
				if (array2 != null)
				{
					A_0.ck += (int)num7 * ((int)array2[num4 * 2 + 1] + num6);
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
			while (A_0.ca[i] == 0)
			{
				i--;
			}
			short[] ca2 = A_0.ca;
			int num8 = i;
			ca2[num8] -= 1;
			A_0.ca[i + 1] = A_0.ca[i + 1] + 2;
			short[] ca3 = A_0.ca;
			int num9 = num2;
			ca3[num9] -= 1;
			num3 -= 2;
		}
		while (num3 > 0);
		for (int i = num2; i != 0; i--)
		{
			int num4 = (int)A_0.ca[i];
			while (num4 != 0)
			{
				int num10 = A_0.cb[--j];
				if (num10 <= this.x)
				{
					if ((int)array[num10 * 2 + 1] != i)
					{
						A_0.cj = (int)((long)A_0.cj + ((long)i - (long)array[num10 * 2 + 1]) * (long)array[num10 * 2]);
						array[num10 * 2 + 1] = (short)i;
					}
					num4--;
				}
			}
		}
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00013D30 File Offset: 0x00012D30
	internal void a(Deflate A_0)
	{
		short[] array = this.w;
		short[] array2 = this.y.m;
		int num = this.y.p;
		int num2 = -1;
		A_0.cc = 0;
		A_0.cd = ck.n;
		for (int i = 0; i < num; i++)
		{
			if (array[i * 2] != 0)
			{
				num2 = (A_0.cb[++A_0.cc] = i);
				A_0.ce[i] = 0;
			}
			else
			{
				array[i * 2 + 1] = 0;
			}
		}
		int num3;
		while (A_0.cc < 2)
		{
			num3 = (A_0.cb[++A_0.cc] = ((num2 < 2) ? (++num2) : 0));
			array[num3 * 2] = 1;
			A_0.ce[num3] = 0;
			A_0.cj--;
			if (array2 != null)
			{
				A_0.ck -= (int)array2[num3 * 2 + 1];
			}
		}
		this.x = num2;
		for (int i = A_0.cc / 2; i >= 1; i--)
		{
			A_0.b(array, i);
		}
		num3 = num;
		do
		{
			int i = A_0.cb[1];
			A_0.cb[1] = A_0.cb[A_0.cc--];
			A_0.b(array, 1);
			int num4 = A_0.cb[1];
			A_0.cb[--A_0.cd] = i;
			A_0.cb[--A_0.cd] = num4;
			array[num3 * 2] = array[i * 2] + array[num4 * 2];
			A_0.ce[num3] = Math.Max(A_0.ce[i], A_0.ce[num4]) + 1;
			array[i * 2 + 1] = (array[num4 * 2 + 1] = (short)num3);
			A_0.cb[1] = num3++;
			A_0.b(array, 1);
		}
		while (A_0.cc >= 2);
		A_0.cb[--A_0.cd] = A_0.cb[1];
		this.b(A_0);
		ck.a(array, num2, A_0.ca);
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00013F68 File Offset: 0x00012F68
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
				A_0[num3] = (short)ck.a((int)a_, num2);
			}
		}
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00013FDC File Offset: 0x00012FDC
	internal static int a(int A_0, int A_1)
	{
		int num = 0;
		do
		{
			num |= (A_0 & 1);
			A_0 = SupportClass.URShift(A_0, 1);
			num <<= 1;
		}
		while (--A_1 > 0);
		return SupportClass.URShift(num, 1);
	}

	// Token: 0x0400028C RID: 652
	private const int a = 15;

	// Token: 0x0400028D RID: 653
	private const int b = 19;

	// Token: 0x0400028E RID: 654
	private const int c = 30;

	// Token: 0x0400028F RID: 655
	private const int d = 256;

	// Token: 0x04000290 RID: 656
	private const int e = 29;

	// Token: 0x04000291 RID: 657
	internal const int f = 7;

	// Token: 0x04000292 RID: 658
	internal const int g = 256;

	// Token: 0x04000293 RID: 659
	internal const int h = 16;

	// Token: 0x04000294 RID: 660
	internal const int i = 17;

	// Token: 0x04000295 RID: 661
	internal const int j = 18;

	// Token: 0x04000296 RID: 662
	internal const int k = 16;

	// Token: 0x04000297 RID: 663
	internal const int l = 512;

	// Token: 0x04000298 RID: 664
	private static readonly int m = 286;

	// Token: 0x04000299 RID: 665
	private static readonly int n = 2 * ck.m + 1;

	// Token: 0x0400029A RID: 666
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

	// Token: 0x0400029B RID: 667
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

	// Token: 0x0400029C RID: 668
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

	// Token: 0x0400029D RID: 669
	internal static readonly byte[] r = new byte[]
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

	// Token: 0x0400029E RID: 670
	internal static readonly byte[] s = new byte[]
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

	// Token: 0x0400029F RID: 671
	internal static readonly byte[] t = new byte[]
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

	// Token: 0x040002A0 RID: 672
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

	// Token: 0x040002A1 RID: 673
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

	// Token: 0x040002A2 RID: 674
	internal short[] w;

	// Token: 0x040002A3 RID: 675
	internal int x;

	// Token: 0x040002A4 RID: 676
	internal cn y;
}
