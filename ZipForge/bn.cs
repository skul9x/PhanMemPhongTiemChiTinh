using System;
using System.Reflection;

// Token: 0x0200004D RID: 77
[DefaultMember("Item")]
internal struct bn
{
	// Token: 0x060002EC RID: 748 RVA: 0x0001154F File Offset: 0x0001054F
	public bn(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00011558 File Offset: 0x00010558
	public byte a(int A_0)
	{
		return bn.c[(int)(checked((IntPtr)(unchecked((ulong)this.b + (ulong)((long)A_0)))))];
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0001156B File Offset: 0x0001056B
	public void a(int A_0, byte A_1)
	{
		bn.c[(int)(checked((IntPtr)(unchecked((ulong)this.b + (ulong)((long)A_0)))))] = A_1;
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0001157F File Offset: 0x0001057F
	public static bn a(by A_0)
	{
		return new bn(A_0.b);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x0001158D File Offset: 0x0001058D
	public static bn a(bt.a A_0)
	{
		return new bn(A_0.b);
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x0001159B File Offset: 0x0001059B
	public static bn a(b7 A_0)
	{
		return new bn(A_0.b);
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x000115A9 File Offset: 0x000105A9
	public static bn b(bn A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b + (ulong)((long)A_1));
		return A_0;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x000115BF File Offset: 0x000105BF
	public static bn b(bn A_0, uint A_1)
	{
		A_0.b += A_1;
		return A_0;
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x000115D1 File Offset: 0x000105D1
	public static bn b(bn A_0)
	{
		A_0.b += 1U;
		return A_0;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x000115E3 File Offset: 0x000105E3
	public static bn a(bn A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b - (ulong)((long)A_1));
		return A_0;
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x000115F9 File Offset: 0x000105F9
	public static bn a(bn A_0, uint A_1)
	{
		A_0.b -= A_1;
		return A_0;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0001160B File Offset: 0x0001060B
	public static bn a(bn A_0)
	{
		A_0.b -= 1U;
		return A_0;
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0001161D File Offset: 0x0001061D
	public static uint g(bn A_0, bn A_1)
	{
		return A_0.b - A_1.b;
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x0001162E File Offset: 0x0001062E
	public static bool f(bn A_0, bn A_1)
	{
		return A_0.b < A_1.b;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00011640 File Offset: 0x00010640
	public static bool e(bn A_0, bn A_1)
	{
		return A_0.b <= A_1.b;
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00011655 File Offset: 0x00010655
	public static bool d(bn A_0, bn A_1)
	{
		return A_0.b > A_1.b;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x00011667 File Offset: 0x00010667
	public static bool c(bn A_0, bn A_1)
	{
		return A_0.b >= A_1.b;
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0001167C File Offset: 0x0001067C
	public static bool b(bn A_0, bn A_1)
	{
		return A_0.b == A_1.b;
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0001168E File Offset: 0x0001068E
	public static bool a(bn A_0, bn A_1)
	{
		return A_0.b != A_1.b;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x000116A4 File Offset: 0x000106A4
	public bool a(object A_0)
	{
		if (A_0 is bn)
		{
			return ((bn)A_0).b == this.b;
		}
		return base.Equals(A_0);
	}

	// Token: 0x06000300 RID: 768 RVA: 0x000116E1 File Offset: 0x000106E1
	public int a()
	{
		return this.b.GetHashCode();
	}

	// Token: 0x04000260 RID: 608
	public const int a = 1;

	// Token: 0x04000261 RID: 609
	public uint b;

	// Token: 0x04000262 RID: 610
	public static byte[] c;

	// Token: 0x04000263 RID: 611
	public static readonly bn d = new bn(0U);
}
