using System;

// Token: 0x0200002C RID: 44
internal class aa
{
	// Token: 0x060000BE RID: 190 RVA: 0x0000B144 File Offset: 0x0000A144
	public aa()
	{
		this.a = -1;
		this.b = -1;
		this.c = aa.a.b;
		this.d = 0;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x0000B174 File Offset: 0x0000A174
	public aa(int A_0, int A_1, aa.a A_2, int A_3)
	{
		this.a = A_0;
		this.b = A_1;
		this.c = A_2;
		this.d = A_3;
	}

	// Token: 0x0400009E RID: 158
	public int a;

	// Token: 0x0400009F RID: 159
	public int b;

	// Token: 0x040000A0 RID: 160
	public aa.a c;

	// Token: 0x040000A1 RID: 161
	public int d;

	// Token: 0x0200002D RID: 45
	public enum a
	{
		// Token: 0x040000A3 RID: 163
		a = 1,
		// Token: 0x040000A4 RID: 164
		b
	}
}
