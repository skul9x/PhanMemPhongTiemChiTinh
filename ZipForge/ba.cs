using System;

// Token: 0x02000030 RID: 48
internal class ba
{
	// Token: 0x060001A7 RID: 423 RVA: 0x0000AB90 File Offset: 0x00009B90
	static ba()
	{
		ba.j = new byte[38];
		uint num = 0U;
		uint num2 = 1U;
		while (num < 4U)
		{
			ba.j[(int)((UIntPtr)num)] = (byte)num2;
			num += 1U;
			num2 += 1U;
		}
		num2 += 1U;
		while (num < 8U)
		{
			ba.j[(int)((UIntPtr)num)] = (byte)num2;
			num += 1U;
			num2 += 2U;
		}
		num2 += 1U;
		while (num < 12U)
		{
			ba.j[(int)((UIntPtr)num)] = (byte)num2;
			num += 1U;
			num2 += 3U;
		}
		num2 += 1U;
		while (num < 38U)
		{
			ba.j[(int)((UIntPtr)num)] = (byte)num2;
			num += 1U;
			num2 += 4U;
		}
		ba.k = new byte[128];
		num = (num2 = 0U);
		while (num2 < 128U)
		{
			num += (((uint)ba.j[(int)((UIntPtr)num)] < num2 + 1U) ? 1U : 0U);
			ba.k[(int)((UIntPtr)num2)] = (byte)num;
			num2 += 1U;
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000AC68 File Offset: 0x00009C68
	public static void f()
	{
		int num = 0;
		while ((long)num < 38L)
		{
			ba.s[num] = new by((uint)(16L + (long)(num * 12)));
			ba.s[num].b(0U);
			ba.s[num].b(by.d);
			ba.s[num].a(0U);
			num++;
		}
		ba.q = ba.r;
		uint a_ = 12U * (ba.l / 8U / 12U * 7U);
		ba.p = bn.b(ba.r, ba.l);
		ba.o = bn.a(ba.p, a_);
		ba.n = bn.a(ba.p, a_);
		ba.m = 0U;
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000AD30 File Offset: 0x00009D30
	public static void a(int A_0)
	{
		uint num = (uint)((uint)A_0 << 20);
		if (ba.l != num)
		{
			ba.e();
			byte[] array = new byte[472U + num];
			bn.c = array;
			by.c = array;
			bt.a.c = array;
			b7.c = array;
			ba.r = new bn(472U);
			ba.l = num;
		}
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000AD8A File Offset: 0x00009D8A
	public static void e()
	{
		if (ba.l != 0U)
		{
			ba.l = 0U;
			bn.c = null;
			by.c = null;
			bt.a.c = null;
			b7.c = null;
			ba.r = bn.d;
		}
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000ADBC File Offset: 0x00009DBC
	public static uint d()
	{
		uint num = ba.l - bn.g(ba.p, ba.o) - bn.g(ba.n, ba.q);
		for (uint num2 = 0U; num2 < 38U; num2 += 1U)
		{
			num -= (uint)(12 * ba.j[(int)((UIntPtr)num2)]) * ba.s[(int)((UIntPtr)num2)].a();
		}
		return num;
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000AE20 File Offset: 0x00009E20
	public static bn b(uint A_0)
	{
		uint num = (uint)ba.k[(int)((UIntPtr)(A_0 - 1U))];
		if (ba.s[(int)((UIntPtr)num)].c())
		{
			return bn.a(ba.s[(int)((UIntPtr)num)].e());
		}
		bn result = ba.o;
		ba.o = bn.b(ba.o, (uint)(ba.j[(int)((UIntPtr)num)] * 12));
		if (bn.e(ba.o, ba.p))
		{
			return result;
		}
		ba.o = bn.a(ba.o, (uint)(ba.j[(int)((UIntPtr)num)] * 12));
		return ba.a(num);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000AEB8 File Offset: 0x00009EB8
	public static bn c()
	{
		if (bn.a(ba.p, ba.o))
		{
			return ba.p = bn.a(ba.p, 12U);
		}
		if (ba.s[0].c())
		{
			return bn.a(ba.s[0].e());
		}
		return ba.a(0U);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000AF18 File Offset: 0x00009F18
	public static bn c(bn A_0, uint A_1)
	{
		uint num = (uint)ba.k[(int)((UIntPtr)(A_1 - 1U))];
		uint num2 = (uint)ba.k[(int)((UIntPtr)A_1)];
		if (num == num2)
		{
			return A_0;
		}
		bn bn = ba.b(A_1 + 1U);
		if (bn.a(bn, bn.d))
		{
			ba.a(bn, A_0, A_1);
			ba.s[(int)((UIntPtr)num)].c(by.a(A_0), A_1);
		}
		return bn;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000AF78 File Offset: 0x00009F78
	public static bn b(bn A_0, uint A_1, uint A_2)
	{
		uint num = (uint)ba.k[(int)((UIntPtr)(A_1 - 1U))];
		uint num2 = (uint)ba.k[(int)((UIntPtr)(A_2 - 1U))];
		if (num == num2)
		{
			return A_0;
		}
		if (ba.s[(int)((UIntPtr)num2)].c())
		{
			bn bn = bn.a(ba.s[(int)((UIntPtr)num2)].e());
			ba.a(bn, A_0, A_2);
			ba.s[(int)((UIntPtr)num)].c(by.a(A_0), (uint)ba.j[(int)((UIntPtr)num)]);
			return bn;
		}
		ba.a(A_0, num, num2);
		return A_0;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000B000 File Offset: 0x0000A000
	public static void b(bn A_0, uint A_1)
	{
		uint num = (uint)ba.k[(int)((UIntPtr)(A_1 - 1U))];
		ba.s[(int)((UIntPtr)num)].c(by.a(A_0), (uint)ba.j[(int)((UIntPtr)num)]);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000B038 File Offset: 0x0000A038
	public static void a(bn A_0)
	{
		if (bn.a(A_0, ba.n))
		{
			ba.s[0].c(by.a(A_0), 1U);
			return;
		}
		by.a(A_0).b(uint.MaxValue);
		ba.n = bn.b(ba.n, 12U);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000B08C File Offset: 0x0000A08C
	public static bn a(bn A_0, uint A_1)
	{
		uint num = (uint)ba.k[(int)((UIntPtr)(A_1 - 1U))];
		if (bn.d(A_0, bn.b(ba.n, 16384)) || bn.d(A_0, bn.a(ba.s[(int)((UIntPtr)num)].b())))
		{
			return A_0;
		}
		bn bn = bn.a(ba.s[(int)((UIntPtr)num)].e());
		ba.a(bn, A_0, A_1);
		A_1 = (uint)ba.j[(int)((UIntPtr)num)];
		if (bn.a(A_0, ba.n))
		{
			ba.s[(int)((UIntPtr)num)].c(by.a(A_0), A_1);
		}
		else
		{
			ba.n = bn.b(ba.n, A_1 * 12U);
		}
		return bn;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000B140 File Offset: 0x0000A140
	public static void b()
	{
		uint[] array = new uint[38];
		for (;;)
		{
			by by;
			by a_ = by = by.a(ba.n);
			if (by.a() != 4294967295U)
			{
				break;
			}
			ba.n = bn.a(by.b(a_, a_.d()));
			array[(int)ba.k[(int)((UIntPtr)(a_.d() - 1U))]] += 1U;
			a_.b(0U);
		}
		for (uint num = 0U; num < 38U; num += 1U)
		{
			by a_ = ba.s[(int)((UIntPtr)num)];
			while (array[(int)((UIntPtr)num)] != 0U)
			{
				while (a_.b().a() == 0U)
				{
					a_.f();
					by[] array2 = ba.s;
					UIntPtr uintPtr = (UIntPtr)num;
					array2[(int)uintPtr].b(array2[(int)uintPtr].a() - 1U);
					if ((array[(int)((UIntPtr)num)] -= 1U) == 0U)
					{
						break;
					}
				}
				a_ = a_.b();
			}
		}
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000B230 File Offset: 0x0000A230
	private static bn a(uint A_0)
	{
		if (ba.m == 0U)
		{
			ba.a();
			if (ba.s[(int)((UIntPtr)A_0)].c())
			{
				return bn.a(ba.s[(int)((UIntPtr)A_0)].e());
			}
		}
		uint num = A_0;
		while ((num += 1U) != 38U)
		{
			if (ba.s[(int)((UIntPtr)num)].c())
			{
				bn bn = bn.a(ba.s[(int)((UIntPtr)num)].e());
				ba.a(bn, num, A_0);
				return bn;
			}
		}
		ba.m -= 1U;
		num = (uint)(ba.j[(int)((UIntPtr)A_0)] * 12);
		if (bn.g(ba.n, ba.q) <= num)
		{
			return bn.d;
		}
		return ba.n = bn.a(ba.n, num);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000B2F4 File Offset: 0x0000A2F4
	private static void a(bn A_0, uint A_1, uint A_2)
	{
		uint num = (uint)(ba.j[(int)((UIntPtr)A_1)] - ba.j[(int)((UIntPtr)A_2)]);
		bn a_ = bn.b(A_0, (uint)(ba.j[(int)((UIntPtr)A_2)] * 12));
		uint num2 = (uint)ba.k[(int)((UIntPtr)(num - 1U))];
		if ((uint)ba.j[(int)((UIntPtr)num2)] != num)
		{
			uint num3 = (uint)ba.j[(int)((UIntPtr)(num2 -= 1U))];
			ba.s[(int)((UIntPtr)num2)].c(by.a(a_), num3);
			a_ = bn.b(a_, num3 * 12U);
			num -= num3;
		}
		ba.s[(int)ba.k[(int)((UIntPtr)(num - 1U))]].c(by.a(a_), num);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000B390 File Offset: 0x0000A390
	private static void a()
	{
		by by = new by(4U);
		by.b(0U);
		by.b(by.d);
		by.a(0U);
		if (bn.a(ba.o, ba.p))
		{
			ba.o.a(0, 0);
		}
		by by2 = by;
		for (uint num = 0U; num < 38U; num += 1U)
		{
			while (ba.s[(int)((UIntPtr)num)].c())
			{
				by by3 = ba.s[(int)((UIntPtr)num)].e();
				if (by3.d() != 0U)
				{
					for (;;)
					{
						by by5;
						by by4 = by5 = by.b(by3, by3.d());
						if (by5.a() != 4294967295U)
						{
							break;
						}
						by3.a(by3.d() + by4.d());
						by4.a(0U);
					}
					by2.a(by3);
					by2 = by3;
				}
			}
		}
		while (by.c())
		{
			by by3 = by.e();
			uint num2 = by3.d();
			if (num2 != 0U)
			{
				while (num2 > 128U)
				{
					ba.s[(int)((UIntPtr)37)].c(by3, 128U);
					num2 -= 128U;
					by3 = by.b(by3, 128);
				}
				uint num3 = (uint)ba.k[(int)((UIntPtr)(num2 - 1U))];
				if ((uint)ba.j[(int)((UIntPtr)num3)] != num2)
				{
					uint num4 = num2 - (uint)ba.j[(int)((UIntPtr)(num3 -= 1U))];
					ba.s[(int)((UIntPtr)(num4 - 1U))].c(by.b(by3, num2 - num4), num4);
				}
				ba.s[(int)((UIntPtr)num3)].c(by3, (uint)ba.j[(int)((UIntPtr)num3)]);
			}
		}
		ba.m = 8192U;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000B53C File Offset: 0x0000A53C
	private static void a(bn A_0, bn A_1, uint A_2)
	{
		do
		{
			A_0.a(0, A_1.a(0));
			A_0.a(1, A_1.a(1));
			A_0.a(2, A_1.a(2));
			A_0.a(3, A_1.a(3));
			A_0.a(4, A_1.a(4));
			A_0.a(5, A_1.a(5));
			A_0.a(6, A_1.a(6));
			A_0.a(7, A_1.a(7));
			A_0.a(8, A_1.a(8));
			A_0.a(9, A_1.a(9));
			A_0.a(10, A_1.a(10));
			A_0.a(11, A_1.a(11));
			A_0 = bn.b(A_0, 12U);
			A_1 = bn.b(A_1, 12U);
		}
		while ((A_2 -= 1U) != 0U);
	}

	// Token: 0x0400015A RID: 346
	private const uint a = 12U;

	// Token: 0x0400015B RID: 347
	private const uint b = 4U;

	// Token: 0x0400015C RID: 348
	private const uint c = 16U;

	// Token: 0x0400015D RID: 349
	private const uint d = 472U;

	// Token: 0x0400015E RID: 350
	private const uint e = 4U;

	// Token: 0x0400015F RID: 351
	private const uint f = 4U;

	// Token: 0x04000160 RID: 352
	private const uint g = 4U;

	// Token: 0x04000161 RID: 353
	private const uint h = 26U;

	// Token: 0x04000162 RID: 354
	private const uint i = 38U;

	// Token: 0x04000163 RID: 355
	private static readonly byte[] j;

	// Token: 0x04000164 RID: 356
	private static readonly byte[] k;

	// Token: 0x04000165 RID: 357
	public static uint l;

	// Token: 0x04000166 RID: 358
	public static uint m;

	// Token: 0x04000167 RID: 359
	public static bn n;

	// Token: 0x04000168 RID: 360
	public static bn o;

	// Token: 0x04000169 RID: 361
	public static bn p;

	// Token: 0x0400016A RID: 362
	public static bn q;

	// Token: 0x0400016B RID: 363
	public static bn r;

	// Token: 0x0400016C RID: 364
	public static by[] s = new by[38];
}
