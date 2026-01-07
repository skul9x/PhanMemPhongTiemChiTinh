using System;

// Token: 0x02000005 RID: 5
internal abstract class c8
{
	// Token: 0x0600001B RID: 27 RVA: 0x00004C03 File Offset: 0x00003C03
	protected bo m()
	{
		return this.b;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00004C0B File Offset: 0x00003C0B
	public byte o()
	{
		return (byte)this.m();
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00004C13 File Offset: 0x00003C13
	public c8(bo A_0, int A_1) : this(A_0, A_1, e8.a)
	{
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00004C1E File Offset: 0x00003C1E
	public c8(bo A_0, int A_1, e8 A_2)
	{
		this.b = A_0;
		this.c = A_1;
		this.a = new ci(A_2);
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00004C40 File Offset: 0x00003C40
	public virtual void a(object[] A_0)
	{
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00004C42 File Offset: 0x00003C42
	public virtual void a(byte[] A_0, int A_1)
	{
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00004C44 File Offset: 0x00003C44
	public virtual int e()
	{
		return this.c;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00004C4C File Offset: 0x00003C4C
	public virtual byte[] b()
	{
		byte[] array = new byte[this.e()];
		array[0] = (byte)this.m();
		return array;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00004C6F File Offset: 0x00003C6F
	public ci n()
	{
		return this.a;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00004C77 File Offset: 0x00003C77
	public virtual string a()
	{
		return string.Empty;
	}

	// Token: 0x0400000A RID: 10
	private ci a;

	// Token: 0x0400000B RID: 11
	private bo b;

	// Token: 0x0400000C RID: 12
	private int c;
}
