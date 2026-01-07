using System;
using System.Collections;
using System.IO;

// Token: 0x0200003C RID: 60
internal class c1 : d3
{
	// Token: 0x06000243 RID: 579 RVA: 0x00012B35 File Offset: 0x00011B35
	public new void a(ushort A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00012B3E File Offset: 0x00011B3E
	public new void b(ushort A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00012B47 File Offset: 0x00011B47
	public c1(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(c1.a, A_0, A_1)
	{
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00012B61 File Offset: 0x00011B61
	public c1() : base(c1.a)
	{
		base.b(null);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00012B80 File Offset: 0x00011B80
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return A_2;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00012B83 File Offset: 0x00011B83
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.e.Length;
		}
		return this.m().Length;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00012BA4 File Offset: 0x00011BA4
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.e);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00012BB8 File Offset: 0x00011BB8
	private new void b()
	{
		if (this.e != null)
		{
			return;
		}
		dl dl = new dl();
		dl dl2 = dl;
		byte[] a_ = new byte[10];
		dl2.a(a_, 0);
		dl.a(this.d, 10);
		dl.a(this.c, 12);
		dl dl3 = dl;
		byte[] a_2 = new byte[4];
		dl3.a(a_2, 14);
		this.e = dl.b();
	}

	// Token: 0x040001A9 RID: 425
	private new static a6 a = eq.a("TXO");

	// Token: 0x040001AA RID: 426
	private new ArrayList b = new ArrayList();

	// Token: 0x040001AB RID: 427
	private new ushort c;

	// Token: 0x040001AC RID: 428
	private new ushort d;

	// Token: 0x040001AD RID: 429
	private new byte[] e;
}
