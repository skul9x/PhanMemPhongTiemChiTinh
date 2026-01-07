using System;
using System.IO;

// Token: 0x020000FC RID: 252
internal class s : d3
{
	// Token: 0x0600088F RID: 2191 RVA: 0x0003CB42 File Offset: 0x0003BB42
	internal new void a(ev A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0003CB4B File Offset: 0x0003BB4B
	public new void a(byte[] A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0003CB65 File Offset: 0x0003BB65
	public s() : base(s.a)
	{
		base.b(null);
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0003CB79 File Offset: 0x0003BB79
	public s(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(s.a, A_0, A_1)
	{
		this.e = base.y();
		this.a(this.e[0] as ev);
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003CBA7 File Offset: 0x0003BBA7
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.d.Length;
		}
		return this.m().Length;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0003CBC8 File Offset: 0x0003BBC8
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.d);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0003CBDC File Offset: 0x0003BBDC
	private new void b()
	{
		if (this.d != null)
		{
			return;
		}
		this.d = this.b;
	}

	// Token: 0x0400059D RID: 1437
	private new static a6 a = eq.a("MSODRAWING");

	// Token: 0x0400059E RID: 1438
	private new byte[] b;

	// Token: 0x0400059F RID: 1439
	private new ev c;

	// Token: 0x040005A0 RID: 1440
	private new byte[] d;

	// Token: 0x040005A1 RID: 1441
	internal new object[] e;
}
