using System;

// Token: 0x0200003F RID: 63
internal struct by
{
	// Token: 0x06000266 RID: 614 RVA: 0x0000FD1B File Offset: 0x0000ED1B
	public by(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000FD24 File Offset: 0x0000ED24
	public uint a()
	{
		return (uint)((int)by.c[(int)((UIntPtr)this.b)] | (int)by.c[(int)((UIntPtr)(this.b + 1U))] << 8 | (int)by.c[(int)((UIntPtr)(this.b + 2U))] << 16 | (int)by.c[(int)((UIntPtr)(this.b + 3U))] << 24);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0000FD78 File Offset: 0x0000ED78
	public void b(uint A_0)
	{
		by.c[(int)((UIntPtr)this.b)] = (byte)A_0;
		by.c[(int)((UIntPtr)(this.b + 1U))] = (byte)(A_0 >> 8);
		by.c[(int)((UIntPtr)(this.b + 2U))] = (byte)(A_0 >> 16);
		by.c[(int)((UIntPtr)(this.b + 3U))] = (byte)(A_0 >> 24);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000FDD0 File Offset: 0x0000EDD0
	public by b()
	{
		return new by((uint)((int)by.c[(int)((UIntPtr)(this.b + 4U))] | (int)by.c[(int)((UIntPtr)(this.b + 5U))] << 8 | (int)by.c[(int)((UIntPtr)(this.b + 6U))] << 16 | (int)by.c[(int)((UIntPtr)(this.b + 7U))] << 24));
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000FE2C File Offset: 0x0000EE2C
	public void b(by A_0)
	{
		by.c[(int)((UIntPtr)(this.b + 4U))] = (byte)A_0.b;
		by.c[(int)((UIntPtr)(this.b + 5U))] = (byte)(A_0.b >> 8);
		by.c[(int)((UIntPtr)(this.b + 6U))] = (byte)(A_0.b >> 16);
		by.c[(int)((UIntPtr)(this.b + 7U))] = (byte)(A_0.b >> 24);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000FEA0 File Offset: 0x0000EEA0
	public uint d()
	{
		return (uint)((int)by.c[(int)((UIntPtr)(this.b + 8U))] | (int)by.c[(int)((UIntPtr)(this.b + 9U))] << 8 | (int)by.c[(int)((UIntPtr)(this.b + 10U))] << 16 | (int)by.c[(int)((UIntPtr)(this.b + 11U))] << 24);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000FEF8 File Offset: 0x0000EEF8
	public void a(uint A_0)
	{
		by.c[(int)((UIntPtr)(this.b + 8U))] = (byte)A_0;
		by.c[(int)((UIntPtr)(this.b + 9U))] = (byte)(A_0 >> 8);
		by.c[(int)((UIntPtr)(this.b + 10U))] = (byte)(A_0 >> 16);
		by.c[(int)((UIntPtr)(this.b + 11U))] = (byte)(A_0 >> 24);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000FF54 File Offset: 0x0000EF54
	public bool c()
	{
		return this.b().b != 0U;
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000FF67 File Offset: 0x0000EF67
	public void a(by A_0)
	{
		A_0.b(this.b());
		this.b(A_0);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000FF80 File Offset: 0x0000EF80
	public void f()
	{
		this.b(this.b().b());
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000FFA1 File Offset: 0x0000EFA1
	public void c(by A_0, uint A_1)
	{
		this.a(A_0);
		A_0.b(uint.MaxValue);
		A_0.a(A_1);
		this.b(this.a() + 1U);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000FFC8 File Offset: 0x0000EFC8
	public by e()
	{
		by result = this.b();
		this.f();
		this.b(this.a() - 1U);
		return result;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000FFF1 File Offset: 0x0000EFF1
	public static by a(bn A_0)
	{
		return new by(A_0.b);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000FFFF File Offset: 0x0000EFFF
	public static by b(by A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b + (ulong)((long)(A_1 * 12)));
		return A_0;
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00010018 File Offset: 0x0000F018
	public static by b(by A_0, uint A_1)
	{
		A_0.b += A_1 * 12U;
		return A_0;
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0001002D File Offset: 0x0000F02D
	public static by a(by A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b - (ulong)((long)(A_1 * 12)));
		return A_0;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00010046 File Offset: 0x0000F046
	public static by a(by A_0, uint A_1)
	{
		A_0.b -= A_1 * 12U;
		return A_0;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0001005B File Offset: 0x0000F05B
	public static bool b(by A_0, by A_1)
	{
		return A_0.b == A_1.b;
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0001006D File Offset: 0x0000F06D
	public static bool a(by A_0, by A_1)
	{
		return A_0.b != A_1.b;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00010084 File Offset: 0x0000F084
	public bool a(object A_0)
	{
		if (A_0 is by)
		{
			return ((by)A_0).b == this.b;
		}
		return base.Equals(A_0);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x000100C1 File Offset: 0x0000F0C1
	public int g()
	{
		return this.b.GetHashCode();
	}

	// Token: 0x040001F7 RID: 503
	public const int a = 12;

	// Token: 0x040001F8 RID: 504
	public uint b;

	// Token: 0x040001F9 RID: 505
	public static byte[] c;

	// Token: 0x040001FA RID: 506
	public static readonly by d = new by(0U);
}
