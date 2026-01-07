using System;

// Token: 0x0200008B RID: 139
internal class cc
{
	// Token: 0x060004B2 RID: 1202 RVA: 0x00025E10 File Offset: 0x00024E10
	public x c()
	{
		return this.f;
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x00025E18 File Offset: 0x00024E18
	public ushort e()
	{
		return this.b;
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x00025E20 File Offset: 0x00024E20
	public byte a()
	{
		return this.c;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00025E28 File Offset: 0x00024E28
	public string d()
	{
		return this.d;
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x00025E30 File Offset: 0x00024E30
	public bool b()
	{
		return this.a() != byte.MaxValue;
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x00025E42 File Offset: 0x00024E42
	public cc(ushort A_0, string A_1, bo A_2, x A_3) : this(A_0, A_1, A_2, A_3, byte.MaxValue)
	{
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x00025E54 File Offset: 0x00024E54
	public cc(ushort A_0, string A_1, bo A_2, x A_3, byte A_4)
	{
		this.b = A_0;
		this.d = A_1;
		this.e = A_2;
		this.f = A_3;
		this.c = A_4;
	}

	// Token: 0x0400038E RID: 910
	public const byte a = 255;

	// Token: 0x0400038F RID: 911
	private ushort b;

	// Token: 0x04000390 RID: 912
	private byte c = byte.MaxValue;

	// Token: 0x04000391 RID: 913
	private string d;

	// Token: 0x04000392 RID: 914
	private bo e;

	// Token: 0x04000393 RID: 915
	private x f;
}
