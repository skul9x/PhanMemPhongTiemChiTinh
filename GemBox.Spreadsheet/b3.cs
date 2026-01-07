using System;

// Token: 0x02000012 RID: 18
internal class b3 : ct
{
	// Token: 0x060000AC RID: 172 RVA: 0x00005F7C File Offset: 0x00004F7C
	internal b3(string A_0, int A_1, int A_2, cw A_3) : base(A_0)
	{
		this.a = A_1;
		this.d = A_2;
		this.c = new aj(A_3.a);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00005FB4 File Offset: 0x00004FB4
	internal b3(string A_0, byte[] A_1) : base(A_0)
	{
		this.a = A_1.Length;
		this.b = A_1;
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00005FDB File Offset: 0x00004FDB
	internal b3(string A_0, int A_1, aj A_2) : base(A_0)
	{
		this.a = A_1;
		this.c = A_2;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00006000 File Offset: 0x00005000
	public int b()
	{
		return this.a;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00006008 File Offset: 0x00005008
	public byte[] a()
	{
		if (this.b != null)
		{
			return this.b;
		}
		if (this.c != null)
		{
			byte[] array = this.c(this);
			this.a(array);
			return array;
		}
		throw new u("Internal error: No data or getStreamDataMethod.");
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x0000604C File Offset: 0x0000504C
	public void b(byte[] A_0)
	{
		this.a = A_0.Length;
		this.d = -1;
		this.b = A_0;
		this.c = null;
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x0000606C File Offset: 0x0000506C
	public void a(int A_0, aj A_1)
	{
		this.a = A_0;
		this.d = -1;
		this.b = null;
		this.c = A_1;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x0000608C File Offset: 0x0000508C
	private void a(byte[] A_0)
	{
		if (A_0.Length != this.a)
		{
			throw new u(string.Concat(new object[]
			{
				"Stream data has size of ",
				A_0.Length,
				" bytes, and expected was ",
				this.a,
				" bytes."
			}));
		}
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000060E8 File Offset: 0x000050E8
	internal void c()
	{
		this.b = this.a();
		this.c = null;
	}

	// Token: 0x0400003B RID: 59
	private int a;

	// Token: 0x0400003C RID: 60
	private byte[] b;

	// Token: 0x0400003D RID: 61
	private aj c;

	// Token: 0x0400003E RID: 62
	internal int d = -1;

	// Token: 0x0400003F RID: 63
	internal int e = -1;
}
