using System;
using System.IO;

// Token: 0x020000A3 RID: 163
internal class ba : d3
{
	// Token: 0x06000597 RID: 1431 RVA: 0x00028241 File Offset: 0x00027241
	public new void a(bool A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x0002824A File Offset: 0x0002724A
	public new void c(ushort A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x00028253 File Offset: 0x00027253
	public new void a(ushort A_0)
	{
		this.d = A_0;
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x0002825C File Offset: 0x0002725C
	public new void b(ushort A_0)
	{
		this.e = A_0;
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x00028265 File Offset: 0x00027265
	public ba(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(ba.a, A_0, A_1)
	{
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x00028274 File Offset: 0x00027274
	public ba() : base(ba.a)
	{
		base.b(null);
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x00028288 File Offset: 0x00027288
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.f.Length;
		}
		return this.m().Length;
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x000282A9 File Offset: 0x000272A9
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.f);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x000282C0 File Offset: 0x000272C0
	private new void b()
	{
		if (this.f != null)
		{
			return;
		}
		dl dl = new dl();
		ushort a_ = this.b ? 2 : 0;
		dl.a(this.c, 0);
		dl.a(this.d, 2);
		dl.a(a_, 4);
		dl.a(this.e, 6);
		dl.a(0, 8);
		this.f = dl.b();
	}

	// Token: 0x040003DF RID: 991
	private new static a6 a = eq.a("NOTE");

	// Token: 0x040003E0 RID: 992
	private new bool b;

	// Token: 0x040003E1 RID: 993
	private new ushort c;

	// Token: 0x040003E2 RID: 994
	private new ushort d;

	// Token: 0x040003E3 RID: 995
	private new ushort e;

	// Token: 0x040003E4 RID: 996
	private byte[] f;
}
