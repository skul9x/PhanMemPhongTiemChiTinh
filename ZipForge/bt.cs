using System;
using System.IO;
using ComponentAce.Compression.Libs.PPMd;

// Token: 0x0200003A RID: 58
internal class bt
{
	// Token: 0x06000215 RID: 533 RVA: 0x0000CE70 File Offset: 0x0000BE70
	static bt()
	{
		bt.p[0] = 0;
		bt.p[1] = 2;
		for (int i = 2; i < 11; i++)
		{
			bt.p[i] = 4;
		}
		for (int j = 11; j < 256; j++)
		{
			bt.p[j] = 6;
		}
		uint num = 1U;
		uint num2 = 1U;
		uint num3 = 5U;
		for (int k = 0; k < 5; k++)
		{
			bt.q[k] = (byte)k;
		}
		for (int l = 5; l < 260; l++)
		{
			bt.q[l] = (byte)num3;
			num -= 1U;
			if (num == 0U)
			{
				num2 += 1U;
				num = num2;
				num3 += 1U;
			}
		}
		bt.l = new b8[24, 32];
		for (int m = 0; m < 24; m++)
		{
			for (int n = 0; n < 32; n++)
			{
				bt.l[m, n] = new b8();
			}
		}
		bt.m = new b8();
		bt.m.b = 44943;
		bt.m.c = 172;
		bt.m.d = 132;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000D014 File Offset: 0x0000C014
	public static bool b(Stream A_0, Stream A_1, int A_2, e A_3)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		Coder.RangeEncoderInitialize();
		bt.a(A_2, A_3);
		for (;;)
		{
			bt.a a_ = bt.n;
			byte b = a_.a();
			int a_2 = A_1.ReadByte();
			if (b != 0)
			{
				a_.b(a_2);
				Coder.RangeEncodeSymbol();
			}
			else
			{
				a_.d(a_2);
				Coder.RangeShiftEncodeSymbol(14);
			}
			while (b7.b(bt.ab, b7.d))
			{
				Coder.RangeEncoderNormalize(A_0);
				do
				{
					bt.u++;
					a_ = a_.l();
					if (bt.a.b(a_, bt.a.d))
					{
						goto IL_103;
					}
				}
				while (a_.a() == bt.z);
				a_.c(a_2);
				Coder.RangeEncodeSymbol();
			}
			if (bt.u == 0 && bn.c(bn.a(bt.ab.a()), ba.n))
			{
				bt.n = bt.ab.a();
			}
			else
			{
				bt.a(a_);
				if (bt.s == 0)
				{
					bt.a();
				}
			}
			Coder.RangeEncoderNormalize(A_0);
		}
		IL_103:
		Coder.RangeEncoderFlush(A_0);
		return true;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000D12B File Offset: 0x0000C12B
	public static void a(e A_0, int A_1)
	{
		bt.t = A_1;
		bt.af = A_0;
		Coder.RangeEncoderInitialize();
		bt.a(A_1, bt.af);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000D14C File Offset: 0x0000C14C
	public static bool b(Stream A_0, Stream A_1, bool A_2)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		for (;;)
		{
			bt.a a_ = bt.n;
			byte b = a_.a();
			int num = A_1.ReadByte();
			if (num == -1 && !A_2)
			{
				break;
			}
			if (b != 0)
			{
				a_.b(num);
				Coder.RangeEncodeSymbol();
			}
			else
			{
				a_.d(num);
				Coder.RangeShiftEncodeSymbol(14);
			}
			while (b7.b(bt.ab, b7.d))
			{
				Coder.RangeEncoderNormalize(A_0);
				do
				{
					bt.u++;
					a_ = a_.l();
					if (bt.a.b(a_, bt.a.d))
					{
						return true;
					}
				}
				while (a_.a() == bt.z);
				a_.c(num);
				Coder.RangeEncodeSymbol();
			}
			if (bt.u == 0 && bn.c(bn.a(bt.ab.a()), ba.n))
			{
				bt.n = bt.ab.a();
			}
			else
			{
				bt.a(a_);
				if (bt.s == 0)
				{
					bt.a();
				}
			}
			Coder.RangeEncoderNormalize(A_0);
		}
		return true;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000D25A File Offset: 0x0000C25A
	public static void a(Stream A_0)
	{
		Coder.RangeEncoderFlush(A_0);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000D262 File Offset: 0x0000C262
	public static void b(int A_0, e A_1)
	{
		bt.t = A_0;
		bt.af = A_1;
		bt.ag = true;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000D278 File Offset: 0x0000C278
	public static bool a(Stream A_0, Stream A_1, bool A_2)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (bt.ag && bt.aj == 0)
		{
			Coder.RangeDecoderInitialize(A_1);
			bt.a(bt.t, bt.af);
			bt.ah = bt.n;
			bt.ai = bt.ah.a();
			bt.ag = false;
		}
		for (;;)
		{
			if (bt.aj == 0)
			{
				if (bt.ai != 0)
				{
					bt.ah.e();
				}
				else
				{
					bt.ah.d();
				}
				Coder.RangeRemoveSubrange();
			}
			while ((b7.b(bt.ab, b7.d) && bt.aj != 2) || bt.aj == 1)
			{
				bt.aj = 0;
				if (A_2)
				{
					Coder.RangeDecoderNormalize(A_1);
				}
				else if (!Coder.SafeRangeDecoderNormalize(A_1))
				{
					goto Block_8;
				}
				do
				{
					bt.u++;
					bt.ah = bt.ah.l();
					if (bt.a.b(bt.ah, bt.a.d))
					{
						goto Block_9;
					}
				}
				while (bt.ah.a() == bt.z);
				bt.ah.h();
				Coder.RangeRemoveSubrange();
			}
			if (bt.aj != 2)
			{
				A_0.WriteByte(bt.ab.b());
				if (bt.u == 0 && bn.c(bn.a(bt.ab.a()), ba.n))
				{
					bt.n = bt.ab.a();
				}
				else
				{
					bt.a(bt.ah);
					if (bt.s == 0)
					{
						bt.a();
					}
				}
				bt.ah = bt.n;
				bt.ai = bt.ah.a();
			}
			bt.aj = 0;
			if (A_2)
			{
				Coder.RangeDecoderNormalize(A_1);
			}
			else if (!Coder.SafeRangeDecoderNormalize(A_1))
			{
				goto Block_18;
			}
		}
		Block_8:
		bt.aj = 1;
		return true;
		Block_9:
		bt.aj = 0;
		return true;
		Block_18:
		bt.aj = 2;
		return true;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000D450 File Offset: 0x0000C450
	public static bool a(Stream A_0, Stream A_1, int A_2, e A_3)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		Coder.RangeDecoderInitialize(A_1);
		bt.a(A_2, A_3);
		bt.a a_ = bt.n;
		byte b = a_.a();
		for (;;)
		{
			if (b != 0)
			{
				a_.e();
			}
			else
			{
				a_.d();
			}
			Coder.RangeRemoveSubrange();
			while (b7.b(bt.ab, b7.d))
			{
				Coder.RangeDecoderNormalize(A_1);
				do
				{
					bt.u++;
					a_ = a_.l();
					if (bt.a.b(a_, bt.a.d))
					{
						return true;
					}
				}
				while (a_.a() == bt.z);
				a_.h();
				Coder.RangeRemoveSubrange();
			}
			A_0.WriteByte(bt.ab.b());
			if (bt.u == 0 && bn.c(bn.a(bt.ab.a()), ba.n))
			{
				bt.n = bt.ab.a();
			}
			else
			{
				bt.a(a_);
				if (bt.s == 0)
				{
					bt.a();
				}
			}
			a_ = bt.n;
			b = a_.a();
			Coder.RangeDecoderNormalize(A_1);
		}
		return true;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000D574 File Offset: 0x0000C574
	private static void a(int A_0, e A_1)
	{
		Array.Clear(bt.r, 0, bt.r.Length);
		bt.s = 1;
		if (A_0 < 2)
		{
			bt.u = bt.t;
			bt.a a = bt.n;
			while (bt.a.a(a.l(), bt.a.d))
			{
				bt.u--;
				a = a.l();
			}
			return;
		}
		bt.t = A_0;
		bt.u = A_0;
		bt.aa = A_1;
		ba.f();
		bt.w = -((A_0 < 12) ? A_0 : 12) - 1;
		bt.x = bt.w;
		bt.n = bt.a.a(ba.c());
		bt.n.b(bt.a.d);
		bt.n.a(byte.MaxValue);
		bt.n.a((ushort)(bt.n.a() + 2));
		bt.n.b(b7.a(ba.b(128U)));
		bt.y = 0;
		for (int i = 0; i < 256; i++)
		{
			b7 b = bt.n.f().a(i);
			b.a((byte)i);
			b.b(1);
			b.a(bt.a.d);
		}
		uint num = 0U;
		int num2 = 0;
		while (num < 25U)
		{
			while ((uint)bt.q[num2] == num)
			{
				num2++;
			}
			for (int j = 0; j < 8; j++)
			{
				checked(bt.o[(int)((IntPtr)(unchecked((ulong)num))), (int)((IntPtr)(unchecked((long)j)))]) = (ushort)(16384L - (long)((int)bt.ac[j] / (num2 + 1)));
			}
			for (int k = 8; k < 64; k += 8)
			{
				for (int l = 0; l < 8; l++)
				{
					checked
					{
						bt.o[(int)((IntPtr)(unchecked((ulong)num))), (int)((IntPtr)(unchecked((long)(k + l))))] = bt.o[(int)((IntPtr)(unchecked((ulong)num))), (int)((IntPtr)(unchecked((long)l)))];
					}
				}
			}
			num += 1U;
		}
		num = 0U;
		uint num3 = 0U;
		while (num < 24U)
		{
			while ((uint)bt.q[(int)((UIntPtr)(num3 + 3U))] == num + 3U)
			{
				num3 += 1U;
			}
			for (int m = 0; m < 32; m++)
			{
				checked(bt.l[(int)((IntPtr)(unchecked((ulong)num))), (int)((IntPtr)(unchecked((long)m)))]).a(2U * num3 + 5U);
			}
			num += 1U;
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000D7A8 File Offset: 0x0000C7A8
	private static void a(bt.a A_0)
	{
		b7 b = b7.d;
		bt.a a_ = bt.n;
		uint num = (uint)bt.ab.c();
		byte b2 = bt.ab.b();
		bt.a a = bt.ab.a();
		bt.a a_2 = A_0.l();
		if (num < 31U && bt.a.a(a_2, bt.a.d))
		{
			if (a_2.a() != 0)
			{
				b = a_2.f();
				if (b.b() != b2)
				{
					byte b3;
					do
					{
						b3 = b.a(1).b();
						b = b7.b(b);
					}
					while (b3 != b2);
					if (b.a(0).c() >= b.a(-1).c())
					{
						bt.b(b.a(0), b.a(-1));
						b = b7.a(b);
					}
				}
				uint num2 = (b.c() < 115) ? 2U : 0U;
				b.b(b.c() + (byte)num2);
				a_2.a(a_2.i() + (ushort)((byte)num2));
			}
			else
			{
				b = a_2.g();
				b.b(b.c() + ((b.c() < 32) ? 1 : 0));
			}
		}
		if (bt.u == 0 && bt.a.a(a, bt.a.d))
		{
			bt.ab.a(bt.a(true, b, A_0));
			if (!bt.a.b(bt.ab.a(), bt.a.d))
			{
				bt.n = bt.ab.a();
				return;
			}
		}
		else
		{
			ba.q.a(0, b2);
			ba.q = bn.b(ba.q);
			bt.a a_3 = bt.a.a(ba.q);
			if (!bn.c(ba.q, ba.n))
			{
				if (bt.a.a(a, bt.a.d))
				{
					if (bn.f(bn.a(a), ba.n))
					{
						a = bt.a(false, b, A_0);
					}
				}
				else
				{
					a = bt.a(b, A_0);
				}
				if (!bt.a.b(a, bt.a.d))
				{
					if (--bt.u == 0)
					{
						a_3 = a;
						ba.q = bn.a(ba.q, bt.a.a(bt.n, A_0) ? 1 : 0);
					}
					else if (bt.aa > global::e.c)
					{
						a_3 = a;
						ba.q = ba.r;
						bt.u = 0;
					}
					uint num3 = (uint)A_0.a();
					uint num4 = (uint)A_0.i() - num3 - num;
					byte b4 = (b2 >= 64) ? 8 : 0;
					while (bt.a.a(a_, A_0))
					{
						uint num5 = (uint)a_.a();
						if (num5 != 0U)
						{
							if ((num5 & 1U) != 0U)
							{
								b = b7.a(ba.c(bn.a(a_.f()), num5 + 1U >> 1));
								if (b7.b(b, b7.d))
								{
									goto IL_458;
								}
								a_.b(b);
							}
							a_.a(a_.i() + ((3U * num5 + 1U < num3) ? 1 : 0));
						}
						else
						{
							b = b7.a(ba.b(1U));
							if (b7.b(b, b7.d))
							{
								goto IL_458;
							}
							bt.a(b, a_.g());
							a_.b(b);
							if (b.c() < 30)
							{
								b.b(b.c() + b.c());
							}
							else
							{
								b.b(120);
							}
							a_.a((ushort)((int)b.c() + bt.v + ((num3 > 2U) ? 1 : 0)));
						}
						uint num2 = (uint)((ulong)(2U * num) * (ulong)((long)(a_.i() + 6)));
						uint num6 = num4 + (uint)a_.i();
						if (num2 < 6U * num6)
						{
							num2 = 1U + ((num2 > num6) ? 1U : 0U) + ((num2 >= 4U * num6) ? 1U : 0U);
							a_.a(a_.i() + 4);
						}
						else
						{
							num2 = 4U + ((num2 > 9U * num6) ? 1U : 0U) + ((num2 > 12U * num6) ? 1U : 0U) + ((num2 > 15U * num6) ? 1U : 0U);
							a_.a(a_.i() + (ushort)num2);
						}
						b7 a_4 = a_.f();
						byte a_5;
						a_.a(a_5 = a_.a() + 1);
						b = b7.b(a_4, (int)a_5);
						b.a(a_3);
						b.a(b2);
						b.b((byte)num2);
						a_.b(a_.b() | b4);
						a_ = a_.l();
					}
					bt.n = a;
					return;
				}
			}
		}
		IL_458:
		bt.a(a_, A_0, a);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000DC18 File Offset: 0x0000CC18
	private static bt.a a(bool A_0, b7 A_1, bt.a A_2)
	{
		bt.a a = bt.ab.a();
		b7[] array = new b7[16];
		uint num = 0U;
		byte b = bt.ab.b();
		if (!A_0)
		{
			array[(int)((UIntPtr)(num++))] = bt.ab;
			if (bt.a.b(A_2.l(), bt.a.d))
			{
				goto IL_173;
			}
		}
		bool flag = false;
		if (b7.a(A_1, b7.d))
		{
			A_2 = A_2.l();
			flag = true;
		}
		for (;;)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				A_2 = A_2.l();
				if (A_2.a() != 0)
				{
					A_1 = A_2.f();
					byte b2;
					if (A_1.b() != b)
					{
						do
						{
							b2 = A_1.a(1).b();
							A_1 = b7.b(A_1);
						}
						while (b2 != b);
					}
					b2 = ((A_1.c() < 115) ? 1 : 0);
					A_1.b(A_1.c() + b2);
					A_2.a(A_2.i() + (ushort)b2);
				}
				else
				{
					A_1 = A_2.g();
					A_1.b(A_1.c() + (byte)(((A_2.l().a() == 0) ? 1 : 0) & ((A_1.c() < 24) ? 1 : 0)));
				}
			}
			if (bt.a.a(A_1.a(), a))
			{
				break;
			}
			array[(int)((UIntPtr)(num++))] = A_1;
			if (!bt.a.a(A_2.l(), bt.a.d))
			{
				goto IL_173;
			}
		}
		A_2 = A_1.a();
		IL_173:
		if (num == 0U)
		{
			return A_2;
		}
		byte a_ = 0;
		byte b3 = (b >= 64) ? 16 : 0;
		b = a.a();
		byte a_2 = b;
		bt.a a_3 = bt.a.a(bn.b(bn.a(a), 1));
		b3 |= ((b >= 64) ? 8 : 0);
		byte a_4;
		if (A_2.a() != 0)
		{
			A_1 = A_2.f();
			if (A_1.b() != b)
			{
				byte b4;
				do
				{
					b4 = A_1.a(1).b();
					A_1 = b7.b(A_1);
				}
				while (b4 != b);
			}
			uint num2 = (uint)(A_1.c() - 1);
			uint num3 = (uint)((long)(A_2.i() - (ushort)A_2.a()) - (long)((ulong)num2));
			a_4 = (byte)(1U + ((2U * num2 <= num3) ? ((5U * num2 > num3) ? 1U : 0U) : ((num2 + 2U * num3 - 3U) / num3)));
		}
		else
		{
			a_4 = A_2.j();
		}
		for (;;)
		{
			bt.a a2 = bt.a.a(ba.c());
			if (bt.a.b(a2, bt.a.d))
			{
				break;
			}
			a2.a(a_);
			a2.b(b3);
			a2.c(a_2);
			a2.d(a_4);
			a2.a(a_3);
			a2.b(A_2);
			A_2 = a2;
			array[(int)((UIntPtr)(num -= 1U))].a(A_2);
			if (num == 0U)
			{
				return A_2;
			}
		}
		return bt.a.d;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000DEDC File Offset: 0x0000CEDC
	private static bt.a a(b7 A_0, bt.a A_1)
	{
		b7[] array = new b7[16];
		uint num = 0U;
		bt.a a_ = A_1;
		bt.a a = bt.a.a(ba.q);
		byte b = bt.ab.b();
		array[(int)((UIntPtr)(num++))] = bt.ab;
		bt.ab.a(a);
		bt.u++;
		bool flag = false;
		if (b7.a(A_0, b7.d))
		{
			A_1 = A_1.l();
			flag = true;
		}
		for (;;)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				if (bt.a.b(A_1.l(), bt.a.d))
				{
					break;
				}
				A_1 = A_1.l();
				if (A_1.a() != 0)
				{
					A_0 = A_1.f();
					byte b2;
					if (A_0.b() != b)
					{
						do
						{
							b2 = A_0.a(1).b();
							A_0 = b7.b(A_0);
						}
						while (b2 != b);
					}
					b2 = ((A_0.c() < 115) ? 2 : 0);
					A_0.b(A_0.c() + b2);
					A_1.a(A_1.i() + (ushort)b2);
				}
				else
				{
					A_0 = A_1.g();
					A_0.b(A_0.c() + ((A_0.c() < 32) ? 1 : 0));
				}
			}
			if (bt.a.a(A_0.a(), bt.a.d))
			{
				goto IL_1A6;
			}
			array[(int)((UIntPtr)(num++))] = A_0;
			A_0.a(a);
			bt.u++;
		}
		if (bt.aa > global::e.c)
		{
			do
			{
				array[(int)((UIntPtr)(num -= 1U))].a(A_1);
			}
			while (num != 0U);
			ba.q = bn.b(ba.r, 1);
			bt.u = 1;
		}
		return A_1;
		IL_1A6:
		if (bt.aa > global::e.c)
		{
			A_1 = A_0.a();
			do
			{
				array[(int)((UIntPtr)(num -= 1U))].a(A_1);
			}
			while (num != 0U);
			ba.q = bn.b(ba.r, 1);
			bt.u = 1;
			return A_1;
		}
		if (bt.a.d(A_0.a(), a))
		{
			b7 b3 = bt.ab;
			bt.ab = A_0;
			A_0.a(bt.a(false, b7.d, A_1));
			bt.ab = b3;
		}
		if (bt.u == 1 && bt.a.b(a_, bt.n))
		{
			bt.ab.a(A_0.a());
			ba.q = bn.a(ba.q);
		}
		return A_0.a();
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000E140 File Offset: 0x0000D140
	private static void a(bt.a A_0, bt.a A_1, bt.a A_2)
	{
		ba.q = ba.r;
		bt.a a_ = bt.n;
		while (bt.a.a(a_, A_0))
		{
			byte b;
			a_.a(b = a_.a() - 1);
			if (b == 0)
			{
				a_.b((a_.b() & 16) + ((a_.f().b() >= 64) ? 8 : 0));
				b7 b2 = a_.f();
				bt.a(a_.g(), b2);
				ba.a(bn.a(b2));
				a_.d((byte)(a_.j() + 11 >> 3));
			}
			else
			{
				a_.a((uint)(a_.a() + 3 >> 1), false);
			}
			a_ = a_.l();
		}
		while (bt.a.a(a_, A_1))
		{
			if (a_.a() == 0)
			{
				a_.d(a_.j() - (byte)(a_.j() >> 1));
			}
			else
			{
				ushort num;
				a_.a(num = a_.i() + 4);
				if (num > (ushort)(128 + 4 * a_.a()))
				{
					a_.a((uint)(a_.a() + 2 >> 1), true);
				}
			}
			a_ = a_.l();
		}
		if (bt.aa > global::e.c)
		{
			bt.n = A_2;
			ba.m += (((ba.s[1].a() & 1U) == 0U) ? 1U : 0U);
			return;
		}
		if (bt.aa == global::e.c)
		{
			while (bt.a.a(bt.n.l(), bt.a.d))
			{
				bt.n = bt.n.l();
			}
			bt.n.e(0);
			bt.aa += 1;
			ba.m = 0U;
			bt.u = bt.t;
			return;
		}
		if (bt.aa == global::e.a || ba.d() < ba.l >> 1)
		{
			bt.a(bt.t, bt.aa);
			bt.s = 0;
			return;
		}
		while (bt.a.a(bt.n.l(), bt.a.d))
		{
			bt.n = bt.n.l();
		}
		do
		{
			bt.n.a(0);
			ba.b();
		}
		while (ba.d() > 3U * (ba.l >> 2));
		ba.m = 0U;
		bt.u = bt.t;
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000E37C File Offset: 0x0000D37C
	private static void b(b7 A_0, b7 A_1)
	{
		byte a_ = A_0.b();
		byte a_2 = A_0.c();
		bt.a a_3 = A_0.a();
		A_0.a(A_1.b());
		A_0.b(A_1.c());
		A_0.a(A_1.a());
		A_1.a(a_);
		A_1.b(a_2);
		A_1.a(a_3);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000E3E3 File Offset: 0x0000D3E3
	private static void a(b7 A_0, b7 A_1)
	{
		A_0.a(A_1.b());
		A_0.b(A_1.c());
		A_0.a(A_1.a());
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000E40F File Offset: 0x0000D40F
	private static int a(int A_0, int A_1, int A_2)
	{
		return A_0 + (1 << A_1 - A_2) >> A_1;
	}

	// Token: 0x06000225 RID: 549 RVA: 0x0000E420 File Offset: 0x0000D420
	private static void a()
	{
		bt.s = 1;
		Array.Clear(bt.r, 0, bt.r.Length);
	}

	// Token: 0x040001B5 RID: 437
	public const uint a = 2225909647U;

	// Token: 0x040001B6 RID: 438
	public const char b = 'I';

	// Token: 0x040001B7 RID: 439
	public const int c = 16;

	// Token: 0x040001B8 RID: 440
	private const byte d = 5;

	// Token: 0x040001B9 RID: 441
	private const byte e = 7;

	// Token: 0x040001BA RID: 442
	private const byte f = 7;

	// Token: 0x040001BB RID: 443
	private const byte g = 14;

	// Token: 0x040001BC RID: 444
	private const uint h = 128U;

	// Token: 0x040001BD RID: 445
	private const uint i = 16384U;

	// Token: 0x040001BE RID: 446
	private const uint j = 124U;

	// Token: 0x040001BF RID: 447
	private const uint k = 9U;

	// Token: 0x040001C0 RID: 448
	private static b8[,] l;

	// Token: 0x040001C1 RID: 449
	private static b8 m;

	// Token: 0x040001C2 RID: 450
	private static bt.a n;

	// Token: 0x040001C3 RID: 451
	private static ushort[,] o = new ushort[25, 64];

	// Token: 0x040001C4 RID: 452
	private static byte[] p = new byte[256];

	// Token: 0x040001C5 RID: 453
	private static byte[] q = new byte[260];

	// Token: 0x040001C6 RID: 454
	private static byte[] r = new byte[256];

	// Token: 0x040001C7 RID: 455
	private static byte s;

	// Token: 0x040001C8 RID: 456
	private static int t;

	// Token: 0x040001C9 RID: 457
	private static int u;

	// Token: 0x040001CA RID: 458
	private static int v;

	// Token: 0x040001CB RID: 459
	private static int w;

	// Token: 0x040001CC RID: 460
	private static int x;

	// Token: 0x040001CD RID: 461
	private static byte y;

	// Token: 0x040001CE RID: 462
	private static byte z;

	// Token: 0x040001CF RID: 463
	private static e aa;

	// Token: 0x040001D0 RID: 464
	private static b7 ab;

	// Token: 0x040001D1 RID: 465
	private static readonly ushort[] ac = new ushort[]
	{
		15581,
		7999,
		22975,
		18675,
		25761,
		23228,
		26162,
		24657
	};

	// Token: 0x040001D2 RID: 466
	private static readonly byte[] ad = new byte[]
	{
		25,
		14,
		9,
		7,
		5,
		5,
		4,
		4,
		4,
		3,
		3,
		3,
		2,
		2,
		2,
		2
	};

	// Token: 0x040001D3 RID: 467
	private static readonly uint[] ae = new uint[]
	{
		0U,
		1996959894U,
		3993919788U,
		2567524794U,
		124634137U,
		1886057615U,
		3915621685U,
		2657392035U,
		249268274U,
		2044508324U,
		3772115230U,
		2547177864U,
		162941995U,
		2125561021U,
		3887607047U,
		2428444049U,
		498536548U,
		1789927666U,
		4089016648U,
		2227061214U,
		450548861U,
		1843258603U,
		4107580753U,
		2211677639U,
		325883990U,
		1684777152U,
		4251122042U,
		2321926636U,
		335633487U,
		1661365465U,
		4195302755U,
		2366115317U,
		997073096U,
		1281953886U,
		3579855332U,
		2724688242U,
		1006888145U,
		1258607687U,
		3524101629U,
		2768942443U,
		901097722U,
		1119000684U,
		3686517206U,
		2898065728U,
		853044451U,
		1172266101U,
		3705015759U,
		2882616665U,
		651767980U,
		1373503546U,
		3369554304U,
		3218104598U,
		565507253U,
		1454621731U,
		3485111705U,
		3099436303U,
		671266974U,
		1594198024U,
		3322730930U,
		2970347812U,
		795835527U,
		1483230225U,
		3244367275U,
		3060149565U,
		1994146192U,
		31158534U,
		2563907772U,
		4023717930U,
		1907459465U,
		112637215U,
		2680153253U,
		3904427059U,
		2013776290U,
		251722036U,
		2517215374U,
		3775830040U,
		2137656763U,
		141376813U,
		2439277719U,
		3865271297U,
		1802195444U,
		476864866U,
		2238001368U,
		4066508878U,
		1812370925U,
		453092731U,
		2181625025U,
		4111451223U,
		1706088902U,
		314042704U,
		2344532202U,
		4240017532U,
		1658658271U,
		366619977U,
		2362670323U,
		4224994405U,
		1303535960U,
		984961486U,
		2747007092U,
		3569037538U,
		1256170817U,
		1037604311U,
		2765210733U,
		3554079995U,
		1131014506U,
		879679996U,
		2909243462U,
		3663771856U,
		1141124467U,
		855842277U,
		2852801631U,
		3708648649U,
		1342533948U,
		654459306U,
		3188396048U,
		3373015174U,
		1466479909U,
		544179635U,
		3110523913U,
		3462522015U,
		1591671054U,
		702138776U,
		2966460450U,
		3352799412U,
		1504918807U,
		783551873U,
		3082640443U,
		3233442989U,
		3988292384U,
		2596254646U,
		62317068U,
		1957810842U,
		3939845945U,
		2647816111U,
		81470997U,
		1943803523U,
		3814918930U,
		2489596804U,
		225274430U,
		2053790376U,
		3826175755U,
		2466906013U,
		167816743U,
		2097651377U,
		4027552580U,
		2265490386U,
		503444072U,
		1762050814U,
		4150417245U,
		2154129355U,
		426522225U,
		1852507879U,
		4275313526U,
		2312317920U,
		282753626U,
		1742555852U,
		4189708143U,
		2394877945U,
		397917763U,
		1622183637U,
		3604390888U,
		2714866558U,
		953729732U,
		1340076626U,
		3518719985U,
		2797360999U,
		1068828381U,
		1219638859U,
		3624741850U,
		2936675148U,
		906185462U,
		1090812512U,
		3747672003U,
		2825379669U,
		829329135U,
		1181335161U,
		3412177804U,
		3160834842U,
		628085408U,
		1382605366U,
		3423369109U,
		3138078467U,
		570562233U,
		1426400815U,
		3317316542U,
		2998733608U,
		733239954U,
		1555261956U,
		3268935591U,
		3050360625U,
		752459403U,
		1541320221U,
		2607071920U,
		3965973030U,
		1969922972U,
		40735498U,
		2617837225U,
		3943577151U,
		1913087877U,
		83908371U,
		2512341634U,
		3803740692U,
		2075208622U,
		213261112U,
		2463272603U,
		3855990285U,
		2094854071U,
		198958881U,
		2262029012U,
		4057260610U,
		1759359992U,
		534414190U,
		2176718541U,
		4139329115U,
		1873836001U,
		414664567U,
		2282248934U,
		4279200368U,
		1711684554U,
		285281116U,
		2405801727U,
		4167216745U,
		1634467795U,
		376229701U,
		2685067896U,
		3608007406U,
		1308918612U,
		956543938U,
		2808555105U,
		3495958263U,
		1231636301U,
		1047427035U,
		2932959818U,
		3654703836U,
		1088359270U,
		936918000U,
		2847714899U,
		3736837829U,
		1202900863U,
		817233897U,
		3183342108U,
		3401237130U,
		1404277552U,
		615818150U,
		3134207493U,
		3453421203U,
		1423857449U,
		601450431U,
		3009837614U,
		3294710456U,
		1567103746U,
		711928724U,
		3020668471U,
		3272380065U,
		1510334235U,
		755167117U
	};

	// Token: 0x040001D4 RID: 468
	private static e af;

	// Token: 0x040001D5 RID: 469
	private static bool ag;

	// Token: 0x040001D6 RID: 470
	private static bt.a ah;

	// Token: 0x040001D7 RID: 471
	private static byte ai;

	// Token: 0x040001D8 RID: 472
	private static byte aj = 0;

	// Token: 0x0200003B RID: 59
	internal struct a
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000E442 File Offset: 0x0000D442
		public a(uint A_0)
		{
			this.b = A_0;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000E44B File Offset: 0x0000D44B
		public byte a()
		{
			return bt.a.c[(int)((UIntPtr)this.b)];
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000E45A File Offset: 0x0000D45A
		public void a(byte A_0)
		{
			bt.a.c[(int)((UIntPtr)this.b)] = A_0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000E46A File Offset: 0x0000D46A
		public byte b()
		{
			return bt.a.c[(int)((UIntPtr)(this.b + 1U))];
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000E47B File Offset: 0x0000D47B
		public void b(byte A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 1U))] = A_0;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000E48D File Offset: 0x0000D48D
		public ushort i()
		{
			return (ushort)((int)bt.a.c[(int)((UIntPtr)(this.b + 2U))] | (int)bt.a.c[(int)((UIntPtr)(this.b + 3U))] << 8);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000E4B1 File Offset: 0x0000D4B1
		public void a(ushort A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 2U))] = (byte)A_0;
			bt.a.c[(int)((UIntPtr)(this.b + 3U))] = (byte)(A_0 >> 8);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000E4D8 File Offset: 0x0000D4D8
		public b7 f()
		{
			return new b7((uint)((int)bt.a.c[(int)((UIntPtr)(this.b + 4U))] | (int)bt.a.c[(int)((UIntPtr)(this.b + 5U))] << 8 | (int)bt.a.c[(int)((UIntPtr)(this.b + 6U))] << 16 | (int)bt.a.c[(int)((UIntPtr)(this.b + 7U))] << 24));
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000E534 File Offset: 0x0000D534
		public void b(b7 A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 4U))] = (byte)A_0.b;
			bt.a.c[(int)((UIntPtr)(this.b + 5U))] = (byte)(A_0.b >> 8);
			bt.a.c[(int)((UIntPtr)(this.b + 6U))] = (byte)(A_0.b >> 16);
			bt.a.c[(int)((UIntPtr)(this.b + 7U))] = (byte)(A_0.b >> 24);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000E5A8 File Offset: 0x0000D5A8
		public bt.a l()
		{
			return new bt.a((uint)((int)bt.a.c[(int)((UIntPtr)(this.b + 8U))] | (int)bt.a.c[(int)((UIntPtr)(this.b + 9U))] << 8 | (int)bt.a.c[(int)((UIntPtr)(this.b + 10U))] << 16 | (int)bt.a.c[(int)((UIntPtr)(this.b + 11U))] << 24));
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000E604 File Offset: 0x0000D604
		public void b(bt.a A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 8U))] = (byte)A_0.b;
			bt.a.c[(int)((UIntPtr)(this.b + 9U))] = (byte)(A_0.b >> 8);
			bt.a.c[(int)((UIntPtr)(this.b + 10U))] = (byte)(A_0.b >> 16);
			bt.a.c[(int)((UIntPtr)(this.b + 11U))] = (byte)(A_0.b >> 24);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000E678 File Offset: 0x0000D678
		public b7 g()
		{
			return new b7(this.b + 2U);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000E687 File Offset: 0x0000D687
		public byte n()
		{
			return bt.a.c[(int)((UIntPtr)(this.b + 2U))];
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000E698 File Offset: 0x0000D698
		public void c(byte A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 2U))] = A_0;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000E6AA File Offset: 0x0000D6AA
		public byte j()
		{
			return bt.a.c[(int)((UIntPtr)(this.b + 3U))];
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000E6BB File Offset: 0x0000D6BB
		public void d(byte A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 3U))] = A_0;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000E6D0 File Offset: 0x0000D6D0
		public bt.a c()
		{
			return new bt.a((uint)((int)bt.a.c[(int)((UIntPtr)(this.b + 4U))] | (int)bt.a.c[(int)((UIntPtr)(this.b + 5U))] << 8 | (int)bt.a.c[(int)((UIntPtr)(this.b + 6U))] << 16 | (int)bt.a.c[(int)((UIntPtr)(this.b + 7U))] << 24));
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000E72C File Offset: 0x0000D72C
		public void a(bt.a A_0)
		{
			bt.a.c[(int)((UIntPtr)(this.b + 4U))] = (byte)A_0.b;
			bt.a.c[(int)((UIntPtr)(this.b + 5U))] = (byte)(A_0.b >> 8);
			bt.a.c[(int)((UIntPtr)(this.b + 6U))] = (byte)(A_0.b >> 16);
			bt.a.c[(int)((UIntPtr)(this.b + 7U))] = (byte)(A_0.b >> 24);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000E79D File Offset: 0x0000D79D
		public static bt.a a(bn A_0)
		{
			return new bt.a(A_0.b);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000E7AB File Offset: 0x0000D7AB
		public static bt.a b(bt.a A_0, int A_1)
		{
			A_0.b = (uint)((ulong)A_0.b + (ulong)((long)(A_1 * 12)));
			return A_0;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000E7C4 File Offset: 0x0000D7C4
		public static bt.a a(bt.a A_0, int A_1)
		{
			A_0.b = (uint)((ulong)A_0.b - (ulong)((long)(A_1 * 12)));
			return A_0;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000E7DD File Offset: 0x0000D7DD
		public static bool d(bt.a A_0, bt.a A_1)
		{
			return A_0.b <= A_1.b;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000E7F2 File Offset: 0x0000D7F2
		public static bool c(bt.a A_0, bt.a A_1)
		{
			return A_0.b >= A_1.b;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000E807 File Offset: 0x0000D807
		public static bool b(bt.a A_0, bt.a A_1)
		{
			return A_0.b == A_1.b;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000E819 File Offset: 0x0000D819
		public static bool a(bt.a A_0, bt.a A_1)
		{
			return A_0.b != A_1.b;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000E830 File Offset: 0x0000D830
		public bool a(object A_0)
		{
			if (A_0 is bt.a)
			{
				return ((bt.a)A_0).b == this.b;
			}
			return base.Equals(A_0);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000E86D File Offset: 0x0000D86D
		public int m()
		{
			return this.b.GetHashCode();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000E87C File Offset: 0x0000D87C
		public void d(int A_0)
		{
			b7 ab = this.g();
			int num = (int)bt.q[(int)(ab.c() - 1)];
			int num2 = (int)(bt.p[(int)this.l().a()] + bt.y + this.b()) + (bt.x >> 26 & 32);
			if ((int)ab.b() == A_0)
			{
				bt.ab = ab;
				ab.b(ab.c() + ((ab.c() < 196) ? 1 : 0));
				Coder.LowCount = 0U;
				Coder.HighCount = (uint)bt.o[num, num2];
				ref ushort ptr = ref bt.o[num, num2];
				ptr += (ushort)(128L - (long)bt.a((int)bt.o[num, num2], 7, 2));
				bt.y = 1;
				bt.x++;
				return;
			}
			Coder.LowCount = (uint)bt.o[num, num2];
			ref ushort ptr2 = ref bt.o[num, num2];
			ptr2 -= (ushort)bt.a((int)bt.o[num, num2], 7, 2);
			Coder.HighCount = 16384U;
			bt.v = (int)bt.ad[bt.o[num, num2] >> 10];
			bt.r[(int)ab.b()] = bt.s;
			bt.y = 0;
			bt.z = 0;
			bt.ab = b7.d;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000E9EC File Offset: 0x0000D9EC
		public void b(int A_0)
		{
			uint num = (uint)this.f().b();
			b7 b = this.f();
			Coder.Scale = (uint)this.i();
			if ((ulong)num == (ulong)((long)A_0))
			{
				Coder.HighCount = (uint)b.c();
				bt.y = ((2U * Coder.HighCount >= Coder.Scale) ? 1 : 0);
				bt.ab = b;
				bt.ab.b(bt.ab.c() + 4);
				this.a(this.i() + 4);
				bt.x += (int)bt.y;
				if (b.c() > 124)
				{
					this.k();
				}
				Coder.LowCount = 0U;
				return;
			}
			uint num2 = (uint)b.c();
			num = (uint)this.a();
			bt.y = 0;
			do
			{
				b7 b2;
				b = (b2 = b7.b(b));
				if ((int)b2.b() == A_0)
				{
					goto Block_6;
				}
				num2 += (uint)b.c();
			}
			while ((num -= 1U) != 0U);
			Coder.LowCount = num2;
			bt.r[(int)b.b()] = bt.s;
			bt.z = this.a();
			num = (uint)this.a();
			bt.ab = b7.d;
			do
			{
				byte[] r = bt.r;
				b7 b3;
				b = (b3 = b7.a(b));
				r[(int)b3.b()] = bt.s;
			}
			while ((num -= 1U) != 0U);
			Coder.HighCount = Coder.Scale;
			return;
			Block_6:
			Coder.HighCount = (Coder.LowCount = num2) + (uint)b.c();
			this.a(b);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000EB50 File Offset: 0x0000DB50
		public void c(int A_0)
		{
			b8 b = this.o();
			uint num = 0U;
			uint num2 = (uint)(this.a() - bt.z);
			b7 b2 = b7.a(this.f(), 1);
			for (;;)
			{
				uint num3 = (uint)b2.a(1).b();
				b2 = b7.b(b2);
				if (bt.r[(int)((UIntPtr)num3)] != bt.s)
				{
					bt.r[(int)((UIntPtr)num3)] = bt.s;
					if ((ulong)num3 == (ulong)((long)A_0))
					{
						goto IL_B2;
					}
					num += (uint)b2.c();
					if ((num2 -= 1U) == 0U)
					{
						break;
					}
				}
			}
			Coder.LowCount = num;
			Coder.Scale += Coder.LowCount;
			Coder.HighCount = Coder.Scale;
			b8 b3 = b;
			b3.b += (ushort)Coder.Scale;
			bt.z = this.a();
			return;
			IL_B2:
			Coder.LowCount = num;
			num += (uint)b2.c();
			Coder.HighCount = num;
			b7 a_ = b2;
			while ((num2 -= 1U) != 0U)
			{
				uint num3;
				do
				{
					num3 = (uint)a_.a(1).b();
					a_ = b7.b(a_);
				}
				while (bt.r[(int)((UIntPtr)num3)] == bt.s);
				num += (uint)a_.c();
			}
			Coder.Scale += num;
			b.a();
			this.c(b2);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000EC80 File Offset: 0x0000DC80
		public void d()
		{
			b7 ab = this.g();
			int num = (int)bt.q[(int)(ab.c() - 1)];
			int num2 = (int)(bt.p[(int)this.l().a()] + bt.y + this.b()) + (bt.x >> 26 & 32);
			if (Coder.RangeGetCurrentShiftCount(14) < (uint)bt.o[num, num2])
			{
				bt.ab = ab;
				ab.b(ab.c() + ((ab.c() < 196) ? 1 : 0));
				Coder.LowCount = 0U;
				Coder.HighCount = (uint)bt.o[num, num2];
				ref ushort ptr = ref bt.o[num, num2];
				ptr += (ushort)(128L - (long)bt.a((int)bt.o[num, num2], 7, 2));
				bt.y = 1;
				bt.x++;
				return;
			}
			Coder.LowCount = (uint)bt.o[num, num2];
			ref ushort ptr2 = ref bt.o[num, num2];
			ptr2 -= (ushort)bt.a((int)bt.o[num, num2], 7, 2);
			Coder.HighCount = 16384U;
			bt.v = (int)bt.ad[bt.o[num, num2] >> 10];
			bt.r[(int)ab.b()] = bt.s;
			bt.y = 0;
			bt.z = 0;
			bt.ab = b7.d;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000EDFC File Offset: 0x0000DDFC
		public void e()
		{
			uint num = (uint)this.f().c();
			b7 b = this.f();
			Coder.Scale = (uint)this.i();
			uint num2 = Coder.RangeGetCurrentCount();
			if (num2 < num)
			{
				Coder.HighCount = num;
				bt.y = ((2U * Coder.HighCount >= Coder.Scale) ? 1 : 0);
				bt.ab = b;
				num += 4U;
				bt.ab.b((byte)num);
				this.a(this.i() + 4);
				bt.x += (int)bt.y;
				if (num > 124U)
				{
					this.k();
				}
				Coder.LowCount = 0U;
				return;
			}
			uint num3 = (uint)this.a();
			bt.y = 0;
			do
			{
				uint num4 = num;
				b7 b2;
				b = (b2 = b7.b(b));
				if ((num = num4 + (uint)b2.c()) > num2)
				{
					goto Block_6;
				}
			}
			while ((num3 -= 1U) != 0U);
			Coder.LowCount = num;
			bt.r[(int)b.b()] = bt.s;
			bt.z = this.a();
			num3 = (uint)this.a();
			bt.ab = b7.d;
			do
			{
				byte[] r = bt.r;
				b7 b3;
				b = (b3 = b7.a(b));
				r[(int)b3.b()] = bt.s;
			}
			while ((num3 -= 1U) != 0U);
			Coder.HighCount = Coder.Scale;
			return;
			Block_6:
			Coder.HighCount = num;
			Coder.LowCount = Coder.HighCount - (uint)b.c();
			this.a(b);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000EF4C File Offset: 0x0000DF4C
		public void h()
		{
			b8 b = this.o();
			uint num = 0U;
			uint num2 = (uint)(this.a() - bt.z);
			uint num3 = 0U;
			b7 b2 = b7.a(this.f(), 1);
			for (;;)
			{
				uint num4 = (uint)b2.a(1).b();
				b2 = b7.b(b2);
				if (bt.r[(int)((UIntPtr)num4)] != bt.s)
				{
					num += (uint)b2.c();
					bt.a.e[(int)((UIntPtr)(num3++))] = b2;
					if ((num2 -= 1U) == 0U)
					{
						break;
					}
				}
			}
			Coder.Scale += num;
			uint num5 = Coder.RangeGetCurrentCount();
			num3 = 0U;
			b2 = bt.a.e[(int)((UIntPtr)num3)];
			if (num5 < num)
			{
				num = 0U;
				while ((num += (uint)b2.c()) <= num5)
				{
					b2 = bt.a.e[(int)((UIntPtr)(num3 += 1U))];
				}
				Coder.HighCount = num;
				Coder.LowCount = Coder.HighCount - (uint)b2.c();
				b.a();
				this.c(b2);
				return;
			}
			Coder.LowCount = num;
			Coder.HighCount = Coder.Scale;
			num2 = (uint)(this.a() - bt.z);
			bt.z = this.a();
			do
			{
				bt.r[(int)bt.a.e[(int)((UIntPtr)num3)].b()] = bt.s;
				num3 += 1U;
			}
			while ((num2 -= 1U) != 0U);
			b8 b3 = b;
			b3.b += (ushort)Coder.Scale;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000F0C0 File Offset: 0x0000E0C0
		public void a(b7 A_0)
		{
			bt.ab = A_0;
			bt.ab.b(bt.ab.c() + 4);
			this.a(this.i() + 4);
			if (A_0.a(0).c() > A_0.a(-1).c())
			{
				bt.b(A_0.a(0), A_0.a(-1));
				A_0 = (bt.ab = b7.a(A_0));
				if (A_0.c() > 124)
				{
					this.k();
				}
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000F14C File Offset: 0x0000E14C
		public void c(b7 A_0)
		{
			bt.ab = A_0;
			bt.ab.b(bt.ab.c() + 4);
			this.a(this.i() + 4);
			if (A_0.c() > 124)
			{
				this.k();
			}
			bt.s += 1;
			bt.x = bt.w;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000F1AC File Offset: 0x0000E1AC
		public b8 o()
		{
			uint num = (uint)(2 * this.a());
			b8 b;
			if (this.a() != 255)
			{
				num = (uint)this.l().a();
				int num2 = (int)(bt.q[(int)(this.a() + 2)] - 3);
				int num3 = (int)(((this.i() > (ushort)(11 * (this.a() + 1))) ? 1 : 0) + (((long)(2 * this.a()) < (long)((ulong)(num + (uint)bt.z))) ? 2 : 0) + this.b());
				b = bt.l[num2, num3];
				Coder.Scale = b.b();
			}
			else
			{
				b = bt.m;
				Coder.Scale = 1U;
			}
			return b;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000F250 File Offset: 0x0000E250
		public void k()
		{
			uint num = (uint)this.a();
			b7 b = bt.ab;
			while (b7.a(b, this.f()))
			{
				bt.b(b.a(0), b.a(-1));
				b = b7.a(b);
			}
			b.b(b.c() + 4);
			this.a(this.i() + 4);
			uint num2 = (uint)(this.i() - (ushort)b.c());
			int num3 = (bt.u != 0 || bt.aa > global::e.c) ? 1 : 0;
			b.b((byte)((int)b.c() + num3 >> 1));
			this.a((ushort)b.c());
			do
			{
				uint num4 = num2;
				b7 b2;
				b = (b2 = b7.b(b));
				num2 = num4 - (uint)b2.c();
				b.b((byte)((int)b.c() + num3 >> 1));
				this.a(this.i() + (ushort)b.c());
				if (b.a(0).c() > b.a(-1).c())
				{
					b7 a_ = b;
					byte b3 = a_.b();
					byte b4 = a_.c();
					bt.a a_2 = a_.a();
					byte b5;
					b7 b6;
					do
					{
						bt.a(a_.a(0), a_.a(-1));
						b5 = b4;
						a_ = (b6 = b7.a(a_));
					}
					while (b5 > b6.a(-1).c());
					a_.a(b3);
					a_.b(b4);
					a_.a(a_2);
				}
			}
			while ((num -= 1U) != 0U);
			if (b.c() == 0)
			{
				b7 b7;
				do
				{
					num += 1U;
					b = (b7 = b7.a(b));
				}
				while (b7.c() == 0);
				num2 += num;
				uint a_3 = (uint)(this.a() + 2 >> 1);
				this.a(this.a() - (byte)num);
				if (this.a() == 0)
				{
					byte b3 = this.f().b();
					byte b4 = this.f().c();
					bt.a a_2 = this.f().a();
					b4 = (byte)(((long)(2 * b4) + (long)((ulong)num2) - 1L) / (long)((ulong)num2));
					if (b4 > 41)
					{
						b4 = 41;
					}
					ba.b(bn.a(this.f()), a_3);
					this.c(b3);
					this.d(b4);
					this.a(a_2);
					this.b((this.b() & 16) + ((b3 >= 64) ? 8 : 0));
					bt.ab = this.g();
					return;
				}
				this.b(b7.a(ba.b(bn.a(this.f()), a_3, (uint)(this.a() + 2 >> 1))));
				this.b(this.b() & 247);
				num = (uint)this.a();
				b = this.f();
				this.b(this.b() | ((b.b() >= 64) ? 8 : 0));
				do
				{
					byte b8 = this.b();
					b7 b9;
					b = (b9 = b7.b(b));
					this.b(b8 | ((b9.b() >= 64) ? 8 : 0));
				}
				while ((num -= 1U) != 0U);
			}
			num2 -= num2 >> 1;
			this.a(this.i() + (ushort)num2);
			this.b(this.b() | 4);
			bt.ab = this.f();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000F58C File Offset: 0x0000E58C
		public void a(uint A_0, bool A_1)
		{
			int num = (int)this.a();
			int num2 = A_1 ? 1 : 0;
			this.b(b7.a(ba.b(bn.a(this.f()), A_0, (uint)(num + 2 >> 1))));
			b7 a_ = this.f();
			this.b((this.b() & 16 + (A_1 ? 4 : 0)) + ((a_.b() >= 64) ? 8 : 0));
			int num3 = (int)(this.i() - (ushort)a_.c());
			a_.b((byte)((int)a_.c() + num2 >> num2));
			this.a((ushort)a_.c());
			do
			{
				int num4 = num3;
				b7 b;
				a_ = (b = b7.b(a_));
				num3 = num4 - (int)b.c();
				a_.b((byte)((int)a_.c() + num2 >> num2));
				this.a(this.i() + (ushort)a_.c());
				this.b(this.b() | ((a_.b() >= 64) ? 8 : 0));
			}
			while (--num != 0);
			num3 = num3 + num2 >> num2;
			this.a(this.i() + (ushort)num3);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F6A8 File Offset: 0x0000E6A8
		public bt.a a(int A_0)
		{
			b7 b;
			if (this.a() != 0)
			{
				uint num = (uint)(this.a() + 2 >> 1);
				this.b(b7.a(ba.a(bn.a(this.f()), num)));
				int num2 = (int)this.a();
				b = b7.b(this.f(), num2);
				while (b7.c(b, this.f()))
				{
					if (bn.f(bn.a(b.a()), ba.n))
					{
						b.a(bt.a.d);
						bt.b(b, this.f().a(num2--));
					}
					else if (A_0 < bt.t)
					{
						b.a(b.a().a(A_0 + 1));
					}
					else
					{
						b.a(bt.a.d);
					}
					b = b7.a(b);
				}
				if (num2 != (int)this.a() && A_0 != 0)
				{
					this.a((byte)num2);
					b = this.f();
					if (num2 < 0)
					{
						ba.b(bn.a(b), num);
						ba.a(bn.a(this));
						return bt.a.d;
					}
					if (num2 == 0)
					{
						this.b((this.b() & 16) + ((b.b() >= 64) ? 8 : 0));
						bt.a(this.g(), b);
						ba.b(bn.a(b), num);
						this.d((byte)(this.j() + 11 >> 3));
					}
					else
					{
						this.a(num, (int)this.i() > 16 * num2);
					}
				}
				return this;
			}
			b = this.g();
			if (!bn.c(bn.a(b.a()), ba.n))
			{
				ba.a(bn.a(this));
				return bt.a.d;
			}
			if (A_0 < bt.t)
			{
				b.a(b.a().a(A_0 + 1));
			}
			else
			{
				b.a(bt.a.d);
			}
			if (bt.a.b(b.a(), bt.a.d) && (long)A_0 > 9L)
			{
				ba.a(bn.a(this));
				return bt.a.d;
			}
			return this;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000F8D0 File Offset: 0x0000E8D0
		public bt.a e(int A_0)
		{
			if (this.a() != 0)
			{
				b7 a_ = b7.b(this.f(), (int)this.a());
				while (b7.c(a_, this.f()))
				{
					if (bn.c(bn.a(a_.a()), ba.n) && A_0 < bt.t)
					{
						a_.a(a_.a().e(A_0 + 1));
					}
					else
					{
						a_.a(bt.a.d);
					}
					a_ = b7.a(a_);
				}
				return this;
			}
			b7 b = this.g();
			if (bn.c(bn.a(b.a()), ba.n) && A_0 < bt.t)
			{
				b.a(b.a().e(A_0 + 1));
			}
			else
			{
				b.a(bt.a.d);
			}
			if (bt.a.b(b.a(), bt.a.d) && (this.l().a() == 0 || this.l().b() == 255))
			{
				ba.b(bn.a(this), 1U);
				return bt.a.d;
			}
			return this;
		}

		// Token: 0x040001D9 RID: 473
		public const int a = 12;

		// Token: 0x040001DA RID: 474
		public uint b;

		// Token: 0x040001DB RID: 475
		public static byte[] c;

		// Token: 0x040001DC RID: 476
		public static readonly bt.a d = new bt.a(0U);

		// Token: 0x040001DD RID: 477
		private static b7[] e = new b7[256];
	}
}
