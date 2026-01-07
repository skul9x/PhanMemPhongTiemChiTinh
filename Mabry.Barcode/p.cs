using System;

// Token: 0x0200000A RID: 10
internal class p : z
{
	// Token: 0x06000028 RID: 40 RVA: 0x000029D4 File Offset: 0x000019D4
	public p(short A_0, string A_1)
	{
		this.a = A_0;
		this.b = A_1;
		this.a = -1;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000029FC File Offset: 0x000019FC
	public p(char A_0, string A_1)
	{
		this.a = (short)A_0;
		this.b = A_1;
		this.a = -1;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002A28 File Offset: 0x00001A28
	public p(short A_0, string A_1, short A_2)
	{
		this.a = A_0;
		this.b = A_1;
		this.a = A_2;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002A50 File Offset: 0x00001A50
	public p(char A_0, string A_1, short A_2)
	{
		this.a = (short)A_0;
		this.b = A_1;
		this.a = A_2;
	}

	// Token: 0x04000049 RID: 73
	public new short a;
}
