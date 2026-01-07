using System;

// Token: 0x0200000F RID: 15
internal class ct
{
	// Token: 0x06000089 RID: 137 RVA: 0x00005A8B File Offset: 0x00004A8B
	internal ct(string A_0)
	{
		this.a = A_0;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00005A9A File Offset: 0x00004A9A
	public string e()
	{
		return this.a;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00005AA2 File Offset: 0x00004AA2
	public void e(string A_0)
	{
		if (A_0 == null || A_0.Length == 0)
		{
			throw new u("Directory entry name can't be empty.");
		}
		if (A_0.Length > 31)
		{
			throw new u("Directory entry name can't be larger than 31 character.");
		}
		this.a = A_0;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00005AD6 File Offset: 0x00004AD6
	internal byte[] d()
	{
		return fr.a(this.b, 16);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00005AE5 File Offset: 0x00004AE5
	internal void d(byte[] A_0)
	{
		fr.a(A_0, 16, ref this.b);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00005AF5 File Offset: 0x00004AF5
	internal byte[] g()
	{
		return fr.a(this.c, 4);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00005B03 File Offset: 0x00004B03
	internal void f(byte[] A_0)
	{
		fr.a(A_0, 4, ref this.c);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00005B12 File Offset: 0x00004B12
	internal byte[] f()
	{
		return fr.a(this.d, 8);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00005B20 File Offset: 0x00004B20
	internal void c(byte[] A_0)
	{
		fr.a(A_0, 8, ref this.d);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00005B2F File Offset: 0x00004B2F
	internal byte[] i()
	{
		return fr.a(this.e, 8);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00005B3D File Offset: 0x00004B3D
	internal void g(byte[] A_0)
	{
		fr.a(A_0, 8, ref this.e);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00005B4C File Offset: 0x00004B4C
	internal byte[] h()
	{
		return fr.a(this.f, 4);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00005B5A File Offset: 0x00004B5A
	internal void e(byte[] A_0)
	{
		fr.a(A_0, 4, ref this.f);
	}

	// Token: 0x04000033 RID: 51
	private string a;

	// Token: 0x04000034 RID: 52
	private byte[] b;

	// Token: 0x04000035 RID: 53
	private byte[] c;

	// Token: 0x04000036 RID: 54
	private byte[] d;

	// Token: 0x04000037 RID: 55
	private byte[] e;

	// Token: 0x04000038 RID: 56
	private byte[] f;
}
