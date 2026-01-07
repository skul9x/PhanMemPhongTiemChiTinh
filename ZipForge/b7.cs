using System;
using System.Reflection;

// Token: 0x0200003D RID: 61
[DefaultMember("Item")]
internal struct b7
{
	// Token: 0x06000252 RID: 594 RVA: 0x0000FAE5 File Offset: 0x0000EAE5
	public b7(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000FAEE File Offset: 0x0000EAEE
	public byte b()
	{
		return b7.c[(int)((UIntPtr)this.b)];
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000FAFD File Offset: 0x0000EAFD
	public void a(byte A_0)
	{
		b7.c[(int)((UIntPtr)this.b)] = A_0;
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000FB0D File Offset: 0x0000EB0D
	public byte c()
	{
		return b7.c[(int)((UIntPtr)(this.b + 1U))];
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000FB1E File Offset: 0x0000EB1E
	public void b(byte A_0)
	{
		b7.c[(int)((UIntPtr)(this.b + 1U))] = A_0;
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000FB30 File Offset: 0x0000EB30
	public bt.a a()
	{
		return new bt.a((uint)((int)b7.c[(int)((UIntPtr)(this.b + 2U))] | (int)b7.c[(int)((UIntPtr)(this.b + 3U))] << 8 | (int)b7.c[(int)((UIntPtr)(this.b + 4U))] << 16 | (int)b7.c[(int)((UIntPtr)(this.b + 5U))] << 24));
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000FB8C File Offset: 0x0000EB8C
	public void a(bt.a A_0)
	{
		b7.c[(int)((UIntPtr)(this.b + 2U))] = (byte)A_0.b;
		b7.c[(int)((UIntPtr)(this.b + 3U))] = (byte)(A_0.b >> 8);
		b7.c[(int)((UIntPtr)(this.b + 4U))] = (byte)(A_0.b >> 16);
		b7.c[(int)((UIntPtr)(this.b + 5U))] = (byte)(A_0.b >> 24);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000FBFD File Offset: 0x0000EBFD
	public b7 a(int A_0)
	{
		return new b7((uint)((ulong)this.b + (ulong)((long)(A_0 * 6))));
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000FC11 File Offset: 0x0000EC11
	public static b7 a(bn A_0)
	{
		return new b7(A_0.b);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000FC1F File Offset: 0x0000EC1F
	public static b7 b(b7 A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b + (ulong)((long)(A_1 * 6)));
		return A_0;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000FC37 File Offset: 0x0000EC37
	public static b7 b(b7 A_0)
	{
		A_0.b += 6U;
		return A_0;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000FC49 File Offset: 0x0000EC49
	public static b7 a(b7 A_0, int A_1)
	{
		A_0.b = (uint)((ulong)A_0.b - (ulong)((long)(A_1 * 6)));
		return A_0;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000FC61 File Offset: 0x0000EC61
	public static b7 a(b7 A_0)
	{
		A_0.b -= 6U;
		return A_0;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000FC73 File Offset: 0x0000EC73
	public static bool d(b7 A_0, b7 A_1)
	{
		return A_0.b <= A_1.b;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000FC88 File Offset: 0x0000EC88
	public static bool c(b7 A_0, b7 A_1)
	{
		return A_0.b >= A_1.b;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000FC9D File Offset: 0x0000EC9D
	public static bool b(b7 A_0, b7 A_1)
	{
		return A_0.b == A_1.b;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000FCAF File Offset: 0x0000ECAF
	public static bool a(b7 A_0, b7 A_1)
	{
		return A_0.b != A_1.b;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000FCC4 File Offset: 0x0000ECC4
	public bool a(object A_0)
	{
		if (A_0 is b7)
		{
			return ((b7)A_0).b == this.b;
		}
		return base.Equals(A_0);
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000FD01 File Offset: 0x0000ED01
	public int d()
	{
		return this.b.GetHashCode();
	}

	// Token: 0x040001EF RID: 495
	public const int a = 6;

	// Token: 0x040001F0 RID: 496
	public uint b;

	// Token: 0x040001F1 RID: 497
	public static byte[] c;

	// Token: 0x040001F2 RID: 498
	public static readonly b7 d = new b7(0U);
}
